using BepInEx.Logging;
using CUCoreLib.Data;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;

namespace LYCI;

public static class ItemRegistrar
{
    public static void RegisterAll(ManualLogSource logger)
    {
        RegisterItem(logger, "LYCI_meatjerky", "Images.meatjerky.png", ItemDefinitions.CreateMeatjerkyInfo());
        RegisterRecipe(logger, "LYCI_meatjerky", RecipeDefinitions.CreateMeatjerkyRecipe());

        RegisterItem(logger, "LYCI_steelpipe", "Images.steelpipe.png", ItemDefinitions.CreateSteelpipeInfo());
        RegisterRecipe(logger, "LYCI_steelpipe", RecipeDefinitions.CreateSteelpipeRecipe());

        RegisterItem(logger, "LYCI_sharp_steelpipe", "Images.sharp_steelpipe.png", ItemDefinitions.CreateSharpSteelpipeInfo());
        RegisterRecipe(logger, "LYCI_sharp_steelpipe", RecipeDefinitions.CreateSharpSteelpipeRecipe());

        RegisterItem(logger, "LYCI_bundle", "Images.bundle.png", ItemDefinitions.CreateBundleInfo());
        RegisterRecipe(logger, "LYCI_bundle", RecipeDefinitions.CreateBundleRecipe());

        RegisterItem(logger, "LYCI_largecanteen", "Images.largecanteen.png", ItemDefinitions.CreateLargecanteenInfo());
        RegisterRecipe(logger, "LYCI_largecanteen", RecipeDefinitions.CreateLargecanteenRecipe());

        RegisterItem(logger, "LYCI_liquidtank", "Images.liquidtank.png", ItemDefinitions.CreateLiquidtankInfo());
        RegisterRecipe(logger, "LYCI_liquidtank", RecipeDefinitions.CreateLiquidtankRecipe());

        RegisterItem(logger, "LYCI_Centrifuge", "Images.Centrifuge.png", ItemDefinitions.CreateCentrifugeInfo());
        RegisterRecipe(logger, "LYCI_Centrifuge", RecipeDefinitions.CreateCentrifugeRecipe());

        RegisterItem(logger, "LYCI_strongbandage", "Images.strongbandage.png", ItemDefinitions.CreateStrongbandageInfo());
        RegisterRecipe(logger, "LYCI_Strongbandage", RecipeDefinitions.CreateStrongbandageRecipe());

        RegisterItem(logger, "LYCI_hemprope", "Images.hemprope.png", ItemDefinitions.CreateHempropeInfo());
        //RegisterRecipe(logger, "LYCI_Hemprope", RecipeDefinitions.CreateHempropeRecipe());

        RegisterItem(logger, "LYCI_backpack", "Images.backpack.png", ItemDefinitions.CreateBackpackInfo());
        RegisterRecipe(logger, "LYCI_Backpack", RecipeDefinitions.CreateBackpackRecipe());
    }

    // 封装成私有方法，保持一物一注册的铁律，同时减少代码冗余
    private static void RegisterItem(ManualLogSource logger, string id, string iconPath, CustomItemInfo info)
    {
        var icon = AssetLoader.LoadEmbeddedSprite(iconPath);
        if (icon == null)
        {
            logger.LogError($"icon missing: {id} (check {iconPath} + EmbeddedResource)");
        }
        else
        {
            ItemRegistry.Register(id, info, icon);
            logger.LogInfo($"Registered: {id}");
        }
    }

    private static void RegisterRecipe(ManualLogSource logger, string id, Recipe recipe)
    {
        try
        {
            RecipeRegistry.Register(recipe);
            logger.LogInfo($"Registered recipe: {id}");
        }
        catch (System.Exception ex)
        {
            logger.LogError($"Recipe registration failed for {id}: {ex.Message}");
        }
    }
}