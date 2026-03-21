using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

// 譜面データに基づいてレーンのライトを自動制御するクラス
public class LightSequencer : MonoBehaviour
{
    private NotesManager notesManager;
    private List<LaneLight> laneLights = new List<LaneLight>();
    private int currentNoteIndex = 0;
    
    // ノートが判定ラインに到達した瞬間に光らせるためのオフセット時間
    // ライトが早すぎたり遅すぎたり感じる場合はこの値を調整してください
    [SerializeField] private float timeOffset = 0.0f; 

    [Header("Spotlights")]
    [Tooltip("Lane 0 (D Key) Triggers")]
    [SerializeField] private List<SpotlightControl> leftSpotlights;
    [Tooltip("Lane 1 & 2 (F, J Keys) Triggers")]
    [SerializeField] private List<SpotlightControl> centerSpotlights;
    [Tooltip("Lane 3 (K Key) Triggers")]
    [SerializeField] private List<SpotlightControl> rightSpotlights;

    void Start()
    {
        // シーン内のNotesManagerを探して取得
        notesManager = FindObjectOfType<NotesManager>();
        if (notesManager == null)
        {
            Debug.LogError("LightSequencer: NotesManagerがシーンに見つかりません！");
            return;
        }

        // シーン内の全てのLaneLightオブジェクトを探して取得
        // LaneLight.num がレーン番号（1-4）に対応していると仮定しています
        // NotesManagerは0-3を使用しているため、マッピングが必要です
        // LaneLight 1: Lane 0 (Dキー)
        // LaneLight 2: Lane 1 (Fキー)
        // LaneLight 3: Lane 2 (Jキー)
        // LaneLight 4: Lane 3 (Kキー)
        
        LaneLight[] lights = FindObjectsOfType<LaneLight>();
        
        // リストに追加
        foreach(var light in lights)
        {
            laneLights.Add(light);
        }
    }

    void Update()
    {
        // NotesManagerがない、またはゲームが開始していない場合は何もしない
        if (notesManager == null || !GManager.instance.Start) return;

        // 現在の経過時間を計算（ゲーム開始時間からの経過時間 + オフセット）
        float currentTime = Time.time - GManager.instance.StartTime + timeOffset;

        // ライトを点灯させるべきノートがあるかチェック
        // 同じフレーム内に複数のノートが来る可能性があるため、whileループを使用
        while (currentNoteIndex < notesManager.NotesTime.Count)
        {
            float noteTime = notesManager.NotesTime[currentNoteIndex];
            int laneIndex = notesManager.LaneNum[currentNoteIndex];

            // ノートの時間が経過した（または現在時刻になった）場合、ライトを点灯
            if (currentTime >= noteTime)
            {
                TriggerLight(laneIndex); // ライト点灯処理を実行
                currentNoteIndex++;      // 次のノートへ進む
            }
            else
            {
                // 次のノートはまだ先の時間なので、チェックを終了
                break;
            }
        }
    }

    // 指定されたレーンのライトを点灯させる関数
    // NotesManagerで計算された adjustedTime (BPM/117f で補正された時間) に基づいて呼び出される
    void TriggerLight(int laneIndex)
    {
        // レーンインデックス（0-3）をLaneLight.num（1-4）に変換
        // NotesManager: 0=Lane1, 1=Lane2, 2=Lane3, 3=Lane4
        int targetNum = laneIndex + 1;

        // 該当する番号のライトを探して点灯処理を呼び出す
        // LaneLight.colorChange() は Cylinder表示をONにし、Alpha値を設定する
        foreach (var light in laneLights)
        {
            if (light.num == targetNum)
            {
                light.colorChange();
            }
        }

        // 装飾用ライトの点灯は DecorationLightVolumeTrigger（音楽ボリューム超過）に委譲

        // スポットライトの点滅制御
        // Lane 0 -> Left
        // Lane 1, 2 -> Center
        // Lane 3 -> Right
        if (laneIndex == 0)
        {
            if (leftSpotlights != null)
                foreach(var spot in leftSpotlights) spot.Flash();
        }
        else if (laneIndex == 1 || laneIndex == 2)
        {
            if (centerSpotlights != null)
                foreach(var spot in centerSpotlights) spot.Flash();
        }
        else if (laneIndex == 3)
        {
            if (rightSpotlights != null)
                foreach(var spot in rightSpotlights) spot.Flash();
        }
    }
}
