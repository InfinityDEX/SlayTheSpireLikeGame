using CardEffect;
using System.IO;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using CardsComponent;
using CreaturesComponent;
using DungeonMapComponent;
using SaveDataComponent;
using AudioComponent;

namespace DIScope
{
    public class RootScope : LifetimeScope
    {
        [field: SerializeField, Header("セーブデータホルダー(prefab)")]
        private SaveDataHolder saveDataHolder;

        [field: SerializeField, Header("仮のマップデータ(prefab)")]
        private TemporaryMapData temporaryMapData;

        [field: SerializeField, Header("カードビュワー(prefab)")]
        private CardViewer cardViewer;

        [field: SerializeField, Header("エネミー組み合わせデータマネージャ(prefab)")]
        private EnemyCombinationsDataManager enemyCombinationsDataManager;

        [field: SerializeField, Header("オーディオコントローラー(prefab)")]
        private AudioController audioController;

        protected override void Configure(IContainerBuilder builder)
        {
            string folderPath = Path.Combine(Application.persistentDataPath, "SaveData");
            builder.RegisterInstance<SaveDataIO>(new (folderPath, "SaveData.json")).As<ISaveDataIO>();
            builder.RegisterInstance<DeckDataIO>(new(folderPath, "DeckData.json")).As<IDeckDataIO>();
            builder.RegisterInstance<DungeonMapDataIO>(new(folderPath, "CurrentDungeonData.json")).As<IDungeonMapDataIO>();
            builder.RegisterComponentInNewPrefab(saveDataHolder, Lifetime.Singleton)
               .DontDestroyOnLoad();
            builder.RegisterComponentInNewPrefab(temporaryMapData, Lifetime.Singleton)
               .DontDestroyOnLoad();
            builder.RegisterComponentInNewPrefab(cardViewer, Lifetime.Singleton)
                .DontDestroyOnLoad();
            builder.RegisterBuildCallback(container =>
            {
                var saveDataHolderInstance = container.Resolve<CardViewer>();
                saveDataHolderInstance.gameObject.SetActive(false);
            });
            builder.RegisterComponentInNewPrefab(enemyCombinationsDataManager, Lifetime.Singleton)
                .DontDestroyOnLoad();
            builder.RegisterComponentInNewPrefab(audioController, Lifetime.Singleton)
                .DontDestroyOnLoad();
        }
    }
}
