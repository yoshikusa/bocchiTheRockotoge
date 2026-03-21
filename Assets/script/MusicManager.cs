using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    AudioSource audioSource; // オーディオソースを管理するための変数
    AudioClip Music;         // 再生する音楽のオーディオクリップ
    string songName;         // 音楽ファイルの名前
    bool played;             // 音楽が再生されたかどうかのフラグ

    void Start()
    {
        // ゲームマネージャのスタートフラグを初期化
        GManager.instance.Start = false;

        // オーディオソースを取得
        audioSource = GetComponent<AudioSource>();

        // インスペクタでAudioClipが設定されているか確認
        if (audioSource.clip != null)
        {
            Music = audioSource.clip;
        }
        else
        {
            // 設定されていない場合はデフォルトの曲をロード
            songName = "guitartokodoku";
            Music = (AudioClip)Resources.Load("Musics/" + songName);
        }

        // 音楽がまだ再生されていない状態に設定
        played = false;
    }

    // 毎フレーム呼び出される更新処理
    void Update()
    {
        // スペースキーが押され、かつ音楽がまだ再生されていない場合
        if (Input.GetKeyDown(KeyCode.Space) && !played)
        {
            // ゲームマネージャのスタートフラグを立てる
            GManager.instance.Start = true;

            // ゲームの開始時間を設定
            GManager.instance.StartTime = Time.time;

            // 音楽が再生されたことを記録
            played = true;

            // 音楽を再生
            audioSource.PlayOneShot(Music);
        }
    }
}
