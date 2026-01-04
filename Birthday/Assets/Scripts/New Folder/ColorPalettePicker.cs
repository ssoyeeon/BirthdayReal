using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // UI 클릭/드래그 감지용

public class ColorPalettePicker : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [Header("References")]
    public RawImage paletteImage;   // 색상표 이미지 (UI)
    public Image colorPreview;      // 현재 선택된 색 보여주는 네모 (선택사항)
    public AdvancedDrawing drawingScript; // 그림 그리는 스크립트 연결

    private Texture2D paletteTexture;
    private RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        // RawImage에 들어있는 텍스처를 가져옵니다.
        paletteTexture = paletteImage.texture as Texture2D;
    }

    // 마우스를 클릭했을 때
    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateColor(eventData);
    }

    // 마우스를 클릭한 채 드래그할 때 (색상을 훑으면서 고를 수 있게)
    public void OnDrag(PointerEventData eventData)
    {
        UpdateColor(eventData);
    }

    void UpdateColor(PointerEventData eventData)
    {
        Vector2 localPoint;

        // 1. 마우스 클릭 위치를 UI 내부 좌표로 변환
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            // 2. 좌표 정규화 (왼쪽 아래가 0,0 / 오른쪽 위가 1,1 이 되도록 계산)
            // localPoint는 중심이 (0,0)이므로 width/2를 더해줘야 함
            float u = (localPoint.x + rectTransform.rect.width * 0.5f) / rectTransform.rect.width;
            float v = (localPoint.y + rectTransform.rect.height * 0.5f) / rectTransform.rect.height;

            // 3. 텍스처에서 색상 추출
            // 텍스처 범위를 벗어나지 않게 Clamp
            u = Mathf.Clamp01(u);
            v = Mathf.Clamp01(v);

            // 실제 이미지의 픽셀 좌표 계산
            int x = Mathf.RoundToInt(u * paletteTexture.width);
            int y = Mathf.RoundToInt(v * paletteTexture.height);

            Color pickedColor = paletteTexture.GetPixel(x, y);

            // 4. 투명한 배경을 찍었으면 무시 (알파값이 1보다 작으면)
            if (pickedColor.a < 1.0f) return;

            // 5. 색상 적용
            if (drawingScript != null)
            {
                drawingScript.brushColor = pickedColor; // 붓 색깔 변경
            }

            if (colorPreview != null)
            {
                colorPreview.color = pickedColor; // 미리보기 색상 변경
            }
        }
    }
}