using System.Collections.Generic;
using UnityEngine;

namespace AudioComponent
{
    /// <summary>
    /// WwiseのSoundBankを管理するクラス
    /// </summary>
    public class SoundBankContainer : MonoBehaviour
    {
        [SerializeField, Header("Wwise Sound Bankリスト")]
        private List<AK.Wwise.Bank> banks;

        [SerializeField, Header("シーン開始イベント")]
        private AK.Wwise.Event sceneStartEvent;

        private void Start()
        {
            foreach (var bank in banks)
            {
                Debug.Log($"Bank Loading: {bank.Name}");
                bank.Load();
                Debug.Log($"Bank Loaded: {bank.Name}");
            }

            if (sceneStartEvent.IsValid())
            {
                Debug.Log($"Scene Start Event: {sceneStartEvent.Name}");
                sceneStartEvent.Post(gameObject);
            }
        }

        private void OnDestroy()
        {
            foreach (var bank in banks)
            {
                Debug.Log($"Bank Unloading: {bank.Name}");
                bank.Unload();
                Debug.Log($"Bank Unloaded: {bank.Name}");
            }
        }
    }
}
