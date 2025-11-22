using System;
using System.Collections.Generic;
using UnityEngine;

public class Tail : MonoBehaviour
{
    [SerializeField] private Transform _detailPrefab;
    [SerializeField] private float _detailDistance = 1;

    private List<Vector3> _positionHistory = new List<Vector3>();
    private List<Transform> _details = new List<Transform>();
    private Transform _snakeHead;
    private float _snakeSpeed = 2f;
    private List<Quaternion> _rotationHistory = new List<Quaternion>();
    private int _playerLayer;
    private bool _isPlayer;



    public void Init(Transform head, float speed, int detailCount, int playerLayer, bool isPlayer)
    {
        _playerLayer = playerLayer;
        _isPlayer = isPlayer;

        if (isPlayer) SetPlayerLayer(gameObject);
        

        _snakeSpeed = speed;
        _snakeHead = head;
        _details.Add(transform);
        _positionHistory.Add(_snakeHead.position);
        _positionHistory.Add(transform.position);
        _rotationHistory.Add(_snakeHead.rotation);
        _rotationHistory.Add(transform.rotation);
        SetDeatailCount(detailCount);
    }

    private void SetPlayerLayer(GameObject gameObject)
    {
        gameObject.layer = _playerLayer;
        var childrens = GetComponentsInChildren<Transform>();
        foreach (var child in childrens)
        {
            child.gameObject.layer = _playerLayer;

        }
    }

    public void SetDeatailCount(int detailCount)
    {
        if (detailCount == _details.Count - 1) { return; }

        int diff = (_details.Count - 1) - detailCount;

        if (diff < 1)
        {
            for (int i = 0; i < -diff; i++)
            {

                AddDetail();

            }
        }
        else
        {
            for (int i = 0; i < diff; i++)
            {

                RemoveDetail();

            }

        }

    }

    private void RemoveDetail()
    {
        if (_details.Count <= 1)
        {
            Debug.LogError("no detail to remove");
            return;
        }
        Transform detail = _details[0];
        _details.Remove(detail);
        Destroy(detail.gameObject);
        _positionHistory.RemoveAt(_positionHistory.Count - 1);
        _rotationHistory.RemoveAt(_rotationHistory.Count - 1);
    }

    private void AddDetail()
    {
        Vector3 position = _details[_details.Count - 1].position;
        Quaternion rotation = _details[_details.Count - 1].rotation;
        Transform detail = Instantiate(_detailPrefab, position, rotation);
        if (_isPlayer) SetPlayerLayer(detail.gameObject);

        _details.Insert(0, detail);
        _positionHistory.Add(position);
        _rotationHistory.Add(rotation);
    }

    private void Update()
    {
        float distance = (_snakeHead.position - _positionHistory[0]).magnitude;



        while (distance > _detailDistance){

            Vector3 direction = (_snakeHead.position - _positionHistory[0]).normalized;


            _positionHistory.Insert(0, _positionHistory[0] + direction * _detailDistance);
            _positionHistory.RemoveAt(_positionHistory.Count - 1);

            _rotationHistory.Insert(0,_snakeHead.rotation);
            _rotationHistory.RemoveAt(_rotationHistory.Count-1);


            distance -= _detailDistance;
        }

        for (int i = 0; i < _details.Count; i++)
        {
            float percent = distance / _detailDistance;

            _details[i].position = Vector3.Lerp(_positionHistory[i + 1], _positionHistory[i], percent);
            _details[i].rotation = Quaternion.Lerp(_rotationHistory[i + 1], _rotationHistory[i], percent);


            //Vector3 direction = (_positionHistory[i] - _positionHistory[i +  1]).normalized;

            //_details[i].position += direction * Time.deltaTime * _snakeSpeed;
        }
    }

    internal void Destroy()
    {
        for (int i = 0; i < _details.Count; i++)
        {
            Destroy(_details[i].gameObject);
        }
    }
}
