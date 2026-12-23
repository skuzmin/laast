using System;
using System.IO;

namespace Laast.Client;

public static class Constants
{
    public static readonly string AppDataPath =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LAAST");

    public static string ConfigFilePath => Path.Combine(AppDataPath, "laast.json");
    public static string LogFilePath => Path.Combine(AppDataPath, "laast.log");

    public const string AppConnectionName = "LAAST";

    public static class DebugLevel
    {
        public const string None = "None";
        public const string Default = "Default";
        public const string Detailed = "Detailed";
    }

    public static class Hotkeys
    {
        public const uint KeyF1 = 0x70;
        public const uint KeyF2 = 0x71;
        public const uint KeyF3 = 0x72;
        public const uint KeyF4 = 0x73;
        public const uint KeyF12 = 0x7B;
    }
}