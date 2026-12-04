using UnityEngine;

public class GrabbableObject : MonoBehaviour
{
    public bool beingCarried = false;
    private Rigidbody rb;
    private RigidbodyConstraints originalConstraints;
    public Transform HoldPos;
    public float throwSpeed = 200;
    public Renderer rend;
    private Color originColor;
    private bool over = false;
    public Color targetColor = Color.yellow;
    private GameObject MainCam;
    private Interact interactable;
    public string[] prompts = { " Grab Object", "" };
    private bool rotating = false;
    private Quaternion rotateBy;
    public MouseLook[] mouseLook;
    private Vector3 originPos;
    private Quaternion originRot;
    public bool canReturn = true;
    private bool objectReset = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originalConstraints = rb.constraints;
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            MainCam = mainCamera.gameObject;
            interactable = mainCamera.GetComponent<Interact>();
        }

        if (rend == null)
        {
            rend = GetComponent<Renderer>();
        }

        if (rend != null)
        {
            originColor = rend.material.color;
        }

        originPos = transform.position;
        originRot = transform.rotation;
    }

    public void Hovering()
    {
        over = true;
        if (!beingCarried && interactable != null && prompts != null && prompts.Length > 0)
        {
            interactable.message = prompts[0];
        }
    }

    public void UnHover()
    {
        over = false;
    }

    public void Interacting()
    {
        if (beingCarried)
        {
            Drop();
            return;
        }

        if (rb == null)
        {
            Debug.LogError($"{nameof(GrabbableObject)} on {name} requires a Rigidbody.", this);
            return;
        }

        if (HoldPos == null && MainCam != null)
        {
            Transform grabPoint = MainCam.transform.Find("ObjectGrabPoint");
            if (grabPoint != null)
            {
                HoldPos = grabPoint;
            }
        }

        if (HoldPos == null)
        {
            Debug.LogError($"{nameof(GrabbableObject)} on {name} needs a HoldPos reference.", this);
            return;
        }

        objectReset = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        transform.SetParent(HoldPos, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        beingCarried = true;

        if (interactable != null)
        {
            if (prompts != null && prompts.Length > 1)
            {
                interactable.message = prompts[1];
            }

            if (interactable.CrosshairUI != null)
            {
                interactable.CrosshairUI.SetActive(true);
            }
        }
    }

    private void Drop()
    {
        beingCarried = false;
        rotating = false;
        transform.SetParent(null, true);

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.WakeUp();
            if (HoldPos != null)
            {
                rb.AddForce(HoldPos.forward * throwSpeed);
            }
        }

        SetMouseLookEnabled(true);

        if (interactable != null && interactable.CrosshairUI != null)
        {
            interactable.CrosshairUI.SetActive(true);
        }
    }

    public void RelativeRotate(float rotateLeftRight, float rotateUpDown)
    {
        float sensitivity = 5f;
        if (MainCam == null)
        {
            return;
        }

        Vector3 relativeUp = MainCam.transform.TransformDirection(Vector3.up);
        Vector3 relativeRight = MainCam.transform.TransformDirection(Vector3.right);
        Vector3 objectRelativeUp = transform.InverseTransformDirection(relativeUp);
        Vector3 objectRelativeRight = transform.InverseTransformDirection(relativeRight);

        float scale = Mathf.Max(Mathf.Abs(transform.localScale.x), 0.001f);
        rotateBy = Quaternion.AngleAxis(rotateLeftRight / scale * sensitivity, objectRelativeUp)
            * Quaternion.AngleAxis(-rotateUpDown / scale * sensitivity, objectRelativeRight);
    }

    private void FixedUpdate()
    {
        if (rotating)
        {
            transform.localRotation *= rotateBy;
        }

        if (!beingCarried)
        {
            if (rend != null && over)
            {
                rend.material.color = Color.Lerp(rend.material.color, targetColor, Time.deltaTime * 4);
            }
            else if (rend != null)
            {
                rend.material.color = Color.Lerp(rend.material.color, originColor, Time.deltaTime * 4);
            }

            ReturnToOrigin();
        }
        else
        {
            if (rend != null)
            {
                rend.material.color = originColor;
            }
        }

    }

    private void Update()
    {
        if (beingCarried)
        {
            if (Input.GetButtonDown("Squint") && !rotating)
            {
                SetMouseLookEnabled(false);
                rotating = true;
            }
            if (Input.GetButton("Squint"))
            {
                RelativeRotate(-Input.GetAxis("Mouse X") * 5, -Input.GetAxis("Mouse Y") * 5);
            }
            if(Input.GetButtonUp("Squint") && rotating)
            {
                SetMouseLookEnabled(true);
                rotating = false;
            }
        }    
    }

    private void SetMouseLookEnabled(bool enabled)
    {
        if (mouseLook == null)
        {
            return;
        }

        for (int i = 0; i < mouseLook.Length; i++)
        {
            if (mouseLook[i] != null)
            {
                mouseLook[i].working = enabled;
            }
        }
    }

    private void ReturnToOrigin()
    {
        if (!canReturn || objectReset)
        {
            return;
        }

        if (Vector3.Distance(originPos, transform.position) <= 0.25f)
        {
            rb.isKinematic = true;
            transform.position = originPos;
            transform.rotation = originRot;
            rb.isKinematic = false;
            objectReset = true;
        }
    }

}
