using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Virus : MonoBehaviour, IPointerDownHandler
{
    public float lifeTime = 1.5f;
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {

            Destroy(gameObject);
            return;
        }

        // 病毒特效：快速脉动 + 变红（不变）
        float remain = 1 - (timer / lifeTime);
        transform.localScale = Vector3.one * (0.9f + Mathf.Sin(Time.time * 8f) * 0.1f);
        GetComponent<Image>().color = Color.Lerp(Color.red, new Color(1f, 0.2f, 0.2f, 1f), remain);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        GameManager.Instance.OnVirusHit();  // 点病毒 = 直接死！
        Destroy(gameObject);
    }
}