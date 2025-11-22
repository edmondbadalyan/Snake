using Colyseus.Schema;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Controller : MonoBehaviour
{
    [SerializeField] private float _cameraOfsettY = 15f;
    [SerializeField] private Transform cursorTransform;
    private MultiPlayerManager _multiPlayerManager;
    private Snake _snakeHead;
    private Camera _mainCamera;
    private Plane _plane;
    private Player _player;
    private PlayerAim _aim;
    public void Init(PlayerAim aim ,Player player,Snake snake)
    {
        _multiPlayerManager = MultiPlayerManager.Instance;

        _aim = aim;
        _player = player;
        _snakeHead = snake;
        _mainCamera = Camera.main;
        _plane = new Plane(Vector3.up, Vector3.zero);

        _mainCamera.transform.parent = _snakeHead.transform;
        _mainCamera.transform.localPosition = Vector3.up * _cameraOfsettY;

        _player.OnChange += Onchange;
    }
    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            MoveCursor();
            _aim.SetTargetDirection(cursorTransform.position);

        }
        SendMove();
    }
    private void MoveCursor()
    {

        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
        _plane.Raycast(ray, out float distance);
        var point =  ray.GetPoint(distance);

        cursorTransform.position = point;
    }
    private void SendMove()
    {

        _aim.GetMoveInfo(out Vector3 position);
        Dictionary<string, object> data = new Dictionary<string, object>() {

            {"x",position.x },
            {"z",position.z }
        
        };

        _multiPlayerManager.SendMessageToColyseys("move",data);
        
    }

    public void Destroy()
    {
        _mainCamera.transform.parent = null;

        _player.OnChange -= Onchange;
        _snakeHead.Destroy();
        Destroy(gameObject);
    }



    private void Onchange(List<DataChange> changes)
    {
        Vector3 position = _snakeHead.transform.position;

        for (int i = 0; i < changes.Count; i++)
        {

            switch (changes[i].Field)
            {
                case "x":
                    position.x = (float)changes[i].Value;
                    break;
                case "z":
                    position.z = (float)changes[i].Value;
                    break;
                case "d":
                    _snakeHead.SetDeatailCount((byte)changes[i].Value);
                    break;

                default:
                    Debug.LogWarning("Problem with " + changes[i].Field);
                    break;


            }
        }
        _snakeHead.SetRotation(position);
    }
}
