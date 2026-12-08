// SIPlugin - BepInEx 5 plugin for Spirit Island.
//
//  1. seed.txt: an integer here fixes the random seed of every new game (same seed + same setup
//     = same decks and same random results). Missing / empty / not a number = normal random seed.
//  2. seedOut.txt: written each time a match starts, with that match's seed.
//
// Both files live in this plugin's folder (BepInEx\plugins\SIPlugin\). The plugin only hooks
// game methods in memory (Harmony); it does not change any game file.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using Handelabra.SpiritIsland.Engine.Controller;
using Handelabra.SpiritIsland.Engine.Model;
using HarmonyLib;

namespace SIPlugin
{
	[BepInPlugin(Guid, "SIPlugin", Version)]
	public class Plugin : BaseUnityPlugin
	{
		public const string Guid = "simod.siplugin";
		public const string Version = "1.1.0";

		private void Awake()
		{
			try
			{
				SIPatches.Install(Path.GetDirectoryName(Info.Location), s => Logger.LogInfo(s), s => Logger.LogWarning(s));
			}
			catch (Exception ex)
			{
				Logger.LogError("SIPlugin could not start, the game runs unmodified: " + ex);
			}
		}
	}

	/// <summary>The actual hooks. Kept free of Unity types so it can be tested outside the game.</summary>
	public static class SIPatches
	{
		public const string SeedFile = "seed.txt";
		public const string SeedOutFile = "seedOut.txt";

		public static string Folder { get; private set; }

		private static Action<string> _info = _ => { };
		private static Action<string> _warn = _ => { };

		public static void Install(string folder, Action<string> info, Action<string> warn)
		{
			Folder = folder;
			_info = info ?? _info;
			_warn = warn ?? _warn;
			WriteDefaultFiles();

			Harmony harmony = new Harmony(Plugin.Guid);
			Patch(harmony, AccessTools.Method(typeof(Game), "SetupRNG"), nameof(SetupRngPrefix), "seed.txt");
			Patch(harmony, AccessTools.Method(typeof(GameController), "StartGame"), nameof(StartGamePrefix), "seedOut.txt");
			_info("SIPlugin " + Plugin.Version + " active. Files: " + folder);
		}

		private static void Patch(Harmony harmony, MethodBase target, string hook, string feature)
		{
			if (target == null)
			{
				_warn("Method for " + feature + " not found (game updated?): " + feature + " disabled.");
				return;
			}
			harmony.Patch(target, prefix: new HarmonyMethod(typeof(SIPatches).GetMethod(hook, BindingFlags.Static | BindingFlags.NonPublic)));
		}

		private static string PathOf(string name)
		{
			return Path.Combine(Folder, name);
		}

		private static void WriteDefaultFiles()
		{
			try
			{
				if (!File.Exists(PathOf(SeedFile)))
				{
					File.WriteAllText(PathOf(SeedFile),
						"# Put one whole number below to fix the random seed of every new game.\n" +
						"# Leave it empty for normal random games. seedOut.txt holds the seed of the last match.\n");
				}
			}
			catch (Exception ex)
			{
				_warn("Could not write " + SeedFile + " in " + Folder + ": " + ex.Message);
			}
		}

		/// <summary>Before the random generator is created: use the seed from seed.txt if it holds a number.</summary>
		private static void SetupRngPrefix(ref int? randomSeed)
		{
			try
			{
				string path = PathOf(SeedFile);
				if (!File.Exists(path))
				{
					return;
				}
				string line = File.ReadAllLines(path)
					.Select(l => (l.IndexOf('#') >= 0 ? l.Substring(0, l.IndexOf('#')) : l).Trim())
					.FirstOrDefault(l => l.Length > 0);
				if (line == null)
				{
					return;
				}
				if (int.TryParse(line, out int seed))
				{
					randomSeed = seed;
					_info("Using seed " + seed + " from seed.txt");
				}
				else
				{
					_warn("seed.txt: '" + line + "' is not a whole number between -2147483648 and 2147483647; using a random seed.");
				}
			}
			catch (Exception ex)
			{
				_warn("Could not read seed.txt: " + ex.Message);
			}
		}

		/// <summary>When a match starts (new or loaded): write its seed to seedOut.txt.</summary>
		private static void StartGamePrefix(GameController __instance)
		{
			try
			{
				int? seed = __instance?.Game?.RandomSeed;
				if (seed.HasValue)
				{
					File.WriteAllText(PathOf(SeedOutFile), seed.Value.ToString());
				}
			}
			catch (Exception ex)
			{
				_warn("Could not write seedOut.txt: " + ex.Message);
			}
		}
	}
}
