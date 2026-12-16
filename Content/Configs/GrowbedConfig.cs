using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace Hydroponics.Content.Configs
{
    public class GrowbedConfig : ModConfig
    {
        // ServerSide: everyone in multiplayer uses the host/server's values
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [Header("Misc")]
        [DefaultValue(10)]
        [Range(1, 1000)]
        public int blockProduction;


        [Header("Growth")]
        [DefaultValue(120)]
        [Range(1, 3600)]
        public int SecondsPerHerb;

        [DefaultValue(240)]
        [Range(1, 3600)]
        public int SecondsPerSunflower;

        [DefaultValue(120)]
        [Range(1, 3600)]
        public int SecondsPerMushroom;

        [DefaultValue(120)]
        [Range(1, 3600)]
        public int SecondsPerViMushroom;

        [DefaultValue(60)]
        [Range(1, 3600)]
        public int SecondsPerGlowingMushroom;

        [DefaultValue(120)]
        [Range(1, 3600)]
        public int SecondsPerPumpkin;

        [DefaultValue(120)]
        [Range(1, 3600)]
        public int SecondsPerCactus;

        [DefaultValue(120)]
        [Range(1, 3600)]
        public int SecondsPerCoral;


        [Header("Capacity")]
        [DefaultValue(60)]
        [Range(1, 9999)]
        public int MaxCapacityHerb;

        [DefaultValue(5)]
        [Range(1, 9999)]
        public int MaxCapacitySunflower;

        [DefaultValue(60)]
        [Range(1, 9999)]
        public int MaxCapacityMushroom;

        [DefaultValue(60)]
        [Range(1, 9999)]
        public int MaxCapacityViMushroom;

        [DefaultValue(600)]
        [Range(1, 9999)]
        public int MaxCapacityGlowingMushroom;

        [DefaultValue(600)]
        [Range(1, 9999)]
        public int MaxCapacityPumpkin;

        [DefaultValue(600)]
        [Range(1, 9999)]
        public int MaxCapacityCactus;

        [DefaultValue(60)]
        [Range(1, 9999)]
        public int MaxCapacityCoral;
    }
}