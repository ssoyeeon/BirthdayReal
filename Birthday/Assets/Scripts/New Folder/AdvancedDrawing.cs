using UnityEngine;
using System.Collections.Generic; // Stack 사용을 위해 필요

public class AdvancedDrawing : MonoBehaviour
{
    [Header("Canvas Settings")]
    public int textureSize = 1024;
    public Color baseColor = Color.white;

    [Header("Brush Settings")]
    public Color brushColor = Color.black;
    [Range(1, 50)] public int brushSize = 5;

    [Header("Undo Settings")]
    [Range(1, 20)] public int maxUndoSteps = 10; // 최대 저장 횟수 (메모리 관리)

    private Texture2D texture;
    private Renderer rend;
    private Color32[] pixelBuffer;
    private Vector2? lastUVPosition = null;

    // Undo를 위한 스택 (지난 캔버스 상태들을 저장)
    private Stack<Color32[]> undoStack = new Stack<Color32[]>();

    void Start()
    {
        rend = GetComponent<Renderer>();
        CreateCanvasTexture();
    }

    void Update()
    {
        // Ctrl + Z 입력 감지 (그리는 중이 아닐 때만)
        if (Input.GetKeyDown(KeyCode.Z) && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)))
        {
            if (!Input.GetMouseButton(0)) // 드래그 중에는 Undo 방지
            {
                PerformUndo();
            }
        }

        // 마우스 클릭 순간 (획의 시작) -> 현재 상태 저장
        if (Input.GetMouseButtonDown(0))
        {
            SaveStateForUndo();
            lastUVPosition = null;
        }

        // 드래그 중 -> 그림 그리기
        if (Input.GetMouseButton(0))
        {
            Draw();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            lastUVPosition = null;
        }
    }

    // 현재 픽셀 상태를 스택에 백업
    void SaveStateForUndo()
    {
        // 1. 스택이 너무 꽉 찼으면, 가장 오래된 기록을 지우기 위해 임시 리스트로 변환
        // (Stack은 밑바닥을 빼는 기능이 없어서 이렇게 처리하거나, Circular Buffer를 써야 함)
        if (undoStack.Count >= maxUndoSteps)
        {
            // 간단한 방법: 스택을 뒤집어서 리스트로 만들고, 맨 앞(오래된 것)을 지우고 다시 스택으로
            // 하지만 성능상 여기서는 그냥 가장 오래된 것을 포기하고 새로 쌓는 방식(무한 증식 방지)만 적용
            // 실제 상용 게임에서는 Circular Buffer 자료구조를 추천합니다.

            // 여기서는 간단하게 가장 밑에 있는(오래된) 데이터를 날리기 위해
            // 스택을 새로 재구축하는 방식 대신, 꽉 차면 맨 아래 데이터를 버리는 로직이 복잡하므로
            // 간단히 "메모리 보호를 위해 한도를 넘으면 가장 오래된 것 삭제" 로직을 구현합니다.

            var tempList = new List<Color32[]>(undoStack); // 스택 -> 리스트
            tempList.RemoveAt(tempList.Count - 1); // 스택의 바닥(리스트의 마지막) 삭제

            undoStack = new Stack<Color32[]>(); // 스택 초기화
            // 다시 스택에 담기 (순서 유지를 위해 역순으로)
            for (int i = tempList.Count - 1; i >= 0; i--)
            {
                undoStack.Push(tempList[i]);
            }
        }

        // 2. 현재 배열을 깊은 복사(Clone)해서 저장
        // 그냥 pixelBuffer를 넣으면 '참조'만 저장되어, 그림이 바뀌면 저장된 것도 같이 바뀜!
        Color32[] snapshot = (Color32[])pixelBuffer.Clone();
        undoStack.Push(snapshot);
    }

    // 스택에서 꺼내서 되돌리기
    void PerformUndo()
    {
        if (undoStack.Count > 0)
        {
            // 스택에서 가장 최근 상태 꺼내기
            Color32[] previousState = undoStack.Pop();

            // 현재 버퍼에 덮어쓰기
            pixelBuffer = previousState;

            // 텍스처에 적용
            texture.SetPixels32(pixelBuffer);
            texture.Apply();

            Debug.Log("Undo 실행됨! 남은 단계: " + undoStack.Count);
        }
        else
        {
            Debug.Log("더 이상 되돌릴 수 없습니다.");
        }
    }

    void CreateCanvasTexture()
    {
        texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;

        pixelBuffer = new Color32[textureSize * textureSize];
        Color32 baseColor32 = baseColor;
        for (int i = 0; i < pixelBuffer.Length; i++)
        {
            pixelBuffer[i] = baseColor32;
        }

        texture.SetPixels32(pixelBuffer);
        texture.Apply();

        rend.material.mainTexture = texture;
    }

    void Draw()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.transform == transform)
            {
                Vector2 currentUV = hit.textureCoord;

                if (lastUVPosition == null) lastUVPosition = currentUV;

                Vector2 pixelStart = lastUVPosition.Value * textureSize;
                Vector2 pixelEnd = currentUV * textureSize;
                float distance = Vector2.Distance(pixelStart, pixelEnd);

                int steps = (int)distance;
                if (steps == 0) steps = 1;

                for (int i = 0; i <= steps; i++)
                {
                    float t = (float)i / steps;
                    Vector2 lerpedUV = Vector2.Lerp(lastUVPosition.Value, currentUV, t);
                    PaintOnBuffer(lerpedUV);
                }

                texture.SetPixels32(pixelBuffer);
                texture.Apply();

                lastUVPosition = currentUV;
            }
        }
    }

    void PaintOnBuffer(Vector2 uv)
    {
        int centerX = (int)(uv.x * textureSize);
        int centerY = (int)(uv.y * textureSize);
        int sizeSq = brushSize * brushSize;
        Color32 c32 = brushColor;

        for (int x = centerX - brushSize; x <= centerX + brushSize; x++)
        {
            for (int y = centerY - brushSize; y <= centerY + brushSize; y++)
            {
                if (x >= 0 && x < textureSize && y >= 0 && y < textureSize)
                {
                    int dX = x - centerX;
                    int dY = y - centerY;
                    if (dX * dX + dY * dY <= sizeSq)
                    {
                        pixelBuffer[y * textureSize + x] = c32;
                    }
                }
            }
        }
    }

    // UI 연결 함수들
    public void SetBrushRed() { brushColor = Color.red; }
    public void SetBrushBlue() { brushColor = Color.blue; }
    public void SetBrushBlack() { brushColor = Color.black; }
    public void SetBrushYellow() { brushColor = Color.yellow; }
    public void SetBrushPink() { brushColor = Color.pink; }
    public void SetBrushGreen() { brushColor = Color.green; }
    public void SetEraser() { brushColor = baseColor; }
    public void SetBrushSize(float size) { brushSize = (int)size; }
}