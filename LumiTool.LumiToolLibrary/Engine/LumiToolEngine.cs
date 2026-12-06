using AssetsTools.NET;
using AssetsTools.NET.Extra;
using LumiTool.Data;
using LumiTool.Data.Wwise;
using SmartPoint.AssetAssistant;
using System.Text.Json.Nodes;

namespace LumiTool.Engine
{
    public class LumiToolEngine
    {
        private BundleEngine bundleEngine;
        private ManifestEngine manifestEngine;
        private FileSystemEngine fileSystemEngine;
        private WwiseEngine wwiseEngine;
        private ConfigEngine configEngine;
        private LoggerEngine loggerEngine;
        private ReLumiSaveEngine reLumiSaveEngine;
        private WonderCardEngine wonderCardEngine;

        public LumiToolEngine()
        {
            bundleEngine = new BundleEngine(this);
            manifestEngine = new ManifestEngine(this);
            fileSystemEngine = new FileSystemEngine(this);
            wwiseEngine = new WwiseEngine(this);
            configEngine = new ConfigEngine(this);
            loggerEngine = new LoggerEngine(this);
            reLumiSaveEngine = new ReLumiSaveEngine(this);
            wonderCardEngine = new WonderCardEngine(this);
        }

        public void UnloadBundles()
        {
            bundleEngine.UnloadBundles();
        }

        public BundleFileInstance LoadBundle(string path, BundleEngine.ManagerID managerID)
        {
            return bundleEngine.LoadBundleFile(path, managerID);
        }

        public AssetsFileInstance LoadAssetsFileFromBundle(BundleFileInstance bundle, BundleEngine.ManagerID managerID)
        {
            return bundleEngine.LoadAssetsFileFromBundle(bundle, managerID);
        }

        public void SetPlatformOfBundle(BundleFileInstance bundle, AssetsFileInstance assetsFile, Platform platform)
        {
            bundleEngine.SetPlatformOfBundle(bundle, assetsFile, platform);
        }

        public void SaveBundleToFile(BundleFileInstance bundle, string path)
        {
            bundleEngine.SaveBundleToFile(bundle, path);
        }

        public ClassDatabaseFile LoadClassPackage(AssetsFileInstance assetsFile, BundleEngine.ManagerID managerID)
        {
            return bundleEngine.LoadClassPackage(assetsFile, managerID);
        }

        public bool AddMonoScript(BundleFileInstance bundle, AssetsFileInstance assetsFile, string assembly, string namezpace, string klass, BundleEngine.ManagerID managerID)
        {
            return bundleEngine.AddMonoScript(bundle, assetsFile, assembly, namezpace, klass, managerID);
        }

        public void CopyDependencies(AssetsFileInstance to, AssetsFileInstance from)
        {
            bundleEngine.CopyDependencies(to, from);
        }

        public void AddDependency(AssetsFileInstance assetsFile, string path)
        {
            bundleEngine.AddDependency(assetsFile, path);
        }

        public void CopyMaterial(AssetFileInfo toMat, AssetTypeValueField fromMatBase)
        {
            bundleEngine.CopyMaterial(toMat, fromMatBase);
        }

        public AssetBundleDownloadManifest LoadManifest(string path)
        {
            return manifestEngine.LoadManifest(path);
        }

        public void SaveManifest(AssetBundleDownloadManifest manifest, string path)
        {
            manifestEngine.SaveManifest(manifest, path);
        }

        public void ReplaceAllRecordsOfManifest(AssetBundleDownloadManifest manifest, AssetBundleRecord[] newRecords)
        {
            manifestEngine.ReplaceAllRecordsOfManifest(manifest, newRecords);
        }

        public void RefreshManifest(AssetBundleDownloadManifest manifest, string romfsPath, string romfsVPath)
        {
            manifestEngine.RefreshManifest(manifest, romfsPath, romfsVPath);
        }

        public List<AssetBundleRecord> FindUnusedRecords(AssetBundleDownloadManifest manifest, string romfsPath, string romfsVPath)
        {
            return manifestEngine.FindUnusedRecords(manifest, romfsPath, romfsVPath);
        }

        public List<string> GenerateLogOfUnusedRecords(AssetBundleDownloadManifest manifest, string romfsPath, string romfsVPath)
        {
            return manifestEngine.GenerateLogOfUnusedRecords(manifest, romfsPath, romfsVPath);
        }

        public string? FindAssetAssistantPath(string path)
        {
            return fileSystemEngine.FindAssetAssistantPath(path);
        }

        public bool ChangeShadersBundlePathIDs(BundleFileInstance toBundle, AssetsFileInstance toAssetsFile, BundleFileInstance fromBundle, AssetsFileInstance fromAssetsFile)
        {
            return bundleEngine.ChangeShadersBundlePathIDs(toBundle, toAssetsFile, fromBundle, fromAssetsFile);
        }

        public long? GetFileSizeAtPath(string path)
        {
            return fileSystemEngine.GetFileSizeAtPath(path);
        }

        public bool DoesFileExist(string path)
        {
            return fileSystemEngine.DoesFileExist(path);
        }

        public void RenameBundle(BundleFileInstance bundle, AssetsFileInstance assetsFile, string newName, string newCAB)
        {
            bundleEngine.RenameBundle(bundle, assetsFile, newName, newCAB);
        }

        public WwiseData LoadBank(string path)
        {
            return wwiseEngine.LoadBank(path);
        }

        public void SaveBank(WwiseData wd, string path)
        {
            wwiseEngine.SaveBank(wd, path);
        }

        public bool MakeNewBDSPWwiseEvent(WwiseData wd, BDSPWwiseEventType eventType, string newEventName, WwiseLoopPointData loopData, WwiseLoopPointData dsLoopData)
        {
            return wwiseEngine.MakeNewBDSPWwiseEvent(wd, eventType, newEventName, loopData, dsLoopData);
        }

        public List<Event> GetEventsOfBank(WwiseData wd)
        {
            return wwiseEngine.GetEventsOfBank(wd);
        }

        public List<Data.Wwise.Action> GetActionsOfEvent(WwiseData wd, Event ev)
        {
            return wwiseEngine.GetActionsOfEvent(wd, ev);
        }

        public void AddActionToEvent(WwiseData wd, Event ev, Data.Wwise.Action action)
        {
            wwiseEngine.AddActionToEvent(wd, ev, action);
        }

        public void RemoveActionOfEvent(WwiseData wd, Event ev, Data.Wwise.Action action)
        {
            wwiseEngine.RemoveActionOfEvent(wd, ev, action);
        }

        public List<MusicSwitchCntr> GetMusicSwitchCntrsOfBank(WwiseData wd)
        {
            return wwiseEngine.GetMusicSwitchCntrsOfBank(wd);
        }

        public uint FNV132Hash(string data)
        {
            return wwiseEngine.FNV132Hash(data);
        }

        public bool UserConfigExists()
        {
            return configEngine.UserConfigExists();
        }

        public void SetFirstBootConfig()
        {
            configEngine.SetFirstBootConfig();
        }

        public void ReloadDependencyConfig()
        {
            configEngine.ReloadDependencyConfig();
        }

        public bool TryReloadDependencyConfig()
        {
            return configEngine.TryReloadDependencyConfig();
        }

        public DependencyConfig GetDependencyConfig()
        {
            return configEngine.GetDependencyConfig();
        }

        public string GetDependencyConfigPath()
        {
            return configEngine.GetDependencyConfigPath();
        }

        public bool SetDependencyConfigPath(string newPath)
        {
            return configEngine.SetDependencyConfigPath(newPath);
        }

        public bool IsDependencyConfigLoaded()
        {
            return configEngine.IsDependencyConfigLoaded();
        }

        public bool IsDependencyConfigEmpty()
        {
            return configEngine.IsDependencyConfigEmpty();
        }

        public List<AssetBundleCompressionType> GetAllAssetBundleCompressionTypes()
        {
            return configEngine.GetAllAssetBundleCompressionTypes();
        }

        public AssetBundleCompressionType GetAssetBundleCompressionType()
        {
            return configEngine.GetAssetBundleCompressionType();
        }

        public void SetAssetBundleCompressionType(AssetBundleCompressionType value)
        {
            configEngine.SetAssetBundleCompressionType(value);
        }

        public void ReassignExternalDependencyReferences(BundleFileInstance bundle, AssetsFileInstance assetsFile, bool massMode, List<string> selectedCabs)
        {
            bundleEngine.ReassignExternalDependencyReferences(bundle, assetsFile, massMode, selectedCabs);
        }

        public void ReassignExternalDependencyReferences(BundleFileInstance bundle, AssetsFileInstance assetsFile, bool massMode, Dictionary<(string, long), DependencyAsset> foundReferences, List<string> selectedCabs)
        {
            bundleEngine.ReassignExternalDependencyReferences(bundle, assetsFile, massMode, foundReferences, selectedCabs);
        }

        public List<string> GetCABNamesInBundleDependencies(AssetsFileInstance assetsFile)
        {
            return bundleEngine.GetCABNamesInBundleDependencies(assetsFile);
        }

        public void AddOnAssetSelectCallback(BundleEngine.FindDependencyAssetDelegate callback)
        {
            bundleEngine.AddOnAssetSelectCallback(callback);
        }

        public void RemoveOnAssetSelectCallback(BundleEngine.FindDependencyAssetDelegate callback)
        {
            bundleEngine.RemoveOnAssetSelectCallback(callback);
        }

        public void AddOnLogCallback(LoggerEngine.LogDelegate callback)
        {
            loggerEngine.AddOnLogCallback(callback);
        }

        public void RemoveOnLogCallback(LoggerEngine.LogDelegate callback)
        {
            loggerEngine.RemoveOnLogCallback(callback);
        }

        public void Log(string message, LogLevel level)
        {
            loggerEngine.Log(message, level);
        }

        public void WriteLinesToFile(string path, List<string> lines)
        {
            fileSystemEngine.WriteLinesToFile(path, lines);
        }

        public void WriteTextToFile(string path, string text)
        {
            fileSystemEngine.WriteTextToFile(path, text);
        }

        public JsonNode LoadJsonReLumiSaveFile(string path)
        {
            return reLumiSaveEngine.LoadJsonReLumiSaveFile(path);
        }

        public void MigrateReLumiSaveFile(JsonNode saveFile, ReLumiSaveVersion version)
        {
            reLumiSaveEngine.MigrateReLumiSaveFile(saveFile, version);
        }

        public void SaveReLumiSaveToFile(string path, JsonNode saveFile)
        {
            reLumiSaveEngine.SaveReLumiSaveToFile(path, saveFile);
        }

        public WonderCard.ConvertionResult CreateWonderCardFromFile(string path, out WonderCard wonderCard)
        {
            return wonderCardEngine.CreateWonderCardFromFile(path, out wonderCard);
        }

        public WonderCard.ConvertionResult CreateWonderCardFromBytes(byte[] dataBytes, out WonderCard wonderCard)
        {
            return wonderCardEngine.CreateWonderCardFromBytes(dataBytes, out wonderCard);
        }

        public void SaveWonderCardToFile(WonderCard card, string path)
        {
            wonderCardEngine.SaveWonderCardToFile(card, path);
        }

        public ushort CalcWonderCardCrc(WonderCard card)
        {
            return wonderCardEngine.CalcCrc(card);
        }
    }
}
