using System.Collections.Generic;
using GridEngine.Core;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MoveMarker : USingleton<MoveMarker>
{
    public Tilemap tilemap;
    private LineRenderer lineRenderer;
    public List<Pos2> marked = new List<Pos2>();
    public List<GameObject> maskObjectPool = new List<GameObject>();
    public List<GameObject> activeMasks = new List<GameObject>();
    
    public Tile markerTile;
    
    private int maskPoolCount = 30;

    public GameObject markerCircleMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        for (int i = 0; i < maskPoolCount; i++)
        {
            var mask = Instantiate(markerCircleMask, new Vector3(0, 0, 0), Quaternion.identity, gameObject.transform);
            mask.SetActive(false);
            maskObjectPool.Add(mask);
        }
    }

    public void SetMarkedTiles(Queue<Pos2> tiles)
    {
        tilemap.ClearAllTiles();
        marked.Clear();
        marked.AddRange(tiles);
        ClearMasks();
        
        foreach (var pos in marked)
        {
            SetMarker(pos);
        }

        ConnectMarked();
    }

    public void ClearMarkedTiles()
    {
        tilemap.ClearAllTiles();
        marked.Clear();
        lineRenderer.positionCount = 0;
        ClearMasks();
    }
    
    public void SetMarker(Pos2 pos)
    {
        if(!marked.Contains(pos)) marked.Add(pos);
        tilemap.SetTile(new Vector3Int(pos.x, pos.y), markerTile);
        Vector3 localPos = tilemap.GetCellCenterLocal(new Vector3Int(pos.x, pos.y));
        AddMask(localPos);
    }

    public void AddMask(Vector3 pos)
    {
        var mask = maskObjectPool[maskObjectPool.Count - 1];
        maskObjectPool.RemoveAt(maskObjectPool.Count - 1);
        activeMasks.Add(mask);
        mask.SetActive(true);
        mask.transform.position = pos;
    }
    
    public void ClearMasks()
    {
        foreach(var mask in activeMasks) 
        {
            mask.SetActive(false);
            maskObjectPool.Add(mask);
        }
        activeMasks.Clear();
    }

    private void ConnectMarked()
    {
        lineRenderer.positionCount = marked.Count;
        for (int i = 0; i < marked.Count; i++)
        {
            Vector3 pos = tilemap.GetCellCenterLocal(new Vector3Int(marked[i].x, marked[i].y));
            pos = pos + new Vector3(0.25f, 0.25f, 0);
            lineRenderer.SetPosition(i, pos);
        }
    }
    
}
