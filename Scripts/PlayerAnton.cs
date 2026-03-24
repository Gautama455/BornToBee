//using System.Collections;
//using System.Linq;
//using UnityEngine;

//[RequireComponent(typeof(AudioSource))]
//public class PlayerAnton : MonoBehaviour
//{
//    public static PlayerAnton Instance { get; private set; }

//    private const string ANIM_IDLE = "Idle";
//    private const string ANIM_WALK = "Walk";
//    private const string LAYER_INTERACTABLE = "Interactable";
//    private const string TAG_PICKABLE = "Pickable";
//    private const string TAG_SITTING = "Sitting";
//    private const string TAG_MOVEIN = "MoveIn";
//    private const float VERTICAL_VELOCITY_DOWN_THRESHOLD = -0.1f;
//    private const float VERTICAL_VELOCITY_UP_THRESHOLD = 0.1f;
//    private const float VERTICAL_SPEED_GROUND = -3f;

//    [Header("References")]
//    public InteractionManager interactionManager;
//    public GameObject walkModel;
//    public GameObject idleModel;

//    [SerializeField, Range(0, 1)] private float stepLength = 0.4f;
//    [SerializeField] private CharacterController characterController;
//    [SerializeField] private LayerMask groundLayer;
//    [SerializeField] private AudioClip[] walkSounds;
//    [SerializeField] private GameObject tipPrefab;

//    [Header("Movement Settings")]
//    [SerializeField] private float maxSpeed = 3f;
//    [SerializeField] private float smoothRotationTime = 0.3f;
//    [SerializeField] private float speedStep = 0.1f;
//    [SerializeField] private float fallingAcceleration = 15f;
//    [SerializeField] private float timeToFall = 0.25f;
//    [SerializeField] private float verticalSpeedInfluence = 1f;
//    [SerializeField] private float slopeStepInfluence = 1f;
//    [SerializeField, Range(0.1f, 1f)] private float minStepPause = 0.2f;

//    private enum Character
//    {
//        DefaultRobot,
//        BigRobot,
//        SpiderRobot
//    }
//    [SerializeField] private Character currentCharacter = Character.DefaultRobot;

//    [HideInInspector] public Vector3 initialPosition;
//    [HideInInspector] public Vector3 initialRotation;



//    private GameObject currentModel;
//    private float currentSpeed;
//    private float verticalSpeed;
//    private float smoothRotationVelocity;
//    private Vector3 moveInput;
//    private float currentTimeToFall;
//    private AudioSource audioSource;
//    private Coroutine walkSoundCoroutine;
//    private Vector3 lastMoveDirection;
//    private float walkTimeCounter = 0f;
//    private GameObject tipObject;
//    private GameObject useTipObject;
//    private GameObject moveInTipObject;
//    private Camera mainCamera;
//    private Canvas mainCanvas;

//    private void Awake()
//    {
//        if (mainCamera == null) mainCamera = Camera.main;

//        if (Instance == null)
//        {
//            Instance = this;
//            InitializePlayer();
//        }
//        else
//        {
//            Destroy(gameObject);
//            return;
//        }

//        audioSource = GetComponent<AudioSource>();
//        mainCanvas = FindAnyObjectByType<Canvas>();
//        ChangeModel(idleModel);
//    }

//    private void Update()
//    {
//        if (transform.parent == null)
//            ProcessMovement();

//        ProcessInteraction();
//    }

//    public void ChangeModel(GameObject model)
//    {
//        if (currentModel == model) return;
//        currentModel = model;
//        idleModel.SetActive(currentModel == idleModel);
//        walkModel.SetActive(currentModel == walkModel);

//        Animator animator = currentModel.GetComponent<Animator>();
//        if (animator != null)
//        {
//            animator.Play(currentModel == idleModel ? ANIM_IDLE : ANIM_WALK);
//        }
//    }

//    private void InitializePlayer()
//    {
//        initialPosition = transform.position;
//        initialRotation = transform.eulerAngles;
//    }

//    private void ProcessMovement()
//    {
//        float horizontal = Input.GetAxisRaw("Horizontal");
//        float vertical = Input.GetAxisRaw("Vertical");

//        Vector3 inputDirection = new Vector3(horizontal, 0, vertical).normalized;
//        Vector3 groundNormal = GetGroundNormal();

//        moveInput = Vector3.zero;

//        if (inputDirection.magnitude > 0.1f)
//        {
//            ChangeModel(walkModel);
//            UpdateSpeed(true);

//            if (currentCharacter != Character.SpiderRobot)
//            {
//                RotateToCameraDirection(inputDirection);
//                moveInput = Quaternion.Euler(0, mainCamera.transform.eulerAngles.y, 0) * inputDirection;
//            }
//            else
//            {
//                RotateToSide();
//                float verticalAxis = Input.GetAxisRaw("Vertical");
//                if (Mathf.Abs(verticalAxis) > Mathf.Epsilon)
//                    moveInput = mainCamera.transform.forward * verticalAxis;
//            }

//            lastMoveDirection = moveInput - Vector3.Project(moveInput, groundNormal);

//            if (walkSoundCoroutine == null && walkSounds != null && walkSounds.Length > 0)
//            {
//                walkSoundCoroutine = StartCoroutine(PlayWalkSounds());
//            }

//            walkTimeCounter += Time.deltaTime;
//        }
//        else
//        {
//            ChangeModel(idleModel);
//            UpdateSpeed(false);
//            moveInput = Vector3.zero;
//            lastMoveDirection = Vector3.zero;
//            walkTimeCounter = 0f;
//        }

//        Vector3 moveDirection = moveInput - Vector3.Project(moveInput, groundNormal);
//        ApplyMovement(moveDirection);
//    }

//    private IEnumerator PlayWalkSounds()
//    {
//        if (!characterController.isGrounded)
//        {
//            walkSoundCoroutine = null;
//            yield break;
//        }

//        while (true)
//        {
//            if (walkSounds.Length == 0) yield break;

//            audioSource.clip = walkSounds[Random.Range(0, walkSounds.Length)];
//            audioSource.Play();

//            float elapsedTime = 0f;

//            while (elapsedTime < stepLength)
//            {
//                float velocityMagnitude = characterController.velocity.magnitude;
//                float verticalSpeedFactor = Mathf.Abs(characterController.velocity.y) / maxSpeed * verticalSpeedInfluence;
//                float steadySpeed = maxSpeed;

//                if (verticalSpeedFactor > 0.1f)
//                {
//                    float discriminant = 1f + 4f * verticalSpeedFactor * speedStep;
//                    steadySpeed = (1f + Mathf.Sqrt(discriminant)) / (2f * verticalSpeedFactor);
//                    steadySpeed = Mathf.Min(steadySpeed, maxSpeed * 0.7f);
//                }

//                float effectiveSpeed = (walkTimeCounter <= 0.1f || velocityMagnitude < 0.1f)
//                    ? steadySpeed * lastMoveDirection.magnitude
//                    : velocityMagnitude;

//                float speedFactor;
//                float delay;

//                if (verticalSpeedFactor <= 0.1f)
//                {
//                    speedFactor = currentSpeed > 0.01f ? maxSpeed / currentSpeed : 1f;
//                    delay = effectiveSpeed > 0.01f ? stepLength * speedFactor : stepLength;
//                }
//                else
//                {
//                    speedFactor = currentSpeed > 0.01f ? currentSpeed / maxSpeed : 1f;
//                    float slopeInfluence = 1f + verticalSpeedFactor * slopeStepInfluence;
//                    delay = effectiveSpeed > 0.01f ? stepLength * speedFactor * slopeInfluence : stepLength * slopeInfluence;
//                    delay = Mathf.Max(delay, minStepPause);
//                }

//                elapsedTime += Time.deltaTime / delay;
//                yield return null;
//            }
//        }
//    }

//    private Vector3 GetGroundNormal()
//    {
//        RaycastHit[] hits = Physics.RaycastAll(transform.position, Vector3.down, 1f, groundLayer);
//        if (hits.Length > 0)
//        {
//            return hits.OrderBy(hit => hit.distance).First().normal;
//        }
//        return Vector3.up;
//    }

//    private void UpdateSpeed(bool isMoving)
//    {
//        float verticalFactor = Mathf.Clamp01(1f - (Mathf.Abs(characterController.velocity.y) * verticalSpeedInfluence) / maxSpeed);
//        float speedMultiplier = 1f;

//        if (characterController.velocity.y < VERTICAL_VELOCITY_DOWN_THRESHOLD)
//        {
//            speedMultiplier = verticalSpeedInfluence;
//        }
//        else if (characterController.velocity.y > VERTICAL_VELOCITY_UP_THRESHOLD)
//        {
//            speedMultiplier = 1f / verticalSpeedInfluence;
//        }

//        float targetSpeed = isMoving ? maxSpeed * verticalFactor * speedMultiplier : 0f;
//        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, speedStep);
//    }

//    private void RotateToCameraDirection(Vector3 direction)
//    {
//        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCamera.transform.eulerAngles.y;
//        float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref smoothRotationVelocity, smoothRotationTime);
//        transform.eulerAngles = new Vector3(0, smoothAngle, 0);
//    }

//    private void RotateToSide()
//    {
//        if (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) return;
//        float vertical = Input.GetAxisRaw("Vertical");
//        float horizontal = Input.GetAxisRaw("Horizontal");
//        float modifier = vertical < 0 ? -1 : 1;
//        float multiplier = vertical != 0 ? 0.5f : 1f;
//        transform.eulerAngles += new Vector3(0, horizontal * modifier * multiplier, 0);
//    }

//    private void ApplyMovement(Vector3 moveDirection)
//    {
//        if (!enabled || !gameObject.activeInHierarchy) return;

//        if (characterController.isGrounded)
//        {
//            currentTimeToFall = timeToFall;
//            Vector3 move = moveDirection * currentSpeed * Time.deltaTime + Vector3.up * CalculateVerticalForce() * Time.deltaTime;
//            characterController.Move(move);
//        }
//        else
//        {
//            currentTimeToFall -= Time.deltaTime;
//            Vector3 horizontalMove = currentTimeToFall > 0 ? moveDirection : Vector3.zero;
//            Vector3 move = horizontalMove * currentSpeed * Time.deltaTime + Vector3.up * CalculateVerticalForce() * Time.deltaTime;
//            characterController.Move(move);
//        }
//    }

//    private float CalculateVerticalForce()
//    {
//        if (characterController.isGrounded)
//        {
//            verticalSpeed = VERTICAL_SPEED_GROUND;
//        }
//        else
//        {
//            verticalSpeed -= fallingAcceleration * Time.deltaTime;
//        }
//        return verticalSpeed;
//    }

//    private void ProcessInteraction()
//    {
//        RaycastHit[] hits = Physics.RaycastAll(transform.position + Vector3.up * 0.5f, mainCamera.transform.forward, 10f);
//        GameObject lookedAtObject = hits.OrderBy(hit => hit.distance).FirstOrDefault().collider?.gameObject;

//        bool isInteractable = lookedAtObject != null && lookedAtObject.layer == LayerMask.NameToLayer(LAYER_INTERACTABLE);
//        bool isValidTag = lookedAtObject != null && lookedAtObject.tag != TAG_PICKABLE && lookedAtObject.tag != TAG_SITTING;

//        if (isInteractable && isValidTag && interactionManager.GetClosestInteractable(transform.position).Contains(lookedAtObject))
//        {
//            if (lookedAtObject.tag == TAG_MOVEIN)
//            {
//                if (moveInTipObject != null) Destroy(moveInTipObject);
//                tipObject = lookedAtObject;
//                if (mainCanvas != null)
//                {
//                    moveInTipObject = Instantiate(tipPrefab, mainCanvas.transform.position, Quaternion.identity, mainCanvas.transform);
//                }
//                if (Input.GetKeyDown(KeyCode.Q))
//                {
//                    tipObject = null;
//                    if (moveInTipObject != null) Destroy(moveInTipObject);
//                    interactionManager.TryUse();
//                }
//                return;
//            }
//            else if (lookedAtObject.GetComponent<ActionInteraction>()?.isActive == true)
//            {
//                if (tipObject != lookedAtObject)
//                {
//                    if (moveInTipObject != null) Destroy(moveInTipObject);
//                    if (useTipObject != null) Destroy(useTipObject);
//                    tipObject = lookedAtObject;
//                    if (mainCanvas != null)
//                    {
//                        useTipObject = Instantiate(tipPrefab, mainCanvas.transform.position, Quaternion.identity, mainCanvas.transform);
//                    }
//                }
//            }
//            else if (tipObject != null)
//            {
//                tipObject = null;
//                if (useTipObject != null) Destroy(useTipObject);
//                Debug.Log("Interaction tip cleared");
//            }
//        }
//        else
//        {
//            tipObject = null;
//            if (useTipObject != null) Destroy(useTipObject);
//            if (moveInTipObject != null) Destroy(moveInTipObject);
//        }

//        if (Input.GetKeyDown(KeyCode.E))
//        {
//            interactionManager.TryUse();
//        }
//    }

//    //private void OnTriggerStay(Collider other)
//    //{
//    //    AnyTriggerOld anyTrigger = other.GetComponent<AnyTriggerOld>();
//    //    if (anyTrigger != null && interactionManager.inTrigger != anyTrigger.triggerName)
//    //    {
//    //        interactionManager.inTrigger = anyTrigger.triggerName;
//    //    }
//    //}

//    private void OnTriggerExit(Collider other)
//    {
//        interactionManager.inTrigger = string.Empty;
//    }
//}
