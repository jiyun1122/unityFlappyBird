using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private GameManager _gameManager;
    public float jumpForce = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         _rigidbody = GetComponent<Rigidbody>();
         _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }
    
    // Update is called once per frame
    void Update()
    {
    
    }

    void OnJump()
    {
        // 위로 이동에 대한 액션
        _rigidbody.linearVelocity = Vector3.up * jumpForce;
    }

    void OnCollisionEnter(Collision other)
    { 
        //Debug.Log("CollisionEnter");
        //Time.timeScale = 0f;
        _gameManager.GameOver();
    }

    // void OnCollisionStay(Collision collision)
    // {
    //     Debug.Log("CollisionStay");
    // }
    //
    // private void OnCollisionExit(Collision other)
    // {
    //     Debug.Log("CollisionExit");
    // }
    // void OnTriggerEnter(Collider other)
    // {
    //     Debug.Log("OnTriggerEnter");
    // }
    //
    // void OnCollisionStay(Collision other)
    // {
    //     Debug.Log("OnCollisionStay");
    // }
    private void OnTriggerExit(Collider other)
    {
        // Debug.Log("점수 증가 코드");
        _gameManager.AddScore();
    
    }
}
