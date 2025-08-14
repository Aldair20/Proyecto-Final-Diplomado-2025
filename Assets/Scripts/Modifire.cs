using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Modifire : MonoBehaviour
{
	public float speed;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Start");
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Actualizando...");
		
		transform.Rotate(Vector3.up*speed*Time.deltaTime);
    }
}
