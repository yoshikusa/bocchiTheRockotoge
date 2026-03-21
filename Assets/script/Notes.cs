using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class Notes : MonoBehaviour
{
    int NoteSpeed = 3; // ノートの移動速度
    bool start = false; // ノートの移動が開始されたかどうかを示すフラグ

    void Update()
    {
        // スペースキーが押されたら、移動開始フラグを立てる
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 現在時刻を取得
            DateTime now = DateTime.Now;

            // 現在時刻をミリ秒まで表示
            // Debug.Log(now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            start = true;
        }

        // 移動開始フラグが立っている場合、ノートを前方に移動させる
        if (start)
        {
            // ノートを毎フレーム前方に移動させる
            // Time.deltaTimeを使って、移動量をフレームごとに調整
            transform.position -= transform.right * Time.deltaTime * NoteSpeed;
        }
    }
}
