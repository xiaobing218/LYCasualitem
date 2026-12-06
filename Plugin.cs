using BepInEx;
using BepInEx.Logging;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using HarmonyLib;
using UnityEngine;

namespace LYCI;

[BepInPlugin(Guid, Name, Version)]
[BepInDependency("net.cucorelib", "1.0.7.1")]
public class Plugin : BaseUnityPlugin
{
	public const string Guid = "LY.LYCasualitem";
	public const string Name = "流陨的实用物品";
	public const string Version = "1.0.0";

	internal new static ManualLogSource Logger;

	private readonly Harmony _harmony = new(Guid);

	private void Awake()
	{
		// ① Logger 必须先赋值，否则 RegisterAll 内部 NRE，后续物品全丢
		Logger = base.Logger;

		// ② 唯一注册出口
		ItemRegistrar.RegisterAll(Logger);

		// ③ 仅当 Patches/ 下存在 Patch 类时再开
		// _harmony.PatchAll();

		Logger.LogInfo($"{Name} loaded!");
	}
}