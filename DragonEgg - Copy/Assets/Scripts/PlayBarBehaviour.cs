using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayBarBehaviour : MonoBehaviour
{
    public float speed;
    Slider slider;
    public GameObject ball;
    static public bool playing;
    public Transform ballStartPosition;
    // Start is called before the first frame update
    void Start()
    {
        slider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playing == false)
        {
            slider.value -= speed * Time.deltaTime;
        }
        else
        {
            slider.value += speed * Time.deltaTime;
        }
    }
    public void FillBar()
    {
        if(SleepBarBehaviour.sleeping == false)
        {
            ball.SetActive(true);
            ball.transform.position = ballStartPosition.position;
            playing = true;
        } 
    }
    public void StopPlaying()
    {
        ball.SetActive(false);
        playing = false;
    }

}
