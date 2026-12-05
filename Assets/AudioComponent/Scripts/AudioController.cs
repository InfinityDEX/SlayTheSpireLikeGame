using UnityEngine;

namespace AudioComponent
{
    /// <summary>
    /// オーディオコントローラークラス
    ///
    /// 音系の操作を管理する。
    /// </summary>
    public class AudioController : MonoBehaviour
    {
        /// <summary>
        /// WwiseのEventをトリガー(発火)させる
        /// </summary>
        /// <param name="e">Wwiseイベント</param>
        /// <returns>イベントが発火出来ればtrue</returns>
        public bool FireWwiseEvent(AK.Wwise.Event e)
        {
            var result = e.Post(gameObject);
            bool ret = result != AkUnitySoundEngine.AK_INVALID_PLAYING_ID;

            Debug.Assert(ret, $"Wwiseイベントの発火に失敗しました: {e.Name}");

            // Postは該当するイベント名のイベントが登録されている場合、そのイベントを発火させた上でイベントのIDを返すが、
            // 登録されていない場合はAK_INVALID_PLAYING_IDが返るので、それをもとに発火できたかどうかを判定する。
            return ret;
        }

        /// <summary>
        /// WwiseのEventをトリガー(発火)させる
        /// </summary>
        /// <param name="eventName">Wwiseイベント名</param>
        /// <returns>イベントが発火出来ればtrue</returns>
        public bool FireWwiseEvent(string eventName)
        {
            var result = AkUnitySoundEngine.PostEvent(eventName, gameObject);
            bool ret = result != AkUnitySoundEngine.AK_INVALID_PLAYING_ID;

            Debug.Assert(ret, $"Wwiseイベントの発火に失敗しました: {eventName}");

            // PostEventは該当するイベント名のイベントが登録されている場合、そのイベントを発火させた上でイベントのIDを返すが、
            // 登録されていない場合はAK_INVALID_PLAYING_IDが返るので、それをもとに発火できたかどうかを判定する。
            return ret;
        }
    }
}
