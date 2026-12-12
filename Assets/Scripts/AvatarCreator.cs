using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AvatarCreator : MonoBehaviour
{
    public Image eye;
    public Image mane;
    public Image face;


    public void ChangeEye(Image image)
    {
        eye.sprite = image.sprite;
    }

    public void ChangeMane(Image image)
    {
        mane.sprite = image.sprite;
    }

    public void ChangeFace(Image image)
    {
        face.sprite = image.sprite;
    }
}
