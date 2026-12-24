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
}