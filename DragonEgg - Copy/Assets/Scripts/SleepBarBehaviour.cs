using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SleepBarBehaviour : MonoBehaviour
{
    public float speed;
    Slider slider;
    public GameObject DragonAsleep;
    public GameObject DragonNeutral;
    static public bool sleeping;
    // Start is called before the first frame update
    void Start()
    {
        slider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (sleeping == false)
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
        if(PlayBarBehaviour.playing == false)
        {
            DragonAsleep.SetActive(true);
            DragonNeutral.SetActive(false);
            sleeping = true;
        }
    }
    public void StopSleeping()
    {
        DragonAsleep.SetActive(false);
        DragonNeutral.SetActive(true);
        sleeping = false;
    }
}
