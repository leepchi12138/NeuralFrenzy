using UnityEngine;
using UnityEngine.UI;                
using UnityEngine.EventSystems;
using TMPro;                        
public class Target : MonoBehaviour, IPointerDownHandler
{
    public float lifeTime = 1.5f;
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            GameManager.Instance.OnTargetMissed();  // 蓝过期=死
            Destroy(gameObject);
        }

        // 新增：蓝目标轻微脉动（和红区分）
        float remain = 1 - (timer / lifeTime);
        transform.localScale = Vector3.one * (0.95f + Mathf.Sin(Time.time * 4f) * 0.05f);  // 慢脉动
        GetComponent<Image>().color = Color.Lerp(Color.red, new Color(0, 1, 1, 1), remain);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        GameManager.Instance.OnTargetHit();
        Destroy(gameObject);
    }
}