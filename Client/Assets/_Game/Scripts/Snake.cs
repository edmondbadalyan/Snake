using UnityEngine;

public class Snake : MonoBehaviour
{
    [SerializeField] private Tail _tailPrefab;
    [SerializeField] private Transform _snakeHead;
    //private Vector3 _directionPoint = Vector3.zero;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private int _playerLayer = 6;
    public float Speed => _speed;

    private Tail _tail;


    public void Init(int detailCount, bool isPlayer = false)
    {
        if (isPlayer) { 
            gameObject.layer = _playerLayer; 
            var childrens = GetComponentsInChildren<Transform>();
            foreach (var child in childrens) {
             child.gameObject.layer = _playerLayer;
             
            }
        }
        _tail = Instantiate(_tailPrefab, transform.position, Quaternion.identity);
        _tail.Init(_snakeHead, _speed, detailCount,_playerLayer,isPlayer);
    }
    public void SetDeatailCount(int detailCount)
    {
        _tailPrefab.SetDeatailCount(detailCount);
    }
    public void Destroy()
    {
        _tail.Destroy();
        Destroy(gameObject);
    }
    private void Update()
    {
        
        Move();

    }

    //private void Rotate()
    //{
    //    Quaternion lookat = Quaternion.LookRotation(_directionPoint);
    //    _snakeHead.rotation = Quaternion.RotateTowards(_snakeHead.rotation, lookat, Time.deltaTime * _rotateSpeed);
    //}

    private void Move()
    {
        transform.position += _snakeHead.forward * Time.deltaTime * _speed;
    }

    //public void LerpRotation(Vector3 direction)
    //{
    //    _directionPoint = direction - _snakeHead.position;
    //}
    public void SetRotation(Vector3 pointToLook)
    {
        //_directionPoint = pointToLook - _snakeHead.position;
        _snakeHead.LookAt(pointToLook);


    }
    public Vector3 GetSnakeHeadPosition()
    {
        return _snakeHead.transform.position;
    }
    

}
