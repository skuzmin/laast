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

    public static class PageIcons
    {
        public const string Pilot = "bot.png";
        public const string Bridge = "bridge.png";
        public const string Windows = "windows.png";
        public const string Commands = "commands.png";
        public const string Settings = "settings.png";
    }

    public static class AppActions
    {
        public const string Pilot = "CTRL+ALT+F1";
        public const string Bridge = "CTRL+ALT+F2";
        public const string Windows = "CTRL+ALT+F3";
        public const string Command = "CTRL+ALT+F4";
        public const string StopAll = "CTRL+ALT+F12";
    }

    public static class DebugLevel
    {
        public const string None = "None";
        public const string Default = "Default";
        public const string Detailed = "Detailed";
    }

    public static class MinimizeModes
    {
        public const string Default = "Default";
        public const string Compact = "Compact";
    }
}