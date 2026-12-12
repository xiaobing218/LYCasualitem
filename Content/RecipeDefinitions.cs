using System.Collections.Generic;
using CUCoreLib.Registries;
using CUCoreLib.Data;

namespace LYCI;

public static class RecipeDefinitions
{
    //-肉干-配方
    public static Recipe CreateMeatjerkyRecipe() => new Recipe
    {
        INT = 2,
        specialKnown = true,
        category = Recipes.RecipeCategory.Food,
        result = new RecipeResult { id = "LYCI_meatjerky" },
        items = new List<RecipeItem>
    {
        new RecipeItem(0f) { quality = new CraftingQuality("meat", 1f) },
        new RecipeItem(0f) { quality = "heatsource", destroyItem = false }
    }
    };

    //-钢管-配方
    public static Recipe CreateSharpSteelpipeRecipe() => new Recipe
    {
        INT = 6,
        specialKnown = true,
        category = Recipes.RecipeCategory.Tools,
        result = new RecipeResult { id = "LYCI_sharp_steelpipe", amount = 1 },
        items = new List<RecipeItem>
    {
        new RecipeItem(0f) { specificId = "LYCI_steelpipe" },
        new RecipeItem(0f) { quality = new CraftingQuality("cutting", 20f), destroyItem = false }
    }
    };

    //-钢管_尖头-配方
    public static Recipe CreateSteelpipeRecipe() => new Recipe
    {
        INT = 6,
        specialKnown = true,
        category = Recipes.RecipeCategory.Tools,
        result = new RecipeResult { id = "LYCI_steelpipe", amount = 1 },
        items = new List<RecipeItem>
    {
        new RecipeItem(0f) { specificId = "scraptube" },
        new RecipeItem(0f) { specificId = "scraptube" },
        new RecipeItem(0f) { specificId = "scraptube" },
        new RecipeItem(0f) { specificId = "scraptube" },
        new RecipeItem(20f) { specificId = "biochem", isLiquid = true },
        new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 5f), destroyItem = false }
    }
    };

    //-收纳袋-配方
    public static Recipe CreateBundleRecipe() => new Recipe
    {
        INT = 8,
        specialKnown = true,
        category = Recipes.RecipeCategory.Utilities,
        result = new RecipeResult { id = "LYCI_bundle", amount = 1 },
        items = new List<RecipeItem>
    {
        new RecipeItem(0f) { specificId = "canvas" },
        new RecipeItem(0f) { specificId = "canvas" },
        new RecipeItem(0f) { specificId = "canvas" },
        new RecipeItem(0f) { specificId = "canvas" },
        new RecipeItem(0f) { specificId = "string" },
        new RecipeItem(0f) { specificId = "string" },
        new RecipeItem(0f) { specificId = "foliagebag" },
        new RecipeItem(40f) { specificId = "biochem", isLiquid = true },
        new RecipeItem(0f) { quality = new CraftingQuality("cutting", 10f), destroyItem = false }
    }
    };

    //-大水壶-配方
    public static Recipe CreateLargecanteenRecipe() => new Recipe
    {
        INT = 8,
        specialKnown = true,
        category = Recipes.RecipeCategory.Utilities,
        result = new RecipeResult { id = "LYCI_largecanteen", amount = 1 },
        items = new List<RecipeItem>
    {
        new RecipeItem(0f) { specificId = "plasticchunk" },
        new RecipeItem(0f) { specificId = "plasticchunk" },
        new RecipeItem(0f) { specificId = "plasticchunk" },
        new RecipeItem(0f) { specificId = "scrappanel" },
        new RecipeItem(0f) { specificId = "scrappanel" },
        new RecipeItem(35f) { specificId = "biochem", isLiquid = true },
        new RecipeItem(0f) { quality = new CraftingQuality("hammering", 5f), destroyItem = false }
    }
    };

    //-液体储罐-配方
    public static Recipe CreateLiquidtankRecipe() => new Recipe
    {
        INT = 9,
        specialKnown = true,
        category = Recipes.RecipeCategory.Utilities,
        result = new RecipeResult { id = "LYCI_liquidtank", amount = 1 },
        items = new List<RecipeItem>
    {
        new RecipeItem(0f) { specificId = "scrappanel" },
        new RecipeItem(0f) { specificId = "scrappanel" },
        new RecipeItem(0f) { specificId = "scrappanel" },
        new RecipeItem(0f) { specificId = "flexiglass" },
        new RecipeItem(0f) { specificId = "plasticchunk" },
        new RecipeItem(50f) { specificId = "biochem", isLiquid = true },
        new RecipeItem(0f) { quality = new CraftingQuality("hammering", 10f), destroyItem = false },
        new RecipeItem(0f) { quality = new CraftingQuality("cutting", 10f), destroyItem = false }
    }
    };

    //-离心机-配方
    public static Recipe CreateCentrifugeRecipe() => new Recipe
    {
        INT = 12,
        specialKnown = true,
        category = Recipes.RecipeCategory.Utilities,
        result = new RecipeResult { id = "LYCI_Centrifuge", amount = 1 },
        items = new List<RecipeItem>
    {
        new RecipeItem(0f) { specificId = "LYCI_liquidtank" },
        new RecipeItem(0f) { specificId = "smallbattery" },
        new RecipeItem(0f) { specificId = "scraptube" },
        new RecipeItem(0f) { specificId = "scrappanel" },
        new RecipeItem(0f) { specificId = "scrappanel" },
        new RecipeItem(0f) { specificId = "bundleofwires" },
        new RecipeItem { specificId = "circuitboard" },
        new RecipeItem(50f) { specificId = "biochem", isLiquid = true },
        new RecipeItem(0f) { quality = new CraftingQuality("hammering", 30f), destroyItem = false },
        new RecipeItem(0f) { quality = new CraftingQuality("cutting", 20f), destroyItem = false }
    }
    };
    //-强力绷带-配方
    public static Recipe CreateStrongbandageRecipe() => new Recipe
    {
        INT = 6,
        specialKnown = true,
        category = Recipes.RecipeCategory.Medicine,
        result = new RecipeResult { id = "LYCI_strongbandage", amount = 1 },
        items = new List<RecipeItem>
    {
        new RecipeItem(0.25f) { quality = new CraftingQuality("dressing", 0f), destroyItem = false },
        new RecipeItem(0.25f) { quality = new CraftingQuality("dressing", 0f), destroyItem = false },
        new RecipeItem(0f) { quality = new CraftingQuality("opiate", 125f), isLiquid = true },
        new RecipeItem(100f) { specificId = "biochem", isLiquid = true },
        new RecipeItem(0f) { quality = new CraftingQuality("disinfectant", 125f), isLiquid = true }
    }
    };

    //-麻绳-配方
    /*
    public static Recipe CreateHempropeRecipe() => new Recipe
    {
        INT = 4,
        specialKnown = true,
        category = Recipes.RecipeCategory.Utilities,
        result = new RecipeResult { id = "LYCI_hemprope", amount = 3 },
        items = new List<RecipeItem>
    {
        new RecipeItem(0f) { quality = new CraftingQuality("foliage", 1f), destroyItem = false },
        new RecipeItem(0f) { quality = new CraftingQuality("foliage", 1f), destroyItem = false },
        new RecipeItem(0f) { quality = new CraftingQuality("foliage", 1f), destroyItem = false },
        new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 10f), destroyItem = false }
    }
    };
    */

    //-双肩收纳背包-配方
    public static Recipe CreateBackpackRecipe() => new Recipe
    {
        INT = 11,
        specialKnown = true,
        category = Recipes.RecipeCategory.Utilities,
        result = new RecipeResult { id = "LYCI_backpack", amount = 1 },
        items = new List<RecipeItem>
    {
        new RecipeItem(0f) { specificId = "LYCI_bundle" },
        new RecipeItem(0f) { specificId = "canvas" },
        new RecipeItem(0f) { specificId = "string" },
        new RecipeItem(0f) { specificId = "string" },
        new RecipeItem(10f) { specificId = "biochem", isLiquid = true },
        new RecipeItem(0f) { quality = new CraftingQuality("cutting", 10f), destroyItem = false }
    }
    };
    
    // 新的合成配方可以在这里添加，注意要保持格式一致。
    
}