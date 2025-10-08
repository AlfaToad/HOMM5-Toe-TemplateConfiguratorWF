using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace TemplateConfigGenerator
{
    public class TemplateGenerationConfig
    {
        public string TemplateName { get; set; }
        public List<ZoneGenerationConfig> Zones { get; set; }
        public List<ConnectionModel> Connections { get; set; }
        public List<TerrainConfig> TerrainConfig { get; set; }
        public Dictionary<string, FactionTerrainConfig> FactionTerrainConfigs { get; set; }
        public List<StartBuildingConfig> StartBuildingConfigs { get; set; }
        public List<SpecificCastleBuildingConfig> SpecificCastlesStartBuildings { get; set; }
        public GeneralData GeneralData { get; set; }
        public double? BaseArmyMultiplier { get; set; }
        public Dictionary<string, double> ArmyMultipliers { get; set; }
        public ScriptFeaturesConfig ScriptFeaturesConfig { get; set; }
        public EntitiesBanModel EntitiesBanConfig { get; set; }
        public StartSpellsConfig StartSpellsConfig { get; set; }
        public List<CustomBuildingConfig> CustomBuildingConfigs { get; set; }
        public ZoneRandomizationConfig ZoneRandomizationConfig { get; set; }
    }

    public class ZoneGenerationConfig
    {
        public int ZoneId { get; set; }
        public TerrainType TerrainType { get; set; }
        public int? MirrorZoneId { get; set; }
        public DwellingGenerationConfig DwellingGenerationConfig { get; set; }
        public ResourcesConfig MineGenerationConfig { get; set; }
        public IntValueConfig AbandonedMines { get; set; }
        public IntValueConfig UpgBuildingsDensity { get; set; }
        public IntValueConfig TreasureDensity { get; set; }
        public IntValueConfig TreasureChestDensity { get; set; }
        public IntValueConfig Prisons { get; set; }
        public IntValueConfig TownGuardStrenght { get; set; }
        public IntValueConfig ShopPoints { get; set; }
        public IntValueConfig ShrinePoints { get; set; }
        public IntValueConfig LuckMoralBuildingsDensity { get; set; }
        public IntValueConfig ResourceBuildingsDensity { get; set; }
        public IntValueConfig TreasureBuildingPoints { get; set; }
        public IntValueConfig TreasureBlocksTotalValue { get; set; }
        public IntValueConfig DenOfThieves { get; set; }
        public IntValueConfig RedwoodObservatoryDensity { get; set; }
        public IntValueConfig Size { get; set; }
        public bool? Town { get; set; }
        public IntValueConfig ZoneStartPointX { get; set; }
        public IntValueConfig ZoneStartPointY { get; set; }
        public IntValueConfig MainTownStartPointX { get; set; }
        public IntValueConfig MainTownStartPointY { get; set; }
        public IntValueConfig MainTownRotationDirection { get; set; }
        public bool? TreasureBlocksScalingFromTownDist { get; set; }
        public IntValueConfig DistBetweenTreasureBlocks { get; set; }
        public IntValueConfig Taverns { get; set; }
        public IntValueConfig TradingPosts { get; set; }
        public IntValueConfig HillForts { get; set; }
        public IntValueConfig SpellMentors { get; set; }
        public IntValueConfig MagicWells { get; set; }
        public IntValueConfig LearningStones { get; set; }
        public IntValueConfig EnlightenmentStones { get; set; }
        public IntValueConfig WisdomStones { get; set; }
        public IntValueConfig RedwoodObservatories { get; set; }
        public IntValueConfig Wagons { get; set; }
        public IntValueConfig Skeletons { get; set; }
        public IntValueConfig TombOfTheWarriors { get; set; }
        public AdditionalMapObjectConfig AdditionalMapObjectConfig { get; set; }
        public bool? RemoveZone { get; set; }
    }

    public class ConnectionModel
    {
        public int SourceZoneIndex { get; set; }
        public int DestZoneIndex { get; set; }
        public bool IsMain { get; set; }
        public bool? RemoveConnection { get; set; }
        public bool? TwoWay { get; set; }
        public int? GuardStrenght { get; set; }
        public bool? Guarded { get; set; }
        public bool? Wide { get; set; }
        public bool? StaticPos { get; set; }
        public int? StartPointX { get; set; }
        public int? StartPointY { get; set; }
        public int? MinRadiusToSearch { get; set; }
        public int? MaxRadiusToSearch { get; set; }
        public int? MinRadiusToMain { get; set; }
        public int? MaxRadiusToMain { get; set; }
        public int? RoadType { get; set; }
    }

    public class TerrainConfig
    {
        public TerrainType TerrainType { get; set; }
        public TerrainType MirrorTerrainType { get; set; }
        public List<string> BuildingsToDelete { get; set; }
        public List<int> BuildingsToAdd { get; set; }
        public TerrainBuildingsConfig NewLuckMoraleBuildings { get; set; }
        public TerrainBuildingsConfig NewShopBuildings { get; set; }
        public TerrainBuildingsConfig NewResourceGivers { get; set; }
        public TerrainBuildingsConfig NewUpgradeBuildings { get; set; }
        public TerrainBuildingsConfig NewShrines { get; set; }
        public TerrainBuildingsConfig NewTreasuryBuildings { get; set; }
        public TerrainBuildingsConfig NewBuffBuildings { get; set; }
    }

    public class FactionTerrainConfig
    {
        public TerrainBuildingsConfig NewLuckMoraleBuildings { get; set; }
        public TerrainBuildingsConfig NewShopBuildings { get; set; }
        public TerrainBuildingsConfig NewResourceGivers { get; set; }
        public TerrainBuildingsConfig NewUpgradeBuildings { get; set; }
        public TerrainBuildingsConfig NewShrines { get; set; }
        public TerrainBuildingsConfig NewTreasuryBuildings { get; set; }
        public TerrainBuildingsConfig NewBuffBuildings { get; set; }
    }

    public class TerrainBuildingsConfig
    {
        public bool? ClearBuildings { get; set; }
        public List<string> BuildingsToDelete { get; set; }
        public List<int> BuildingsToAdd { get; set; }
    }

    public class GeneralData
    {
        public int? Mine1LevelGuardLevel { get; set; }
        public int? Mine2LevelGuardLevel { get; set; }
        public int? MineGoldGuardLevel { get; set; }
    }

    public class IntValueConfig
    {
        public int? MinValue { get; set; }
        public int? MaxValue { get; set; }
    }

    public class ResourcesConfig
    {
        public IntValueConfig Wood { get; set; }
        public IntValueConfig Ore { get; set; }
        public IntValueConfig Mercury { get; set; }
        public IntValueConfig Crystals { get; set; }
        public IntValueConfig Sulfur { get; set; }
        public IntValueConfig Gems { get; set; }
        public IntValueConfig Gold { get; set; }
    }

    public class DwellingGenerationConfig
    {
        public BuildingTextureConfig BuildingTexture { get; set; }
        public CreaturesConfiguration CreaturesConfiguration { get; set; }
        public RandomDwellingConfig RandomDwellingConfig { get; set; }
        public StaticDwellingConfigs StaticDwellingConfigs { get; set; }
        public DwellingByPointsConfig DwellingByPointsConfig { get; set; }
        public DependantDwellingConfig DependantDwellingConfig { get; set; }
    }

    public class CreaturesConfiguration
    {
        public IntValueConfig ReplacementsCount { get; set; }
        public bool? TerrainFaction { get; set; }
        public bool? NonPlayersFactions { get; set; }
        public bool PlayerFactions { get; set; }
        public PlayerType PlayerType { get; set; }
        public bool? NoGrades { get; set; }
        public bool? Grades { get; set; }
        public bool? Neutrals { get; set; }
        public double? BaseCostMultiplier { get; set; }
        public double? BaseResourcesMultiplier { get; set; }
        public double? BaseGrowMultiplier { get; set; }
        public List<CreatureModifier> CreatureModifiers { get; set; }
        public List<CreatureTierReplacement> CreatureTierReplacements { get; set; }
        public bool? NonUniqueReplacements { get; set; }
    }

    public class CreatureModifier
    {
        public int Tier { get; set; }
        public double? CostMultiplier { get; set; }
        public double? ResourcesMultiplier { get; set; }
        public double? GrowMultiplier { get; set; }
    }

    public class CreatureTierReplacement
    {
        public int Tier { get; set; }
        public List<string> CreatureIds { get; set; }
    }

    public class RandomDwellingConfig
    {
        public int MinCount { get; set; }
        public int MaxCount { get; set; }
        public long? MinTiersCount { get; set; }
        public long? MaxTiersCount { get; set; }
        public bool? UniformDistribution { get; set; }
        public List<long> AllowedTiers { get; set; }
        public long? MinCountPerTier { get; set; }
        public long? MaxCountPerTier { get; set; }
    }

    public class StaticDwellingConfigs
    {
        public List<DwellingValue> DwellingValue { get; set; }
    }

    public class DwellingByPointsConfig
    {
        public long PointsCount { get; set; }
        public Dictionary<string, long> PointsCountByFaction { get; set; }
        public DwellingValue DwellingPoints { get; set; }
        public Dictionary<string, DwellingValue> DwellingPointsByFaction { get; set; }
        public long? MinTiersCount { get; set; }
        public long? MaxTiersCount { get; set; }
        public List<long> AllowedTiers { get; set; }
        public DwellingValue MinCountPerTier { get; set; }
        public Dictionary<string, DwellingValue> MinCountPerTierByFaction { get; set; }
        public DwellingValue MaxCountPerTier { get; set; }
        public Dictionary<string, DwellingValue> MaxCountPerTierByFaction { get; set; }
    }

    public class DependantDwellingConfig
    {
        public long ZoneId { get; set; }
        public int MinCount { get; set; }
        public int MaxCount { get; set; }
        public long? MinTiersCount { get; set; }
        public long? MaxTiersCount { get; set; }
        public bool? UniformDistribution { get; set; }
        public long? MinCountPerTier { get; set; }
        public long? MaxCountPerTier { get; set; }
        public bool IsCopyMode { get; set; }
    }

    public class DwellingValue
    {
        public long? T1 { get; set; }
        public long? T2 { get; set; }
        public long? T3 { get; set; }
        public long? T4 { get; set; }
        public long? T5 { get; set; }
        public long? T6 { get; set; }
        public long? T7 { get; set; }
    }

    public class AdditionalMapObjectConfig
    {
        public List<AdditionalObjectModel> StaticObjects { get; set; }
        public Dictionary<string, AdditionalObjectModels> StaticObjectsByCastle { get; set; }
        public List<AdditionalObjectByPointsModel> ByPointModels { get; set; }
        public List<AdditionalObjectFewOfModel> FewOfModels { get; set; }
        public List<ArtifactsGenerationModel> ArtifactsGenerationModels { get; set; }
        public ResourcesGenerationModel ResourcesGenerationModel { get; set; }
    }

    public class AdditionalObjectModels
    {
        public List<AdditionalObjectModel> Objects { get; set; }
    }

    public class AdditionalObjectModel
    {
        public int BuildingId { get; set; }
        public IntValueConfig Count { get; set; }
    }

    public class AdditionalObjectByPointsModel
    {
        public long PointsCount { get; set; }
        public Dictionary<string, long> PointsCountByFaction { get; set; }
        public Dictionary<int, long> PointsByBuildingId { get; set; }
        public long? MinBuildingsCount { get; set; }
        public long? MaxBuildingsCount { get; set; }
    }

    public class AdditionalObjectFewOfModel
    {
        public List<FewOfModel> Models { get; set; }
        public IntValueConfig Count { get; set; }
    }

    public class FewOfModel
    {
        public List<AdditionalObjectModel> Objects { get; set; }
        public IntValueConfig Count { get; set; }
    }

    public class ArtifactsGenerationModel
    {
        public List<ArtifactType> AllowedArtifacts { get; set; }
        public long? MinValue { get; set; }
        public long? MaxValue { get; set; }
        public long TotalValue { get; set; }
        public long? AllowedDuplicatesCount { get; set; }
        public double? GuardsMultiplier { get; set; }
    }

    public class ResourcesGenerationModel
    {
        public IntValueConfig Wood { get; set; }
        public IntValueConfig Ore { get; set; }
        public double? BaseResourcesGuardsMultiplier { get; set; }
        public IntValueConfig Mercury { get; set; }
        public IntValueConfig Gems { get; set; }
        public IntValueConfig Crystal { get; set; }
        public IntValueConfig Sulfur { get; set; }
        public double? RareResourcesGuardsMultiplier { get; set; }
        public IntValueConfig Chest { get; set; }
        public double? ChestGuardsMultiplier { get; set; }
        public IntValueConfig Gold { get; set; }
        public double? GoldGuardsMultiplier { get; set; }
        public IntValueConfig Campfire { get; set; }
        public double? CampfireGuardsMultiplier { get; set; }
    }

    public class CustomBuildingConfig
    {
        public int Id { get; set; }
        public long? Value { get; set; }
        public long? GuardStrenght { get; set; }
        public BuildingTextureConfig BuildingTexture { get; set; }
        public RoadType RoadType { get; set; }
        public CreatureBuildingConfig CreatureBuilding { get; set; }
        public string XdbRef { get; set; }
        public PandoraBoxConfig PandoraBox { get; set; }
        public ResourceBuildingConfig ResourceGiver { get; set; }
        public ScriptBuildingConfig ScriptBuilding { get; set; }
        public MageEyeConfig MageEye { get; set; }
        public RunicChestConfig RunicChest { get; set; }
        public ArtifactXdb ArtifactXdb { get; set; }
        public MapObjectXdb MapObjectXdb { get; set; }
        public DefaultBuildingConfig DefaultBuilding { get; set; }
        public BuildingInteractionMessage InteractionMessageType { get; set; }
        public LocalizedCustomTextsModel CustomTexts { get; set; }
    }

    public class CreatureBuildingConfig
    {
        public List<long> TiersPool { get; set; }
        public bool? NoGrades { get; set; }
        public bool? Grades { get; set; }
        public bool? Neutrals { get; set; }
        public List<TerrainType> TerrainTypes { get; set; }
        public bool PlayerFactions { get; set; }
        public PlayerType PlayerType { get; set; }
        public List<string> CreatureIds { get; set; }
        public double? CostMultiplier { get; set; }
        public double? ResourcesMultiplier { get; set; }
        public double? GrowMultiplier { get; set; }
        public bool? IsDwelling { get; set; }
        public List<BuildingGuardsArray> GuardsPool { get; set; }
    }

    public class BuildingGuardsArray
    {
        public List<BuildingGuardConfig> Guards { get; set; }
    }

    public class BuildingGuardConfig
    {
        public string CreatureId { get; set; }
        public double? GrowMultiplier { get; set; }
    }

    public class PandoraBoxConfig
    {
        public List<long> GoldAmount { get; set; }
        public List<long> ExpAmount { get; set; }
        public List<PandoraArtifactConfig> Artifacts { get; set; }
        public List<PandoraCreatureConfig> PandoraCreatureConfig { get; set; }
        public List<PandoraSpellConfig> Spells { get; set; }
        public List<ResourcesConfig> Resources { get; set; }
    }

    public class ScriptBuildingConfig
    {
        public ScriptBuilding ScriptBuilding { get; set; }
    }

    public class DefaultBuildingConfig
    {
        public DefaultBuilding DefaultBuilding { get; set; }
    }

    public class ResourceBuildingConfig
    {
        public List<ResourcesConfig> ResourcesConfigs { get; set; }
    }

    public class RunicChestConfig
    {
        public List<SpellType> Runes { get; set; }
        public List<long> RuneTiers { get; set; }
        public long? Count { get; set; }
        public long? ExpAmount { get; set; }
    }

    public class MageEyeConfig
    {
        public long CoordinateX { get; set; }
        public long CoordinateY { get; set; }
        public int? Radius { get; set; }
    }

    public class ArtifactXdb
    {
        public ArtifactType ArtifactType { get; set; }
    }

    public class MapObjectXdb
    {
        public MapObject MapObject { get; set; }
    }

    public class PandoraCreatureConfig
    {
        public List<long> TiersPool { get; set; }
        public bool? NoGrades { get; set; }
        public bool? Grades { get; set; }
        public bool? Neutrals { get; set; }
        public List<TerrainType> TerrainTypes { get; set; }
        public bool PlayerFactions { get; set; }
        public PlayerType PlayerType { get; set; }
        public List<string> CreatureIds { get; set; }
        public double? GrowMultiplier { get; set; }
    }

    public class PandoraArtifactConfig
    {
        public List<ArtifactType> Artifacts { get; set; }
        public List<ArtifactCategory> ArtifactCategories { get; set; }
        public List<ArtifactSlot> ArtifactSlots { get; set; }
        public List<IntValueConfig> CostRanges { get; set; }
        public long? Count { get; set; }
    }

    public class PandoraSpellConfig
    {
        public List<SpellType> Spells { get; set; }
        public List<MagicSchool> MagicSchools { get; set; }
        public List<long> MagicTiers { get; set; }
        public List<long> RuneTiers { get; set; }
        public List<long> WarCryTiers { get; set; }
        public long? Count { get; set; }
    }

    public class StartBuildingConfig
    {
        public bool? ApplyAllTerrains { get; set; }
        public TerrainType TerrainType { get; set; }
        public CastleType CastleType { get; set; }
        public List<BuildingType> Buildings { get; set; }
        public BuildingMode BuildingMode { get; set; }
    }

    public class SpecificCastleBuildingConfig
    {
        public long? CoordinateX { get; set; }
        public long? CoordinateY { get; set; }
        public long? SearchRadius { get; set; }
        public List<BuildingType> Buildings { get; set; }
    }

    public class ScriptFeaturesConfig
    {
        public CastleCaptureModel CastleCaptureProps { get; set; }
        public GMRebuildModel GMRebuildProps { get; set; }
        public GloballyDisabledBuildingsModel GloballyDisabledBuildingsProps { get; set; }
        public List<ForcedFinalBattleModel> ForcedFinalBattleProps { get; set; }
        public List<AdditionalStartCastle> AdditionalStartCastles { get; set; }
    }

    public class CastleCaptureModel
    {
        public long CoordinateX { get; set; }
        public long CoordinateY { get; set; }
        public int? SearchRadius { get; set; }
        public long EventTimer { get; set; }
        public bool? DisableFortifications { get; set; }
        public bool IsForcedFinalBattle { get; set; }
    }

    public class AdditionalStartCastle
    {
        public long StartCoordinateX { get; set; }
        public long StartCoordinateY { get; set; }
        public int? SearchRadius { get; set; }
        public long TargetCoordinateX { get; set; }
        public long TargetCoordinateY { get; set; }
        public int? TargetSearchRadius { get; set; }
    }

    public class ResourcesModel
    {
        public long? Wood { get; set; }
        public long? Ore { get; set; }
        public long? Mercury { get; set; }
        public long? Sulfur { get; set; }
        public long? Gem { get; set; }
        public long? Crystal { get; set; }
        public long? Gold { get; set; }
    }

    public class GMRebuildModel
    {
        public long MinimalGMLevel { get; set; }
        public long MinimalWarCriesLevel { get; set; }
        public ResourcesModel RebuildCost { get; set; }
    }

    public class GloballyDisabledBuildingsModel
    {
        public List<BuildingType> Buildings { get; set; }
    }

    public class ForcedFinalBattleModel
    {
        public long Week { get; set; }
        public long Day { get; set; }
    }

    public class ZoneRandomizationConfig
    {
        public List<IntArray> ZonesToSwap { get; set; }
        public bool? IsSymmetricalSwap { get; set; }
        public List<long> ZonesToRandomize { get; set; }
    }

    public class IntArray
    {
        public List<int> Values { get; set; }
    }

    public class StartSpellsByPlayer
    {
        public PlayerType PlayerType { get; set; }
        public List<SpellType> Spells { get; set; }
    }

    public class StartSpellsByRace
    {
        public CastleType CastleType { get; set; }
        public List<SpellType> Spells { get; set; }
    }

    public class StartSpellsByHero
    {
        public HeroType HeroType { get; set; }
        public List<SpellType> Spells { get; set; }
    }

    public class StartSpellsConfig
    {
        public List<SpellType> GlobalSpells { get; set; }
        public List<StartSpellsByPlayer> SpellsByPlayers { get; set; }
        public List<StartSpellsByRace> SpellsByRaces { get; set; }
        public List<StartSpellsByHero> SpellsByHeroes { get; set; }
    }

    public class BannedBasesByClass
    {
        public HeroClassType Class { get; set; }
        public List<SkillType> Skills { get; set; }
    }

    public class BasesBanModel
    {
        public List<SkillType> CommonBannedSkills { get; set; }
        public List<BannedBasesByClass> SkillsBannedForClass { get; set; }
    }

    public class EntitiesBanModel
    {
        public List<HeroType> BannedHeroes { get; set; }
        public List<SpellType> BannedSpells { get; set; }
        public List<ArtifactType> BannedArtifacts { get; set; }
        public BasesBanModel BannedBases { get; set; }
        public bool? BanMaradeur { get; set; }
    }

    public class CustomTextsModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class LocalizedCustomTextsModel
    {
        public Dictionary<string, CustomTextsModel> Texts { get; set; }
    }

    // Enums
    public enum TerrainType
    {
        TerrainTypeNull = 0,            // нет значения
        FirstPlayer = 1,                // террейн первого игрока
        SecondPlayer = 2,               // террейн второго игрока
        Terrain1 = 3,                   // первый случайный свободный террейн
        Terrain2 = 4,                   // второй случайный свободный террейн
        Terrain3 = 5,                   // третий случайный свободный террейн
        Terrain4 = 6,                   // четвёртый случайный свободный террейн
        Terrain5 = 7,                   // пятый случайный свободный террейн
        Terrain6 = 8,                   // шестой случайный свободный террейн

        Humans = 9,                     // террейн хумов
        Inferno = 10,                   // террейн инферно
        Necropolis = 11,                // террейн некров
        Elves = 12,                     // террейн эльфов
        Liga = 13,                      // террейн лиги
        Mages = 14,                     // террейн магов
        Dwarfs = 15,                    // террейн гномов
        Horde = 16                      // террейн орды
    }

    public enum PlayerType
    {
        Any = 0,                        // любой игрок игроки
        First = 1,                      // первый игрока
        Second = 2                      // второй игрока
    }

    public enum BuildingTextureConfig
    {
        BuildingTextureConfigNull = 0,
        DefaultDwellingByTerrain = 1,   // Двелинг в соответствии с террейном
        DefaultDwellingByCreature = 2,  // Двелинг в соотстветствии с юнитом

        NeutralCreatureBuilding = 3,    // Здание нейтралов
        TowerByCreature = 4,            // Башня в соотстветствии с юнитом
        TowerByTerrain = 5,             // Башня в соответствии с террейном

        TowerGates = 10,                // Текстура портала
        RunicChest = 11,                // Рунная коробка
        DwarvenCareer = 12,             // Шахта с редкими ресурсами
        WoodShelter = 13,               // Склад дерева
        OreShelter = 14,                // Склад руды

        RandomChest = 20,               // Сундук с неизвестным наполнением
        ArtsChest = 21,                 // Сундук с артефактом
        GoldChest = 22,                 // Сундук с золотом
        ExpChest = 23,                  // Сундук с экспой
        ResourceChest = 24,             // Сундук с реурсами
        SpellsChest = 25,               // Сундук с заклинаниями

        PandoraBox = 100,               // ящик пандоры
        Random = 101                    // случайная текстура
    }

    public enum RoadType
    {
        NoRoad = 0,                     // без дорорги
        SecondaryRoad = 1,              // второстепенная дорога
        MainRoad = 2                    // основная дорога
    }

    public enum BuildingInteractionMessage
    {
        NoMessage = 0,                  // взаимодействие без какого-либо сообщения
        Default = 1,                    // вывод стандартного игрового сообщения для подобного типа зданий
        Scouting = 2,                   // вывод сообщения в стиле "Разведки"
        Custom = 3                      // кастомное сообщение(пока не реализовано)
    }

    public enum BuildingType
    {
        T1 = 0,                         // Т1 двелл
        T1G = 1,                        // Т1 гс
        T2 = 2,                         // Т2 двелл
        T2G = 3,                        // Т2 гс
        T3 = 4,                         // Т3 двелл
        T3G = 5,                        // Т3 гс
        T4 = 6,                         // Т4 двелл
        T4G = 7,                        // Т4 гс
        T5 = 8,                         // Т5 двелл
        T5G = 9,                        // Т5 гс
        T6 = 10,                        // Т6 двелл
        T6G = 11,                       // Т6 гс
        T7 = 12,                        // Т7 двелл
        T7G = 13,                       // Т7 гс
        Tavern = 14,                    // Таверна
        Forge = 15,                     // Кузница
        Market1 = 16,                   // Рынок
        Market2 = 17,                   // Склад
        GM1 = 18,                       // Гм лвл 1
        GM2 = 19,                       // Гм лвл 2
        GM3 = 20,                       // Гм лвл 3
        GM4 = 21,                       // Гм лвл 4
        GM5 = 22,                       // Гм лвл 5
        Fort1 = 23,                     // Форт
        Fort2 = 24,                     // Цитадель
        Fort3 = 25,                     // Замок
        Gold1 = 26,                     // Дом старейшин
        Gold2 = 27,                     // Ратуша
        Gold3 = 28,                     // Магистрат
        Gold4 = 29,                     // Капитолий
        Asha = 30,                      // Здание за Слезу Асхи
        HavenTrainingGrounds = 31,      // Трен лвл 1
        HavenHeroesMonument = 32,       // Трен лвл 2
        HavenStables = 33,              // Конюшня
        HavenFarms = 34,                // Фермы на прирост крестьян
        InfernoHellGates = 35,          // +10% к гейтингу
        InfernoDemonsGrow = 36,         // Прирост демонов +2
        InfernoHallOfHorror = 37,       // Прирост коней +1
        InfernoSacrificialPit = 38,     // Жертвенная яма
        NecromancyAmplifier = 39,       // +1000 очков некромантии
        NecromancyUnholyTemple = 40,    // Конвертер нежити
        NecromancyGraves = 41,          // Прирост скелетов +6
        NecromancyDragonTombstone = 42, // Прирост драконов +1
        PreserveAvengerGuild = 43,      // Гильдия мстителей
        PreserveAvengerBrotherhood = 44,// Братство мстителей, +10% шанс прока заклятых
        PreserveMysticPond = 45,        // Пруд +ресурсы
        PreserveSparklingFountain = 46, // Фонтан +удачи
        PreserveBloomingGrove = 47,     // Прирост фей
        PreserveTreantSamplings = 48,   // Прирост энтов
        DungeonAltarOfElements = 49,    // Элементальные цепочки
        DungeonAltarOfPrimalChaos = 50, // +10% урона от цепочек
        DungeonRitualPit = 51,          // Ритуальная яма
        DungeonTradePost = 52,          // Лавка артефактов
        DungeonHallOfIntrigue = 53,     // +1 знания героям
        AcademyLibrary = 54,            // Библиотека
        AcademyArcaneForge = 55,        // Кузница миниартефактов
        AcademyArtifactMerchant = 56,   // Лавка артефактов
        AcademyTreasureCave = 57,       // +500 золота и прирост джиннов
        FortressRunicShrine1 = 58,      // Руны лвл 1
        FortressRunicShrine2 = 59,      // Руны лвл 2
        FortressRunicShrine3 = 60,      // Руны лвл 3
        FortressArena = 61,             // Прирост берсерков
        FortressGuardPost = 62,         // Сторожевая башня +отряд карликов
        FortressStoneworks = 63,        // Укрепленные стены
        FortressRunicAcademy = 64,      // Прирост жрецов рун
        StrongholdHallOfTrial = 65,     // Кличи лвл 1
        StrongholdHallOfMastership = 66,// Кличи лвл 2
        StrongholdHallOfMight = 67,     // Кличи лвл 3
        StrongholdGarbagePile = 68,     // Прирост гоблинов
        StrongholdTravellerShelter = 69,// Талисманы для походных артов
        StrongholdPileOfOurFoes = 70,   // Куча черепов +кровь на старте боя
        StrongholdSlaveMarket = 71      // Рынок рабов
    }

    public enum BuildingMode
    {
        All = 0,                        //Здание будет построенно во всех городах фракции
        StartCastle = 1,                //Здание будет построенно только в стартовых городах игроков
        NeutralCastle = 2               //Здание будет построенно только в нейтральных городах
    }

    public enum ScriptBuilding
    {
        TowerPortal = 0                 // Портал перемещающий игрока к ближайшему родному городу
    }

    public enum DefaultBuilding
    {
        GoldChest5k = 0,                // Сундук на 5k золота
        GoldChest10k = 1,               // Сундук на 10k золота
        GoldChest15k = 2,               // Сундук на 15k золота
        GoldChest20k = 3,               // Сундук на 20k золота

        ExpChest5k = 4,                 // Сундук на 5k опыта
        ExpChest10k = 5,                // Сундук на 10k опыта
        ExpChest15k = 6,                // Сундук на 15k опыта
        ExpChest20k = 7,                // Сундук на 20k опыта

        MinorArtChest = 8,              // Сундук с малым артефактом
        MajorArtChest = 9,              // Сундук с большим артефактом
        RelicArtChest = 10,             // Сундук с реликтовым артефактом

        FullDestructiveMagicChest = 11, // Сундук со всеми заклинаниями Разрушения (Все кличи для орка)
        FullDarkMagicChest = 12,        // Сундук со всеми заклинаниями Тьмы (Все кличи для орка)
        FullLightMagicChest = 13,       // Сундук со всеми заклинаниями Света (Все кличи для орка)
        FullSummoningMagicChest = 14,   // Сундук со всеми заклинаниями Призыва (Все кличи для орка)
        FullAdventureMagicChest = 15,   // Сундук со всеми заклинаниями Приключений (Все кличи для орка)
        RandomFullMagicSchoolChest = 16,// Сундук со всеми заклинаниями случайной школы (Все кличи для орка)

        FullT1MagicChest = 17,          // Сундук со всеми заклинаниями 1 уровня (Т1 для орка)
        FullT2MagicChest = 18,          // Сундук со всеми заклинаниями 2 уровня (Т2 для орка)
        FullT3MagicChest = 19,          // Сундук со всеми заклинаниями 3 уровня (Т2 для орка)
        FullT4MagicChest = 20,          // Сундук со всеми заклинаниями 4 уровня (T3 для орка)
        FullT5MagicChest = 21,          // Сундук со всеми заклинаниями 5 уровня (T3 для орка)

        RandomT1MagicChest = 22,        // Сундук со случайным заклинанием 1 уровня (T1 для орка)
        RandomT2MagicChest = 23,        // Сундук со случайным заклинанием 2 уровня (T2 для орка)
        RandomT3MagicChest = 24,        // Сундук со случайным заклинанием 3 уровня (T2 для орка)
        RandomT4MagicChest = 25,        // Сундук со случайным заклинанием 4 уровня (T3 для орка)
        RandomT5MagicChest = 26,        // Сундук со случайным заклинанием 5 уровня (T3 для орка)

        RandomT1CreatureBox = 27,       // Ящик со случайным грейженным существом 1 ранга x3 прирост
        RandomT2CreatureBox = 28,       // Ящик со случайным грейженным существом 2 ранга x3 прирост
        RandomT3CreatureBox = 29,       // Ящик со случайным грейженным существом 3 ранга x3 прирост
        RandomT4CreatureBox = 30,       // Ящик со случайным грейженным существом 4 ранга x3 прирост
        RandomT5CreatureBox = 31,       // Ящик со случайным грейженным существом 5 ранга x3 прирост
        RandomT6CreatureBox = 32,       // Ящик со случайным грейженным существом 6 ранга x3 прирост
        RandomT7CreatureBox = 33,       // Ящик со случайным грейженным существом 7 ранга x3 прирост

        HighTierRunicChest = 34,        // Сундук с высокоуровневыми (т3-т5) рунами и 5к экспы герою не гнома
        RandomRunicChest = 35,          // Сундук со случайной руной и 3к экспы герою не гнома
        T1RunicChest = 36,              // Сундук с руной 1 ранга и 1к экспы герою не гнома
        T2RunicChest = 37,              // Сундук с руной 2 ранга и 2к экспы герою не гнома
        T3RunicChest = 38,              // Сундук с руной 3 ранга и 3к экспы герою не гнома
        T4RunicChest = 39,              // Сундук с руной 4 ранга и 4к экспы герою не гнома
        T5RunicChest = 40,              // Сундук с руной 5 ранга и 5к экспы герою не гнома

        WoodGiver = 41,                 // Здание выдающее 5-10 дерева
        OreGiver = 42,                  // Здание выдающее 5-10 руды
        RareResourceGiver = 43,         // Здание выдающее 5-10 случайного редкого ресурса

        DefaultBuildingTowerPortal = 44 // Портал в родной город
    }

    public enum CastleType
    {
        Undefined = 0,
        Humans = 1,
        Inferno = 2,
        Necropolis = 3,
        Elves = 4,
        Liga = 5,
        Mages = 6,
        Dwarfs = 7,
        Horde = 8,
        Random = 9
    }

    public enum HeroClassType
    {
        None = 0,
        Knight = 1,                     // Рыцарь
        Demonlord = 2,                  // Повелитель демонов
        Necromancer = 3,                // Некромант
        Ranger = 4,                     // Рейнджер
        Warlock = 5,                    // Чернокнижник
        Wizard = 6,                     // Маг
        Runemage = 7,                   // Рунный жрец
        Barbarian = 8                   // Варвар
    }

    public enum SkillType
    {
        NoSkill = 0,
        Logistics = 1,                  // Логистика
        WarMachines = 2,                // Машины
        Learning = 3,                   // Образование
        Leadership = 4,                 // Лидерство
        Luck = 5,                       // Удача
        Offence = 6,                    // Нападение
        Defence = 7,                    // Защита
        Sorcery = 8,                    // Чародейство
        DestructiveMagic = 9,           // Магия Хаоса
        DarkMagic = 10,                 // Магия Тьмы
        LightMagic = 11,                // Магия Света
        SummoningMagic = 12,            // Магия Призыва
        Training = 13,                  // Контрудар
        Gating = 14,                    // Открытие врат
        Necromancy = 15,                // Некромантия
        Avenger = 16,                   // Мститель
        Artificier = 17,                // Мастер артефактов
        Invocation = 18,                // Неодолимая магия
        Runelore = 151,                 // Магия рун
        DemonicRage = 172,              // Гнев крови
        BarbarianLearning = 183,        // Образование варвара
        Voice = 187,                    // Кличи
        ShatterDestructive = 191,       // Приглушение Хаоса
        ShatterDark = 195,              // Приглушение Тьмы
        ShatterLight = 199,             // Приглушение Света
        ShatterSummoning = 203          // Приглушение Призыва
    }

    public enum SpellType
    {
        SpellNone = 0,
        MagicArrow = 1,                 // Магическая стрела
        MagicFist = 2,                  // Магический кулак
        LightningBolt = 3,              // Молния
        IceBolt = 4,                    // Льдина
        Fireball = 5,                   // Огненный шар
        FrostRing = 6,                  // Кольцо холода
        ChainLightning = 7,             // Цепь молний
        MeteorShower = 8,               // Метеоритный дождь 
        Implosion = 9,                  // Шок земли
        Armageddon = 10,                // Армагеддон
        Curse = 11,                     // Ослабление
        Slow = 12,                      // Замедление
        DisruptingRay = 13,             // Разрушающий луч
        Plague = 14,                    // Чума
        Weakness = 15,                  // Немощность
        Forgetfullness = 17,            // Рассеянность
        Berserk = 18,                   // Берсерк
        Blind = 19,                     // Ослепление
        Hypnotize = 20,                 // Подчинение
        UnholyWord = 21,                // Нечестивое слово
        Bless = 23,                     // Божественная сила
        Haste = 24,                     // Ускорение
        Stoneskin = 25,                 // Каменная кожа
        Dispel = 26,                    // Снятие чар
        Bloodlust = 28,                 // Карающий удар
        DeflectArrows = 29,             // Уклонение
        Antimagic = 31,                 // Антимагия
        Teleport = 32,                  // Телепорт
        CelestialShield = 34,           // Небесный щит
        HolyWord = 35,                  // Святое слово
        LandMine = 38,                  // Огненная ловушка
        WaspSwarm = 39,                 // Призыв осиного роя
        Phantom = 40,                   // Создание фантома
        Earthquake = 41,                // Землетрясение
        AnimateDead = 42,               // Поднятие мертвых 
        SummonElementals = 43,          // Призыв элементалей
        Resurrect = 48,                 // Воскрешение
        SummonBoat = 49,                // Вызов корабля
        DimensionDoor = 50,             // Астральные врата
        TownPortal = 51,                // Портал в город
        SummonCreatures = 234,          // Вызов подкреплений
        ConjurePhoenix = 235,           // Призыв феникса
        Firewall = 236,                 // Огненная стена
        StoneSpikes = 237,              // Каменные шипы
        RuneOfCharge = 249,             // Руна энергии
        RuneOfBerserk = 250,            // Руна берсеркерства
        RuneOfMagicControl = 251,       // Руна магического надзора
        RuneOfExorcism = 252,           // Руна экзорцизма
        RuneOfElementalImmunity = 253,  // Руна стихийной невосприимчивости
        RuneOfStunning = 254,           // Руна громового раската
        RuneOfBattlerage = 255,         // Руна боевой ярости
        RuneOfEtherealness = 256,       // Руна неосязаемости
        RuneOfRevive = 257,             // Руна воскрешения
        RuneOfDragonform = 258,         // Руна драконьего обличия
        Sorrow = 277,                   // Скорбь
        Vampirism = 278,                // Вампиризм 
        DeepFreeze = 279,               // Останавливающий холод
        Regeneration = 280,             // Регенерация
        DivineVengeance = 281,          // Божественная месть
        ArcaneCrystal = 282,            // Магический кристалл
        SummonHive = 283,               // Призыв улья
        BladeBarrier = 284,             // Стена мечей
        RallingCry = 290,               // Сборный клич
        CallOfBlood = 291,              // Зов крови
        WordOfTheChief = 292,           // Слово воштя
        FearMyRoar = 293,               // Пугалка
        Battlecry = 294,                // Боевой клич
        ShoutOfMany = 295,              // Ярость орды
        SummonAirElementals = 378,      // Призыв элементалей воздуха
        SummonEarthElementals = 379,    // Призыв элементалей земли
        SummonFireElementals = 380,     // Призыв элементалей огня
        SummonWaterElementals = 381     // Призыв элементалей воды
    }

    public enum MagicSchool
    {
        Destructive = 0,                // Хаос
        Dark = 1,                       // Тьма
        Light = 2,                      // Свет
        Summoning = 3,                  // Призыв
        Adventure = 4,                  // Контроль
        Runic = 5,                      // Руны гномов
        Warcries = 6,                   // Кличи орков
        Special = 7                     // Абилки существ/героев и технические спеллы
    }

    public enum HeroType
    {
        NotSelected = 0,

        Brand = 1,                      // Бранд
        Bersy = 2,                      // Ибба
        Egil = 3,                       // Эрлинг 
        Ottar = 4,                      // Хельмар
        Una = 5,                        // Инга
        Ingvar = 6,                     // Ингвар
        Skeggy = 7,                     // Карли
        Vegeyr = 8,                     // Свея

        Metlirn = 9,                    // Анвэн
        Diraya = 10,                    // Дираэль
        Gillion = 11,                   // Гильраэн
        Ossir = 12,                     // Оссир
        Nadaur = 13,                    // Таланар
        Elleshar = 14,                  // Винраэль
        Linaas = 15,                    // Вингаэль
        Itil = 16,                      // Ильфина

        Hero3 = 17,                     // Гаруна
        Hero4 = 18,                     // Гошак
        Hero7 = 19,                     // Хаггеш
        Hero9 = 20,                     // Киган
        Hero1 = 21,                     // Краг
        Hero6 = 22,                     // Шак-Карукат
        Hero8 = 23,                     // Тилсек
        Hero2 = 24,                     // Аргат

        Orrin = 25,                     // Дугал
        Nathaniel = 26,                 // Эллайна
        Ving = 27,                      // Айрис
        Sarge = 28,                     // Аксель
        Mardigo = 29,                   // Ласло
        Maeve = 30,                     // Мив
        Brem = 31,                      // Рутгер
        Christian = 32,                 // Витторио

        Efion = 33,                     // Аластор
        Deleb = 34,                     // Дэлеб
        Calid = 35,                     // Грол
        Grok = 36,                      // Грок
        Oddrema = 37,                   // Джезебет
        Marder = 38,                    // Марбас
        Jazaz = 39,                     // Ниброс
        Nymus = 40,                     // Нимус

        Eruina = 41,                    // Эрин
        Menel = 42,                     // Кифра
        Dalom = 43,                     // Летос
        Inagost = 44,                   // Синитар
        Ferigl = 45,                    // Соргалл
        Ohtarig = 46,                   // Вайшан
        Almegir = 47,                   // Ирбет
        Urunir = 48,                    // Иранна

        Faiz = 49,                      // Фаиз
        Tan = 50,                       // Джалиб
        Havez = 51,                     // Хафиз
        Sufi = 52,                      // Ора
        Razzak = 53,                    // Нархиз 
        Nur = 54,                       // Назир
        Astral = 55,                    // Нура
        Isher = 56,                     // Раззак

        Nemor = 57,                     // Дейдра
        Gles = 58,                      // Каспар
        Tamika = 59,                    // Лукреция
        Muscip = 60,                    // Наадир
        Straker = 61,                   // Орсон
        Effig = 62,                     // Равенна
        Pelt = 63,                      // Влад
        Aberrar = 64,                   // Золтан


        // Сampain Heroes

        Rolf = 65,
        Tolgar = 66,
        Vulfsten = 67,
        Hangvul = 93,

        Alaron = 68,
        Faidaen = 69,
        Tieru = 70,

        Gotai = 71,
        Kurak = 72,
        Kudjin = 73,
        Kuniak = 94,

        Alarik = 74,
        Dunkan = 75,
        Isabel = 76,
        Valeria = 77,
        Nikolas_Hum = 95,
        Godrik = 96,
        Frida = 98,

        Agrail = 78,
        Biara = 79,
        Orlando = 80,
        Vlastelin = 81,

        Illaia = 82,
        Railag = 83,
        Shadia = 84,
        Tralsai = 85,

        Maahir = 86,
        Sairus = 87,
        Zehir = 88,
        Temkhan = 97,

        Arantir = 89,
        Markel = 90,
        Nikolas = 91,
        Ornella = 92,

        // h 5.5 heroes

        Davius55 = 1000,
        Emilia55 = 1001,
        Gurvilin55 = 1002,
        Josephine55 = 1003,
        Minasli55 = 1004,
        Rissa55 = 1005,
        Theodorus55 = 1006,
        Agbeth55 = 1007,
        Darkstorm55 = 1008,
        Kastore55 = 1009,
        Ranleth55 = 1010,
        Sephinroth55 = 1011,
        Sylsai55 = 1012,
        Bart55 = 1013,
        Haegeir55 = 1014,
        Hedwig55 = 1015,
        Maximus55 = 1016,
        Tazar55 = 1017,
        Uland55 = 1018,
        Benedikt55 = 1019,
        Bertrand55 = 1020,
        Gabrielle55 = 1021,
        Jeddite55 = 1022,
        Laszlo55 = 1023,
        Lorenzo55 = 1024,
        Orlando55 = 1025,
        Ash55 = 1026,
        Calh55 = 1027,
        Calid55 = 1028,
        Harkenraz55 = 1029,
        Malustar55 = 1030,
        Zydar55 = 1031,
        Aislinn55 = 1032,
        Archilus55 = 1033,
        Giovanni55 = 1034,
        Nimbus55 = 1035,
        Sandro55 = 1036,
        Thant55 = 1037,
        Vidomina55 = 1038,
        Xerxon55 = 1039,
        Elleshar55 = 1040,
        Gem55 = 1041,
        Ivor55 = 1042,
        Jenova55 = 1043,
        Kyrre55 = 1044,
        Melodia55 = 1045,
        Mephala55 = 1046,
        Tieru55 = 1047,
        Azar55 = 1048,
        CragHack55 = 1049,
        Erika55 = 1050,
        Kraal55 = 1051,
        Matewa55 = 1052,
        Mukha55 = 1053,
        Shiva55 = 1054,
        Zouleika55 = 1055
    }

    public enum ArtifactType
    {
        None = 0,                       // None
        SwordOfRuins = 1,               // Меч мощи
        DwarfKingAxe = 2,               // Секира короля гномов
        WandOfSpell = 3,                // Палочка с заклинанием
        UnicornBow = 4,                 // Лук из рога единорога
        TitansTrident = 5,              // Трезубец титанов
        StaffOfTheUnderworld = 6,       // Посох Преисподней
        Shackles = 7,                   // Кандалы неизбежности
        FourLeafClover = 8,             // Четырехлистный клевер
        IceShield = 9,                  // Ледяной щит
        Sextant = 10,                   // Секстант морских эльфов
        CrownOfLion = 11,               // Корона льва
        CrownOfManyEyes = 12,           // Корона всевидящего
        ArmorOfForgottenHero = 13,      // Доспехи забытого героя
        BreastplateOfPower = 14,        // Нагрудник огромной мощи
        PedantOfMastery = 15,           // Кулон мастерства
        NecklaceOfLion = 16,            // Ошейник льва
        NecklaceOfBloodyClaw = 17,      // Ожерелье кровавого когтя
        EvercoldIcycle = 18,            // Кулон ледяных объятий
        NecklaceOfVictory = 19,         // Ожерелье победы
        RingOfLightningProtection = 20, // Кольцо защиты от молний
        RingOfVitality = 21,            // Кольцо жизненной силы
        RingOfHaste = 22,               // Кольцо скорости
        NightmarishRing = 23,           // Кольцо сломленного духа
        BootsOfSwiftJourney = 24,       // Сапоги путешественника
        GoldenHorseshoe = 25,           // Золотая подкова
        BootsOfOpenRoad = 26,           // Сапоги открытого пути
        BootsOfMagicDefence = 27,       // Сапоги магической защиты
        EndlessSackOfGold = 28,         // Сумка бесконечного золота
        EndlessBagOfGold = 29,          // Мешочек бесконечного золота
        CapeOfLion = 31,                // Накидка с гривой льва
        PhoenixFeatherCape = 32,        // Накидка из перьев феникса
        CloakOfMourning = 33,           // Плащ смертоносной тени
        TurbanOfEnlightenment = 34,     // Тюрбан просвещения
        ChainMailOfEnlightenment = 35,  // Кольчуга просвещения
        DragonScaleArmor = 36,          // Доспех из чешуи дракона
        DragonScaleShield = 37,         // Щит из чешуи дракона
        DragonBoneGraves = 38,          // Поножи из кости дракона
        DragonWingMantle = 39,          // Мантия из крыльев дракона
        DragonTeethNecklace = 40,       // Ожерелье из зубов дракона
        DragonTalonCrown = 41,          // Корона из когтей дракона
        DragonEyeRing = 42,             // Кольцо глаз дракона
        DragonFlameTongue = 43,         // Пламенный язык дракона
        RobeOfSarIssa = 44,             // Халат Сар-Иссы
        StaffOfSarIssa = 45,            // Посох Сар-Иссы
        CrownOfSarIssa = 46,            // Корона Сар-Иссы
        RingOfSarIssa = 47,             // Кольцо Сар-Иссы
        DwarvenKingCuirass = 48,        // Кираса короля гномов
        DwarvenKingGreaves = 49,        // Поножи короля гномов
        DwarvenKingHelmet = 50,         // Шлем короля гномов
        DwarvenKingShield = 51,         // Щит короля гномов
        ScrollOfSpell = 52,             // Свиток с заклинанием
        NecromancerHelm = 55,           // Шлем некроманта
        ArmorOfValor = 56,              // Доспехи бесстрашия
        WindstriderBoots = 57,          // Сапоги странника
        Moonblade = 58,                 // Лунный клинок
        RingOfCelerity = 59,            // Кольцо стремительности
        ElementalWaistband = 60,        // Кольцо элементалей
        EmeraldSlippers = 61,           // Изумрудные туфли
        CloakOfSylanna = 62,            // Плащ силанны
        CursedWaistband = 63,           // Проклятое кольцо
        TunicOfFlesh = 64,              // Туника из плоти
        RingOfCaution = 65,             // Кольцо предостережения
        HelmOfChaos = 66,               // Шлем хаоса
        PendantOfConflux = 67,          // Кулон поглощения
        SandalsOfBlessed = 68,          // Сандалии святого
        SandroCloak = 69,               // Плащ Сандро
        NecromancerRing = 70,           // Кольцо грешников
        NecromancerAmulet = 71,         // Амулет некроманта
        OgreClub = 74,                  // Дубина людоеда
        OgreShield = 75,                // Щит людоеда
        TomeOfChaos = 76,               // Том магии Хаоса
        TomeOfLight = 77,               // Том магии Света
        TomeOfDark = 78,                // Том магии Тьмы
        TomeOfSummon = 79,              // Том магии Призыва
        BeginnerMagicStick = 80,        // Волшебная палочка новичка
        RunicAxe = 81,                  // Рунный боевой топор
        RunicHarness = 82,              // Рунная боевая упряжь
        SkullOfMarkal = 83,             // Шлем Маркела
        BearhideWraps = 84,             // Тайные защитные покровы
        DwarvenHammer = 85,             // Гномий кузнечный молот
        RuneOfFlame = 86,               // Руна пламени
        TarotDesk = 87,                 // Колода Таро
        CrownOfLeadership = 88,         // Корона лидерства
        MaskOfDoppelganger = 89,        // Маска справедливости
        EdgeOfBalance = 90,             // На грани равновесия
        RingOfMachines = 91,            // Кольцо родства с машинами
        HornOfPlenty = 92,              // Рог изобилия
        RingOfUnsummon = 93,            // Кольцо изгнания
        BookOfPower = 94,               // Том Силы
        TreebornQuiver = 95,            // Изумительный колчан
        RingOfSilence = 97              // Кольцо безмолвия
    }

    public enum ArtifactCategory
    {
        Minor = 0,                      //Минор
        Major = 1,                      //Мажор
        Relic = 2,                      //Реликт
        Grail = 3	
    }

    public enum ArtifactSlot
    {
        Inventory = 0,                  // только в сумке
        Primary = 1,                    // оружие
        Secondary = 2,                  // щит
        Head = 3,                       // голова
        Chest = 4,                      // грудь
        Neck = 5,                       // шея
        Finger = 6,                     // кольцо
        Feet = 7,                       // сапоги
        Shoulders = 8,                  // плечи
        MiscSlot = 9                    // карман
    }

    public enum MapObject
    {
        None = 0,
        EnchantedTreasure = 1,          // Сокровищница +1к голды
        MagicSpring = 2,                // Волшебный ручей
        Astrologer = 3,                 // Астролог
        WarMachineFactory = 4,          // Мастерская машин
        RefugeeCamp = 5,                // Рефьюга
        BlackMarket = 6,                // Рынок артов
        SpellShop = 7,                  // Библа заклов
        Stables = 8,                    // Конюшня
        LakeOfMermaids = 9,             // Озеро на пруху
        LakeOfScarlettSwan = 10,        // Озеро на мувы
        FountainOfYouth = 11,           // Фонтан удачи
        Tavern = 12,                    // Таверна
        Windmill = 13,                  // Мельница
        SchoolOfMagic = 14,             // Школа магии (+2 на выбор)
        WitchHut = 15,                  // Хижина ведьмы
        Arena = 16,                     // Арена
        MercenaryCamp = 17,             // +1 напа
        MarlettoTower = 18,             // +1 дефа
        GardenOfRevelation = 19,        // +1 знания
        StarAxis = 20,                  // +1 sp
        LibraryOfEnlightenment = 21,    // +2 +2 sp znanie
        WarAcademy = 22,                // 1 дефа/напа
        ElementalConflux = 23,          // Сопряжение стихий
        Oasis = 24,                     // Оазис
        Mystical_Garden = 25,           // Сад славного народца
        Rally_Flag = 26,                // Разорваный флаг
        FaerieRing = 27,                
        FountainOfFortune = 28,         // Фонтан удачи
        IdolOfFortune = 29,             
        Temple = 30,                    
        RandomSanctuary = 31,           
        ShamanOfNomads = 32,            
        TreeOfKnowledge = 33,           // Лвл-ап дерево
        ShrineOfMagic1 = 34,            // Святилище магии 1 уровня
        ShrineOfMagic2 = 35,            // Святилище магии 2 уровня
        ShrineOfMagic3 = 36,            // Святилище магии 3 уровня
        Crypt = 37,                     // Склеп
        GargoyleStoneVault = 38,        // Гаргулятник
        DwarvenTreasury = 39,           // Гномник
        DemonBank = 40,                 // Бесятник
        ElementalStockpile = 41,        // Элемник
        MonasteryBank = 42,             // Монастырь
        MagiVault = 43,                 // Магятник
        TreantThicket = 44,             // Энтятник
        WitchBank = 45,                 // Кровавый храм
        NecroEstate = 46,               // Некрятник
        OrcDeposit = 47,                // Орчатник
        DragonUtopia = 48,              // Утопия драконов
        RedwoodObservatory = 49,        // Обзорка
        MagicWell = 50,                 // Колодец магии
        LearningStone = 51,             // Шрайн 1к экспы
        EnlightenmentStone = 52,        // Шрайн 5к экспы
        WisdomStone = 53,               // Шрайн 10к экспы
        Wagon = 54,                     // Телега с ресурсами
        Skeleton = 55,                  // Скелет с артами
        TombOfTheWarrior = 56,          // Могила воина
        TradingPost = 57,               // Факория
        HillFort = 58,                  // Форт
        SpellMentor = 59,               // Ментор
        DenOfThieves = 60,              // Логово воров
        Wood = 61,                      // Кучка дерева
        Ore = 62,                       // Кучка руды
        Mercury = 63,                   // Кучка ртути
        Gems = 64,                      // Кучка самоцеветов
        Crystal = 65,                   // Кучка кристалов
        Sulfur = 66,                    // Кучка серы
        Chest = 67,                     // Сундук
        Gold = 68,                      // Кучка золота
        Campfire = 69                   // Костёр
    }
}