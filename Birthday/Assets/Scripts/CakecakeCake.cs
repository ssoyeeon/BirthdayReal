using System.Collections;
using TMPro; // TextMeshPro를 쓴다면 필요
using UnityEngine;
using UnityEngine.SceneManagement;

public class CakecakeCake : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip CakeSound;

    public GameObject birthtext;
    public GameObject CakeImage;

    public float timerCount;
    private bool isEventTriggered = false; // "이미 실행했니?" 확인용 스위치

    void Start()
    {
        CakeImage.SetActive(false);
        birthtext.SetActive(false);
    }

    void Update()
    {
        timerCount += Time.deltaTime;

        // 4초가 지났고(AND) && 아직 이벤트가 실행 안 됐다면(!isEventTriggered)
        if (timerCount >= 4 && isEventTriggered == false)
        {
            isEventTriggered = true; // "이제 실행했다!"라고 스위치를 켬 (다시는 여기 못 들어옴)

            if (audioSource != null && CakeSound != null)
            {
                audioSource.PlayOneShot(CakeSound);
            }

            birthtext.SetActive(true);
            CakeImage.SetActive(true);

            StartCoroutine(NextScene());
        }
    }

    IEnumerator NextScene()
    {
        yield return new WaitForSeconds(3f); // 3초 대기 후
        SceneManager.LoadScene("RealScene"); // 씬 이동
    }
}