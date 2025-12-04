using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SocketContainer : MonoBehaviour
{
    private Dictionary<GameObject, bool> dictOfScrews = new Dictionary<GameObject, bool>();
    private Dictionary<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor, InteractionLayerMask> dictOfSocketInteractors = new Dictionary<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor, InteractionLayerMask>();
    private List<SocketManager> listOfSocketManagers = new List<SocketManager>();

    private Rigidbody containerRB;
    public bool attachingEnabled = false;
    public bool grabbingEnabled = true;

    private InteractionLayerMask permanentLayer;

    private void Awake()
    {
        containerRB = GetComponent<Rigidbody>();
    }

    void Start()
    {
        foreach (Transform child in transform)
        {
            if (child.CompareTag("screw"))
            {
                dictOfScrews.Add(child.gameObject, true);
            }
            else
            {
                var socketManager = child.GetComponent<SocketManager>();
                if (socketManager != null)
                    listOfSocketManagers.Add(socketManager);

                var socketInteractor = child.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor>();
                if (socketInteractor != null)
                    dictOfSocketInteractors.Add(socketInteractor, socketInteractor.interactionLayers);
            }
        }

        SetSocketsState(false);
    }

    public void ChangeStateOfScrew(GameObject snapCollider, bool state)
    {
        if (dictOfScrews.ContainsKey(snapCollider))
            dictOfScrews[snapCollider] = state;

        CheckIfGrabbingEnabled();

        if (grabbingEnabled)
        {
            containerRB.useGravity = true;
            containerRB.isKinematic = false;
        }
        else
        {
            containerRB.useGravity = false;
            containerRB.isKinematic = true;
        }

        SetSocketsState(attachingEnabled);
    }

    private void CheckIfGrabbingEnabled()
    {
        bool localGrabbingEnabled = true;
        bool localAttachingEnabled = false;

        foreach (var kvp in dictOfScrews)
        {
            localGrabbingEnabled = localGrabbingEnabled && kvp.Value;
            localAttachingEnabled = localAttachingEnabled || kvp.Value;
        }

        grabbingEnabled = localGrabbingEnabled;
        attachingEnabled = localAttachingEnabled;
    }

    public void SetSocketsState(bool currentState)
    {
        for (int i = 0; i < listOfSocketManagers.Count; i++)
        {
            listOfSocketManagers[i].isActive = currentState;

            var interactor = dictOfSocketInteractors.Keys.ElementAt(i);

            if (!currentState)
                interactor.interactionLayers = 0;
            else
                interactor.interactionLayers = dictOfSocketInteractors[interactor];
        }
    }

    void Update()
    {
        // Opcional: lógica por frame si necesitas depurar o extender
    }
}
