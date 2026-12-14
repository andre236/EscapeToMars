using Entities;
using Managers;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Responsável por: inicialização de referências, estado do jogador
/// (intenções de movimento, teleporte, controle desligado, vitória)
/// e leitura do joystick (analógico + D-pad).
/// NÃO executa movimento — isso é papel do PlayerMovement.
/// </summary>
public class JoystickInputReader : MonoBehaviour
{
    // ---------- Inicialização ----------
    private GameObject _flag;
    private Player _player;
    private Transform _initialPosition;
    private Image _indicativeTouch;

    [Header("Deadzone do Analógico")]
    [Range(0f, 0.9f)]
    [SerializeField] private float _deadzone = 0.5f;

    [Header("Botões do D-pad (KeyCode)")]
    [SerializeField] private KeyCode _dpadUp = KeyCode.JoystickButton4;
    [SerializeField] private KeyCode _dpadDown = KeyCode.JoystickButton6;
    [SerializeField] private KeyCode _dpadLeft = KeyCode.JoystickButton7;
    [SerializeField] private KeyCode _dpadRight = KeyCode.JoystickButton5;

    [Header("Eixos do Analógico")]
    [SerializeField] private string _horizontalAxis = "Horizontal";
    [SerializeField] private string _verticalAxis = "Vertical";

    [Header("Debug")]
    [SerializeField] private bool _showDebug = false;

    // ---------- Estado do jogador ----------
    public bool IsMovingByArrow { get; private set; } = false;
    public bool IsTeleporting { get; private set; } = false;
    public bool CantMove { get; private set; } = false;

    public bool RequestToMoveUp { get; private set; }
    public bool RequestToMoveDown { get; private set; }
    public bool RequestToMoveLeft { get; private set; }
    public bool RequestToMoveRight { get; private set; }

    // ---------- Saída de input ----------
    public bool UpPressed { get; private set; }
    public bool DownPressed { get; private set; }
    public bool LeftPressed { get; private set; }
    public bool RightPressed { get; private set; }
    public Vector2 RawAxis { get; private set; }
    public Vector2 Direction { get; private set; }

    // ---------- Inicialização ----------
    private void Awake()
    {
        _flag = GameObject.FindGameObjectWithTag("Flag");
        _player = GetComponent<Player>();
        _initialPosition = GameObject.Find("StartPositionPlayer").GetComponent<Transform>();
        _indicativeTouch = GameObject.Find("TouchIndicativeImage").GetComponent<Image>();
    }

    private void OnEnable()
    {
        _flag = GameObject.FindGameObjectWithTag("Flag");
        _player = GetComponent<Player>();
        _initialPosition = GameObject.Find("StartPositionPlayer").GetComponent<Transform>();
    }

    private void Start()
    {
        // Reposiciona o jogador na posição inicial (arredondada)
        transform.position = _initialPosition.transform.position;
        transform.position = new Vector2(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.y));
    }

    // ---------- Loop ----------
    private void Update()
    {
        bool canRead = !_player.IsDead
                    && !GameManager.Instance.IsLoadingStep
                    && !GameManager.Instance.Win
                    && GameManager.Instance.GameStarted
                    && !IsMovingByArrow
                    && !IsTeleporting
                    && !CantMove;

        if (!canRead)
        {
            ClearRequests();
            return;
        }

        ReadAnalog();
        ReadDPad();
        ResolveDirection();

        if (_showDebug && Direction != Vector2.zero)
            Debug.Log($"[Joystick] Dir={Direction} Raw={RawAxis}");
    }

    // ---------- Leitura ----------
    private void ReadAnalog()
    {
        float h = Input.GetAxisRaw(_horizontalAxis);
        float v = Input.GetAxisRaw(_verticalAxis);

        if (Mathf.Abs(h) < _deadzone) h = 0f;
        if (Mathf.Abs(v) < _deadzone) v = 0f;

        RawAxis = new Vector2(h, v);
    }

    private void ReadDPad()
    {
        if (Input.GetKeyDown(_dpadUp)) RawAxis = new Vector2(RawAxis.x, 1f);
        if (Input.GetKeyDown(_dpadDown)) RawAxis = new Vector2(RawAxis.x, -1f);
        if (Input.GetKeyDown(_dpadLeft)) RawAxis = new Vector2(-1f, RawAxis.y);
        if (Input.GetKeyDown(_dpadRight)) RawAxis = new Vector2(1f, RawAxis.y);
    }

    private void ResolveDirection()
    {
        UpPressed = DownPressed = LeftPressed = RightPressed = false;
        Direction = Vector2.zero;

        if (RawAxis == Vector2.zero) return;

        if (Mathf.Abs(RawAxis.x) > Mathf.Abs(RawAxis.y))
        {
            if (RawAxis.x > 0) { RightPressed = true; Direction = Vector2.right; }
            else { LeftPressed = true; Direction = Vector2.left; }
        }
        else
        {
            if (RawAxis.y > 0) { UpPressed = true; Direction = Vector2.up; }
            else { DownPressed = true; Direction = Vector2.down; }
        }

        // Atualiza intenções (para o PlayerMovement consumir)
        if (UpPressed) MoveUpPlayer();
        if (DownPressed) MoveDownPlayer();
        if (LeftPressed) MoveLeftPlayer();
        if (RightPressed) MoveRightPlayer();
    }

    // ---------- Intenções de movimento ----------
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

    public void ClearRequests()
    {
        RequestToMoveUp = false;
        RequestToMoveDown = false;
        RequestToMoveLeft = false;
        RequestToMoveRight = false;
    }

    // ---------- Comportamentos de estado ----------
    public void MoveToDestinyWithPortal(Transform destiny)
    {
        transform.position = new Vector2(destiny.transform.position.x, destiny.transform.position.y);
    }

    public void GettingArrow(bool onArrow)
    {
        IsMovingByArrow = onArrow;
    }

    public void GettingPortal(bool onPortal)
    {
        IsTeleporting = onPortal;
        if (IsTeleporting) ClearRequests();
    }

    public void TurnOFFcontrol(bool cantMove)
    {
        CantMove = cantMove;
        if (CantMove) ClearRequests();
    }

    public void MoveToFlag()
    {
        transform.position = Vector2.MoveTowards(
            transform.position, _flag.transform.position, 2 * Time.fixedDeltaTime);
    }
}