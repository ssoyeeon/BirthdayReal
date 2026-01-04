using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public int sizeX; //땅의 좌우크기
    public int sizeZ; //땅의 상하크기

    public GameObject[] blocks; //블록 저장

    // Start is called before the first frame update
    void Start()
    {
        GenerateTerrain();
    }

    //땅 만들기 함수
    void GenerateTerrain()
    {
        //땅의 좌우,상하 크기까지 반복하며 블록복사 배치 
        for (int x = 0; x < sizeX; x++)
        {
            for (int z = 0; z < sizeZ; z++)
            {
                Instantiate(blocks[0], new Vector3(x, 0, z), Quaternion.identity);
            }
        }
    }
}