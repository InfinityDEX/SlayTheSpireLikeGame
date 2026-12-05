using UnityEngine;
using VContainer;

namespace AudioComponent
{
    public class SoundTrigger : MonoBehaviour
    {
        [SerializeField, Header("再生したいWwiseイベント")]
        private AK.Wwise.Event wwiseEvent;

        [Inject]
        private AudioController audioController;

        public void Play()
        {
            audioController.FireWwiseEvent(wwiseEvent);
        }
    }
}
