/*
    CODE ATTRIBUTION

    TITLE: SoundPlayer Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.media.soundplayer>

    TITLE: Path.Combine Method
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.io.path.combine>

    TITLE: File.Exists Method
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.io.file.exists>
*/

using System;
using System.IO;
using System.Media;

namespace PROG6221_POE_P3_ST10481447.Audio
{
    public static class AudioPlayer
    {
        private const string WavFileName = "greeting.wav";

        public static string PlayGreeting()
        {
            // This section tries to find the greeting file before attempting playback.
            string? wavPath = FindGreetingFile();

            if (string.IsNullOrWhiteSpace(wavPath))
            {
                return "Voice greeting file not found. Please check that greeting.wav is inside the Resources folder and that Copy to Output Directory is set to Copy always.";
            }

            try
            {
                // This section plays the WAV greeting from the Resources folder.
                using (SoundPlayer player = new SoundPlayer(wavPath))
                {
                    player.PlaySync();
                }

                return string.Empty;
            }
            catch (Exception exception)
            {
                return "The voice greeting could not play: " + exception.Message;
            }
        }

        private static string? FindGreetingFile()
        {
            // This section checks the normal build output folder first.
            string outputFolderPath = Path.Combine(AppContext.BaseDirectory, "Resources", WavFileName);

            if (File.Exists(outputFolderPath))
            {
                return outputFolderPath;
            }

            // This section checks the current working directory as a backup.
            string workingDirectoryPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", WavFileName);

            if (File.Exists(workingDirectoryPath))
            {
                return workingDirectoryPath;
            }

            // This section checks parent folders while debugging in Visual Studio.
            DirectoryInfo? currentDirectory = new DirectoryInfo(AppContext.BaseDirectory);

            while (currentDirectory != null)
            {
                string possibleProjectResourcePath = Path.Combine(currentDirectory.FullName, "Resources", WavFileName);

                if (File.Exists(possibleProjectResourcePath))
                {
                    return possibleProjectResourcePath;
                }

                currentDirectory = currentDirectory.Parent;
            }

            return null;
        }
    }
}