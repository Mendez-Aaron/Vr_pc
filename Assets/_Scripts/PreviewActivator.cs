using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PreviewActivator : MonoBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable = null;
    private PreviewManager previewManager = null;
    private Collider boxCollider;

    private void Awake()
    {
        previewManager = GameObject.Find("GameManager").GetComponent<PreviewManager>();
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        // Eventos actualizados (no obsoletos)
        grabInteractable.selectEntered.AddListener(OnSelectEnteredHandler);
        grabInteractable.selectExited.AddListener(OnSelectExitedHandler);

        boxCollider = GetComponent<Collider>();
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnSelectEnteredHandler);
            grabInteractable.selectExited.RemoveListener(OnSelectExitedHandler);
        }
    }

    private void OnSelectEnteredHandler(SelectEnterEventArgs args)
    {
        // Evita comparaciones innecesarias si el objeto es el mismo tipo
        if (args.interactorObject.transform.gameObject.CompareTag(gameObject.tag))
            return;

        boxCollider.isTrigger = true;
        previewManager.SetPreviewOn(gameObject);
    }

    private void OnSelectExitedHandler(SelectExitEventArgs args)
    {
        // Evitar ejecutar si el evento fue cancelado
        if (args.isCanceled)
            return;

        if (args.interactorObject.transform.gameObject.CompareTag(gameObject.tag))
            return;

        boxCollider.isTrigger = false;
        previewManager.SetPreviewOff();
    }
}
