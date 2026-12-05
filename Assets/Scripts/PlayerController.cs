using UnityEngine;

/// <summary>
/// Third-person controller for 小晴. Click to lock the cursor; after that, moving
/// the mouse turns the camera without holding a button. Esc releases the cursor.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 3.6f;
    public float sprintSpeed = 6.8f;
    public float jumpSpeed = 6.2f;
    public float gravity = 18f;
    public float mouseSensitivity = 1.8f;
    public float minPitch = -25f;
    public float maxPitch = 62f;
    public float minZoom = 2.2f;
    public float maxZoom = 8.5f;
    public float defaultZoom = 4.4f;

    public Transform cameraPivot;
    public Camera playerCamera;
    public XiaoQingCharacter character;

    CharacterController cc;
    float yaw;
    float pitch = 16f;
    float zoom;
    float verticalVel;
    bool cursorLocked;
    Vector3 lastPlanarVel;

    public bool CursorLocked => cursorLocked;

    public void Setup(XiaoQingCharacter xiaoQing, Camera cam)
    {
        character = xiaoQing;
        playerCamera = cam;
        cc = GetComponent<CharacterController>();
        if (cc == null) cc = gameObject.AddComponent<CharacterController>();
        cc.height = 1.15f;
        cc.radius = 0.22f;
        cc.center = new Vector3(0f, 0.62f, 0f);
        cc.slopeLimit = 45f;
        cc.stepOffset = 0.25f;
        cc.minMoveDistance = 0f;

        zoom = defaultZoom;
        yaw = transform.eulerAngles.y;

        if (cameraPivot == null)
        {
            var pivot = new GameObject("CameraPivot");
            cameraPivot = pivot.transform;
        }
        cameraPivot.SetParent(null, true);
        if (playerCamera == null)
        {
            var camGo = new GameObject("PlayerCamera");
            playerCamera = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }
        playerCamera.transform.SetParent(cameraPivot, false);
        playerCamera.fieldOfView = 52f;
        playerCamera.nearClipPlane = 0.08f;
        playerCamera.farClipPlane = 280f;
        playerCamera.backgroundColor = new Color(0.62f, 0.82f, 0.95f);

        PlaceCamera();
        UnlockCursor();
    }

    void Update()
    {
        HandleCursor();
        HandleLook();
        HandleMove();
    }

    void LateUpdate()
    {
        PlaceCamera();
    }

    void HandleCursor()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
            return;
        }
        if (!cursorLocked && Input.GetMouseButtonDown(0))
        {
            // Click anywhere in the game view to capture the mouse.
            LockCursor();
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        cursorLocked = true;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        cursorLocked = false;
    }

    void HandleLook()
    {
        zoom = Mathf.Clamp(zoom - Input.GetAxis("Mouse ScrollWheel") * 3.2f, minZoom, maxZoom);
        if (!cursorLocked) return;

        yaw += Input.GetAxis("Mouse X") * mouseSensitivity * 10f;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity * 10f;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    void HandleMove()
    {
        if (cc == null) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        var input = new Vector3(h, 0f, v);
        if (input.sqrMagnitude > 1f) input.Normalize();

        var camFwd = playerCamera ? playerCamera.transform.forward : transform.forward;
        var camRight = playerCamera ? playerCamera.transform.right : transform.right;
        camFwd.y = 0f;
        camRight.y = 0f;
        camFwd.Normalize();
        camRight.Normalize();
        var wish = camRight * input.x + camFwd * input.z;

        bool sprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        float speed = sprint ? sprintSpeed : walkSpeed;

        bool grounded = cc.isGrounded;
        if (grounded && verticalVel < 0f) verticalVel = -1.5f;
        if (grounded && Input.GetKeyDown(KeyCode.Space))
            verticalVel = jumpSpeed;

        verticalVel -= gravity * Time.deltaTime;

        var motion = wish * speed;
        lastPlanarVel = motion;
        motion.y = verticalVel;
        cc.Move(motion * Time.deltaTime);

        if (wish.sqrMagnitude > 0.01f)
        {
            var target = Quaternion.LookRotation(wish, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, 1f - Mathf.Exp(-10f * Time.deltaTime));
        }

        if (character)
            character.Animate(new Vector3(lastPlanarVel.x, cc.velocity.y, lastPlanarVel.z), cc.isGrounded, !cc.isGrounded, Time.deltaTime);
    }

    void PlaceCamera()
    {
        if (cameraPivot == null || playerCamera == null) return;
        var target = transform.position + Vector3.up * 0.95f;
        cameraPivot.position = target;
        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);

        var desired = target - cameraPivot.forward * zoom;
        // Keep the camera from sinking into hills.
        var dir = desired - target;
        float dist = dir.magnitude;
        var dirN = dir / Mathf.Max(dist, 0.001f);
        if (Physics.SphereCast(target, 0.18f, dirN, out RaycastHit hit, dist, ~0, QueryTriggerInteraction.Ignore))
        {
            desired = target + dirN * Mathf.Max(0.4f, hit.distance - 0.2f);
        }
        playerCamera.transform.position = desired;
        playerCamera.transform.LookAt(target + Vector3.up * 0.08f);
    }
}
