using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Data
{
    public string name;       // 曲名
    public float BPM;         // 曲のBPM (1分間の拍数)
    public Note[] notes;      // ノートのデータ配列
}

[Serializable]
public class Note
{
    public float time;        // ノートの出現時間（秒）
    public int midi;          // MIDIノート番号
}

public class NotesManager : MonoBehaviour
{
    public int noteNum;       // 読み込んだノートの数
    private string songName;  // 曲の名前

    public List<int> LaneNum = new List<int>();       // ノートのレーン番号のリスト
    public List<int> NoteType = new List<int>();      // ノートの種類のリスト
    public List<float> NotesTime = new List<float>(); // ノートが流れる時間のリスト
    public List<GameObject> NotesObj = new List<GameObject>(); // 生成されたノートオブジェクトのリスト

    [SerializeField] private float NotesSpeed; // ノートの移動速度
    [SerializeField] GameObject noteObj;       // ノートオブジェクトのプレハブ

    // ゲームオブジェクトが有効になった時に呼ばれる
    void OnEnable()
    {
        noteNum = 0;                  // ノート数を初期化
        songName = "guitartokodoku";      // 読み込む曲の名前を設定
        Load(songName);               // 曲データのロード
    }

    // 曲データをロードする関数
    private void Load(string SongName)
    {
        // リソースからJSON形式の曲データを読み込み、オブジェクトに変換
        var textAsset = Resources.Load<TextAsset>(SongName);
        if (textAsset == null)
        {
            Debug.LogError($"Notes JSON not found at Resources/{SongName}");
            return;
        }
        string inputString = textAsset.text;
        Data inputJson = JsonUtility.FromJson<Data>(inputString); // JSONデータをDataクラスに変換

        noteNum = inputJson.notes.Length; // 読み込んだノート数を設定

        // 読み込んだノートごとにループ
        for (int i = 0; i < inputJson.notes.Length; i++)
        {
            // ノート出現時間を取得し、117 BPMに基づいて調整
            float originalTime = inputJson.notes[i].time;
            float adjustedTime = originalTime * (inputJson.BPM / 117f); // 元のBPMから117 BPMに調整

            // MIDIノート番号をレーン番号に変換
            int laneNum = ConvertMidiToLane(inputJson.notes[i].midi);
            
            NotesTime.Add(adjustedTime);               // 調整した時間をリストに追加
            LaneNum.Add(laneNum);                      // 変換したレーン番号をリストに追加
            NoteType.Add(0);                           // ノートの種類をリストに追加（仮）

            // ノートのZ座標を計算して配置（判定線に向かって移動するように調整）
            float z = NotesTime[NotesTime.Count - 1] * NotesSpeed;
            // Y座標をレーン位置に配置、X座標は判定線位置に固定（垂直配置）
            float yPosition = GetLaneYPosition(laneNum);
            var newNoteObj = Instantiate(noteObj, new Vector3(-2f, yPosition, z), Quaternion.identity);
            // ノートの初期回転を設定（Y軸90度、Z軸180度）
            newNoteObj.transform.Rotate(90, 90, 180, Space.Self);
            NotesObj.Add(newNoteObj);
        }
    }

    // MIDIノート番号をレーン番号に変換する関数
    private int ConvertMidiToLane(int midiNote)
    {
        // MIDIノート番号を4つのレーン（0-3）にマッピング
        // MIDI 73や74などの高音域も含めて適切に分散
        if (midiNote <= 50) return 0;      // 低音域（～50）
        else if (midiNote <= 60) return 1; // 中低音域（51-60）
        else if (midiNote <= 70) return 2; // 中高音域（61-70）
        else return 3;                     // 高音域（71～）MIDI 73, 74などを含む
    }

    // レーン番号からY座標を取得する関数（垂直配置）
    private float GetLaneYPosition(int laneNum)
    {
        switch (laneNum)
        {
            case 0: return 3.53f;  // 上端レーン
            case 1: return 2.43f;  // 上から2番目
            case 2: return 1.34f;  // 上から3番目
            case 3: return 0.25f;  // 下端レーン
            default: return 0.13f; // 判定線のY座標
        }
    }
}