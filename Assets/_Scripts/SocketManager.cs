using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SocketManager : MonoBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor socketInteractor = null;
    public bool isActive = true;
    private SocketContainer socketContainer;

    private void Awake()
    {
        socketInteractor = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor>();

        // Suscribirse a los nuevos eventos (no obsoletos)
        socketInteractor.selectEntered.AddListener(OnSelectEnteredHandler);
        socketInteractor.selectExited.AddListener(OnSelectExitedHandler);

        // Si este socket tiene un padre con SocketContainer, lo guardamos
        socketContainer = GetComponentInParent<SocketContainer>();
    }

    private void OnDestroy()
    {
        if (socketInteractor != null)
        {
            socketInteractor.selectEntered.RemoveListener(OnSelectEnteredHandler);
            socketInteractor.selectExited.RemoveListener(OnSelectExitedHandler);
        }
    }

    private void OnSelectEnteredHandler(SelectEnterEventArgs args)
    {
        if (CompareTag("screw") && socketContainer != null)
        {
            socketContainer.ChangeStateOfScrew(gameObject, false);
        }

        isActive = false;
    }

    private void OnSelectExitedHandler(SelectExitEventArgs args)
    {
        // Importante: ignorar cancelaciones automáticas (nuevo comportamiento del toolkit)
        if (args.isCanceled)
            return;

        if (CompareTag("screw") && socketContainer != null)
        {
            socketContainer.ChangeStateOfScrew(gameObject, true);
        }

        isActive = true;
    }
}
