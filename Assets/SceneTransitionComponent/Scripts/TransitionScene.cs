using CommonComponent;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SceneTransitionComponent
{
    /// <summary>
    /// シーン移動クラス
    ///
    /// UnityのUI（Button）で画面遷移したい場合にGameObjectに本コンポーネントを
    /// アタッチしてシーン移動のメソッドを呼び出す。
    /// </summary>
    public class TransitionScene : MonoBehaviour
    {
        /// <summary>
        /// タイトルシーンに移動
        /// </summary>
        public void GoToTitleScene()
        {
            SceneManager.LoadScene(SceneNames.Title, LoadSceneMode.Single);
        }

        /// <summary>
        /// マップシーンに移動
        /// </summary>
        public void GoToMapScene()
        {
            SceneManager.LoadScene(SceneNames.Map, LoadSceneMode.Single);
        }
    }
}
