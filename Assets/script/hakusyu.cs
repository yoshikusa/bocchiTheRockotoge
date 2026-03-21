using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class hakusyu : MonoBehaviour
{
    //===== 定義領域 =====
    private Animator anim;  // Animatorをanimという変数で定義する

    //===== 初期処理 =====
    void Start()
    {
        // 変数animに、Animatorコンポーネントを設定する
        anim = gameObject.GetComponent<Animator>();
    }

    //===== 主処理 =====
    void Update()
    {
        // 音楽再生中は DanceWithMusicSync に任せる（キー入力無効）
        if (GManager.instance.Start) return;

        // もし、D, F, J, Kキーのいずれかが押されたら
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.F) || Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.K))
        {
            // Bool型のパラメーターであるBoolanimeをTrueにする
            anim.SetBool("Boolanime", true);

            // Dキーが押された場合に現在時刻を表示する
            //if (Input.GetKey(KeyCode.D))
            {
                //string currentTime = DateTime.Now.ToString("HH:mm:ss.fff"); // 現在時刻をフォーマット
                //Debug.Log("現在時刻: " + currentTime); // コンソールに出力
            }
        }
        else
        {
            // いずれのキーも押されていない場合、Falseに戻す
            anim.SetBool("Boolanime", false);
        }
    }
}
