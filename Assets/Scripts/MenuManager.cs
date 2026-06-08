using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public RectTransform[] panels = new RectTransform[5];
    public float duration = 0.4f;

    [Tooltip("Extra spacing between panels in canvas units. 0 = flush.")]
    public float panelSpacing = 0f;

    [Header("Nav Buttons")]
    public Button[] navButtons = new Button[5];
    public Color activeColor = new Color(0.2f, 0.6f, 1f);
    public Color inactiveColor = new Color(0.5f, 0.5f, 0.5f);
    public Color pressedColor = new Color(0.1f, 0.4f, 0.9f);

    private int currentPanel = 0;

    void Start()
    {
        for (int i = 0; i < panels.Length; i++)
        {
            Vector2 pos = panels[i].anchoredPosition;
            pos.x = i * (PanelWidth() + panelSpacing);
            panels[i].anchoredPosition = pos;
        }

        for (int i = 0; i < navButtons.Length; i++)
        {
            if (navButtons[i] == null) continue;

            ColorBlock cb = navButtons[i].colors;
            cb.normalColor = inactiveColor;
            cb.highlightedColor = inactiveColor;
            cb.pressedColor = pressedColor;
            cb.selectedColor = inactiveColor;
            navButtons[i].colors = cb;
        }

        UpdateButtonColors(0);
    }

    public void ShowPanel(int index)
    {
        if (index == currentPanel) return;
        currentPanel = index;

        float step = PanelWidth() + panelSpacing;

        for (int i = 0; i < panels.Length; i++)
        {
            float targetX = (i - index) * step;
            panels[i].DOAnchorPosX(targetX, duration).SetEase(Ease.OutCubic);
        }

        UpdateButtonColors(index);
    }

    void UpdateButtonColors(int activeIndex)
    {
        for (int i = 0; i < navButtons.Length; i++)
        {
            if (navButtons[i] == null) continue;

            ColorBlock cb = navButtons[i].colors;
            cb.normalColor = i == activeIndex ? activeColor : inactiveColor;
            cb.highlightedColor = i == activeIndex ? activeColor : inactiveColor;
            cb.selectedColor = i == activeIndex ? activeColor : inactiveColor;
            navButtons[i].colors = cb;
        }
    }

    float PanelWidth()
    {
        return panels[0].rect.width;
    }

    public void GoToHome() => ShowPanel(0);
    public void GoToOptions() => ShowPanel(1);
    public void GoToProfile() => ShowPanel(2);
    public void GoToLeaderboard() => ShowPanel(3);
    public void GoToAnnouncements() => ShowPanel(4);
}