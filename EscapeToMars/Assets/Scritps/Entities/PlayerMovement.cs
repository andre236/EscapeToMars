using Entities;
using Managers;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private GameObject _flag;

    private Rigidbody2D _playerRB;
    private Transform _initialPosition;

    [SerializeField]
    private LayerMask _permissionLayersMovement;

    private Vector2 _movementVector;
    private Vector2 _rbPlayerPositionRoundX;
    private Vector2 _rbPlayerPositionRoundY;

    private Vector2 _startTouchPosition;
    private int _swipeFingerId;
    private bool _isTrackingSwipe;

#if UNITY_EDITOR
    private Vector2 _mouseSwipeStartPosition;
    private bool _isTrackingMouseSwipe;
#endif

    private Player _player;

    private const float MinimumSwipeDistance = 50f;

    public int MovementSpeed { get; private set; } = 5;

    public bool IsMovingByArrow { get; private set; } = false;
    public bool IsTeleporting { get; private set; } = false;
    public bool RequestToMoveUp { get; private set; }
    public bool RequestToMoveDown { get; private set; }
    public bool RequestToMoveLeft { get; private set; }
    public bool RequestToMoveRight { get; private set; }
    public bool CantMove { get; private set; } = false;

    private void Awake()
    {
        _flag = GameObject.FindGameObjectWithTag("Flag");
        _player = GetComponent<Player>();
        _playerRB = GetComponent<Rigidbody2D>();
        _initialPosition = GameObject.Find("StartPositionPlayer").GetComponent<Transform>();
    }

    void Start()
    {
        transform.position = _initialPosition.transform.position;
        transform.position = new Vector2(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));

    }

    void Update()
    {
        bool CanMove = !_player.IsDead && !GameManager.Instance.IsLoadingStep && !GameManager.Instance.Win && GameManager.Instance.GameStarted && !IsMovingByArrow && !IsTeleporting && !CantMove;

        if (CanMove)
        {
            ControlToMove();
        }
    }

    void FixedUpdate()
    {
        if (!_player.IsDead && !GameManager.Instance.IsLoadingStep && !GameManager.Instance.Win && GameManager.Instance.GameStarted && !IsTeleporting)
        {
            ToMove();
        }

        if (GameManager.Instance.Win)
        {
            MoveToFlag();
        }
    }

    private void OnEnable()
    {
        _flag = GameObject.FindGameObjectWithTag("Flag");
        _player = GetComponent<Player>();
        _playerRB = GetComponent<Rigidbody2D>();
        _initialPosition = GameObject.Find("StartPositionPlayer").GetComponent<Transform>();
    }

    void ToMove()
    {
        _rbPlayerPositionRoundX = new Vector3(Mathf.Round(_playerRB.position.x), _playerRB.position.y);
        _rbPlayerPositionRoundY = new Vector3(_playerRB.position.x, Mathf.Round(_playerRB.position.y));

        _playerRB.MovePosition(_playerRB.position + _movementVector * MovementSpeed * Time.fixedDeltaTime);
    }

    public void MoveToFlag()
    {
        transform.position = Vector2.MoveTowards(gameObject.transform.position, _flag.transform.position, 2 * Time.fixedDeltaTime);
    }


    public void MoveUpPlayer()
    {
        RequestToMoveUp = true;
        RequestToMoveDown = false;
        RequestToMoveRight = false;
        RequestToMoveLeft = false;
    }

    public void MoveDownPlayer()
    {
        RequestToMoveUp = false;
        RequestToMoveDown = true;
        RequestToMoveRight = false;
        RequestToMoveLeft = false;
    }

    public void MoveRightPlayer()
    {
        RequestToMoveUp = false;
        RequestToMoveDown = false;
        RequestToMoveRight = true;
        RequestToMoveLeft = false;
    }

    public void MoveLeftPlayer()
    {
        RequestToMoveUp = false;
        RequestToMoveDown = false;
        RequestToMoveRight = false;
        RequestToMoveLeft = true;
    }

    public void ControlToMove()
    {
        var rayCastUpA = Physics2D.Raycast(new Vector2(transform.position.x + -0.25f, transform.position.y), Vector2.up, 0.6f, _permissionLayersMovement);
        var rayCastUpB = Physics2D.Raycast(new Vector2(transform.position.x + 0.25f, transform.position.y), Vector2.up, 0.6f, _permissionLayersMovement);

        var rayCastDownA = Physics2D.Raycast(new Vector2(transform.position.x + -0.25f, transform.position.y), Vector2.down, 0.6f, _permissionLayersMovement);
        var rayCastDownB = Physics2D.Raycast(new Vector2(transform.position.x + 0.25f, transform.position.y), Vector2.down, 0.6f, _permissionLayersMovement);

        var rayCastRightA = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y + 0.16f), Vector2.right, 0.6f, _permissionLayersMovement);
        var rayCastRightB = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y + -0.28f), Vector2.right, 0.6f, _permissionLayersMovement);

        var rayCastLeftA = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y + 0.16f), Vector2.left, 0.6f, _permissionLayersMovement);
        var rayCastLeftB = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y + -0.28f), Vector2.left, 0.6f, _permissionLayersMovement);

        bool ConditionsPlayerToMove = !_player.IsDead && !GameManager.Instance.IsLoadingStep;

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S) && ConditionsPlayerToMove)
        {
            RequestToMoveDown = true;
            RequestToMoveUp = false;
            RequestToMoveRight = false;
            RequestToMoveLeft = false;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) && ConditionsPlayerToMove)
        {
            RequestToMoveUp = true;
            RequestToMoveDown = false;
            RequestToMoveRight = false;
            RequestToMoveLeft = false;
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D) && ConditionsPlayerToMove)
        {
            RequestToMoveRight = true;
            RequestToMoveUp = false;
            RequestToMoveDown = false;
            RequestToMoveLeft = false;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A) && ConditionsPlayerToMove)
        {
            RequestToMoveLeft = true;
            RequestToMoveRight = false;
            RequestToMoveUp = false;
            RequestToMoveDown = false;
        }

        ReadSwipeInput(ConditionsPlayerToMove);

        if (RequestToMoveDown && rayCastDownA.collider == null && rayCastDownB.collider == null)
        {
            MoveToDirection("down");
            RequestToMoveDown = false;
        }

        if (RequestToMoveUp && rayCastUpA.collider == null && rayCastUpB.collider == null)
        {
            MoveToDirection("up");
            RequestToMoveUp = false;
        }

        if (RequestToMoveLeft && rayCastLeftA.collider == null && rayCastLeftB.collider == null)
        {
            MoveToDirection("left");
            RequestToMoveLeft = false;
        }

        if (RequestToMoveRight && rayCastRightA.collider == null && rayCastRightB.collider == null)
        {
            MoveToDirection("right");
            RequestToMoveRight = false;
        }

    }

    private void ReadSwipeInput(bool canMove)
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            if (touch.phase == TouchPhase.Began)
            {
                _swipeFingerId = touch.fingerId;
                _startTouchPosition = touch.position;
                _isTrackingSwipe = true;
                continue;
            }

            if (!_isTrackingSwipe || touch.fingerId != _swipeFingerId)
            {
                continue;
            }

            if (touch.phase == TouchPhase.Canceled)
            {
                _isTrackingSwipe = false;
                continue;
            }

            if (touch.phase != TouchPhase.Ended)
            {
                continue;
            }

            _isTrackingSwipe = false;
            Vector2 swipeDelta = touch.position - _startTouchPosition;
            RequestMovementFromSwipe(swipeDelta, canMove);
        }

#if UNITY_EDITOR
        ReadMouseSwipeInput(canMove);
#endif
    }

    private void RequestMovementFromSwipe(Vector2 swipeDelta, bool canMove)
    {
        if (!canMove || swipeDelta.magnitude < MinimumSwipeDistance)
        {
            return;
        }

        if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
        {
            if (swipeDelta.x < 0)
            {
                MoveLeftPlayer();
            }
            else
            {
                MoveRightPlayer();
            }
        }
        else if (swipeDelta.y < 0)
        {
            MoveDownPlayer();
        }
        else
        {
            MoveUpPlayer();
        }
    }

#if UNITY_EDITOR
    private void ReadMouseSwipeInput(bool canMove)
    {
        if (Input.GetMouseButtonDown(0))
        {
            _mouseSwipeStartPosition = Input.mousePosition;
            _isTrackingMouseSwipe = true;
        }

        if (Input.GetMouseButtonUp(0) && _isTrackingMouseSwipe)
        {
            _isTrackingMouseSwipe = false;
            Vector2 swipeDelta = (Vector2)Input.mousePosition - _mouseSwipeStartPosition;
            RequestMovementFromSwipe(swipeDelta, canMove);
        }
    }
#endif

    public void MoveToDirection(string direction)
    {
        switch (direction)
        {
            case "up":
                _movementVector.y = 1;
                _movementVector.x = 0;
                _playerRB.position = _rbPlayerPositionRoundX;
                break;
            case "down":
                _movementVector.y = -1;
                _movementVector.x = 0;
                _playerRB.position = _rbPlayerPositionRoundX;
                break;
            case "right":
                _movementVector.x = 1;
                _movementVector.y = 0;
                _playerRB.position = _rbPlayerPositionRoundY;
                break;
            case "left":
                _movementVector.x = -1;
                _movementVector.y = 0;
                _playerRB.position = _rbPlayerPositionRoundY;
                break;
        }
    }

    public void GettingArrow(bool onArrow)
    {
        IsMovingByArrow = onArrow;
    }

    public void MoveToDestinyWithPortal(Transform destiny)
    {
        _movementVector.y = 0;
        _movementVector.x = 0;
        transform.position = new Vector2(destiny.transform.position.x, destiny.transform.position.y);
    }

    public void GettingPortal(bool onPortal)
    {
        IsTeleporting = onPortal;
        if (IsTeleporting)
        {
            RequestToMoveRight = false;
            RequestToMoveUp = false;
            RequestToMoveDown = false;
            RequestToMoveLeft = false;
        }
    }

    public void TurnOFFcontrol(bool cantMove)
    {
        CantMove = cantMove;
    }
}
