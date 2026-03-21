using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// レーンのライト（Cylinderなど）を制御するクラス
public class LaneLight : MonoBehaviour
{
    // ライトが消える（フェードアウトする）速度
    [SerializeField] private float Speed = 3;
    
    // レーン番号（1: Dキー, 2: Fキー, 3: Jキー, 4: Kキー）
    [SerializeField] public int num = 0;
    
    // オブジェクトのレンダラーコンポーネント
    private Renderer rend;
    
    // 現在の透明度（アルファ値）
    private float alfa = 0;

    // ゲーム開始時に呼ばれる初期化処理
    void Start()
    {
        rend = GetComponent<Renderer>();
        
        // 初期状態では非表示にする
        if (rend != null)
        {
            rend.enabled = false;
        }
    }

    // 毎フレーム呼ばれる更新処理
    void Update()
    {
        // レンダラーが存在する場合の表示制御
        if (rend != null)
        {
            // アルファ値が0より大きい場合（点灯中）
            if (alfa > 0)
            {
                // 表示されていなければ表示をONにする
                if (!rend.enabled) rend.enabled = true;
                
                // アルファ値を適用して色を更新
                rend.material.color = new Color(rend.material.color.r, rend.material.color.g, rend.material.color.b, alfa);
            }
            else
            {
                // アルファ値が0以下なら表示をOFFにする（完全に消す）
                if (rend.enabled) rend.enabled = false;
            }
        }

        /* 判定と演出の分離のため、キー入力による直接点灯は無効化
        // キー入力による手動点灯テスト用（デバッグ用）
        // レーン1 (Dキー)
        if (num == 1)
        {
            if (Input.GetKeyDown(KeyCode.D))
            {
                colorChange();
            }
        }
        // レーン2 (Fキー)
        if (num == 2)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                colorChange();
            }
        }
        // レーン3 (Jキー - コメントアウト中)
        if (num == 3)
        {
            if (Input.GetKeyDown(KeyCode.J))
            {
                //colorChange();
            }
        }
        // レーン4 (Kキー)
        if (num == 4)
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                colorChange();
            }
        }
        */

        // 時間経過とともにアルファ値を減衰させる（フェードアウト）
        alfa -= Speed * Time.deltaTime;
        
        // アルファ値が負にならないように0でクランプ
        if (alfa < 0) alfa = 0;
    }

    // ライトを点灯させる関数
    // NotesManagerやLightSequencerから呼び出される
    public void colorChange()
    {
        // アルファ値を設定して点灯状態にする
        alfa = 0.3f;
        
        if (rend != null)
        {
            rend.enabled = true;
            // 即座に色を反映
            rend.material.color = new Color(rend.material.color.r, rend.material.color.g, rend.material.color.b, alfa);
        }
    }
}
