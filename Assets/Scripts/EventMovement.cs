using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEditor;
using Unity.VisualScripting;

public class EventMovement : MonoBehaviour
{
    protected Rigidbody rb;
    private Renderer mr;
    private Material originalMaterial;
    [SerializeField] private Material collectibleMaterial;
    public float force = 10.0f;
    public float horizSpeed = 10.0f;
    public float forceDefault = 10.0f;
    public GameObject collectedPopup;
    protected Vector2 moveInput;
    private bool canJump = true;
    public float jumpTime = 1.2f;
    public float trampolineTimer = 3.0f;
    public float downForce = 10.0f;
    public float rampModifier = 20.0f;
    [SerializeField] private float movementSmoothing = 12.0f;
    private Vector3 smoothedMoveVelocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mr = GetComponentInChildren<Renderer>();
        if (mr != null)
        {
            originalMaterial = mr.sharedMaterial;
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // FixedUpdate is called once per frame
    void FixedUpdate()
    {
        Vector3 inputMove = new Vector3(moveInput.x, 0.0f, moveInput.y);
        inputMove = Vector3.ClampMagnitude(inputMove, 1.0f);

        Vector3 targetVelocity = inputMove * horizSpeed;
        float blend = 1.0f - Mathf.Exp(-movementSmoothing * Time.fixedDeltaTime);

        smoothedMoveVelocity = Vector3.Lerp(smoothedMoveVelocity, targetVelocity, blend);

        rb.MovePosition(rb.position + smoothedMoveVelocity * Time.fixedDeltaTime);
        // Vector3 move = new Vector3(moveInput.x, 0.0f, moveInput.y);
        // rb.MovePosition(transform.position + move * horizSpeed * Time.fixedDeltaTime);
    }

    public void OnJump()
    {
        if (canJump == true) {
            rb.AddForce(Vector3.up * force, ForceMode.Impulse);
            canJump = false;
            StartCoroutine(ResetJump(jumpTime));
        }
    }

    public void OnJumpEnded()
    {
        rb.AddForce(Vector3.down * downForce, ForceMode.Impulse);
    }

    private IEnumerator ResetJump(float timer)
    {
        yield return new WaitForSeconds(timer);
        canJump = true;
    }

    void OnMove(InputValue input)
    {
        moveInput = input.Get<Vector2>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            if (mr == null)
            {
                Debug.LogError("PlayerMovement could not find a Renderer on this object or its children.", this);
                return;
            }

            if (collectibleMaterial == null)
            {
                Debug.LogError("Assign a collectible material to PlayerMovement.", this);
                return;
            }

            if (FindAnyObjectByType<ScoreKeeper>().score < 4){
                StartCoroutine(ShowCollectibleEffect());
            }
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Ramp"))
        {
            force = rampModifier;
            rb.freezeRotation = false;
        }

        if (other.gameObject.CompareTag("Trampoline"))
        {
            canJump = false;
            StartCoroutine(ResetJump(trampolineTimer));
        }
    }

    void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("Ramp"))
        {
            rb.freezeRotation = true;
            rb.rotation = Quaternion.Euler(0,0,0);
            StartCoroutine(StopRampBoost());
        }
    }

    IEnumerator StopRampBoost()
    {
        yield return new WaitForSeconds(1.0f);
        force = forceDefault;
    }

    IEnumerator ShowCollectibleEffect()
    {
        mr.material = collectibleMaterial;
        collectedPopup.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        collectedPopup.SetActive(false);
        mr.material = originalMaterial;
    } 
}
