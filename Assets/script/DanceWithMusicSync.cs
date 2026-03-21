using UnityEngine;

/// <summary>
/// motion|motion（ダンスモーション）を音楽開始に合わせて再生する。
/// 音楽開始と同時に Animator の「motion|motion」を先頭から再生し、音楽再生中はダンスを継続する。
/// </summary>
public class DanceWithMusicSync : MonoBehaviour
{
    [Tooltip("制御する Animator（未設定なら同一オブジェクトから取得）")]
    [SerializeField] private Animator animator;

    [Tooltip("ryocontroller のダンス state 名")]
    [SerializeField] private string danceStateName = "motion|motion";

    private bool danceStarted;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            Debug.LogError("DanceWithMusicSync: Animator が見つかりません。");
    }

    void Update()
    {
        if (animator == null) return;

        if (GManager.instance.Start)
        {
            if (!danceStarted)
            {
                animator.Play(danceStateName, 0, 0f);
                danceStarted = true;
            }
            animator.SetBool("Boolanime", true);
        }
        else
        {
            danceStarted = false;
        }
    }
}
