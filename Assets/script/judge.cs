using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Judge : MonoBehaviour
{
    //変数の宣言
    [SerializeField] private GameObject[] MessageObj; // プレイヤーに判定を伝えるゲームオブジェクト
    [SerializeField] NotesManager notesManager;      // スクリプト「notesManager」を入れる変数
    private float timeLag;                           // timeLag をクラスのフィールドとして定義
    private bool missProcessed = false;

    private bool judgedWaitingDelete = false; // 判定後、判定線通過まで削除を待つフラグ
    // 判定線の参照または座標（Inspector から移動可能）
    [SerializeField] private Transform judgeLineTransform; // ここに判定線用のオブジェクトをアサインすると、その座標を使用
    [SerializeField] private float judgeLineX = -2f;        // オブジェクト未指定時のデフォルトX
    [SerializeField] private float judgeLineZ = 35f;        // オブジェクト未指定時のデフォルトZ
    // 位置ベースの判定ウィンドウ（ワールドZ距離）。Inspectorで調整可能。
    [SerializeField] private float perfectWindowZ = 0.30f;
    [SerializeField] private float greatWindowZ   = 0.45f;
    [SerializeField] private float badWindowZ     = 0.60f;

    void Update()
    {
        if (GManager.instance.Start)
        {
            // ノーツが存在しない場合は処理をスキップ
            if (notesManager.NotesTime.Count == 0 || notesManager.LaneNum.Count == 0)
            {
                return;
            }

            // Miss判定の重複実行を防ぐためのフラグチェック
            missProcessed = false;

            // すでに判定済みで通過待ちなら、追加の入力は無視
            if (!judgedWaitingDelete && Input.GetKeyDown(KeyCode.D)) // Dキーが押されたとき
            {
                if (notesManager.LaneNum[0] == 0) // レーン0（左端）はDキーで判定
                {
                    var posErr = GetPositionErrorZ(notesManager.NotesObj[0]);
                    JudgementByPosition(posErr); // 位置誤差で判定
                    missProcessed = true;
                }
            }
            if (!judgedWaitingDelete && Input.GetKeyDown(KeyCode.F))
            {
                if (notesManager.LaneNum[0] == 1) // レーン1はFキーで判定
                {
                    var posErr = GetPositionErrorZ(notesManager.NotesObj[0]);
                    JudgementByPosition(posErr);
                    missProcessed = true;
                }
            }
            if (!judgedWaitingDelete && Input.GetKeyDown(KeyCode.J))
            {
                if (notesManager.LaneNum[0] == 2) // レーン2はJキーで判定
                {
                    var posErr = GetPositionErrorZ(notesManager.NotesObj[0]);
                    JudgementByPosition(posErr);
                    missProcessed = true;
                }
            }
            if (!judgedWaitingDelete && Input.GetKeyDown(KeyCode.K))
            {
                if (notesManager.LaneNum[0] == 3) // レーン3（右端）はKキーで判定
                {
                    var posErr = GetPositionErrorZ(notesManager.NotesObj[0]);
                    JudgementByPosition(posErr);
                    missProcessed = true;
                }
            }

            // Miss判定は入力処理が行われなかった場合のみ実行（位置ベース）
            if (!judgedWaitingDelete && !missProcessed && notesManager.NotesObj.Count > 0 && notesManager.NotesObj[0] != null)
            {
                // Badの許容距離を越えて判定線を通過したらMiss
                float noteZ = notesManager.NotesObj[0].transform.position.z;
                if (noteZ < GetJudgeLineZ() - badWindowZ)
                {
                    message(3);
                    deleteData();
                    GManager.instance.miss++;
                    GManager.instance.combo = 0;
                }
            }

            // 判定済みの場合は、判定線を越えてからノーツを削除
            if (judgedWaitingDelete && notesManager.NotesObj.Count > 0 && notesManager.NotesObj[0] != null)
            {
                float noteZ = notesManager.NotesObj[0].transform.position.z;
                // 判定線を明確に越えたら削除（< を使用）
                if (noteZ < GetJudgeLineZ())
                {
                    deleteData();
                    judgedWaitingDelete = false;
                }
            }
            missProcessed = false;
        }
    }

    

    // 位置誤差で判定
    void JudgementByPosition(float posErrZ)
    {
        if (posErrZ <= perfectWindowZ)
        {
            message(0); // Perfect
            GManager.instance.perfect++;
            GManager.instance.combo++;
            judgedWaitingDelete = true; // すぐには消さず、通過後に削除
        }
        else if (posErrZ <= greatWindowZ)
        {
            message(1); // Great
            GManager.instance.great++;
            GManager.instance.combo++;
            judgedWaitingDelete = true;
        }
        else if (posErrZ <= badWindowZ)
        {
            message(2); // Bad
            GManager.instance.bad++;
            GManager.instance.combo = 0;
            judgedWaitingDelete = true;
        }
    }

    // 判定線Zとの距離（絶対値）を返す
    float GetPositionErrorZ(GameObject note)
    {
        if (note == null) return float.MaxValue;
        return Mathf.Abs(note.transform.position.z - GetJudgeLineZ());
    }

    // 時間→位置の換算はせず、ワールド距離ウィンドウで判定（Inspector調整）

    float GetABS(float num) // 引数の絶対値を返す関数
    {
        return Mathf.Abs(num);
    }

    void deleteData() // すでにたたいたノーツを削除する関数
    {
        // ノートオブジェクトがあれば破棄
        if (notesManager.NotesObj.Count > 0 && notesManager.NotesObj[0] != null)
        {
            Destroy(notesManager.NotesObj[0]);
        }
        
        // リストからデータを削除
        if (notesManager.NotesTime.Count > 0) notesManager.NotesTime.RemoveAt(0);
        if (notesManager.LaneNum.Count > 0) notesManager.LaneNum.RemoveAt(0);
        if (notesManager.NoteType.Count > 0) notesManager.NoteType.RemoveAt(0);
        if (notesManager.NotesObj.Count > 0) notesManager.NotesObj.RemoveAt(0);
    }

    void message(int judge) // 判定を表示する
    {
        // 垂直配置に対応：Y座標をレーン位置に、X座標を判定線位置に設定
        float yPosition = GetLaneYPosition(notesManager.LaneNum[0]);
        Instantiate(MessageObj[judge], new Vector3(GetJudgeLineX(), yPosition, GetJudgeLineZ()), Quaternion.Euler(0, -90, 0));
    }

    // レーン番号からY座標を取得する関数（垂直配置用）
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

    void DisplayTimeLag(float lag) // timeLag を画面に表示する
    {
        Debug.Log($"Time Lag: {lag} seconds");
    }

    // 現在の判定線座標（Transform が設定されていればそれを優先）
    private float GetJudgeLineX()
    {
        return judgeLineTransform != null ? judgeLineTransform.position.x : judgeLineX;
    }

    private float GetJudgeLineZ()
    {
        return judgeLineTransform != null ? judgeLineTransform.position.z : judgeLineZ;
    }
}
