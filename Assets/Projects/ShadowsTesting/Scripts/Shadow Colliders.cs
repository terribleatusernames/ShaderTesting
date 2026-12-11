using Clipper2Lib;
using System.Collections.Generic;
using UnityEngine;

public class ShadowColliders : MonoBehaviour
{
    public Transform lightTransform;

    private MeshFilter filter;

    public LayerMask layerFilter;

    public GameObject polygonColliderHolder;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        GenerateShadowColliders();
    }


    private void DeleteShadowColliders()
    {
        
    }

    private void GenerateShadowColliders()
    {
        float lightY = lightTransform.position.y;

        filter = GetComponent<MeshFilter>();

        layerFilter = LayerMask.GetMask("Floor");

        var mesh = filter.mesh;

        PathsD shadowTris = new PathsD();
        PathsD cutTris = new PathsD();

        Vector3 castDirection = new Vector3(0, 1, 1).normalized;


        for (int i = 0; i < mesh.triangles.Length; i += 3)
        {
            //max===
            Vector3 firstPoint = transform.TransformPoint(mesh.vertices[mesh.triangles[i]]);
            Vector3 secondPoint = transform.TransformPoint(mesh.vertices[mesh.triangles[i + 1]]);
            Vector3 thirdPoint = transform.TransformPoint(mesh.vertices[mesh.triangles[i + 2]]);

            PathD path = new PathD();

            Vector2 point1 = (CastRayShadow(lightTransform.position, firstPoint));
            Vector2 point2 = (CastRayShadow(lightTransform.position, secondPoint));
            Vector2 point3 = (CastRayShadow(lightTransform.position, thirdPoint));
            //max===

            //add the points to the PathsD polygon
            path.Add(new PointD(point1.x, point1.y));
            path.Add(new PointD(point2.x, point2.y));
            path.Add(new PointD(point3.x, point3.y));

            //reverse the path if its clockwise

            //clipper2 will negate the shapes when they merge if they are clockwise. 
            //this happens because when we take the 3d shape then flatten it down the areas become negative for some reason.
            //in all honestly i dont quite understand why this happens but it does and this is the fix for it.
            if (!Clipper.IsPositive(path))
                path.Reverse();

            //add polygon to list
            shadowTris.Add(path);

           
        }
       //merge shadow shape
        PathsD merged = Clipper.Union(shadowTris, FillRule.NonZero);

        //do literally the same thing as above but with new angle
        for (int i = 0; i < mesh.triangles.Length; i += 3)
        {
            Vector3 firstPoint = transform.TransformPoint(mesh.vertices[mesh.triangles[i]]);
            Vector3 secondPoint = transform.TransformPoint(mesh.vertices[mesh.triangles[i + 1]]);
            Vector3 thirdPoint = transform.TransformPoint(mesh.vertices[mesh.triangles[i + 2]]);

            if (firstPoint.y < lightY || secondPoint.y < lightY || thirdPoint.y < lightY)
                continue;

            PathD cutPath = new PathD();

            //only change is where we call the cast
            Vector2 point1 = (CastRayFloor(firstPoint, castDirection));
            Vector2 point2 = (CastRayFloor(secondPoint, castDirection));
            Vector2 point3 = (CastRayFloor(thirdPoint, castDirection));


            cutPath.Add(new PointD(point1.x, point1.y));
            cutPath.Add(new PointD(point2.x, point2.y));
            cutPath.Add(new PointD(point3.x, point3.y));

            if (!Clipper.IsPositive(cutPath))
                cutPath.Reverse();

            cutTris.Add(cutPath);


        }

        //merge cut shape
        PathsD cutShape = Clipper.Union(cutTris, FillRule.NonZero);

        //cut shape from shadow
        PathsD result = Clipper.Difference(merged, cutShape, FillRule.NonZero);

        //clean up the tiny slivers that sometimes show up when subtracting
        PathsD cleaned = new PathsD();
        foreach (PathD p in result)
        {
            if (System.Math.Abs(Clipper.Area(p)) > .5)   // tune this number when u find more slivers (kinda just need to eyeball it idk how to accurately find)
                cleaned.Add(p);
        }

        PolygonCollider2D col = polygonColliderHolder.AddComponent<PolygonCollider2D>();
        col.pathCount = cleaned.Count;

        for (int i = 0; i < cleaned.Count; i++)
        {
            PathD path = cleaned[i];
            Vector2[] points = new Vector2[path.Count];

            for (int j = 0; j < path.Count; j++)
            {
                points[j] = new Vector2((float)path[j].x, (float)path[j].y);
            }
            col.SetPath(i, points);
        }

    }
    private Vector2 CastRayFloor(Vector3 origin, Vector3 direction)
    {
        Ray ray = new Ray(origin - direction * 0.9f, direction);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, layerFilter))
        {
            return new Vector2(hit.point.x, hit.point.y);
        }

        return Vector2.zero;
    }

    private Vector2 CastRayShadow(Vector3 origin, Vector3 vertex)
    {
        Ray ray = new Ray(origin, (vertex - origin).normalized);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, layerFilter))
        {
            return new Vector2(hit.point.x, hit.point.y);
        }

        return Vector2.zero;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
