using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace CreaturesComponent
{
    /// <summary>
    /// アイコンバッチ管理クラス
    /// 
    /// アイコンの画像をIDで紐付け管理し、
    /// IDを渡すことでアイコンバッチを生成する
    /// </summary>
    public class IconBatchManager : MonoBehaviour
    {
        [field:SerializeField, Header("行動アイコンバッチを配置するオブジェクト")]
        private GameObject actionBatchGroup;

        [field:SerializeField, Header("効果アイコンバッチを配置するオブジェクト")]
        private GameObject effectBatchGroup;

        [field:SerializeField, Header("アイコンバッチのプレハブ")]
        private IconBatch batchPrefab;

        [System.Serializable]
        public struct IconEntry
        {
            public int iconId;
            public Sprite iconSprite;
        }

        [field:SerializeField, Header("アイコンリスト")]
        public List<IconEntry> iconList = new List<IconEntry>();

        /// <summary>
        /// 行動アイコンバッチ
        /// </summary>
        private List<IconBatch> actionBatches;

        /// <summary>
        /// 効果アイコンバッチ
        /// </summary>
        private List<IconBatch> effectBatches;

        public void Awake()
        {
            actionBatches = new List<IconBatch>();
            effectBatches = new List<IconBatch>();
        }


        /// <summary>
        /// 新しい行動バッチを追加。
        /// </summary>
        /// <param name="iconSprite">バッチ画像</param>
        /// <returns>生成した行動バッチオブジェクト本体</returns>
        public IconBatch GenerateActionBatch(Sprite iconSprite)
        {
            var batch = GenerateBatch(iconSprite, actionBatchGroup.transform);
            actionBatches.Add(batch);
            return batch;
        }

        /// <summary>
        /// 新しいエフェクトバッチを追加。
        /// </summary>
        /// <param name="batchId">バッチ画像のID</param>
        /// <returns>生成したエフェクトバッチオブジェクト本体</returns>
        public IconBatch GenerateEffectBatch(int iconId)
        {
            var batch = GenerateBatch(iconId, effectBatchGroup.transform);
            effectBatches.Add(batch);
            return batch;
        }

        /// <summary>
        /// 新しいバッチを追加
        /// </summary>
        /// <param name="iconId">バッチ画像のID</param>
        /// <param name="parent">生成したバッチの親オブジェクト</param>
        /// <returns>生成したバッチ本体</returns>
        private IconBatch GenerateBatch(int iconId, Transform parent)
        {
            // iconIdに該当するSpriteを探す
            Sprite iconSprite = null;
            foreach (var entry in iconList)
            {
                if (entry.iconId == iconId)
                {
                    iconSprite = entry.iconSprite;
                    break;
                }
            }

            // 該当するIDが見つからなかったら
            if(iconSprite == null)
            {
                Debug.LogWarning($"ID[{iconId}]のバッチ画像は登録されていません。");
                // 何も生成せずに終了
                return null;
            }

            return GenerateBatch(iconSprite, parent);
        }

        /// <summary>
        /// 新しいバッチを追加
        /// </summary>
        /// <param name="iconSprite">バッチ画像</param>
        /// <param name="parent">生成したバッチの親オブジェクト</param>
        /// <returns>生成したバッチ本体</returns>
        private IconBatch GenerateBatch(Sprite iconSprite, Transform parent)
        {
            // バッチ画像が設定されていなかったら
            if (iconSprite == null)
            {
                Debug.LogWarning($"[{name}]のバッチ画像が設定されていません。");
                // 何も生成せずに終了
                return null;
            }

            IconBatch effectBatch = Instantiate(batchPrefab, parent);
            // Spriteを渡してセット
            effectBatch.SetIconSprite(iconSprite);
            return effectBatch;
        }

        /// <summary>
        /// 行動バッチを全て削除
        /// </summary>
        public void ResetActionBatches()
        {
            ResetBatches(actionBatches);
        }

        /// <summary>
        /// 効果バッチを全て削除
        /// </summary>
        public void ResetEffectBatches()
        {
            ResetBatches(effectBatches);
        }

        /// <summary>
        /// 渡したリストにある全てのバッチを削除
        /// </summary>
        /// <param name="batches">アイコンバッチ</param>
        private void ResetBatches(List<IconBatch> batches)
        {
            batches.ForEach(e => {
                if(e != null)
                    Destroy(e.gameObject);
            });
        }
    }

    /// 以下エディタ拡張
#if UNITY_EDITOR


    /// <summary>
    /// IconBatchManagerエディタ拡張クラス
    /// </summary>
    [CustomEditor(typeof(IconBatchManager))]
    public class EffectBatchManagerEditor : Editor
    {
        private SerializedProperty iconListProp;

        // --- ユーティリティメソッド ---
        // iconList以外のSerializeField/publicなフィールドをデフォルトレンダリングで描画
        void DrawDefaultInspectorExceptIconList()
        {
            // すべてのフィールドを取得
            var obj = serializedObject.targetObject;
            var type = obj.GetType();

            SerializedProperty iterator = serializedObject.GetIterator();
            bool enterChildren = true;
            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;

                // "iconList"はカスタム表示のためスキップ
                if (iterator.propertyPath == "iconList")
                    continue;

                // "m_Script"は常に最上部・自動で描画されるので必要なければ除外（Unity既定）
                if (iterator.propertyPath == "m_Script")
                    continue;

                EditorGUILayout.PropertyField(iterator, true);
            }
        }

        private void OnEnable()
        {
            iconListProp = serializedObject.FindProperty("iconList");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // すべての[SerializeField]やpublic変数をInspector上部にデフォルトレンダリングで表示
            DrawDefaultInspectorExceptIconList();


            EditorGUILayout.LabelField("アイコンリスト", EditorStyles.boldLabel);

            // ヘッダー
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("ID", GUILayout.Width(40));
            GUILayout.Label("Icon Image", GUILayout.ExpandWidth(true));
            GUILayout.Label("", GUILayout.Width(25)); // for 上に追加
            GUILayout.Label("", GUILayout.Width(25)); // for 下に追加
            GUILayout.Label("", GUILayout.Width(25)); // for 削除
            EditorGUILayout.EndHorizontal();

            int insertIndexAbove = -1;
            int insertIndexBelow = -1;
            int deleteIndex = -1;

            for (int i = 0; i < iconListProp.arraySize; i++)
            {
                SerializedProperty iconEntryProp = iconListProp.GetArrayElementAtIndex(i);
                SerializedProperty iconIdProp = iconEntryProp.FindPropertyRelative("iconId");
                SerializedProperty iconSpriteProp = iconEntryProp.FindPropertyRelative("iconSprite");

                EditorGUILayout.BeginHorizontal();

                // IDをラベルで表示(変更不可)
                EditorGUILayout.LabelField(iconIdProp.intValue.ToString(), GUILayout.Width(40));

                iconSpriteProp.objectReferenceValue = EditorGUILayout.ObjectField(
                    iconSpriteProp.objectReferenceValue,
                    typeof(Sprite),
                    true,
                    GUILayout.ExpandWidth(true)
                );

                // 上に追加ボタン
                if (GUILayout.Button("上に追加", GUILayout.Width(60)))
                {
                    insertIndexAbove = i;
                }
                // 下に追加ボタン
                if (GUILayout.Button("下に追加", GUILayout.Width(60)))
                {
                    insertIndexBelow = i;
                }
                // 削除ボタン
                if (GUILayout.Button("削除", GUILayout.Width(40)))
                {
                    deleteIndex = i;
                }
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("新規アイコン追加"))
            {
                insertIndexBelow = iconListProp.arraySize - 1;
            }

            // 行削除処理
            if (deleteIndex != -1)
            {
                iconListProp.DeleteArrayElementAtIndex(deleteIndex);
                // IDを振り直し
                for (int j = 0; j < iconListProp.arraySize; j++)
                {
                    SerializedProperty cardWithID = iconListProp.GetArrayElementAtIndex(j);
                    cardWithID.FindPropertyRelative("iconId").intValue = j;
                }
            }

            // 上に挿入処理
            if (insertIndexAbove != -1)
            {
                iconListProp.InsertArrayElementAtIndex(insertIndexAbove);
                SerializedProperty newElement = iconListProp.GetArrayElementAtIndex(insertIndexAbove);
                newElement.FindPropertyRelative("iconSprite").objectReferenceValue = null;

                // IDをすべて振り直し (0, 1, 2,...)
                for (int j = 0; j < iconListProp.arraySize; j++)
                {
                    SerializedProperty cardWithID = iconListProp.GetArrayElementAtIndex(j);
                    cardWithID.FindPropertyRelative("iconId").intValue = j;
                }
            }

            // 下に挿入処理
            if (insertIndexBelow != -1)
            {
                iconListProp.InsertArrayElementAtIndex(insertIndexBelow + 1);
                SerializedProperty newElement = iconListProp.GetArrayElementAtIndex(insertIndexBelow + 1);
                newElement.FindPropertyRelative("iconSprite").objectReferenceValue = null;

                // IDをすべて振り直し (0, 1, 2,...)
                for (int j = 0; j < iconListProp.arraySize; j++)
                {
                    SerializedProperty cardWithID = iconListProp.GetArrayElementAtIndex(j);
                    cardWithID.FindPropertyRelative("iconId").intValue = j;
                }
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
#endif
}
