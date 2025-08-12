using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public static GameController instance;
    public BoxSpawner boxSpawner;
    public Box currenBox;
    public int score;
    public Text scoreText;
    public CameraFollow cameraFollow;
    public int MoveCount;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        GetMouseInput();
    }
    void GetMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            currenBox.DropBox();
        }
    }
    public void SpawnNewBox()
    {
        Invoke("NextBox", 2f);
    }
    public void NextBox()
    {
        boxSpawner.SpawnBox();
    }
    public void addscore()
    {
        score++;
        scoreText.text = "" + score;
    }
    public void MoveCamera()
    {
        MoveCount++;
        if (MoveCount == 2)
        {
            MoveCount = 0;
            cameraFollow.targetPos.y += 2;
        }
    }
}

    

