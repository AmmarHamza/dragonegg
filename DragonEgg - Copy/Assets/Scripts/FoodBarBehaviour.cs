using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FoodBarBehaviour : MonoBehaviour
{
    public float speed;
    Slider slider;
    public float increaseFraction;
    public GameObject sandwich;
    BoxCollider2D sandwichCollider;
    public GameObject DragonNeutral;
    public GameObject DragonEating;
    public Transform mouth;
    // Start is called before the first frame update
    void Start()
    {
        slider = GetComponent<Slider>();
        sandwichCollider = sandwich.GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        slider.value -= speed * Time.deltaTime;
    }
    public void FillBar()
    {
        if (SleepBarBehaviour.sleeping == false)
        {
            sandwich.SetActive(true);
            sandwich.transform.position = Input.mousePosition;
            DragonEating.SetActive(true);
            DragonNeutral.SetActive(false);
            if (sandwichCollider.OverlapPoint(mouth.position))
            {
                sandwich.SetActive(false);
                DragonEating.SetActive(false);
                DragonNeutral.SetActive(true);
                slider.value += slider.value + increaseFraction;
            }
        }
    }
}
