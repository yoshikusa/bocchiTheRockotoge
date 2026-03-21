using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpotlightControl : MonoBehaviour
{
    private Renderer rend;
    private Color baseColor;
    
    [Header("Flash Settings")]
    [SerializeField] private Color flashColor = new Color(2f, 2f, 2f, 1f); 
    [SerializeField] private float decaySpeed = 5.0f;

    [Header("Linked Objects (Cylinders)")]
    // ここに連動させたいCylinderをドラッグ&ドロップできるようにします
    [SerializeField] private List<GameObject> targetObjects = new List<GameObject>();

    private float currentIntensity = 0.0f;

    void Start()
    {
        rend = GetComponent<Renderer>();
        if (rend != null)
        {
            if (rend.material.HasProperty("_EmissionColor"))
            {
                rend.material.EnableKeyword("_EMISSION");
                baseColor = rend.material.GetColor("_EmissionColor");
            }
            else
            {
                baseColor = Color.black;
            }
        }

        // 開始時は連動オブジェクトを非表示にしておく
        SetObjectsActive(false);
    }

    void Update()
    {
        if (currentIntensity > 0)
        {
            currentIntensity -= Time.deltaTime * decaySpeed;
            if (currentIntensity <= 0)
            {
                currentIntensity = 0;
                // 強度が0になったら連動オブジェクトを非表示にする
                SetObjectsActive(false);
            }

            Color finalColor = Color.Lerp(baseColor, flashColor, currentIntensity);
            
            if (rend != null)
            {
                rend.material.SetColor("_EmissionColor", finalColor);
                DynamicGI.SetEmissive(rend, finalColor);
            }
        }
    }

    public void Flash()
    {
        currentIntensity = 1.0f;
        // 点灯した瞬間に連動オブジェクトを表示する
        SetObjectsActive(true);
    }

    // リストに登録されたオブジェクトの有効/無効を一括で切り替える関数
    private void SetObjectsActive(bool state)
    {
        foreach (var obj in targetObjects)
        {
            if (obj != null)
            {
                // MeshRendererのチェックボックスを切り替える（インスペクターの操作を再現）
                var mesh = obj.GetComponent<MeshRenderer>();
                if (mesh != null) mesh.enabled = state;
            }
        }
    }
}
