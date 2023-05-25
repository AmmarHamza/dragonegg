using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    static public bool clean = true;
    public Slider loveSlider;
    public Slider cleanSlider;
    public Slider foodSlider;
    public Slider playSlider;
    public Slider sleepSlider;
    public GameObject DragonNeutral;
    public GameObject DragonSad;
    public GameObject DragonDirty;
    public GameObject DragonAsleep;
    public GameObject DragonEating;
    public TextMeshProUGUI budget;
    float coins = -10;
    // Start is called before the first frame update
    void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {
        if (cleanSlider.value < 0.5f)
        {
            clean = false;
            print("dirty");
        }
        else
        {
            clean = true;
            print("clean");
        }

        if (clean == false)
        {
            print("dirtyDragon");
            DragonDirty.SetActive(true);
            DragonSad.SetActive(false);
            DragonNeutral.SetActive(false);
            DragonAsleep.SetActive(false);
            DragonEating.SetActive(false);
        }
        else if(loveSlider.value < 0.5f && foodSlider.value < 0.5f && playSlider.value < 0.5f && sleepSlider.value < 0.5f)
        {
            print("sadDragon");
            DragonDirty.SetActive(false);
            DragonSad.SetActive(true);
            DragonDirty.SetActive(false);
            DragonAsleep.SetActive(false);
            DragonEating.SetActive(false);
        }

        if(loveSlider.value == loveSlider.maxValue && foodSlider.value == foodSlider.maxValue && playSlider.value == playSlider.maxValue && sleepSlider.value == sleepSlider.maxValue)
        {
            coins += 10;
            budget.text = coins.ToString();
        }
    }
}
