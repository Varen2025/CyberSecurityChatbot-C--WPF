/*
    CODE ATTRIBUTION

    TITLE: Console Application ASCII Design
    AUTHOR: Programming is Fun
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://programmingisfun.com/command-line-ascii-design/>

    TITLE: Verbatim text and strings
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/verbatim>
*/

namespace PROG6221_POE_P3_ST10481447.UI
{
    public static class AsciiArt
    {
        // This section stores the compact CyberSecurity banner for the WPF sidebar.
        public static readonly string[] BotNameBanner =
        {
            @"   ____      _               ",
            @"  / ___|   _| |__   ___ _ __ ",
            @" | |  | | | | '_ \ / _ \ '__|",
            @" | |__| |_| | |_) |  __/ |   ",
            @"  \____\__, |_.__/ \___|_|   ",
            @"       |___/                 ",
            @"   ____                      _ _         ",
            @"  / ___|  ___  ___ _   _ _ _(_) |_ _   _ ",
            @"  \___ \ / _ \/ __| | | | '__| | __| | | |",
            @"   ___) |  __/ (__| |_| | |  | | |_| |_| |",
            @"  |____/ \___|\___|\__,_|_|  |_|\__|\__, |",
            @"                                     |___/ "
        };

        // This section stores the ChatBot sub-banner for the WPF sidebar.
        public static readonly string[] BotSubBanner =
        {
            @"  ____ _           _   ____        _   ",
            @" / ___| |__   __ _| |_| __ )  ___ | |_ ",
            @"| |   | '_ \ / _` | __|  _ \ / _ \| __|",
            @"| |___| | | | (_| | |_| |_) | (_) | |_ ",
            @" \____|_| |_|\__,_|\__|____/ \___/ \__|"
        };

        // This section stores the display text used below the ASCII art.
        public const string BotName = "CyberSecurity ChatBot";

        public const string BotType = "Cybersecurity Awareness Chatbot";

        public const string BotSlogan = "[ STAY ALERT ] [ STAY SAFE ] [ THINK BEFORE YOU CLICK ]";
    }
}