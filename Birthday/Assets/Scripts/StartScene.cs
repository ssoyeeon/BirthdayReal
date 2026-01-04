using UnityEngine;

public class StartScene : MonoBehaviour
{
    public int isComing;

    public GameObject BlueBlueSky;
    public GameObject QuitButton;
    public GameObject CakeCanvas;
    public GameObject ErrorCanvas;

    public AudioSource audioSource; // 恍 家府 犁积侩
    public AudioClip ErrorSound;     // 恍 家府 颇老

    private void Awake()
    {
        BlueBlueSky.SetActive(false);
        QuitButton.SetActive(true);
        CakeCanvas.SetActive(false);
        ErrorCanvas.SetActive(true);
    }

    private void Start()
    {
        isComing += 1; 
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F11))
        {
            isComing = 0;
        }

        if (Input.GetKeyDown(KeyCode.F12))
        {
            isComing += 1;
        }

        if(isComing == 3)
        {
            if (audioSource != null && ErrorSound != null)
            {
                for (int i = 0; i < 3; i++)
                {
                    audioSource.PlayDelayed(1f);
                    if (i == 3)
                    {
                        BlueBlueSky.SetActive(false);
                    }
                }

            }

            BlueBlueSky.SetActive(true);
            QuitButton.SetActive(false); 

        }
    }

    public void Quit()
    {
        Application.Quit();
    }
}
