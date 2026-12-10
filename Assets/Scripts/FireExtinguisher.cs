using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class FireExtinguisher : MonoBehaviour
{
    [SerializeField] Transform nozzle;
    [SerializeField] ParticleSystem spray;
    [SerializeField] AudioSource sprayAudio;   // можно оставить пустым
    [SerializeField] float range = 3f;
    [SerializeField] float radius = 0.4f;
    [SerializeField] float charge = 30f;       // секунд работы

    XRGrabInteractable grab;
    Transform holder;
    bool spraying;
    float remaining;
    static readonly RaycastHit[] hits = new RaycastHit[16];

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        remaining = charge;
    }

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrabbed);
        grab.selectExited.AddListener(OnReleased);
        grab.activated.AddListener(OnActivated);
        grab.deactivated.AddListener(OnDeactivated);
    }

    void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrabbed);
        grab.selectExited.RemoveListener(OnReleased);
        grab.activated.RemoveListener(OnActivated);
        grab.deactivated.RemoveListener(OnDeactivated);
    }

    void OnGrabbed(SelectEnterEventArgs args) { holder = args.interactorObject.transform; }
    void OnReleased(SelectExitEventArgs args) { holder = null; StopSpray(); }
    void OnActivated(ActivateEventArgs args) { StartSpray(); }
    void OnDeactivated(DeactivateEventArgs args) { StopSpray(); }

    void StartSpray()
    {
        if (remaining <= 0f) return;
        spraying = true;
        if (spray != null) spray.Play();
        if (sprayAudio != null) sprayAudio.Play();
    }

    void StopSpray()
    {
        spraying = false;
        if (spray != null) spray.Stop();
        if (sprayAudio != null) sprayAudio.Stop();
    }

    void Update()
    {
        if (!spraying) return;

        remaining -= Time.deltaTime;
        if (remaining <= 0f) { StopSpray(); return; }

        // направляем струю туда, куда смотрит контроллер
        if (holder != null && nozzle != null)
            nozzle.rotation = Quaternion.LookRotation(holder.forward);

        int count = Physics.SphereCastNonAlloc(nozzle.position, radius, nozzle.forward,
            hits, range, ~0, QueryTriggerInteraction.Collide);

        for (int i = 0; i < count; i++)
        {
            var fire = hits[i].collider.GetComponentInParent<Fire>();
            if (fire != null) fire.Extinguish(Time.deltaTime);
        }
    }
}