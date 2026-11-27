using System.IO;
using UnityEngine;

namespace DungeonMapComponent
{
    /// <summary>
    /// ダンジョンマップデータIOインターフェース
    /// </summary>
    public interface IDungeonMapDataIO
    {
        /// <summary>
        /// データ読込処理
        /// </summary>
        /// <returns>読み込んだデータを加工したDungeonMapJsonインスタンス。（ファイルがなかった場合nullを返す）</returns>
        public DungeonMapJson Load();

        /// <summary>
        /// データ保存処理
        /// </summary>
        /// <param name="json">保存したいダンジョンマップ情報Jsonエンティティ</param>
        public void Save(DungeonMapJson json);

        /// <summary>
        /// データファイル削除
        /// </summary>
        public void Delete();
    }


    /// <summary>
    /// ダンジョンマップデータIOクラス
    /// </summary>
    public class DungeonMapDataIO : IDungeonMapDataIO
    {
        /// <summary>
        /// セーブデータの保存パス
        /// </summary>
        private string folderPath;
        private string fileName;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="folderPath">セーブデータ保存先パス</param>
        /// <param name="fileName">セーブデータファイル名</param>
        public DungeonMapDataIO(string folderPath, string fileName)
        {
            this.folderPath = folderPath;
            this.fileName = fileName;
        }

        /// <summary>
        /// データ読込処理
        /// </summary>
        /// <returns>読み込んだデータを加工したDungeonMapJsonインスタンス。（ファイルがなかった場合nullを返す）</returns>
        public DungeonMapJson Load()
        {
            string saveFilePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(saveFilePath)) return null;
            var jsonText = File.ReadAllText(saveFilePath);

            var ret = JsonUtility.FromJson<DungeonMapJson>(jsonText);
            Debug.Log("マップデータファイルを読み込みました: " + saveFilePath);
            return ret;
        }

        /// <summary>
        /// データ保存処理
        /// </summary>
        /// <param name="json">保存したいダンジョンマップ情報Jsonエンティティ</param>
        public void Save(DungeonMapJson dungeonMapJson)
        {
            string saveFilePath = Path.Combine(folderPath, fileName);

            //  フォルダが存在しない場合は作成する
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Json形式にコンバートしてファイルに保存
            var jsonText = JsonUtility.ToJson(dungeonMapJson, true);
            File.WriteAllText(saveFilePath, jsonText);
            Debug.Log("マップデータファイルを保存しました: " + saveFilePath);
        }

        /// <summary>
        /// データファイル削除
        /// </summary>
        public void Delete()
        {
            string saveFilePath = Path.Combine(folderPath, fileName);

            //  フォルダが存在しない場合は削除することはできないので以降の処理をスキップする
            if (!Directory.Exists(folderPath))
            {
                Debug.LogWarning($"フォルダ[{folderPath}]はありませんでした。マップデータ削除処理は行われていません。");
                return;
            }

            if (!File.Exists(saveFilePath))
            {
                Debug.LogWarning($"ファイル[{saveFilePath}]はありませんでした。マップデータ削除処理は行われていません。");
                return;
            }

            File.Delete(saveFilePath);
            Debug.Log("マップデータファイルを削除しました: " + saveFilePath);
        }
    }
}
