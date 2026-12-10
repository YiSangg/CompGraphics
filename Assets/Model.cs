using UnityEngine;
using System.Collections.Generic;
public class Model
{
    public List<Vector3> vertices  = new List<Vector3>();
    public List<Vector3Int> faces = new List< Vector3Int>();


    public Model()
    {

        addVerts();
        addFaces();
    }


    void addVerts()
    {

        vertices.Add(new Vector3(-0.5f, 3.5f, 0f)); // 0
        vertices.Add(new Vector3(0.5f, 3.5f, 0f)); // 1
        vertices.Add(new Vector3(-1.5f, 2.5f, 0f)); // 2

        vertices.Add(new Vector3(-0.5f, 2.5f, 0f)); // 3
        vertices.Add(new Vector3(0.5f, 2.5f, 0f)); // 4
        vertices.Add(new Vector3(1.5f, 2.5f, 0f)); // 5

        vertices.Add(new Vector3(-0.5f, -0.5f, 0f)); // 6
        vertices.Add(new Vector3(0.5f, -0.5f, 0f)); // 7 
        vertices.Add(new Vector3(-0.5f, -1.5f, 0f)); // 8

        vertices.Add(new Vector3(0.5f, -1.5f, 0f)); // 9 
        vertices.Add(new Vector3(-1.5f, -3.5f, 0f)); // 10
        vertices.Add(new Vector3(-0.5f, -3.5f, 0f)); // 11

        vertices.Add(new Vector3(0.5f, -3.5f, 0f)); // 12
        vertices.Add(new Vector3(1.5f, -3.5f, 0f)); // 13

// BACKFACE

        vertices.Add(new Vector3(-0.5f, 3.5f, 0.5f)); // 14 0
        vertices.Add(new Vector3(0.5f, 3.5f, 0.5f)); // 15 1 
        vertices.Add(new Vector3(-1.5f, 2.5f, 0.5f)); // 16 2

        vertices.Add(new Vector3(-0.5f, 2.5f, 0.5f)); // 17 3
        vertices.Add(new Vector3(0.5f, 2.5f, 0.5f)); // 18 4 
        vertices.Add(new Vector3(1.5f, 2.5f, 0.5f)); // 19 5

        vertices.Add(new Vector3(-0.5f, -0.5f, 0.5f)); // 20 6
        vertices.Add(new Vector3(0.5f, -0.5f, 0.5f)); // 21 7
        vertices.Add(new Vector3(-0.5f, -1.5f, 0.5f)); // 22 8

        vertices.Add(new Vector3(0.5f, -1.5f, 0.5f)); // 23 9
        vertices.Add(new Vector3(-1.5f, -3.5f, 0.5f)); // 24 10
        vertices.Add(new Vector3(-0.5f, -3.5f, 0.5f)); // 25 11

        vertices.Add(new Vector3(0.5f, -3.5f, 0.5f)); // 26 12
        vertices.Add(new Vector3(1.5f, -3.5f, 0.5f)); // 27 13

    }

    void addFaces()
    {

    // FRONTFACE

        faces.Add(new Vector3Int(0,2,3)); //1
        faces.Add(new Vector3Int(3,2,10)); //2
        faces.Add(new Vector3Int(3,10,11)); //3
        faces.Add(new Vector3Int(0,3,1)); //4
        faces.Add(new Vector3Int(1,3,4)); //5
        faces.Add(new Vector3Int(1,4,5)); //6
        faces.Add(new Vector3Int(5,4,12)); //7
        faces.Add(new Vector3Int(5,12,13)); //8
        faces.Add(new Vector3Int(6,8,7)); //9
        faces.Add(new Vector3Int(7,8,9)); //10

    // BACKFACE
    
        faces.Add(new Vector3Int(14,16,17)); //1
        faces.Add(new Vector3Int(17,16,24)); //2
        faces.Add(new Vector3Int(17,24,25)); //3
        faces.Add(new Vector3Int(14,17,15)); //4
        faces.Add(new Vector3Int(15,17,18)); //5
        faces.Add(new Vector3Int(15,18,19)); //6
        faces.Add(new Vector3Int(19,18,26)); //7
        faces.Add(new Vector3Int(19,26,27)); //8
        faces.Add(new Vector3Int(20,22,21)); //9
        faces.Add(new Vector3Int(21,22,23)); //10

    //SIDEFACE

        faces.Add(new Vector3Int(0,14,1));
        faces.Add(new Vector3Int(1,14,15));
        faces.Add(new Vector3Int(1,19,5));
        faces.Add(new Vector3Int(1,15,19)); 
        faces.Add(new Vector3Int(16,14,0));
        faces.Add(new Vector3Int(0,2,16));
        
        faces.Add(new Vector3Int(7,6,21));
        faces.Add(new Vector3Int(6,20,21));

        faces.Add(new Vector3Int(17,20,6));
        faces.Add(new Vector3Int(6,3,17));

        faces.Add(new Vector3Int(7,21,18));
        faces.Add(new Vector3Int(18,4,7));

        faces.Add(new Vector3Int(18,17,3));
        faces.Add(new Vector3Int(3,4,18));

        faces.Add(new Vector3Int(24,16,2)); //SIDE OF A
        faces.Add(new Vector3Int(10,24,2));

        faces.Add(new Vector3Int(19,27,13)); //SIDE OF A
        faces.Add(new Vector3Int(13,5,19));

        faces.Add(new Vector3Int(8,22,25));
        faces.Add(new Vector3Int(11,8,25));

        faces.Add(new Vector3Int(9,12,26));
        faces.Add(new Vector3Int(9,26,23));

        faces.Add(new Vector3Int(25,24,10));
        faces.Add(new Vector3Int(25,10,11));

        faces.Add(new Vector3Int(27,26,12));
        faces.Add(new Vector3Int(27,12,13));

        faces.Add(new Vector3Int(23,22,8));
        faces.Add(new Vector3Int(23,8,9));

        /*for (int i = 0; i < vertices.Count; i++)
        {
            Debug.Log($"Base Vertex {i}: {vertices[i].ToString("F3")}");
        }
        */

    }

    Vector2 CalculateFrontBackUV(Vector3 vertex)
    {
        float u = (vertex.x + 1.5f) / 3.0f;
        float v = (vertex.y + 3.5f) / 7.0f;

        return new Vector2(u, v);
    }

    Vector2 CalculateSideUV(Vector3Int face, int vertexIndex)
    {
        Vector3 a = vertices[face.x];
        Vector3 b = vertices[face.y];
        Vector3 c = vertices[face.z];

        Vector3 current = vertices[vertexIndex];

        // Find the two vertices that are on the same Z plane.
        Vector3 edgeA = a;
        Vector3 edgeB = b;

        if (Mathf.Approximately(a.z, b.z))
        {
            edgeA = a;
            edgeB = b;
        }
        else if (Mathf.Approximately(a.z, c.z))
        {
            edgeA = a;
            edgeB = c;
        }
        else
        {
            edgeA = b;
            edgeB = c;
        }

        // Use the original vertex indices to give the edge
        // a consistent texture direction.
        int indexA = face.x;
        int indexB = face.y;

        if (Mathf.Approximately(edgeA.x, a.x) &&
            Mathf.Approximately(edgeA.y, a.y) &&
            Mathf.Approximately(edgeA.z, a.z))
        {
            indexA = face.x;
        }
        else if (Mathf.Approximately(edgeA.x, b.x) &&
                 Mathf.Approximately(edgeA.y, b.y) &&
                 Mathf.Approximately(edgeA.z, b.z))
        {
            indexA = face.y;
        }
        else
        {
            indexA = face.z;
        }

        if (Mathf.Approximately(edgeB.x, a.x) &&
            Mathf.Approximately(edgeB.y, a.y) &&
            Mathf.Approximately(edgeB.z, a.z))
        {
            indexB = face.x;
        }
        else if (Mathf.Approximately(edgeB.x, b.x) &&
                 Mathf.Approximately(edgeB.y, b.y) &&
                 Mathf.Approximately(edgeB.z, b.z))
        {
            indexB = face.y;
        }
        else
        {
            indexB = face.z;
        }

        int baseA = indexA % 14;
        int baseB = indexB % 14;

        float vCoord = baseA < baseB ? 0f : 1f;

        // If this is the other edge vertex, use the opposite V.
        if (vertexIndex == indexB)
            vCoord = baseA < baseB ? 1f : 0f;

        // The U coordinate represents the extrusion depth.
        float uCoord = current.z / 0.5f;

        return new Vector2(uCoord, vCoord);
    }




    public GameObject CreateUnityGameObject()
    {
        Mesh mesh = new Mesh();
        GameObject newGO = new GameObject();
     
        MeshFilter mesh_filter = newGO.AddComponent<MeshFilter>();
        MeshRenderer mesh_renderer = newGO.AddComponent<MeshRenderer>();


        List<Vector3> coords = new List<Vector3>();
        List<int> dummy_indices = new List<int>();
        List<Vector2> text_coords = new List<Vector2>();
        List<Vector3> normalz = new List<Vector3>();

        for (int i = 0; i < faces.Count; i++)
        {
            Vector3Int face = faces[i];

            Vector3 a = vertices[face.x];
            Vector3 b = vertices[face.y];
            Vector3 c = vertices[face.z];

            // Add vertices
            coords.Add(a);
            coords.Add(b);
            coords.Add(c);

            // Calculate UV coordinates
            if (i < 20)
            {
                
                text_coords.Add(CalculateFrontBackUV(a));
                text_coords.Add(CalculateFrontBackUV(b));
                text_coords.Add(CalculateFrontBackUV(c));
            }
            else
            {
                
                text_coords.Add(CalculateSideUV(face, face.x));
                text_coords.Add(CalculateSideUV(face, face.y));
                text_coords.Add(CalculateSideUV(face, face.z));
            }

            // Add triangle indices
            if (i < 10)
            {
                // Front face
                dummy_indices.Add(i * 3);
                dummy_indices.Add(i * 3 + 2);
                dummy_indices.Add(i * 3 + 1);
            }
            else
            {
                // Back and side faces
                dummy_indices.Add(i * 3);
                dummy_indices.Add(i * 3 + 1);
                dummy_indices.Add(i * 3 + 2);
            }
        }


        mesh.vertices = coords.ToArray();
        mesh.triangles = dummy_indices.ToArray();

        mesh.uv = text_coords.ToArray();

        mesh.RecalculateNormals();

        mesh_filter.mesh = mesh;

        return newGO;
    }


}
