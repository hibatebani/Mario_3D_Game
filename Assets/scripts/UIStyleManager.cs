using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIStyleManager : MonoBehaviour
{
    // Apply this script to the GameManager or a UI Manager object

    public Color panelColor = new Color(0.1f, 0.1f, 0.15f, 0.95f); // Sleek Dark Blue
    public Color buttonColor = new Color(0.2f, 0.6f, 1f, 1f); // Nice Blue
    public TMP_FontAsset font; // Assign if you have one, or I will use default

    public void ApplyStyle(GameObject panel)
    {
        if (panel == null) return;

        // 1. Force Full Screen Stretch
        RectTransform rt = panel.GetComponent<RectTransform>();
        if (rt != null)
        {
            // Set anchors to stretch (0,0 to 1,1)
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            // Zero out offsets/margins
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        // 2. Style the Panel Background
        Image bg = panel.GetComponent<Image>();
        if (bg != null)
        {
            bg.color = panelColor;
        }

        // 3. Style Buttons (and Check for Exit)
        Button[] buttons = panel.GetComponentsInChildren<Button>();
        bool hasExit = false;

        foreach (var btn in buttons)
        {
            Image btnImg = btn.GetComponent<Image>();
            if (btnImg != null)
            {
                btnImg.color = buttonColor;
            }

            // Add Hover effect script if missing
            if (btn.GetComponent<UIButtonEffect>() == null)
            {
                btn.gameObject.AddComponent<UIButtonEffect>();
            }

            // Style Text inside Button
            TextMeshProUGUI btnText = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
            {
                btnText.color = Color.white;
                btnText.enableVertexGradient = true;
                btnText.colorGradient = new VertexGradient(Color.white, Color.white, new Color(0.8f, 0.8f, 0.8f), new Color(0.8f, 0.8f, 0.8f));
                
                if (btnText.text.ToLower().Contains("exit") || btnText.text.ToLower().Contains("quit"))
                    hasExit = true;
            }
        }

        // 4. Create Exit Button if missing (Only for Start or Lose panels)
        if (!hasExit && (panel.name.ToLower().Contains("start") || panel.name.ToLower().Contains("menu")))
        {
            CreateExitButton(panel);
        }

        // 5. Style Title Texts
        TextMeshProUGUI[] allTexts = panel.GetComponentsInChildren<TextMeshProUGUI>();
        foreach (var txt in allTexts)
        {
            if (txt.GetComponentInParent<Button>() == null)
            {
                txt.color = Color.white;
                txt.fontSizeMin = 24;
            }
        }
    }

    void CreateExitButton(GameObject parentPanel)
    {
        // Try to clone an existing button to keep size/style
        Button[] existing = parentPanel.GetComponentsInChildren<Button>();
        if (existing.Length > 0)
        {
            GameObject exitBtn = Instantiate(existing[0].gameObject, parentPanel.transform);
            exitBtn.name = "ExitButton";
            
            // Move it down
            RectTransform btnRT = exitBtn.GetComponent<RectTransform>();
            btnRT.anchoredPosition = new Vector2(btnRT.anchoredPosition.x, btnRT.anchoredPosition.y - 120); // More spacing

            // Change Color to RED
            Image img = exitBtn.GetComponent<Image>();
            if (img != null) img.color = new Color(0.8f, 0.2f, 0.2f, 1f); // Red

            // Change Text
            TextMeshProUGUI txt = exitBtn.GetComponentInChildren<TextMeshProUGUI>();
            if (txt)
            {
                 txt.text = "LEAVE GAME";
                 // Force update to ensure it renders
                 txt.SetAllDirty();
            }

            // Remove old events and Add Quit
            Button b = exitBtn.GetComponent<Button>();
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => FindFirstObjectByType<gameManager>().QuitGame());
        }
    }

    void Start()
    {
        // One-time HUD Layout Fix
        gameManager gm = FindFirstObjectByType<gameManager>();
        if (gm != null)
        {
            // Move Timer to Top Center-Left with padding
            if (gm.timerText != null)
            {
                RectTransform tr = gm.timerText.GetComponent<RectTransform>();
                if (tr != null)
                {
                    tr.anchorMin = new Vector2(0.5f, 1f); // Top Center
                    tr.anchorMax = new Vector2(0.5f, 1f);
                    tr.pivot = new Vector2(0.5f, 1f);
                    tr.anchoredPosition = new Vector2(0, -50); // Move down 50px
                    tr.sizeDelta = new Vector2(300, 60);
                }
            }

            // Move Hearts to Top Left
            if (gm.heart1 != null)
            {
                // Assuming hearts are siblings. If not, this might be tricky, but let's try to arrange them.
                // We'll set the first heart, and assume others follow layout or we set them manually.
                float startX = 50;
                float startY = -50;
                float gap = 60;

                SetImagePosition(gm.heart1, new Vector2(0, 1), new Vector2(0, 1), new Vector2(startX, startY));
                SetImagePosition(gm.heart2, new Vector2(0, 1), new Vector2(0, 1), new Vector2(startX + gap, startY));
                SetImagePosition(gm.heart3, new Vector2(0, 1), new Vector2(0, 1), new Vector2(startX + gap * 2, startY));
            }
        }
    }

    void SetImagePosition(Image img, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos)
    {
        if (img == null) return;
        RectTransform rt = img.rectTransform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0, 1); // Top Left pivot
        rt.anchoredPosition = pos;
    }
}