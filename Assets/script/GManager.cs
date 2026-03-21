using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GManager : MonoBehaviour
{
    public static GManager instance = null; // ゲームマネージャのシングルトンインスタンス

    public int songID;        // 曲のIDを管理する変数
    public float noteSpeed;   // ノートのスピードを管理する変数

    public bool Start;        // ゲームが開始されたかどうかのフラグ
    public float StartTime;   // ゲームが開始された時間

    public int combo;         // 現在のコンボ数
    public int score;         // 現在のスコア

    public int perfect;       // パーフェクト判定の回数
    public int great;         // グレート判定の回数
    public int bad;           // バッド判定の回数
    public int miss;          // ミス判定の回数

    public void Awake()
    {
        // シングルトンパターンの実装
        // インスタンスがまだ存在しない場合は、このオブジェクトをインスタンスとして設定
        if (instance == null)
        {
            instance = this;
            // シーンが切り替わってもこのオブジェクトを破棄しないように設定
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            // すでにインスタンスが存在する場合は、このオブジェクトを破棄
            Destroy(this.gameObject);
        }
    }
}
