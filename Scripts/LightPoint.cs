using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightPoint : MonoBehaviour
{

    public List<Vector3> path;

    /// <summary>
    /// Creates a new lightpoint object at the designated position and size, and with correct frame rate and path
    /// </summary>
    /// <param name="_path"></param>
    /// <param name="size"></param>
    /// <param name="_frameRate"></param>
    /// <param name="mat"></param>
    public void SetValues (string _name, List<Vector3> _path, float size, Material mat)
    {
        name = _name;
        SetMaterial(mat);
        SetScale(size);
        path = _path;
        //transform.SetPositionAndRotation(path[0], transform.rotation); //set position to designated position
    }

    public void addFrame(Vector3 point)
    {
        //print("adding " + point);
        path.Add(point);
    }

    public void setPositionFromFrame(int frame)
    {
        //23-1213 PREVENT OVERFLOW FOR THIS EXPERIMENT
        if(frame > path.Count-1)
            frame = path.Count-1;

        transform.position = path[frame];
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetMaterial(Material newMat)
    {
        gameObject.GetComponent<MeshRenderer>().material = newMat; //set material to specified material

    }

    public void SetScale(float scale)
    {
        transform.localScale = new Vector3(scale, scale, scale); //set transform scale to new scale
        //print("rescaled " + scale);
    }
}
