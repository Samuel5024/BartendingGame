using UnityEngine;
using TMPro;

public class Interact : MonoBehaviour
{
    [SerializeField] private float interactionDistance = 3f;

    [HideInInspector]
    public bool hover = false;
    public GameObject InteractionUI;
    public GameObject CrosshairUI;
    private TextMeshProUGUI dispText;
    [System.NonSerialized]
    public string message = "";
    [System.NonSerialized]
    public GameObject currentObj = null;
    private Transform storedIntObj;

    private void Start()
    {
        if (InteractionUI != null)
        {
            dispText = InteractionUI.GetComponent<TextMeshProUGUI>();
            if (dispText != null)
            {
                dispText.text = "";
            }
        }

        if (CrosshairUI != null)
        {
            CrosshairUI.SetActive(true);
        }
    }

    private void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, interactionDistance))
        {
            Transform interactable = FindInteractableRoot(hit.transform);
            if (interactable != null)
            {
                if (storedIntObj != interactable)
                {
                    ClearStoredInteractable();
                    storedIntObj = interactable;
                    message = "";
                }

                currentObj = interactable.gameObject;
                interactable.SendMessage("Hovering", SendMessageOptions.DontRequireReceiver);
                SetInteractionText(message);
                hover = true;

                if (Input.GetButtonDown("Interact"))
                {
                    interactable.SendMessage("Interacting", SendMessageOptions.DontRequireReceiver);
                }

                if (Input.GetButtonDown("Squint"))
                {
                    interactable.SendMessage("Looking", SendMessageOptions.DontRequireReceiver);
                }

                return;
            }
        }

        ClearStoredInteractable();
        currentObj = null;
        hover = false;
        message = "";
        SetInteractionText("");
    }

    private Transform FindInteractableRoot(Transform candidate)
    {
        while (candidate != null)
        {
            if (candidate.CompareTag("Interactable"))
            {
                return candidate;
            }

            candidate = candidate.parent;
        }

        return null;
    }

    private void ClearStoredInteractable()
    {
        if (storedIntObj != null)
        {
            storedIntObj.SendMessage("UnHover", SendMessageOptions.DontRequireReceiver);
            storedIntObj = null;
        }
    }

    private void SetInteractionText(string text)
    {
        if (dispText != null)
        {
            dispText.text = text;
        }
    }
}
