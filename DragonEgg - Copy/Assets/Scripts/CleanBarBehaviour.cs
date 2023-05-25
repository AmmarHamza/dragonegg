using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CleanBarBehaviour : MonoBehaviour
{
    public float speed;
    Slider slider;
    public GameObject towel;
    BoxCollider2D towelCollider;
    public GameObject DragonNeutral;
    public GameObject DragonDirty;
    public Transform[] dirt = new Transform[2];
    // Start is called before the first frame update
    void Start()
    {
        slider = GetComponent<Slider>();
        towelCollider = towel.GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        slider.value -= speed * Time.deltaTime;
    }
    public void FillBar()
    {
        if(SleepBarBehaviour.sleeping == false)
        {
            towel.SetActive(true);
            towel.transform.position = Input.mousePosition;
            if (towelCollider.OverlapPoint(dirt[0].position) || towelCollider.OverlapPoint(dirt[1].position))
            {
                DragonDirty.SetActive(false);
                DragonNeutral.SetActive(true);
                slider.value = slider.maxValue;
            }
        }
    }
    public void StopCleaning()
    {
        towel.SetActive(false);
    }
}
