
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ChaserUI : MonoBehaviour
{
    private Image chaserImage;

    private void Awake()
    {
        chaserImage = GetComponent<Image>();
        chaserImage.enabled = false;
    }

    public void SetChaserVisible(bool isChaser)
    {
        if (chaserImage == null)
            chaserImage = GetComponent<Image>();

        chaserImage.enabled = isChaser;
    }
}
