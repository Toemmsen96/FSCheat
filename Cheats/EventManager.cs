using System;
using System.Collections.Generic;
using System.Reflection;
using CTDynamicModMenu.Commands;
using HarmonyLib;

namespace FSCheat.Cheats
{
    /// <summary>
    /// Shared logic for the "Events" commands: starts vault incidents on demand.
    ///
    /// Mirrors how the game itself starts a random incident (VaultEmergencyState.DoEmergency /
    /// CreateRoomEmergencyEvent): the incident is queued as an Emergency RandomEvent on the
    /// GameRandomEventMgr, which runs it as soon as the vault is idle (entrance door closed, no dialog
    /// open, not in build/assign mode, ...). Invaders (raiders, deathclaws, ghouls, ...) then use their
    /// IEmergencyManager.BeginAttack() and arrive at the vault door; room incidents (fire, radroaches,
    /// mole rats, radscorpions) call Room.StartEmergency() on the target room.
    /// </summary>
    internal static class EventManager
    {
        internal const string Category = "Events";

        // Incident types offered by the generic /incident command. Scorched is left out on purpose:
        // it is the Ultracite season's combat-wave system and depends on season wave data.
        internal static readonly ERoomEmergencyMode[] TriggerableTypes =
        {
            ERoomEmergencyMode.Raiders,
            ERoomEmergencyMode.Deathclaw,
            ERoomEmergencyMode.Ghoul,
            ERoomEmergencyMode.Fire,
            ERoomEmergencyMode.Radroach,
            ERoomEmergencyMode.Molerat,
            ERoomEmergencyMode.Radscorpion,
            ERoomEmergencyMode.Protectron,
            ERoomEmergencyMode.Alien,
            ERoomEmergencyMode.Securitron,
            ERoomEmergencyMode.EnclaveSecurity,
            ERoomEmergencyMode.EnclavePowerArmor,
            ERoomEmergencyMode.Gen1Synth,
            ERoomEmergencyMode.Gen2Synth,
        };

        private static readonly Dictionary<string, ERoomEmergencyMode> typeAliases = new Dictionary<string, ERoomEmergencyMode>
        {
            { "raider", ERoomEmergencyMode.Raiders },
            { "raiders", ERoomEmergencyMode.Raiders },
            { "deathclaw", ERoomEmergencyMode.Deathclaw },
            { "deathclaws", ERoomEmergencyMode.Deathclaw },
            { "ghoul", ERoomEmergencyMode.Ghoul },
            { "ghouls", ERoomEmergencyMode.Ghoul },
            { "feral", ERoomEmergencyMode.Ghoul },
            { "ferals", ERoomEmergencyMode.Ghoul },
            { "feralghoul", ERoomEmergencyMode.Ghoul },
            { "feralghouls", ERoomEmergencyMode.Ghoul },
            { "fire", ERoomEmergencyMode.Fire },
            { "fires", ERoomEmergencyMode.Fire },
            { "radroach", ERoomEmergencyMode.Radroach },
            { "radroaches", ERoomEmergencyMode.Radroach },
            { "roach", ERoomEmergencyMode.Radroach },
            { "roaches", ERoomEmergencyMode.Radroach },
            { "molerat", ERoomEmergencyMode.Molerat },
            { "molerats", ERoomEmergencyMode.Molerat },
            { "radscorpion", ERoomEmergencyMode.Radscorpion },
            { "radscorpions", ERoomEmergencyMode.Radscorpion },
            { "scorpion", ERoomEmergencyMode.Radscorpion },
            { "scorpions", ERoomEmergencyMode.Radscorpion },
            { "protectron", ERoomEmergencyMode.Protectron },
            { "protectrons", ERoomEmergencyMode.Protectron },
            { "alien", ERoomEmergencyMode.Alien },
            { "aliens", ERoomEmergencyMode.Alien },
            { "securitron", ERoomEmergencyMode.Securitron },
            { "securitrons", ERoomEmergencyMode.Securitron },
            { "enclavesecurity", ERoomEmergencyMode.EnclaveSecurity },
            { "enclave", ERoomEmergencyMode.EnclaveSecurity },
            { "enclavepowerarmor", ERoomEmergencyMode.EnclavePowerArmor },
            { "powerarmor", ERoomEmergencyMode.EnclavePowerArmor },
            { "gen1synth", ERoomEmergencyMode.Gen1Synth },
            { "gen1synths", ERoomEmergencyMode.Gen1Synth },
            { "gen2synth", ERoomEmergencyMode.Gen2Synth },
            { "gen2synths", ERoomEmergencyMode.Gen2Synth },
        };

        /// <summary>Parses a user supplied incident name (case, spaces, '-' and '_' are ignored).</summary>
        internal static bool TryParseType(string input, out ERoomEmergencyMode mode)
        {
            mode = ERoomEmergencyMode.None;
            if (string.IsNullOrEmpty(input)) return false;
            string key = input.ToLowerInvariant().Replace(" ", "").Replace("-", "").Replace("_", "");
            return typeAliases.TryGetValue(key, out mode);
        }

        internal static string TypeList => "raiders, deathclaws, ghouls, fire, radroaches, molerats, radscorpions, protectrons, aliens, securitrons, enclavesecurity, enclavepowerarmor, gen1synth, gen2synth";

        internal static string DisplayName(ERoomEmergencyMode mode)
        {
            switch (mode)
            {
                case ERoomEmergencyMode.Raiders: return "Raiders";
                case ERoomEmergencyMode.Deathclaw: return "Deathclaws";
                case ERoomEmergencyMode.Ghoul: return "Feral ghouls";
                case ERoomEmergencyMode.Fire: return "Fire";
                case ERoomEmergencyMode.Radroach: return "Radroaches";
                case ERoomEmergencyMode.Molerat: return "Mole rats";
                case ERoomEmergencyMode.Radscorpion: return "Radscorpions";
                case ERoomEmergencyMode.Protectron: return "Protectrons";
                case ERoomEmergencyMode.Alien: return "Aliens";
                case ERoomEmergencyMode.Securitron: return "Securitrons";
                case ERoomEmergencyMode.EnclaveSecurity: return "Enclave security";
                case ERoomEmergencyMode.EnclavePowerArmor: return "Enclave power armor";
                case ERoomEmergencyMode.Gen1Synth: return "Gen 1 synths";
                case ERoomEmergencyMode.Gen2Synth: return "Gen 2 synths";
                default: return mode.ToString();
            }
        }

        private static string RoomLabel(Room room)
        {
            if (room == null) return "unknown room";
            string name = null;
            try { name = room.RoomName; } catch { }
            return string.IsNullOrEmpty(name) ? room.RoomType.ToString() : name;
        }

        // ---------------------------------------------------------------------------------------
        // Trigger entry point
        // ---------------------------------------------------------------------------------------

        /// <summary>
        /// Queues an incident of the given type.
        /// </summary>
        /// <param name="mode">Incident type.</param>
        /// <param name="forceRandomRoom">Room incidents only: ignore the selected room and pick a random one.</param>
        /// <param name="invaderCount">Raiders / deathclaws / aliens only: group size, 0 = game default.</param>
        internal static void Trigger(ERoomEmergencyMode mode, bool forceRandomRoom = false, int invaderCount = 0)
        {
            try
            {
                if (!CanTrigger(mode, out string reason))
                {
                    Utils.DisplayError(reason);
                    return;
                }

                IEmergencyManager mgr = VaultEmergencyTypes.GetEmergencyManager(mode);
                if (mgr != null)
                {
                    QueueInvaderAttack(mode, mgr, invaderCount);
                }
                else
                {
                    QueueRoomIncident(mode, forceRandomRoom);
                }
            }
            catch (Exception e)
            {
                Utils.DisplayError($"Could not start {DisplayName(mode)}: {e.Message}");
                Plugin.logger.LogError(e);
            }
        }

        /// <summary>True when a vault is loaded (not on the main menu, not in a quest scene).</summary>
        internal static bool IsVaultLoaded()
        {
            return MonoSingleton<Vault>.IsInstanceValid
                && MonoSingleton<Vault>.Instance.EmergencyState != null
                && MonoSingleton<Vault>.Instance.Rooms != null
                && MonoSingleton<GameRandomEventMgr>.IsInstanceValid;
        }

        private static bool CanTrigger(ERoomEmergencyMode mode, out string reason)
        {
            reason = null;
            if (!IsVaultLoaded())
            {
                reason = "No vault loaded. Load a vault first.";
                return false;
            }
            if (Array.IndexOf(TriggerableTypes, mode) < 0)
            {
                reason = $"{DisplayName(mode)} cannot be triggered.";
                return false;
            }
            if (MonoSingleton<TutorialManager>.IsInstanceValid && !MonoSingleton<TutorialManager>.Instance.IsTutorialFinished())
            {
                reason = "Incidents can't be triggered until the vault tutorial is finished.";
                return false;
            }

            Vault vault = MonoSingleton<Vault>.Instance;
            VaultEmergencyState state = vault.EmergencyState;
            if (!state.Enabled)
            {
                reason = "Incidents are disabled in this vault right now.";
                return false;
            }
            if (state.InEmergency || state.EmergencyTriggered || vault.IsARoomInEmergencyOrFastForward())
            {
                reason = "An incident is already in progress (or a room is being rushed). Wait until it is over.";
                return false;
            }
            if (HasQueuedEmergency())
            {
                reason = "An incident is already queued and will start as soon as the vault is idle.";
                return false;
            }
            // Same check the game uses before starting any random incident (season blocklists, and
            // Securitron / Enclave / synth incidents only exist in season vaults). The user's own
            // /blockincident list is ignored here on purpose: an explicit trigger always wins.
            if (!BlockIncidents.IsAllowedIgnoringUserBlocks(mode))
            {
                reason = $"{DisplayName(mode)} can't happen in this vault (only available in season vaults or blocked by the active season).";
                return false;
            }
            return true;
        }

        private static readonly FieldInfo randomEventListField = AccessTools.Field(typeof(GameRandomEventMgr), "m_randomEventList");

        /// <summary>
        /// The game discards a new Emergency event while another one is still waiting in the queue,
        /// so check for that first to be able to tell the player.
        /// </summary>
        private static bool HasQueuedEmergency()
        {
            if (randomEventListField == null) return false;
            if (!(randomEventListField.GetValue(MonoSingleton<GameRandomEventMgr>.Instance) is List<RandomEvent> list)) return false;
            return list.Exists(e => e != null && e.Category == ERandomEventCategory.Emergency);
        }

        private const string QueuedNote = "starts as soon as the vault is idle (entrance door closed, no dialog open, not in build mode)";

        // ---------------------------------------------------------------------------------------
        // Invaders (raiders, deathclaws, ghouls, ...): they attack through the vault door
        // ---------------------------------------------------------------------------------------

        private static void QueueInvaderAttack(ERoomEmergencyMode mode, IEmergencyManager mgr, int invaderCount)
        {
            MonoSingleton<GameRandomEventMgr>.Instance.AddEvent(new RandomEvent(ERandomEventCategory.Emergency, delegate
            {
                try
                {
                    if (!IsVaultLoaded()) return;
                    BeginAttackWithCount(mode, mgr, invaderCount);
                    if (mgr.HasInvaders)
                    {
                        if (MonoSingleton<TutorialManager>.IsInstanceValid) MonoSingleton<TutorialManager>.Instance.OnIncidentOccurs(mode);
                        Utils.DisplayMessage($"{DisplayName(mode)} are attacking the vault door!");
                    }
                    else
                    {
                        Utils.DisplayWarning($"{DisplayName(mode)} attack did not start (the game refused it, e.g. another incident started first).");
                    }
                }
                catch (Exception e)
                {
                    Utils.DisplayError($"{DisplayName(mode)} attack failed: {e.Message}");
                    Plugin.logger.LogError(e);
                }
            }), discardIfCategoryExist: true);

            string size = invaderCount > 0 ? $" ({invaderCount})" : "";
            Utils.DisplayMessage($"{DisplayName(mode)}{size} queued at the vault door, {QueuedNote}.");
        }

        private static readonly FieldInfo deathclawCountField = AccessTools.Field(typeof(DeathclawMgr), "m_deathclawInitialCount");

        private static void BeginAttackWithCount(ERoomEmergencyMode mode, IEmergencyManager mgr, int invaderCount)
        {
            if (invaderCount > 0 && mgr is DeathclawMgr deathclawMgr && deathclawCountField != null)
            {
                // DeathclawMgr spawns m_deathclawInitialCount (3) deathclaws; each one is its own
                // instance, so a different count needs no other changes. Restore it afterwards.
                object previous = deathclawCountField.GetValue(deathclawMgr);
                deathclawCountField.SetValue(deathclawMgr, invaderCount);
                try { mgr.BeginAttack(); }
                finally { deathclawCountField.SetValue(deathclawMgr, previous); }
                return;
            }
            // AlienMgr derives from RaidersMgr and only swaps the health values and the spawned dweller type,
            // so the raider group size override works for aliens too.
            if (invaderCount > 0 && mgr is RaidersMgr raidersMgr && (mode == ERoomEmergencyMode.Raiders || mode == ERoomEmergencyMode.Alien))
            {
                raiderCountOverride = invaderCount;
                raiderOverrideTarget = raidersMgr;
                try { mgr.BeginAttack(); }
                finally
                {
                    raiderCountOverride = 0;
                    raiderOverrideTarget = null;
                }
                return;
            }
            mgr.BeginAttack();
        }

        // ---------------------------------------------------------------------------------------
        // Room incidents (fire, radroaches, mole rats, radscorpions)
        // ---------------------------------------------------------------------------------------

        private static void QueueRoomIncident(ERoomEmergencyMode mode, bool forceRandomRoom)
        {
            Vault vault = MonoSingleton<Vault>.Instance;
            Room target = null;
            bool selected = false;

            if (!forceRandomRoom)
            {
                Room selectedRoom = GetSelectedRoom();
                if (selectedRoom != null)
                {
                    if (IsValidRoomTarget(selectedRoom))
                    {
                        target = selectedRoom;
                        selected = true;
                    }
                    else
                    {
                        Utils.DisplayWarning($"The selected room ({RoomLabel(selectedRoom)}) can't have an incident right now, picking a random room instead.");
                    }
                }
            }

            if (target == null)
            {
                target = GetRandomRoomFor(mode, vault);
            }
            if (target == null)
            {
                Utils.DisplayError($"No room can have {DisplayName(mode).ToLowerInvariant()} right now (rooms being built, burned or recovering don't count).");
                return;
            }

            Room room = target;
            MonoSingleton<GameRandomEventMgr>.Instance.AddEvent(new RandomEvent(ERandomEventCategory.Emergency, delegate
            {
                try
                {
                    if (!IsVaultLoaded()) return;
                    if (room == null || !MonoSingleton<Vault>.Instance.Rooms.Contains(room) || !IsValidRoomTarget(room))
                    {
                        Utils.DisplayWarning($"{DisplayName(mode)} cancelled: the target room changed before the incident could start.");
                        return;
                    }
                    // Same steps as the game's VaultEmergencyState.CreateRoomEmergencyEvent.
                    if (MonoSingleton<GameViewManager>.IsInstanceValid) MonoSingleton<GameViewManager>.Instance.SwitchToSectionThirdView(room.RoomSections[0]);
                    room.StartEmergency(mode, null);
                    if (MonoSingleton<TutorialManager>.IsInstanceValid) MonoSingleton<TutorialManager>.Instance.OnIncidentOccurs(mode);
                    Utils.DisplayMessage($"{DisplayName(mode)} started in {RoomLabel(room)}!");
                }
                catch (Exception e)
                {
                    Utils.DisplayError($"{DisplayName(mode)} failed to start: {e.Message}");
                    Plugin.logger.LogError(e);
                }
            }), discardIfCategoryExist: true);

            string where = selected ? "the selected room" : "a random room";
            Utils.DisplayMessage($"{DisplayName(mode)} queued in {where} ({RoomLabel(room)}), {QueuedNote}.");
        }

        /// <summary>
        /// The room the player is looking at: zoomed in on (section view) or highlighted in the vault view.
        /// Null when no room is selected.
        /// </summary>
        private static Room GetSelectedRoom()
        {
            if (!MonoSingleton<GameViewManager>.IsInstanceValid) return null;
            GameViewManager view = MonoSingleton<GameViewManager>.Instance;
            Room room = view.StateSection?.GetRoom();
            if (room == null) room = view.StateRoomVault?.GetRoom();
            return room;
        }

        /// <summary>
        /// Same room filter as Vault.RoomQualifiesForEmergency (no elevators, entrance or wasteland),
        /// plus the room *state* check the game uses when an incident spreads to a room
        /// (RoomState.CanDoAction(PropagateEmergency) is false while building, burned, recovering,
        /// just fixed or already in an incident). Room.CanDoAction is not used on purpose: it also
        /// checks Room.EmergencyDone, which stays set on rooms that had an incident until the next
        /// incident starts and would wrongly exclude them.
        /// </summary>
        private static bool IsValidRoomTarget(Room room)
        {
            if (room == null || room.CurrentState == null || room.RoomSections == null || room.RoomSections.Count == 0) return false;
            ERoomType type = room.RoomType;
            if (type == ERoomType.Elevator || type == ERoomType.Entrance || type == ERoomType.FakeWasteland) return false;
            if (room.IsInEmergencyOrFastForward) return false;
            return room.CurrentState.CanDoAction(ERoomAction.PropagateEmergency);
        }

        private static readonly Random random = new Random();

        private static Room GetRandomRoomFor(ERoomEmergencyMode mode, Vault vault)
        {
            List<Room> candidates = new List<Room>();
            foreach (Room room in vault.Rooms)
            {
                if (IsValidRoomTarget(room)) candidates.Add(room);
            }
            if (candidates.Count == 0) return null;

            // Mole rats dig in from the dirt, so like a failed rush the game prefers rooms at the
            // edge of the vault (Vault.RoomQualifiesForMoleratEmergency). Fall back to any room.
            if (mode == ERoomEmergencyMode.Molerat)
            {
                List<Room> edgeRooms = candidates.FindAll(r => SafeQualifiesForMolerat(vault, r));
                if (edgeRooms.Count > 0) candidates = edgeRooms;
            }
            return candidates[random.Next(candidates.Count)];
        }

        private static bool SafeQualifiesForMolerat(Vault vault, Room room)
        {
            try { return vault.RoomQualifiesForMoleratEmergency(room); }
            catch { return false; }
        }

        // ---------------------------------------------------------------------------------------
        // Raider group size
        // ---------------------------------------------------------------------------------------

        // Only set for the duration of our own RaidersMgr.BeginAttack() call.
        private static int raiderCountOverride = 0;
        private static RaidersMgr raiderOverrideTarget = null;

        private static readonly FieldInfo fLevel = AccessTools.Field(typeof(RaidersMgr), "m_level");
        private static readonly FieldInfo fLifeMax = AccessTools.Field(typeof(RaidersMgr), "m_lifeMax");
        private static readonly FieldInfo fLife = AccessTools.Field(typeof(RaidersMgr), "m_life");
        private static readonly FieldInfo fRaiderCount = AccessTools.Field(typeof(RaidersMgr), "m_raiderCount");
        private static readonly FieldInfo fAliveRaiders = AccessTools.Field(typeof(RaidersMgr), "m_aliveRaiders");
        private static readonly FieldInfo fCyclesInRoomMax = AccessTools.Field(typeof(RaidersMgr), "m_cyclesInRoomMax");
        private static readonly FieldInfo fInvaderInstances = AccessTools.Field(typeof(RaidersMgr), "m_invaderInstances");
        private static readonly PropertyInfo pHealthCost = AccessTools.Property(typeof(RaidersMgr), "HealthCost");
        private static readonly PropertyInfo pBattleTime = AccessTools.Property(typeof(RaidersMgr), "BattleTime");
        private static readonly PropertyInfo pCycleTime = AccessTools.Property(typeof(RaidersMgr), "CycleTime");
        private static readonly MethodInfo mCreateInvaderDweller = AccessTools.Method(typeof(RaidersMgr), "CreateInvaderDweller");

        // Raiders share one health pool: the game computes lifeMax from the vault level and spawns
        // ceil(lifeMax / HealthCost) raider dwellers, so each raider stands for HealthCost health.
        // To spawn N raiders we keep that ratio (lifeMax = N * HealthCost). This keeps the visible
        // raider count consistent with the pool, also after a save/reload (Deserialize recomputes the
        // count the same way). The tiny 0.999 factor keeps ceil() from rounding up to N + 1.
        [HarmonyPatch(typeof(RaidersMgr), "PrepareBeginAttackInvaders")]
        [HarmonyPrefix]
        private static bool RaidersPrepareBeginAttackInvadersPrefix(RaidersMgr __instance)
        {
            if (raiderCountOverride <= 0 || !ReferenceEquals(__instance, raiderOverrideTarget)) return true;

            if (fLevel == null || fLifeMax == null || fLife == null || fRaiderCount == null || fAliveRaiders == null
                || fCyclesInRoomMax == null || fInvaderInstances == null || pHealthCost == null || pBattleTime == null
                || pCycleTime == null || mCreateInvaderDweller == null)
            {
                Plugin.logger.LogWarning("Raider group size: game members not found, using the default raider count.");
                return true;
            }

            bool spawned = false;
            try
            {
                float healthCost = (float)pHealthCost.GetValue(__instance, null);
                float battleTime = (float)pBattleTime.GetValue(__instance, null);
                float cycleTime = (float)pCycleTime.GetValue(__instance, null);
                if (!(fInvaderInstances.GetValue(__instance) is List<Dweller> instances) || healthCost <= 0f || cycleTime <= 0f)
                {
                    return true;
                }

                int count = raiderCountOverride;
                float lifeMax = count * healthCost * 0.999f;
                fLevel.SetValue(__instance, MonoSingleton<Vault>.Instance.GetLevelFactor());
                fCyclesInRoomMax.SetValue(__instance, battleTime / cycleTime);
                fLifeMax.SetValue(__instance, lifeMax);
                fLife.SetValue(__instance, lifeMax);
                fRaiderCount.SetValue(__instance, count);
                fAliveRaiders.SetValue(__instance, count);
                for (int i = 0; i < count; i++)
                {
                    spawned = true;
                    // RaidersMgr.CreateInvaderDweller(Room targetRoom, int node, EGender gender, EDwellerRarity rarity)
                    Dweller raider = mCreateInvaderDweller.Invoke(__instance, new object[] { null, i, EGender.Any, EDwellerRarity.Common }) as Dweller;
                    if (raider != null) instances.Add(raider);
                }
                return false;
            }
            catch (Exception e)
            {
                Plugin.logger.LogError("Raider group size override failed: " + e);
                // If some raiders were already spawned, don't let the original spawn a second group.
                return !spawned;
            }
        }
    }

    /// <summary>Base class for the one-click incident commands (no arguments, usable as a menu button).</summary>
    internal abstract class TriggerIncidentCommand : CustomCommand
    {
        protected abstract ERoomEmergencyMode Mode { get; }
        public override string Category => EventManager.Category;
        public override bool IsToggle => false;

        protected virtual int InvaderCount => 0;

        public override void Execute(CommandInput message)
        {
            bool forceRandom = message != null && message.Args.Exists(a => string.Equals(a, "random", StringComparison.OrdinalIgnoreCase));
            EventManager.Trigger(Mode, forceRandom, InvaderCount);
        }
    }
}
