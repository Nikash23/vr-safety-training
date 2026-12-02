using UnityEngine;

public class HelpToggle : MonoBehaviour
{
    [SerializeField] GameObject hintPanel;

    public void Toggle()
    {
        if (hintPanel != null)
            hintPanel.SetActive(!hintPanel.activeSelf);
    }
}
