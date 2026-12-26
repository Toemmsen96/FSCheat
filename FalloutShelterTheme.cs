using CTDynamicModMenu;

namespace FSCheat
{
    /// <summary>Menu theme with the colours, frame and font of the game's own windows inside a vault.</summary>
    internal static class FalloutShelterTheme
    {
        public static MenuTheme Create()
        {
            return new MenuTheme("Fallout Shelter")
            {
                Window = MenuTheme.Rgb(0x001400),
                WindowBorder = MenuTheme.Rgb(0x12FF15),
                WindowFrameWidth = 2f,
                WindowFrameOuter = MenuTheme.Rgb(0x065A07),
                WindowCornerRadius = 12f,
                TitleBar = MenuTheme.Rgb(0x065A07),
                Title = MenuTheme.Rgb(0x12FF15),

                Surface = MenuTheme.Rgb(0x084509),
                SurfaceHover = MenuTheme.Rgb(0x0D780F),
                SurfaceActive = MenuTheme.Rgb(0x065A07),
                SurfaceBorder = MenuTheme.Rgb(0x0D780F),
                Field = MenuTheme.Rgb(0x000A00),
                FieldBorder = MenuTheme.Rgb(0x0D780F),

                Accent = MenuTheme.Rgb(0x12FF15),
                AccentHover = MenuTheme.Rgb(0x7DFF7F),
                AccentActive = MenuTheme.Rgb(0x0DB810),
                OnAccent = MenuTheme.Rgb(0x04400A),
                Danger = MenuTheme.Rgb(0xC33106),
                DangerActive = MenuTheme.Rgb(0x8E2404),

                On = MenuTheme.Rgb(0x12FF15),
                OnMark = MenuTheme.Rgb(0x04400A),
                Off = MenuTheme.Rgb(0x001400),
                Track = MenuTheme.Rgb(0x0D780F),

                Text = MenuTheme.Rgb(0x12FF15),
                TextMuted = MenuTheme.Rgb(0x0FC412),
                Value = MenuTheme.Rgb(0xE1CB19),
                Info = MenuTheme.Rgb(0x12FF15),
                Warning = MenuTheme.Rgb(0xE1CB19),
                Error = MenuTheme.Rgb(0xFF1212),

                FontName = "FuturaStd-CondensedBold",
                FontScale = 1.2f,
                UpperCaseTitles = true,
            };
        }
    }
}
