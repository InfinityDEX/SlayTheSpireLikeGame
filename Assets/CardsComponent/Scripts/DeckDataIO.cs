using System.IO;
using UnityEngine;
using static CardsComponent.DeckInfomation;

namespace CardsComponent
{
    /// <summary>
    /// デッキデータIOインターフェース
    /// </summary>
    public interface IDeckDataIO
    {
        /// <summary>
        /// Jsonファイルからデッキデータ読み取る
        /// </summary>
        /// <returns>Jsonファイルから読み取ったデッキデータ</returns>
        public DeckDataJson LoadDeckDataFromJsonFile();

        /// <summary>
        /// デッキデータをJsonファイルに保存する
        /// </summary>
        /// <param name="deckDataJson">保存したいデッキデータ</param>
        public void SaveDeckDataToJsonFile(DeckDataJson deckDataJson);

        /// <summary>
        /// デッキデータJsonファイルを削除する
        /// </summary>
        public void DeleteDeckDataJsonFile();
    }

    /// <summary>
    /// デッキデータIOクラス
    /// </summary>
    public class DeckDataIO : IDeckDataIO
    {
        /// <summary>
        /// デフォルトデッキのファイルパス(Resourcesフォルダ内)
        /// </summary>
        private const string DefaultDeckDataPath = "MetaData/DefaultDeckData.json";

        /// <summary>
        /// デッキデータを保存するJsonファイルの保存フォルダパス
        /// </summary>
        private string folderPath;

        /// <summary>
        /// デッキデータJsonファイル名
        /// </summary>
        private string fileName;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="folderPath">デッキデータファイル保存パス</param>
        /// <param name="fileName">デッキデータファイル名</param>
        public DeckDataIO(string folderPath, string fileName)
        {
            this.folderPath = folderPath;
            this.fileName = fileName;
        }

        /// <summary>
        /// Jsonファイルからデッキデータ読み取る
        /// </summary>
        /// <returns>Jsonファイルから読み取ったデッキデータ</returns>
        public DeckDataJson LoadDeckDataFromJsonFile()
        {
            string filePath = Path.Combine(folderPath, fileName);

            //  フォルダが存在しない場合は作成する
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // ファイルがない場合はデフォルトデッキデータをコピーして新規作成する。
            if (!File.Exists(filePath))
            {
                Debug.Log($"{filePath}が見つかりません。Resourcesフォルダ内の{DefaultDeckDataPath}を複製して新規作成します: ");

                // デフォルトデッキデータのパス
                TextAsset defaultDeckTextAsset = Resources.Load<TextAsset>(DefaultDeckDataPath.Replace(".json", ""));
                if (defaultDeckTextAsset != null)
                {
                    // DefaultDeckData.jsonの内容をDeckData.jsonに新規作成
                    File.WriteAllText(filePath, defaultDeckTextAsset.text);
                    Debug.Log("DefaultDeckData.jsonをDeckData.jsonとしてコピーしました。");
                }
                else
                {
                    throw new FileNotFoundException("DefaultDeckData.jsonがビルドデータ内にありません。");
                }
            }

            string json = System.IO.File.ReadAllText(filePath);

            var ret = JsonUtility.FromJson<DeckDataJson>(json);
            Debug.Log("デッキデータファイルを読み込みました: " + filePath);
            return ret;
        }

        /// <summary>
        /// デッキデータをJsonファイルに保存する
        /// </summary>
        /// <param name="deckDataJson">保存したいデッキデータ</param>
        public void SaveDeckDataToJsonFile(DeckDataJson deckDataJson)
        {
            // デッキデータの書き込み
            string json = JsonUtility.ToJson(deckDataJson, true);
            string filePath = Path.Combine(folderPath, fileName);

            //  フォルダが存在しない場合は作成する
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // ファイルに書き込む
            File.WriteAllText(filePath, json);
            Debug.Log("デッキデータファイルを保存しました: " + filePath);
        }

        /// <summary>
        /// デッキデータJsonファイルを削除する
        /// </summary>
        public void DeleteDeckDataJsonFile()
        {
            string filePath = Path.Combine(folderPath, fileName);

            //  フォルダが存在しない場合は削除することはできないので以降の処理をスキップする
            if (!Directory.Exists(folderPath))
            {
                Debug.LogWarning($"フォルダ[{folderPath}]はありませんでした。デッキデータ削除処理は行われていません。");
                return;
            }

            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"ファイル[{filePath}]はありませんでした。デッキデータ削除処理は行われていません。");
                return;
            }

            File.Delete(filePath);
            Debug.Log("デッキデータファイルを削除しました: " + filePath);
        }
    }
}
