using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    Animator _animator;

    CharacterController _characterController;
    Vector2 _moveValue;

    InputAction _jumpAction;

    [SerializeField] float _jumpHeight = 2;
    InputAction _moveAction;


    [SerializeField] float _moveSpeed = 5;

    [SerializeField] float _gravity = -9.81f;

    Vector3 _playerGravity;

    [SerializeField] LayerMask _groundLayer;

    [SerializeField] Transform _sensorPosition;

    Vector3 _sensorSize;

    void Awake()
    {
        _characterController = GetComponent<CharacterController>();

        _animator = GetComponent<Animator>();

        _moveAction = InputSystem.actions["Move"];
        _jumpAction = InputSystem.actions["Jump"];

    }
 
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _moveValue = _moveAction.ReadValue<Vector2>();



        if(_jumpAction.WasPressedThisFrame() && (IsGrounded()))
        {
            _animator.SetBool("IsJumping", true);
            Jump();

        }
        else 
        {
            _animator.SetBool("IsJumping", false);
        }

        Movement();
        Gravity();


    }

    void Movement()
    {
        _animator.SetFloat("Horizontal", _moveValue.x);
        _animator.SetFloat("Vertical", _moveValue.y);

       Vector3 moveDirection = new Vector3(_moveValue.x, 0, _moveValue.y);
       _characterController.Move(moveDirection * _moveSpeed * Time.deltaTime);
        
        
    }


    void Jump()
    {
        _playerGravity.y = Mathf.Sqrt(_jumpHeight * -2 * _gravity);
        _characterController.Move(_playerGravity);

    }
    void Gravity()
    {
        _playerGravity.y += _gravity * -2 *  Time.deltaTime;

    }
    bool IsGrounded()
    {
        return Physics.CheckSphere(_sensorPosition.position,0.5f, _groundLayer);

    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(_sensorPosition.position, _sensorSize);
    }
    
}
