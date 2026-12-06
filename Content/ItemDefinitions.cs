using CUCoreLib.Data;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using LYCI.Helpers;
using System.Collections.Generic;
using UnityEngine;

namespace LYCI;

public static class ItemDefinitions
{
    // ---- 1. 肉干 (Meatjerky) ----
    public static CustomItemInfo CreateMeatjerkyInfo() => new CustomItemInfo
    {
        fullName = "LYCI_meatjerky",
        description = "LYCI_meatjerkydsc",
        category = "food",
        weight = 0.25f,
        value = 10,
        tags = "meat,cangetwet", // 补充 tags
        usable = true,
        decayMinutes = 0f,
        useAction = (body, item) =>
        {
            body.hunger += 10f;
            body.happiness += 5f;
            body.stamina += 10f;
            item.condition -= 0.1f;
            Sound.Play("eatCrunch", body.transform.position);
        },
        rec = new Recognition(0)
    };

    // ---- 2. 钢管 (Steelpipe) ----
    public static CustomItemInfo CreateSteelpipeInfo() => new CustomItemInfo
    {
        fullName = "LYCI_steelpipe",
        description = "LYCI_steelpipedsc",
        category = "weapon",
        weight = 0.5f,
        value = 10,
        tags = "cangetwet",
        rec = new Recognition(0),
        rotSpeed = -5f,
        destroyAtZeroCondition = false,
        qualities = new List<CraftingQuality>
        {
            new CraftingQuality("cutting", 100f),
            new CraftingQuality("hammering", 100f)
        },
        slotRotation = -90f,
        HeldSpriteOffset = new Vector2(1f, 0f),
        Tool = new ToolProperties
        {
            Damage = 60f,
            StructuralDamage = 60f,
            AttackCooldownMultiplier = 0f,
            Cooldown = 0.2f,
            PhysicalSwing = false,
            StaminaUse = -5f,
            Piercing = true,
            KnockBack = 300f,
            Distance = 8f,
            ConditionLossOnHit = 0f
            // 如果 ToolProperties 里有击退或距离字段，可以在这里补：Knockback = 2f, Distance = 6f
        }
    };

    // ---- 3. 尖头钢管 (Sharp Steelpipe) ----
    public static CustomItemInfo CreateSharpSteelpipeInfo() => new CustomItemInfo
    {
        fullName = "LYCI_sharp_steelpipe",
        description = "LYCI_sharp_steelpipedsc",
        category = "weapon",
        weight = 0.45f,
        value = 10,
        tags = "cangetwet",
        rec = new Recognition(0),
        rotSpeed = -5f,
        destroyAtZeroCondition = false,
        qualities = new List<CraftingQuality>
        {
            new CraftingQuality("cutting", 100f)
        },
        slotRotation = -90f,
        HeldSpriteOffset = new Vector2(1f, 0f),
        Tool = new ToolProperties
        {
            Damage = 100f,
            StructuralDamage = 25f,
            AttackCooldownMultiplier = 0f,
            Cooldown = 0.2f,
            PhysicalSwing = false,
            StaminaUse = -5f,
            Piercing = true,
            KnockBack = 300f,
            Distance = 8f,
            ConditionLossOnHit = 0f
        }
    };

    // ---- 4. 收纳袋 (Bundle) ----
    public static CustomItemInfo CreateBundleInfo() => new CustomItemInfo
    {
        fullName = "LYCI_bundle",
        description = "LYCI_bundledsc",
        category = "container",
        weight = 0.5f,
        value = 2,
        tags = "cangetwet",
        rec = new Recognition(0),
        Container = new ContainerProperties
        {
            Capacity = 30f,
            MaxWeightPerItem = 4f,
            EncumbranceReduction = 0.05f
        }
    };

    // ---- 5. 大水壶 (Large Canteen) ----
    public static CustomItemInfo CreateLargecanteenInfo() => new CustomItemInfo
    {
        fullName = "LYCI_largecanteen",
        description = "LYCI_largecanteendsc",
        category = "container",
        weight = 1.0f,
        value = 2,
        usable = true,
        rec = new Recognition(0),
        tags = "cangetwet",

        // 核心属性
        destroyAtZeroCondition = false, // 耐久归零不销毁
        scaleWeightWithCondition = true,// 重量随水量/耐久变化
        combineable = true,             // 允许液体合并
        capacity = 1500f,                 // 对应 JSON 的 capacity

        // 关于 autoFill: 
        // 如果你希望生成出来就是满的，取消下面这行的注释；
        // 如果希望生成出来是空水壶（像原版一样），则保持注释。
        // defaultContents = new List<LiquidStack> { new LiquidStack("water", 1500f) },
        autoFill = true, // 对应 JSON 的 autoFill

        // 使用逻辑：直接调用原版容器的 Drink 方法（喝 100ml，自动播放喝水动画/声音）
        useAction = (body, item) =>
        {
            var container = item.GetComponent<WaterContainerItem>();
            if (container != null)
            {
                container.Drink(body);
            }
        }
    };

    // ---- 6. 通用液体储罐 (Liquid Tank) ----
    public static CustomItemInfo CreateLiquidtankInfo() => new CustomItemInfo
    {
        fullName = "LYCI_liquidtank",
        description = "LYCI_liquidtankdsc",
        category = "container",
        weight = 0.5f,
        value = 10,
        rec = new Recognition(0),
        tags = "cangetwet",

        // 容器属性
        autoFill = false,
        destroyAtZeroCondition = false,
        scaleWeightWithCondition = true,
        combineable = true,
        LiquidMask = AssetLoader.LoadEmbeddedSprite("Images.Liquidtank_fill.png"),

        // 核心：液体容量 5000ml
        capacity = 5000f

        // 注：不需要配置 usable = true 和 useAction，因为它只是一个储罐，不是用来喝的
    };

    // ---- 7. 回旋离心机 (Centrifugal Spinner) ----
    public static CustomItemInfo CreateCentrifugeInfo() => new CustomItemInfo
    {
        fullName = "LYCI_Centrifuge",
        description = "LYCI_Centrifugedsc",
        category = "utility",
        weight = 1.0f,
        value = 20,
        rec = new Recognition(0),
        tags = "cangetwet",

        // 液体属性
        destroyAtZeroCondition = false,
        scaleWeightWithCondition = true,
        combineable = true,
        autoFill = false,
        capacity = 2500f,

        // 启用背包使用
        usable = true,

        // 离心机分离逻辑
        useAction = (body, item) =>
        {
            var container = item.GetComponent<WaterContainerItem>();
            if (container == null || container.CurrentTotal <= 0f) return;

            // 1. 遍历离心机里当前的所有液体类型
            foreach (LiquidStack liquidStack in container.stack)
            {
                // rate = 1.0，原样输出
                float remaining = liquidStack.amount * 1.0f;
                while (remaining > 0f)
                {
                    float portion = Mathf.Min(remaining, 1000f); // 一个瓶子最多装 1000ml

                    // 生成一个原版的制作瓶 (craftingbottle)
                    GameObject bottleObj = Utils.Create("craftingbottle", item.transform.position, 0f);
                    var bottleContainer = bottleObj.GetComponent<WaterContainerItem>();

                    if (bottleContainer != null)
                    {
                        // 装入液体
                        bottleContainer.AddLiquid(liquidStack.liquidId, portion);
                        // 玩家自动拾取
                        body.AutoPickUpItem(bottleObj.GetComponent<Item>());
                    }

                    remaining -= portion;
                }
            }

            // 2. 清空离心机里的液体
            container.DrainAll();

            // 3. 播放音效（如果原版没有 "centrifuge" 这个音效，可以改成 "drink" 或者 "pour"）
            Sound.Play("centrifuge", item.transform.position, false, false, item.transform, 1f, 1f, false, false);

            // 可选：消耗一点离心机自身的耐久（如果你希望它有使用寿命，可以取消注释）
            // item.condition -= 0.1f; 
        }
    };

    // ---- 8. 强效绷带 (Strong Bandage) ----
    public static CustomItemInfo CreateStrongbandageInfo() => new CustomItemInfo
    {
        fullName = "LYCI_strongbandage",
        description = "LYCI_strongbandagedsc",
        category = "medical",
        weight = 0.5f,
        value = 30,
        qualities = new List<CraftingQuality>
        {
            new CraftingQuality("Dressing", 125f)
        },
        rec = new Recognition(4),

        // 基础属性
        tags = "medicine,dressing,cangetwet",
        scaleWeightWithCondition = true,
        decayMinutes = 0f,
        destroyAtZeroCondition = true,
        usableOnLimb = true, // 必须开启肢体使用

        // 核心 2：通过委托调用我们自己写的脚本，实现持续回血
        useLimbAction = LYCI.Helpers.StrongBandageHelper.GetAction()
    };

    // ---- 9. 麻绳 (Hemp Rope) ----
    public static CustomItemInfo CreateHempropeInfo() => new CustomItemInfo
    {
        fullName = "LYCI_hemprope",
        description = "LYCI_hempropedsc",
        category = "medicine", // JSON 写的是 medicine，如果游戏没这分类可改成 utility
        weight = 0.1f,
        value = 2,
        qualities = new List<CraftingQuality>
        {
            new CraftingQuality("foliage", 1f),
        },
        rec = new Recognition(0)
    };

    // ---- 10. 双肩收纳背包 (Backpack) ----
    public static CustomItemInfo CreateBackpackInfo() => new CustomItemInfo
    {
        fullName = "LYCI_backpack",
        description = "LYCI_backpackdsc",
        category = "container",
        weight = 0.5f,
        value = 30,
        tags = "bigpack",
        destroyAtZeroCondition = false,
        rec = new Recognition(3),

        // 1. 穿戴属性
        wearable = true,
        desiredWearLimb = "UpTorso",
        decayMinutes = 0f,
        //wearableVisualOffset = (int)5f,
        wearSlotId = "back",
        wearableArmor = 10f, // 如果有护甲属性可以填，旧 JSON 没有

        // 2. 容器属性
        Container = new ContainerProperties
        {
            Capacity = 45f,
            MaxWeightPerItem = 4f,
            EncumbranceReduction = 0f
        }
    };
}