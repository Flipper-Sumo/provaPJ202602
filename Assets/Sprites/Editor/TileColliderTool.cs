using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class TileColliderTool
{
    [MenuItem("Tools/Tiles/Colocar Collider Type = Grid em todos os Tiles")]
    static void SetAllGrid()
    {
        int count = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Tile", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile == null) continue;
            if (tile.colliderType == Tile.ColliderType.Grid) continue;

            tile.colliderType = Tile.ColliderType.Grid;
            EditorUtility.SetDirty(tile);
            count++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Tiles alterados para Collider Type = Grid: " + count);
    }
}