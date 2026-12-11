using UnityEngine;
using Unity.Mathematics;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Camera), typeof(Follow2D))]
public class FollowCamera2D : MonoBehaviour
{
    [SerializeField] private Tilemap boundingTileMap;

    private Camera viewCamera;
    private Follow2D follow2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        viewCamera = GetComponent<Camera>();
        follow2D = GetComponent<Follow2D>();
    }

    void Start()
    {
        if (boundingTileMap)
        {
            boundingTileMap.CompressBounds();
            CalculateBounds();
        }
    }


    private void CalculateBounds()
    {
        if (!boundingTileMap) return;

        float halfHeight = viewCamera.orthographicSize;
        float halfWidth = halfHeight * viewCamera.aspect;

        Bounds bounds = boundingTileMap.localBounds;

        Vector3 worldMin = boundingTileMap.transform.TransformPoint(bounds.min);
        Vector3 worldMax = boundingTileMap.transform.TransformPoint(bounds.max);

        follow2D.LeftBound = worldMin.x + halfWidth;
        follow2D.RightBound = worldMax.x - halfWidth;

        follow2D.BottomBound = worldMin.y + halfHeight;
        follow2D.TopBound = worldMax.y - halfHeight;

        //if level is too narrow, centre camera.
        if (follow2D.LeftBound > follow2D.RightBound)
        {
            float centerX = (worldMin.y + worldMax.y) / 2f;
            follow2D.LeftBound = centerX;
            follow2D.RightBound = centerX;
        }
    }
}