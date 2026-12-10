
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GraphicsPipeline : MonoBehaviour
{
    StreamWriter writer;
    public Texture2D letterTexture;
    GameObject letterObject;
    float angle = 0f;

    void Start()
    {

        // STREAMWRITER created by AI to automate calculations and write to Data.txt file. I do already know the formulas for the transformations,
        // but I want to automate the calculations and write them to a file for documentation purposes.
        string filePath = Path.Combine(Application.dataPath, "Data.txt");
        writer = new StreamWriter(filePath, false);


        try
        {
            writer.WriteLine("GRAPHICS ASSIGNMENT 1");
            writer.WriteLine("T Number: T00255407");
            writer.WriteLine("====================================");


            Model myModel = new Model();
            letterObject = myModel.CreateUnityGameObject();
            letterObject.name = "Letter A";

            MeshRenderer meshRenderer =
                letterObject.GetComponent<MeshRenderer>();

            Material textureMaterial =
                new Material(Shader.Find("Standard"));

            textureMaterial.mainTexture = letterTexture;
            textureMaterial.color = Color.red;

            meshRenderer.material = textureMaterial;

            // STEP 1: VERTICES OF LETTER A

            List<Vector3> verts3 = myModel.vertices;
            List<Vector4> verts = convertToHomg(verts3);

            writeVectorsToFile(
                verts,
                "VERTICES OF LETTER A",
                "===================================="
            );


            // STEP 2: ROTATION

            Vector3 axis = new Vector3(20, -1, -1).normalized;

            Matrix4x4 rotationMatrix =
                Matrix4x4.TRS(
                    Vector3.zero,
                    Quaternion.AngleAxis(angle, axis),
                    Vector3.one
                );

            writeMatrixToFile(
                rotationMatrix,
                "ROTATION MATRIX",
                "------------------------------------"
            );

            List<Vector4> imageAfterRotation =
                applyTransformation(verts, rotationMatrix);

            writeVectorsToFile(
                imageAfterRotation,
                "IMAGE AFTER ROTATION",
                "===================================="
            );


            // STEP 3: SCALE

            Vector3 scale = new Vector3(20, 1, 1);

            Matrix4x4 scaleMatrix =
                Matrix4x4.TRS(
                    Vector3.zero,
                    Quaternion.identity,
                    scale
                );

            writeMatrixToFile(
                scaleMatrix,
                "SCALE MATRIX",
                "------------------------------------"
            );

            // SINGLE MATRIX FOR ROTATION AND SCALE

            Matrix4x4 rotationScaleMatrix =
                scaleMatrix * rotationMatrix;

            writeMatrixToFile(
                rotationScaleMatrix,
                "SINGLE MATRIX OF TRANSFORMATIONS (ROTATION AND SCALE)",
                "------------------------------------"
            );

            List<Vector4> imageAfterScale =
                applyTransformation(imageAfterRotation, scaleMatrix);

            writeVectorsToFile(
                imageAfterScale,
                "IMAGE AFTER SCALE",
                "===================================="
            );


            // STEP 4: TRANSLATION

            Vector3 translation = new Vector3(2, -5, 0);

            Matrix4x4 translationMatrix =
                Matrix4x4.TRS(
                    translation,
                    Quaternion.identity,
                    Vector3.one
                );

            writeMatrixToFile(
                translationMatrix,
                "TRANSLATION MATRIX",
                "------------------------------------"
            );

            List<Vector4> imageAfterTranslation =
                applyTransformation(imageAfterScale, translationMatrix);

            writeVectorsToFile(
                imageAfterTranslation,
                "IMAGE AFTER TRANSLATION",
                "===================================="
            );

            // COMBINED MATRIX FOR ROTATION, SCALE AND TRANSLATION

            Matrix4x4 transformationMatrix =
                translationMatrix * scaleMatrix * rotationMatrix;

            writeMatrixToFile(
                transformationMatrix,
                "SINGLE MATRIX OF TRANSFORMATIONS (ROTATION, SCALE AND TRANSLATION)",
                "------------------------------------"
            );

            writeVectorsToFile(
                applyTransformation(verts, transformationMatrix),
                "IMAGE AFTER TRANSFORMATIONS",
                "===================================="
            );


            // STEP 5: VIEWING TRANSFORMATION

            Vector3 cameraPosition = new Vector3(22, 2, 49);
            Vector3 cameraLookAt = new Vector3(-1, 20, -1);
            Vector3 cameraUp = new Vector3(0, -1, 20);

            Matrix4x4 viewingMatrix =
                Matrix4x4.LookAt(
                    cameraPosition,
                    cameraLookAt,
                    cameraUp
                );

            writeMatrixToFile(
                viewingMatrix,
                "VIEWING MATRIX",
                "------------------------------------"
            );

            List<Vector4> imageAfterViewing =
                applyTransformation(imageAfterTranslation, viewingMatrix);

            writeVectorsToFile(
                imageAfterViewing,
                "IMAGE AFTER VIEWING MATRIX",
                "===================================="
            );


            // STEP 6: PROJECTION
            // Projection onto the plane z = -1

            Matrix4x4 projectionMatrix = Matrix4x4.zero;

            projectionMatrix.m00 = 1;
            projectionMatrix.m11 = 1;
            projectionMatrix.m22 = 1;
            projectionMatrix.m32 = -1;

            writeMatrixToFile(
                projectionMatrix,
                "PROJECTION MATRIX",
                "------------------------------------"
            );


            // SINGLE MATRIX FOR EVERYTHING

            Matrix4x4 completeMatrix =
                projectionMatrix *
                viewingMatrix *
                translationMatrix *
                scaleMatrix *
                rotationMatrix;

            writeMatrixToFile(
                completeMatrix,
                "SINGLE MATRIX FOR EVERYTHING",
                "===================================="
            );


            // STEP 7: IMAGE AFTER PROJECTION

            List<Vector4> imageAfterProjection =
                applyTransformation(imageAfterViewing, projectionMatrix);

            writeVectorsToFile(
                imageAfterProjection,
                "PROJECTION BY HAND - BEFORE DIVISION",
                "------------------------------------"
            );


            // STEP 8: FINAL IMAGE
            // Perspective division

            List<Vector4> finalImage = new List<Vector4>();

            writer.WriteLine("PROJECTION BY HAND - PERSPECTIVE DIVISION");

            for (int i = 0; i < imageAfterProjection.Count; i++)
            {
                Vector4 v = imageAfterProjection[i];

                if (Mathf.Abs(v.w) > 0.00001f)
                {
                    Vector4 projectedVertex = new Vector4(
                        v.x / v.w,
                        v.y / v.w,
                        v.z / v.w,
                        1
                    );

                    finalImage.Add(projectedVertex);

                    writer.WriteLine(
                        "Vertex " + i + ": ( " +
                        projectedVertex.x + " , " +
                        projectedVertex.y + " , " +
                        projectedVertex.z + " , " +
                        projectedVertex.w + " )"
                    );
                }
                else
                {
                    finalImage.Add(v);

                    writer.WriteLine(
                        "Vertex " + i + ": Cannot divide by zero"
                    );
                }
            }

            writeVectorsToFile(
                finalImage,
                "FINAL IMAGE",
                "===================================="
            );

            writer.WriteLine("END OF ASSIGNMENT DATA");

            /*Debug.Log("Graphics pipeline data written successfully.");
            Debug.Log("File location: " + filePath);
            */
        }
        finally
        {
            writer.Flush();
            writer.Close();
        }

        /*
        // LINE CLIPPING TEST

        Vector2 s = new Vector2(2, 4);
        Vector2 e = new Vector2(3, -3);

        print(Intercept(s, e, 0));

        if (LineClip(ref s, ref e))
        {
            print(s);
            print(e);
        }
        else
        {
            print("Line rejected");
        }
        */
    }


    // WRITE MATRIX TO FILE

    private void writeMatrixToFile(
        Matrix4x4 matrix,
        string before,
        string after)
    {
        writer.WriteLine(before);

        for (int i = 0; i < 4; i++)
        {
            Vector4 v = matrix.GetRow(i);

            writer.WriteLine(
                "( " + v.x + " , " +
                v.y + " , " +
                v.z + " , " +
                v.w + " )"
            );
        }

        writer.WriteLine(after);
    }


    // WRITE VECTORS TO FILE

    private void writeVectorsToFile(
        List<Vector4> verts,
        string before,
        string after)
    {
        writer.WriteLine(before);

        for (int i = 0; i < verts.Count; i++)
        {
            Vector4 v = verts[i];

            writer.WriteLine(
                "Vertex " + i + ": ( " +
                v.x + " , " +
                v.y + " , " +
                v.z + " , " +
                v.w + " )"
            );
        }

        writer.WriteLine(after);
    }


    // CONVERT VECTORS TO HOMOGENEOUS COORDINATES

    private List<Vector4> convertToHomg(List<Vector3> vertices)
    {
        List<Vector4> output = new List<Vector4>();

        foreach (Vector3 v in vertices)
        {
            output.Add(new Vector4(v.x, v.y, v.z, 1.0f));
        }

        return output;
    }


    // APPLY TRANSFORMATION MATRIX

    private List<Vector4> applyTransformation(
        List<Vector4> verts,
        Matrix4x4 transformMatrix)
    {
        List<Vector4> output = new List<Vector4>();

        foreach (Vector4 v in verts)
        {
            output.Add(transformMatrix * v);
        }

        return output;
    }


    // DISPLAY MATRIX

    private void displayMatrix(Matrix4x4 matrix)
    {
        for (int i = 0; i < 4; i++)
        {
            print(matrix.GetRow(i));
        }
    }


    void Update()
    {
        angle += 60f * Time.deltaTime;

        if (letterObject != null)
        {
            letterObject.transform.rotation =
                Quaternion.AngleAxis(angle, Vector3.up);
        }
    }


    // LINE CLIPPING


    bool LineClip(ref Vector2 start, ref Vector2 end)
    {
        OutCode inViewPort = new OutCode(false, false, false, false);

        OutCode startOC = new OutCode(start);
        OutCode endOC = new OutCode(end);

        // Both endpoints are inside the viewport
        if (startOC == inViewPort && endOC == inViewPort)
        {
            return true;
        }

        // Both endpoints are outside on the same side
        if ((startOC * endOC) != inViewPort)
        {
            return false;
        }

        if (startOC == inViewPort)
        {
            return LineClip(ref end, ref start);
        }

        if (startOC.u)
        {
            start = Intercept(start, end, 0);
            return LineClip(ref start, ref end);
        }

        if (startOC.d)
        {
            start = Intercept(start, end, 1);
            return LineClip(ref start, ref end);
        }

        if (startOC.l)
        {
            start = Intercept(start, end, 2);
            return LineClip(ref start, ref end);
        }

        if (startOC.r)
        {
            start = Intercept(start, end, 3);
            return LineClip(ref start, ref end);
        }

        return false;
    }



    // CALCULATE INTERSECTION WITH VIEWPORT EDGE

    Vector2 Intercept(Vector2 start, Vector2 end, int edgeIndex)
    {
        if (end.x != start.x)
        {
            float m = (end.y - start.y) / (end.x - start.x);

            switch (edgeIndex)
            {
                case 0:
                    if (m != 0)
                    {
                        return new Vector2(
                            start.x + (1 / m) * (1 - start.y),
                            1
                        );
                    }
                    else
                    {
                        if (start.y == 1)
                            return start;

                        return new Vector2(float.NaN, float.NaN);
                    }

                case 1:
                    if (m != 0)
                    {
                        return new Vector2(
                            start.x + (1 / m) * (-1 - start.y),
                            -1
                        );
                    }
                    else
                    {
                        if (start.y == -1)
                            return start;

                        return new Vector2(float.NaN, float.NaN);
                    }

                case 2:
                    return new Vector2(
                        -1,
                        start.y + m * (-1 - start.x)
                    );

                default:
                    return new Vector2(
                        1,
                        start.y + m * (1 - start.x)
                    );
            }
        }
        else
        {
            switch (edgeIndex)
            {
                case 0:
                    return new Vector2(start.x, 1);

                case 1:
                    return new Vector2(start.x, -1);

                case 2:
                    if (start.x == -1)
                        return start;

                    return new Vector2(float.NaN, float.NaN);

                default:
                    if (start.x == 1)
                        return start;

                    return new Vector2(float.NaN, float.NaN);
            }
        }
    }
}
