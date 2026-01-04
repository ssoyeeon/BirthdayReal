using UnityEngine;

public class BlockInteraction : MonoBehaviour
{
    [Header("Settings")]
    public Transform cameraTransform; // 1인칭 카메라
    public GameObject blockPrefab;    // 설치할 큐브 프리팹
    public float range = 5.0f;        // 블록 닿는 거리 (마크는 보통 4~5)

    [Header("Tag Filter")]
    public string blockTag = "Block"; // 파괴 가능한 블록의 태그 이름

    void Update()
    {
        // 좌클릭: 블록 파괴
        if (Input.GetMouseButtonDown(0))
        {
            BreakBlock();
        }

        // 우클릭: 블록 설치
        if (Input.GetMouseButtonDown(1))
        {
            PlaceBlock();
        }
    }

    // 블록 파괴 로직
    void BreakBlock()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            // 태그를 확인해서 'Block'인 경우에만 파괴 (바닥이나 플레이어 파괴 방지)
            if (hit.transform.CompareTag(blockTag))
            {
                Destroy(hit.transform.gameObject);
            }
        }
    }

    // 블록 설치 로직
    void PlaceBlock()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            // 1. 클릭한 지점(hit.point)에서 표면의 방향(hit.normal)으로 0.5만큼 나옵니다.
            // 큐브의 크기가 1x1x1일 때, 중심점을 찾기 위한 계산입니다.
            Vector3 placePosition = hit.point + (hit.normal * 0.5f);

            // 2. 좌표를 정수(Integer)로 반올림합니다. (Grid Snapping)
            // 이렇게 해야 블록이 (1.2, 3.5, 0.1)이 아니라 (1, 4, 0) 처럼 딱딱 맞게 설치됩니다.
            Vector3 snappedPosition = new Vector3(
                Mathf.Round(placePosition.x),
                Mathf.Round(placePosition.y),
                Mathf.Round(placePosition.z)
            );

            // 3. 블록 생성
            Instantiate(blockPrefab, snappedPosition, Quaternion.identity);
        }
    }
}