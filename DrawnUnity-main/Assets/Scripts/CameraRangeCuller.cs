using System.Collections.Generic;
using UnityEngine;

public class CameraRangeCuller
{
    private readonly Camera camera;
    private readonly float maxDistance;
    private readonly float maxSide;
    private readonly List<Matrix4x4> output = new List<Matrix4x4>();

    public CameraRangeCuller(Camera camera, float maxDistance, float maxSide)
    {
        this.camera = camera;
        this.maxDistance = maxDistance;
        this.maxSide = maxSide;
    }

    public List<Matrix4x4> Cull(List<Matrix4x4> source)
    {
        output.Clear();

        Vector3 forward = camera.transform.forward;
        Vector3 camPos = camera.transform.position;

        for (int i = 0; i < source.Count; i++)
        {
            Matrix4x4 matrix = source[i];
            Vector3 pos = matrix.GetPosition();
            Vector3 toObject = pos - camPos;

            float along = Vector3.Dot(forward, toObject);
            Vector3 sideways = toObject - forward * along;
            float sideDistance = sideways.magnitude;

            if (along < 0f || along > maxDistance || sideDistance > maxSide)
            {
                output.Add(Matrix4x4.TRS(pos, matrix.rotation, Vector3.zero));
            }
            else
            {
                output.Add(matrix);
            }
        }

        return output;
    }
}