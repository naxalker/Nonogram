using UnityEngine;
using UnityEngine.UI;

// Level textures keep the colored and the black-and-white picture side by side,
// so sampling exactly at the sprite edge can draw a line of the other picture.
public class UvInset : BaseMeshEffect
{
    private const float INSET = 0.002f;

    public override void ModifyMesh(VertexHelper vertexHelper)
    {
        if (!IsActive() || vertexHelper.currentVertCount == 0)
            return;

        UIVertex vertex = default;
        Vector4 center = Vector4.zero;

        for (int i = 0; i < vertexHelper.currentVertCount; i++)
        {
            vertexHelper.PopulateUIVertex(ref vertex, i);
            center += vertex.uv0 / vertexHelper.currentVertCount;
        }

        for (int i = 0; i < vertexHelper.currentVertCount; i++)
        {
            vertexHelper.PopulateUIVertex(ref vertex, i);
            vertex.uv0 = Vector4.Lerp(vertex.uv0, center, INSET);
            vertexHelper.SetUIVertex(vertex, i);
        }
    }
}
