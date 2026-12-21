
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;

public class MapGenerator : MonoBehaviour
{
    public enum MapShape
    {
        Square,
        Triangle,
        Circle
    }

    [Header("Map Settings")]
    public MapShape mapShape;
    public int width = 10;
    public int height = 10;

    public int triangleRows = 10;
    public float circleRadius = 5.5f;

    public float tileSize = 10f;

    [Header("Normal Tiles")]
    public Tile waterTile;
    public Tile fireTile;
    public Tile grassTile;
    public Tile windTile;

    [Header("Enhanced Tiles")]
    public Tile enhancedWaterTile;
    public Tile enhancedFireTile;
    public Tile enhancedGrassTile;
    public Tile enhancedWindTile;

    private Tile[] normalTiles;
    private Tile[] enhancedTiles;
    private System.Random rng;

    // 타일 제거용 난수 생성기
    private System.Random removeRng;

    // 생성된 타일들을 저장하는 리스트
    private List<Tile> generatedTiles = new List<Tile>();
    private bool isRemovalTimerStarted = false;
    private bool isMapGenerated = false;

    [Header("Tile Warning Materials")]
    [SerializeField] private Tile[] warningTilePrefabs;

    private Material[] warningMaterials;

    [Header("Background Settings")]
    public GameObject squareBackground;
    public GameObject triangleBackground;
    public GameObject circleBackground;

    [Header("Skybox Settings")]
    public Material squareSkybox;
    public Material triangleSkybox;
    public Material circleSkybox;

    void Awake()
    {
        // 4개의 타일을 배열에 넣음
        normalTiles = new Tile[]
        {
            waterTile,
            fireTile,
            grassTile,
            windTile
        };

        enhancedTiles = new Tile[]
        {
            enhancedWaterTile,
            enhancedFireTile,
            enhancedGrassTile,
            enhancedWindTile
        };
    }

    // 테스트용
    void Start()
    {
        warningMaterials = new Material[warningTilePrefabs.Length];

        for (int i = 0; i < warningTilePrefabs.Length; i++)
        {
            Renderer prefabRenderer =
                warningTilePrefabs[i].GetComponent<Renderer>();

            warningMaterials[i] = prefabRenderer.sharedMaterial;
        }
    }

    void Update()
    {
        // 맵 생성이 끝나지 않았거나 타이머가 이미 시작됐다면 종료
        if (!isMapGenerated || isRemovalTimerStarted)
            return;

        if (GameStateManager.Instance == null)
            return;

        // 게임이 시작될 때까지 대기
        if (GameStateManager.Instance.CurrentPhase != GamePhase.Playing)
            return;

        // 타이머 중복 실행 방지
        isRemovalTimerStarted = true;

        StartCoroutine(RemoveTilesRoutine());

        Debug.Log("[MapGenerator] 타일 제거 타이머 시작");
    }

    public void GenerateMap(MapShape selectedShape, int seed)
    {
        generatedTiles.Clear();
        mapShape = selectedShape;

        SetBackground(selectedShape);

        SetSkybox(selectedShape);

        // Seed를 이용해 랜덤 생성기 초기화
        rng = new System.Random(seed);
        removeRng = new System.Random(seed);

        switch (selectedShape)
        {
            case MapShape.Square:
                GenerateSquareMap();
                break;

            case MapShape.Triangle:
                GenerateTriangleMap();
                break;

            case MapShape.Circle:
                GenerateCircleMap();
                break;
        }

        SetSpawnPoints(selectedShape);

        isMapGenerated = true;

        Debug.Log(
            $"[MapGenerator] {selectedShape} 맵 생성 완료 / Seed: {seed}"
        );
    }

    void GenerateSquareMap()
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Tile selectedTile = GetRandomTile();

                Vector3 position = new Vector3(
                    x * tileSize,
                    0,
                    z * tileSize
                );

                Tile newTile = Instantiate(
                    selectedTile,
                    position,
                    Quaternion.identity
                );
                generatedTiles.Add(newTile);
            }
        }
    }

    // 삼각형 맵 생성
    void GenerateTriangleMap()
    {
        for (int row = 0; row < triangleRows; row++)
        {
            int tileCount = row * 2 + 1;

            for (int x = 0; x < tileCount; x++)
            {
                Tile selectedTile = GetRandomTile();

                float xPosition = x - row;

                Vector3 position = new Vector3(
                    xPosition * tileSize,
                    0,
                    (triangleRows - 1 - row) * tileSize
                );

                Tile newTile = Instantiate(
                    selectedTile,
                    position,
                    Quaternion.identity
                );
                generatedTiles.Add(newTile);
            }
        }
    }

    // 원형 맵 생성
    void GenerateCircleMap()
    {
        int radius = Mathf.CeilToInt(circleRadius);

        for (int x = -radius; x <= radius; x++)
        {
            for (int z = -radius; z <= radius; z++)
            {
                if (x * x + z * z > circleRadius * circleRadius)
                    continue;

                Tile selectedTile = GetRandomTile();

                Vector3 position = new Vector3(
                    x * tileSize,
                    0,
                    z * tileSize
                );

                Tile newTile = Instantiate(
                    selectedTile,
                    position,
                    Quaternion.identity
                );
                generatedTiles.Add(newTile);
            }
        }
    }

    // Seed 기반 랜덤 타일 선택
    Tile GetRandomTile()
    {
        // 0~5 중 하나 선택
        int roll = rng.Next(6);

        // 5/6 확률로 일반 타일
        if (roll < 5)
        {
            int index = rng.Next(normalTiles.Length);
            return normalTiles[index];
        }

        // 1/6 확률로 강화 타일
        int enhancedIndex = rng.Next(enhancedTiles.Length);
        return enhancedTiles[enhancedIndex];
        }

    // 정사각형: 네 모서리
    void SetSquareSpawnPoints(Transform[] points)
    {
        SetPosition(points[0], 0, 0);
        SetPosition(points[1], (width - 1) * tileSize, 0);
        SetPosition(points[2], 0, (height - 1) * tileSize);
        SetPosition(points[3], (width - 1) * tileSize, (height - 1) * tileSize);
    }

    // 삼각형: 세 꼭짓점 + 중심
    void SetTriangleSpawnPoints(Transform[] points)
    {
        float size = tileSize;
        float extent = triangleRows - 1;

        SetPosition(points[0], 0, extent * size);
        SetPosition(points[1], -extent * size, 0);
        SetPosition(points[2], extent * size, 0);
        SetPosition(points[3], 0, (extent / 3f) * size);
    }

    // 원형: 네 방향
    void SetCircleSpawnPoints(Transform[] points)
    {
        float radius = 5f * tileSize;

        SetPosition(points[0], 0, radius);
        SetPosition(points[1], radius, 0);
        SetPosition(points[2], 0, -radius);
        SetPosition(points[3], -radius, 0);
    }

    
    void SetSpawnPoints(MapShape selectedShape)
    {
        GameObject spawnParent = GameObject.Find("SpawnPoints");

        if (spawnParent == null)
        {
            Debug.LogError("SpawnPoints 오브젝트를 찾을 수 없습니다.");
            return;
        }

        Transform[] spawnPoints = new Transform[4];

        for (int i = 0; i < 4; i++)
        {
            spawnPoints[i] = spawnParent.transform.Find(
                "SpawnPoint0" + (i + 1)
            );

            if (spawnPoints[i] == null)
            {
                Debug.LogError(
                    "SpawnPoint0" + (i + 1) + "을 찾을 수 없습니다."
                );
                return;
            }
        }

        // 기존 스폰 위치 설정 유지
        switch (selectedShape)
        {
            case MapShape.Square:
                SetSquareSpawnPoints(spawnPoints);
                break;

            case MapShape.Triangle:
                SetTriangleSpawnPoints(spawnPoints);
                break;

            case MapShape.Circle:
                SetCircleSpawnPoints(spawnPoints);
                break;
        }

        // 맵 형태별 중심 계산
        Vector3 mapCenter;

        switch (selectedShape)
        {
            case MapShape.Square:
                mapCenter = new Vector3(
                    (width - 1) * tileSize * 0.5f,
                    0f,
                    (height - 1) * tileSize * 0.5f
                );
                break;

            case MapShape.Triangle:
                mapCenter = new Vector3(
                    0f,
                    0f,
                    (triangleRows - 1) * tileSize / 3f
                );
                break;

            case MapShape.Circle:
            default:
                mapCenter = Vector3.zero;
                break;
        }

        // 각 스폰 포인트가 맵 중심을 바라보도록 설정
        foreach (Transform point in spawnPoints)
        {
            Vector3 direction = mapCenter - point.position;
            direction.y = 0f;

            // 중심과 같은 위치에 있는 경우 회전 유지
            if (direction.sqrMagnitude > 0.001f)
            {
                point.rotation = Quaternion.LookRotation(
                    direction,
                    Vector3.up
                );
            }
        }
    }


    // 스폰 위치 설정 (기존 Y 높이 유지)
    void SetPosition(Transform point, float x, float z)
    {
        Vector3 position = point.position;

        position.x = x;
        position.z = z;

        point.position = position;
    }



    public void SetBackground(MapShape shape)
    {
        squareBackground.SetActive(false);
        triangleBackground.SetActive(false);
        circleBackground.SetActive(false);

        switch (shape)
        {
            case MapShape.Square:
                squareBackground.SetActive(true);
                break;

            case MapShape.Triangle:
                triangleBackground.SetActive(true);
                break;

            case MapShape.Circle:
                circleBackground.SetActive(true);
                break;
        }
    }

    void SetSkybox(MapShape shape)
    {
        switch (shape)
        {
            case MapShape.Square:
                RenderSettings.skybox = squareSkybox;
                break;

            case MapShape.Triangle:
                RenderSettings.skybox = triangleSkybox;
                break;

            case MapShape.Circle:
                RenderSettings.skybox = circleSkybox;
                break;
        }
    }

    IEnumerator RemoveTilesRoutine()
    {
        while (GameStateManager.Instance != null &&
               GameStateManager.Instance.CurrentPhase == GamePhase.Playing)
        {
            // 다음 타일 제거까지 55초 대기
            yield return new WaitForSeconds(55f);

            if (GameStateManager.Instance == null ||
                GameStateManager.Instance.CurrentPhase != GamePhase.Playing)
            {
                yield break;
            }

            int index = GetRandomActiveTileIndex();

            if (index == -1)
            {
                Debug.Log("[MapGenerator] 제거할 타일이 없습니다.");
                yield break;
            }

            Tile targetTile = generatedTiles[index];

            // 제거 대상 타일 경고 시작
            targetTile.StartWarning(warningMaterials, 5f, 0.25f);

            Debug.Log($"[MapGenerator] 타일 경고 시작 / Index: {index}");

            // 5초 동안 경고
            yield return new WaitForSeconds(5f);

            // 경고 도중 게임이 끝났다면 제거하지 않음
            if (GameStateManager.Instance == null ||
                GameStateManager.Instance.CurrentPhase != GamePhase.Playing)
            {
                targetTile.StopWarning();
                yield break;
            }

            // 타일 제거
            RemoveTile(index);

            Debug.Log($"[MapGenerator] 타일 제거 완료 / Index: {index}");
        }
    }

    // 살아 있는 타일 중 하나를 랜덤으로 선택
    public int GetRandomActiveTileIndex()
    {
        List<int> activeIndices = new List<int>();

        for (int i = 0; i < generatedTiles.Count; i++)
        {
            if (generatedTiles[i] != null)
            {
            activeIndices.Add(i);
            }
        }

        if (activeIndices.Count == 0)
            return -1;

        int randomIndex = removeRng.Next(activeIndices.Count);

        return activeIndices[randomIndex];
    }

    // 지정된 인덱스의 타일 제거
    public void RemoveTile(int index)
    {
        if (index < 0 || index >= generatedTiles.Count)
            return;

        if (generatedTiles[index] == null)
            return;

        Destroy(generatedTiles[index].gameObject);

        generatedTiles[index] = null;
    }
}
