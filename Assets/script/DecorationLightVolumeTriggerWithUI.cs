using System.Collections.Generic;
using UnityEngine;

public class DecorationLightVolumeTriggerWithUI : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    [Header("Decoration Lights")]
    [SerializeField] private List<SpotlightControl> decorationLights = new List<SpotlightControl>();

    [Header("Volume Threshold")]
    [SerializeField] [Range(0.01f, 0.5f)] private float volumeThreshold = 0.05f;
    [SerializeField] private float cooldownSeconds = 0.08f;

    [Header("BPM Settings")]
    [Tooltip("NotesManager等から取得するか、手動で入力してください")]
    [SerializeField] private float bpm = 117f;

    [Header("Light Debug Monitor")]
    [Tooltip("ONで画面左上にボリューム情報を表示")]
    [SerializeField] private bool showMonitor = true;

    private const int SampleCount = 256;
    private float[] samples = new float[SampleCount];
    private float currentLevel = 0f; // 現在の音量を保持
    private float lastFlashTime = -999f;

    void Update()
    {
        if (audioSource == null || !audioSource.isPlaying) return;

        // 音量レベルを取得 (RMS計算)
        audioSource.GetOutputData(samples, 0);
        float sumSq = 0f;
        for (int i = 0; i < samples.Length; i++)
            sumSq += samples[i] * samples[i];

        currentLevel = Mathf.Sqrt(sumSq / samples.Length);

        bool above = currentLevel > volumeThreshold;
        bool cooldownOk = (Time.time - lastFlashTime) >= cooldownSeconds;

        // 2回目以降も光るよう、!wasAboveThreshold の制約を外した修正版ロジック
        if (above && cooldownOk)
        {
            foreach (var deco in decorationLights)
            {
                if (deco != null) deco.Flash();
            }
            lastFlashTime = Time.time;
        }
    }

    // 画面上に半透明の情報を表示する
    void OnGUI()
    {
        // 1. スクリプト自体のチェックボックスがオフなら表示しない
        if (!enabled) return;
        // 2. Show Monitor のチェックボックスがオフなら表示しない
        if (!showMonitor) return;
        // --- 以下、表示処理（上記2つの条件がONの時のみ実行される） ---
        // 背景の黒い半透明ボックス
        GUI.Box(new Rect(10, 10, 250, 120), "Light Debug Monitor");

        // テキスト用のスタイル設定
        GUIStyle style = new GUIStyle();
        style.fontSize = 18;
        style.normal.textColor = Color.white;

        // 各情報の表示
        GUI.Label(new Rect(20, 40, 200, 30), $"BPM: {bpm}", style);

        // 閾値の表示
        GUI.Label(new Rect(20, 65, 200, 30), $"Threshold: {volumeThreshold:F3}", style);

        // 現在のボリュームを表示（閾値を超えたら赤文字にする演出）
        if (currentLevel > volumeThreshold) style.normal.textColor = Color.red;
        GUI.Label(new Rect(20, 90, 200, 30), $"Current Vol: {currentLevel:F4}", style);

        // ボリュームを視覚的にバーで表示
        GUI.color = Color.gray;
        GUI.HorizontalSlider(new Rect(20, 120, 200, 20), currentLevel, 0f, 0.5f);
        GUI.color = Color.white;
    }
}
