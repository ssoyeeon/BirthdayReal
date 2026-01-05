using UnityEngine;
using System.Collections;

public class StartScene : MonoBehaviour
{
    public int isComing; // 현재 몇 번째 방문인지 보여줄 변수

    public GameObject BlueBlueSky;
    public GameObject QuitButton;
    public GameObject CakeCanvas;
    public GameObject ErrorCanvas;

    public AudioSource audioSource;
    public AudioClip ErrorSound;

    private bool isEventStarted = false;

    private void Awake()
    {
        BlueBlueSky.SetActive(false);
        QuitButton.SetActive(true);
        CakeCanvas.SetActive(false);
        ErrorCanvas.SetActive(true);
    }

    private void Start()
    {
        isComing = PlayerPrefs.GetInt("VisitCount", 0);

        isComing += 1;

        PlayerPrefs.SetInt("VisitCount", isComing);
        PlayerPrefs.Save(); // 확실하게 저장

        Debug.Log("현재 방문 횟수: " + isComing); // 콘솔에서 확인용
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F11))
        {
            isComing = 0;
            isEventStarted = false;
            PlayerPrefs.DeleteKey("VisitCount"); // 저장된 기록 삭제
            Debug.Log("방문 기록 초기화됨!");
        }

        if (Input.GetKeyDown(KeyCode.F12))
        {
            isComing += 1;
            PlayerPrefs.SetInt("VisitCount", isComing); // 이것도 저장해줘야 함
            PlayerPrefs.Save();
        }

        if (isComing == 3 && !isEventStarted)
        {
            StartCoroutine(PlaySoundAndShowCake());
        }
    }

    IEnumerator PlaySoundAndShowCake()
    {
        isEventStarted = true;

        BlueBlueSky.SetActive(true);
        QuitButton.SetActive(false);

        for (int i = 0; i < 3; i++)
        {
            if (audioSource != null && ErrorSound != null)
            {
                audioSource.PlayOneShot(ErrorSound);
            }
            yield return new WaitForSeconds(0.5f);
        }
        yield return new WaitForSeconds(2f);

        BlueBlueSky.SetActive(false);
        CakeCanvas.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }
}