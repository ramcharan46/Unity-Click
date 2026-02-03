using UnityEngine;
using UnityEngine.UI;

public class ScribbleProgress : MonoBehaviour
{
    public Image fillImage;


    void Update()
    {
        Vector3 pos = fillImage.rectTransform.localPosition;
        pos.y = pos.y+Random.Range(-1f, 1f);
        //fillImage.rectTransform.localPosition = pos;
    }
}