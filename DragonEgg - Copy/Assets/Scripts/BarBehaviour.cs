using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BarBehaviour : MonoBehaviour
{
    public float speed;
    Slider slider;
    public float increaseFraction;
    // Start is called before the first frame update
    void Start()
    {
        slider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        slider.value -= speed * Time.deltaTime;
    }
    public void FillBar()
    {
        slider.value += slider.value + increaseFraction;
    }
}
