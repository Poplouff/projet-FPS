using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

public class createCube : MonoBehaviour
{
    public GameObject cube;

    public void SpawnCube()
    {
        Instantiate(cube);
    }
}
