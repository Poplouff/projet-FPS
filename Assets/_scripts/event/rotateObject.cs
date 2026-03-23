using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

public class RotateCube : MonoBehaviour
{
    public GameObject cube;
    public int rotate;

    public void RotateTheCube()
    {
    }

    public void FixedUpdate()
    {
        if (rotate <= 30)
        {
            cube.transform.Rotate(0, 1, 0);
            rotate++;
        }
    }
}
