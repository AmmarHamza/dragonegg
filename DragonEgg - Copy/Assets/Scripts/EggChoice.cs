using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EggChoice : MonoBehaviour
{
    public void RedEgg()
    {
        SceneManager.LoadScene("RedDragon");
    }
    public void GreenEgg()
    {
        SceneManager.LoadScene("GreenDragon");
    } 
    public void BlueEgg()
    {
        SceneManager.LoadScene("BlueDragon");
    }

}
