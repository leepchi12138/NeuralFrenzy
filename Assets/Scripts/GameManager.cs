using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI引用")]
    public TMP_Text scoreText;
    public TMP_Text comboText;
    public GameObject startButton;
    public GameObject restartButton;  // ← 新增：独立重启按钮
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public Canvas mainCanvas;

    [Header("正常蓝目标")]
    public GameObject targetPrefab;

    [Header("红色病毒")]
    public GameObject virusPrefab;
    public int virusStartScore = 15;  // >15分开始有病毒概率
    public float virusSpawnChance = 0.25f;  // 25%概率额外生成病毒

    [Header("难度")]
    public float initialSpawnInterval = 1.8f;
    public float minSpawnInterval = 0.35f;
    public float initialLifeTime = 1.8f;
    public float minLifeTime = 0.55f;

    private float currentSpawnInterval;
    private float currentLifeTime;
    private int score = 0;
    private int combo = 0;
    private bool isPlaying = false;
    private bool justHitTarget = false;
    private int hitsSinceLastAcceleration = 0;

    private void Awake() => Instance = this;

    private void Start()
    {
        startButton.GetComponent<Button>().onClick.AddListener(StartGame);
        restartButton.GetComponent<Button>().onClick.AddListener(StartGame);  // ← 重启按钮也调用StartGame
        restartButton.SetActive(false);  // 初始隐藏
    }

    public void StartGame()
    {
        score = 0;
        combo = 0;
        hitsSinceLastAcceleration = 0;
        currentSpawnInterval = initialSpawnInterval;
        currentLifeTime = initialLifeTime;
        isPlaying = true;
        startButton.SetActive(false);
        restartButton.SetActive(false);  // 隐藏重启按钮
        gameOverPanel.SetActive(false);
        UpdateUI();
        foreach (var t in FindObjectsOfType<Target>()) Destroy(t.gameObject);
        foreach (var v in FindObjectsOfType<Virus>()) Destroy(v.gameObject);
        SpawnNextTarget();  // 生成第一个蓝目标
    }

    private void SpawnNextTarget()
    {
        if (!isPlaying) return;

        // 1. 总是生成1个蓝目标
        if (targetPrefab != null)
        {
            GameObject targetObj = Instantiate(targetPrefab, mainCanvas.transform);
            SetupPosition(targetObj);
            var targetScript = targetObj.GetComponent<Target>();
            if (targetScript != null) targetScript.lifeTime = currentLifeTime;
        }

        // 2. 后期额外生成病毒（同时出现！不重复）
        if (score >= virusStartScore && virusPrefab != null && Random.value < virusSpawnChance)
        {
            GameObject virusObj = Instantiate(virusPrefab, mainCanvas.transform);
            SetupPosition(virusObj);
            var virusScript = virusObj.GetComponent<Virus>();
            if (virusScript != null) virusScript.lifeTime = currentLifeTime;
        }
    }

    private void SetupPosition(GameObject obj)
    {
        var rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);  // 中心锚点
        rt.pivot = new Vector2(0.5f, 0.5f);

        // 修复：用 Canvas 尺寸计算（跨平台安全！）
        RectTransform canvasRect = mainCanvas.GetComponent<RectTransform>();
        float canvasHalfWidth = canvasRect.sizeDelta.x / 2f;
        float canvasHalfHeight = canvasRect.sizeDelta.y / 2f;

        float margin = 120f;

        rt.anchoredPosition = new Vector2(
            Random.Range(-canvasHalfWidth + margin, canvasHalfWidth - margin),
            Random.Range(-canvasHalfHeight + margin, canvasHalfHeight - margin)
        );
    }

    public void OnTargetHit()
    {
        if (!isPlaying) return;
        justHitTarget = true;
        score++;
        combo++;
        hitsSinceLastAcceleration++;
        UpdateUI();

        if (hitsSinceLastAcceleration >= 5)
        {
            hitsSinceLastAcceleration = 0;
            currentSpawnInterval = Mathf.Max(minSpawnInterval, currentSpawnInterval - 0.12f);
            currentLifeTime = Mathf.Max(minLifeTime, currentLifeTime - 0.08f);
        }

        // 点蓝后，0.2秒生成下一个（蓝）+可能红
        Invoke("SpawnNextTarget", 0.2f);
    }

    public void OnVirusHit()
    {
        GameOver();  // 点红=死
    }

    public void OnTargetMissed()
    {
        GameOver();  // 任何过期=死
    }

    private void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        comboText.text = "Combo: " + combo;
    }

    public void GameOver()
    {
        isPlaying = false;
        gameOverPanel.SetActive(true);
        finalScoreText.text = $"The Best Score: {score}\nThe Best Combo: {combo}";
        restartButton.SetActive(true);  // 显示独立重启按钮
    }

    private void Update()
    {
        if (!isPlaying || !Input.GetMouseButtonDown(0)) return;

        if (justHitTarget)
        {
            justHitTarget = false;
            return;
        }

        PointerEventData pointer = new PointerEventData(EventSystem.current);
        pointer.position = Input.mousePosition;
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, results);

        bool hitTarget = false;
        foreach (var r in results)
        {
            if (r.gameObject.GetComponent<Target>() != null)
            {
                hitTarget = true;
                break;
            }
        }

        if (!hitTarget)
        {
            GameOver();
        }
    }
}