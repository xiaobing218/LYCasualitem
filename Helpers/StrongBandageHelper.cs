using System;
using System.Reflection;
using UnityEngine;
using CUCoreLib.Data; // 必须引入这个命名空间才能用 ItemInfo.UseLimb

namespace LYCI.Helpers;

public static class StrongBandageHelper
{
    private static Type _onBandageUseType;
    private static ConstructorInfo _bandageMinigameCtor;
    private static MethodInfo _startMinigameMethod;
    private static MemberInfo _mainMember;

    static StrongBandageHelper()
    {
        // 利用反射获取原版包扎小游戏的内部类和方法
        _onBandageUseType = typeof(BandageMinigame).GetNestedType("OnBandageUse", BindingFlags.Public);
        if (_onBandageUseType == null) Debug.LogError("[LYCI] 找不到 BandageMinigame.OnBandageUse");

        _bandageMinigameCtor = typeof(BandageMinigame).GetConstructor(
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
            null, new Type[] { _onBandageUseType, typeof(Color), typeof(Limb) }, null);

        _startMinigameMethod = typeof(MinigameBase).GetMethod("StartMinigame",
            BindingFlags.Public | BindingFlags.Instance, null, new Type[] { typeof(Minigame), typeof(Item) }, null);

        _mainMember = typeof(MinigameBase).GetField("main", BindingFlags.Public | BindingFlags.Static)
                   ?? typeof(MinigameBase).GetProperty("main", BindingFlags.Public | BindingFlags.Static) as MemberInfo;
    }

    // ✅ 关键修改：返回类型改为 ItemInfo.UseLimb
    public static ItemInfo.UseLimb GetAction()
    {
        return (limb, item) =>
        {
            if (limb == null || item == null) return;

            // 涂抹时的核心逻辑
            Action<float> onUse = (progress) =>
            {
                // 扣除物品耐久
                item.condition -= progress * 0.05f;

                // 核心效果：涂抹进度越快，恢复越多
                limb.muscleHealth += progress * 50f;
                limb.skinHealth += progress * 50f;
                limb.disinfectionTime += progress * 120f;
                limb.pain -= progress * 50f;
                limb.bleedAmount -= progress * 50f;
                limb.boneHealTimer -= progress * 60f;
                limb.dislocationTimer -= progress * 60f;
            };

            try
            {
                var onBandageUse = Delegate.CreateDelegate(_onBandageUseType, onUse.Target, onUse.Method);

                var minigame = _bandageMinigameCtor.Invoke(new object[] {
                    onBandageUse,
                    new Color(0.79f, 0.61f, 0.61f),
                    limb
                });

                var mainInstance = _mainMember is FieldInfo f ? f.GetValue(null) :
                                   (_mainMember is PropertyInfo p ? p.GetValue(null) : null);

                if (mainInstance != null && _startMinigameMethod != null)
                {
                    _startMinigameMethod.Invoke(mainInstance, new object[] { (Minigame)minigame, item });
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[LYCI] 包扎小游戏启动失败: {ex.Message}");
            }
        };
    }
}