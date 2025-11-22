using Colyseus;
using Colyseus.Schema;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class MultiPlayerManager : ColyseusManager<MultiPlayerManager>
{
    #region Server
    private const string GameRoomName = "state_handler";
    private ColyseusRoom<State> _room;
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        InitializeClient();
        Connection();
    }

    private async void Connection()
    {
        _room = await client.JoinOrCreate<State>(GameRoomName);
        _room.OnStateChange += OnChange; 
    }

    private void OnChange(State state, bool isFirstState)
    {
        if(!isFirstState) { return; }
        _room.OnStateChange -= OnChange;


        state.players.ForEach((key, player) =>
        {
            if (key == _room.SessionId) CreatePlayer(player);
            else CreateEnemy(key, player);
        });
        state.apples.ForEach((apple) => CreateApple(apple));



        _room.State.players.OnAdd += CreateEnemy;
        _room.State.players.OnRemove += RemoveEnemy;

        _room.State.apples.OnAdd += (key,apple) => CreateApple(apple);
        _room.State.apples.OnRemove += Apples_OnRemove;



    }

    public void SendMessageToColyseys(string key,Dictionary<string,object> data)
    {

        _room.Send(key,data);
    }

    protected override void OnApplicationQuit()
    {
        base.OnApplicationQuit();
        LeaveRoom();
    }

    private void LeaveRoom()
    {
        _room?.Leave();
    }
    #endregion




    #region Player
    [SerializeField] private Controller controllerPrefab;
    [SerializeField] private PlayerAim _playerAim;
    [SerializeField] private Snake snakePrefab;
    private void CreatePlayer(Player player)
    {
        Vector3 position = new Vector3(player.x, 0 ,player.z);
       Snake snake = Instantiate(snakePrefab, position, Quaternion.identity);
        snake.Init(player.d,true);

        PlayerAim aim = Instantiate(_playerAim,position,Quaternion.identity);
        aim.Init(snake.Speed,snake);

       Controller controller = Instantiate(controllerPrefab);
        controller.Init(aim,player,snake);
    }
    #endregion
    #region Enemy
    Dictionary<string,EnemyController> _enemies = new Dictionary<string,EnemyController>();

    

    private void CreateEnemy(string key, Player player)
    {
        Vector3 position = new Vector3(player.x, 0, player.z);
        Snake snake = Instantiate(snakePrefab, position, Quaternion.identity);
        snake.Init(player.d);

        EnemyController enemy = snake.AddComponent<EnemyController>();
        enemy.Init(player, snake);

        _enemies.Add(key, enemy); 

    }

    private void RemoveEnemy(string key, Player value)
    {
        if (_enemies.ContainsKey(key) == false) { Debug.LogWarning("ѕопытка уничтожить врага которого нет в словаре"); return; }

        EnemyController enemy = _enemies[key];
        _enemies.Remove(key);
        enemy.Destroy();
    }
    #endregion

    #region Apple
    [SerializeField] private Apple applePrefab;
    private Dictionary<Vector2Float,Apple> _apples = new Dictionary<Vector2Float, Apple>();
    private void Apples_OnRemove(int key, Vector2Float vector2Float)
    {
        if (!_apples.ContainsKey(vector2Float)) return;
        
        Apple apple = _apples[vector2Float];
        _apples.Remove(vector2Float);
        apple.Destroy();
        
    }

    private void CreateApple(Vector2Float vector2Float)
    {
        Vector3 position = new Vector3(vector2Float.x,0, vector2Float.z);
        Apple apple = Instantiate(applePrefab, position, Quaternion.identity);
            apple.Init(vector2Float);
        _apples.Add(vector2Float,apple);
    }

    #endregion

}
