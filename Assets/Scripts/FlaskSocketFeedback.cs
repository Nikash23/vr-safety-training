using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSocketInteractor))]
public class FlaskSocketFeedback : MonoBehaviour
{
    [SerializeField] Renderer indicator;
    [SerializeField] Color emptyColor = Color.red;
    [SerializeField] Color filledColor = Color.green;

    XRSocketInteractor socket;

    void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
    }

    void OnEnable()
    {
        socket.selectEntered.AddListener(OnFilled);
        socket.selectExited.AddListener(OnEmptied);
        SetColor(emptyColor);
    }

    void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnFilled);
        socket.selectExited.RemoveListener(OnEmptied);
    }

    void OnFilled(SelectEnterEventArgs args) => SetColor(filledColor);
    void OnEmptied(SelectExitEventArgs args) => SetColor(emptyColor);

    void SetColor(Color c)
    {
        if (indicator != null) indicator.material.color = c;
    }
}