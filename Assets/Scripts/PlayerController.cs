using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerControler : MonoBehaviour
{
    public Rigidbody _rigidbody;
    private Vector2 _inputVector;
    private int _count;
    public string CountText => $"Count : {_count}";
    private bool _isGameEnd;

    [SerializeField] private float _speed;
    [SerializeField] private float _stopRate;

    [SerializeField] private TextMeshProUGUI _countText;
    [SerializeField] private GameObject _gameWinPanel;
    [SerializeField] private GameObject _enemy;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _count = 0;
        _countText.SetText(CountText);
        _gameWinPanel.SetActive(false);
        _isGameEnd = false;
    }
    // Update is called once per frame
    void FixedUpdate()
    {

        Vector3 input = new Vector3(_inputVector.x, 0,  _inputVector.y);
        //입력이 있나 없나를 기준으로 이동 처리, 감소
        if (input == Vector3.zero || _isGameEnd)
        {
            //이동 입력이 없다
            Vector3 currentVelocity = _rigidbody.linearVelocity;
            _rigidbody.linearVelocity = Vector3.Lerp(currentVelocity, Vector3.zero, _stopRate);
        }
        else
        {
            //이동 입력이 들어왔다
            Debug.Log(input);
            Vector3 movement = input * _speed;
            _rigidbody.AddForce(movement);
        }
    }
    public void OnMove(InputAction.CallbackContext context) 
    {
      _inputVector = context.ReadValue<Vector2>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Contains("PickUp"))
        {
            other.gameObject.SetActive(false);
            _count++;
            _countText.SetText(CountText);
        }
        if (_count >= 11)
        {
            _gameWinPanel.SetActive(true);
            _isGameEnd=true;
            Destroy(_enemy.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision) 
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            _gameWinPanel.SetActive(true);
            var text = _gameWinPanel.GetComponentInChildren<TextMeshProUGUI>();
            text.text = "You Lose!";
        }
    }
}
