using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 音楽のボリュームが一定値を超えた瞬間に装飾用ライトを点灯させる。
/// </summary>
public class DecorationLightVolumeTrigger : MonoBehaviour
{
    [Header("Audio")]
    [Tooltip("再生中の音楽の AudioSource（例: MusicManager が付いたオブジェクト）")]
    [SerializeField] private AudioSource audioSource;

    [Header("Decoration Lights")]
    [Tooltip("ボリューム超過時に点灯させる装飾用ライト")]
    [SerializeField] private List<SpotlightControl> decorationLights = new List<SpotlightControl>();

    [Header("Volume Threshold")]
    [Tooltip("この値（0～1）を超えた瞬間に点灯。音声サンプルは -1～1 なので、0.02～0.2 程度から調整")]
    [SerializeField] [Range(0.01f, 0.5f)] private float volumeThreshold = 0.05f;

    [Tooltip("連続点灯を防ぐ最小間隔（秒）")]
    [SerializeField] private float cooldownSeconds = 0.08f;

    [Header("Debug")]
    [Tooltip("ONにすると Console に「どの Spotlight に Flash() を送ったか」を表示")]
    [SerializeField] private bool logFlashToConsole;

    private const int SampleCount = 256;
    private float[] samples = new float[SampleCount];
    private float lastFlashTime = -999f;

    void Update()
    {
        if (audioSource == null || decorationLights == null || decorationLights.Count == 0)
            return;

        if (!audioSource.isPlaying)
            return;

        // 現在フレームの音量レベルを取得（RMS）
        audioSource.GetOutputData(samples, 0);
        float sumSq = 0f;
        for (int i = 0; i < samples.Length; i++)
            sumSq += samples[i] * samples[i];
        float level = Mathf.Sqrt(sumSq / samples.Length);

        bool above = level > volumeThreshold;
        bool cooldownOk = (Time.time - lastFlashTime) >= cooldownSeconds;

        // 閾値を超えており、かつ前回の点灯から一定時間（cooldownSeconds）経っていれば点灯
        if (above && cooldownOk)
        {
            foreach (var deco in decorationLights)
            {
                if (deco != null)
                {
                    deco.Flash();
                    if (logFlashToConsole)
                        Debug.Log($"[DecorationLightVolumeTrigger] Flash() → {deco.gameObject.name} (volume={level:F4}, threshold={volumeThreshold})");
                }
            }
            lastFlashTime = Time.time;
        }
    }
}
