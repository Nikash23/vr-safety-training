using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class EmergencyButton : MonoBehaviour
{
    [SerializeField] GameObject beaconRotor;
    [SerializeField] AudioSource alarmSound;
    [SerializeField] Renderer buttonRenderer;
    [SerializeField] AlarmAtmosphere atmosphere;

    XRSimpleInteractable interactable;
    bool alarmOn;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        if (beaconRotor != null) beaconRotor.SetActive(false);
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

        if (atmosphere != null)
            atmosphere.SetAlarm(alarmOn);

        if (beaconRotor != null)
            beaconRotor.SetActive(alarmOn);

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