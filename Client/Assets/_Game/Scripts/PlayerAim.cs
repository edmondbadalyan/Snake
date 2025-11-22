using System;
using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    [SerializeField] private LayerMask _collisionLayer;
    [SerializeField] private float _overlapRadius = .5f;
    private Vector3 _targetDirection = Vector3.zero;
    private float _speed;
    private Snake _snake;
    [SerializeField] private float _rotateSpeed = 90f;

    public void Init(float speed, Snake snake)
    {
        _speed = speed;
        this._snake = snake;
    }
    private void Update()
    {
        Move();
        Rotate();
    }
    private void FixedUpdate()
    {
        CheckCollision();
    }

    private void CheckCollision()
    {
        Collider[] colliders = Physics.OverlapSphere(_snake.GetSnakeHeadPosition(), _overlapRadius, _collisionLayer);
        foreach (Collider collider in colliders) {
            if (collider.TryGetComponent(out Apple apple)) {

                apple.Collect();

            }
            else
            {
                GameOver();
            }
         
        }
    }

    private void GameOver()
    {
        FindAnyObjectByType<Controller>().Destroy();
        Destroy(gameObject);
    }

    private void Move()
    {
        transform.position += transform.forward * _speed * Time.deltaTime;
    }
    private void Rotate()
    {
        Quaternion targetRotation = Quaternion.LookRotation(_targetDirection);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, Time.deltaTime * _rotateSpeed);
    }
    public void SetTargetDirection(Vector3 pointToLook)
    {
        _targetDirection = pointToLook - transform.position;
    }
    public void GetMoveInfo(out Vector3 position)
    {
        position = transform.position;
    }
}
