using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class EmergencyButton : MonoBehaviour
{
    [SerializeField] Light alarmLight;
    [SerializeField] AudioSource alarmSound;
    [SerializeField] Renderer buttonRenderer;

    XRSimpleInteractable interactable;
    bool alarmOn;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
    }

    void OnEnable()
    {
        interactable.selectEntered.AddListener(OnPressed);
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnPressed);
    }

    void OnPressed(SelectEnterEventArgs args)
    {
        alarmOn = !alarmOn;

        if (alarmLight != null)
            alarmLight.enabled = alarmOn;

        if (alarmSound != null)
        {
            if (alarmOn) alarmSound.Play();
            else alarmSound.Stop();
        }

        if (buttonRenderer != null)
            buttonRenderer.material.color = alarmOn ? Color.yellow : Color.red;

        Debug.Log("Alarm: " + (alarmOn ? "ON" : "OFF"));
    }
}