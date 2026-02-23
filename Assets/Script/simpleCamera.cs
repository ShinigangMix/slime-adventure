using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleCamera : MonoBehaviour
{
    [SerializeField] GameObject thingToFollow;
    [SerializeField] BoxCollider2D cameraBounds;
    private Vector2 minBounds; 
    private Vector2 maxBounds; 
    private float camHalfWidth;
    private float camHalfHeight;
    void LateUpdate() {
        Vector3 targetPos = thingToFollow.transform.position + new Vector3(0,1,-10);

         float clampedX = Mathf.Clamp(targetPos.x, minBounds.x + camHalfWidth, maxBounds.x - camHalfWidth);
        float clampedY = Mathf.Clamp(targetPos.y, minBounds.y + camHalfHeight, maxBounds.y - camHalfHeight);

        transform.position = new Vector3(clampedX, clampedY, targetPos.z);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Start()
    {
        thingToFollow = GameObject.FindGameObjectWithTag("Player");
    if (cameraBounds != null)
    {
        
            Bounds bounds = cameraBounds.bounds;
            minBounds = bounds.min;
            maxBounds = bounds.max;

            Camera cam = Camera.main;
            camHalfHeight = cam.orthographicSize;
            camHalfWidth = camHalfHeight * cam.aspect; 
    }
    }
}
