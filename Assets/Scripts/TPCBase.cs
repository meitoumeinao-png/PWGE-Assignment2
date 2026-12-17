using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using static UnityEngine.Audio.GeneratorInstance;

namespace PGGE
{
    // The base class for all third-person camera controllers
    public abstract class TPCBase
    {
        protected Transform mCameraTransform;
        protected Transform mPlayerTransform;
  


        //This is to simply a way to initialised the ideal vector on intialisation of scene via protected, while not needing a object in scene to instantiate it.
        // Do note that defaultOrbitDistance is place in PlayerMovement simply because it is the script that intialises the variables and allow for real time edits in the editor.during debugging.
        protected float collisionSkin = 0.4f;   // offset from wall
         protected float sphereRadius = 0.25f;   // spherecast radius
         protected float easeSpeed = 8f;         // how fast to catch up
        private const float MinCameraDistance = 0.1f;

        public Transform CameraTransform
        {
            get
            {
                return mCameraTransform;
            }
        }
        public Transform PlayerTransform
        {
            get
            {
                return mPlayerTransform;
            }
        }


        public TPCBase(Transform cameraTransform, Transform playerTransform)
        {
            mCameraTransform = cameraTransform;
            mPlayerTransform = playerTransform;
        }


        public void RepositionCamera(Vector3 desiredPosition)
        {
            //-------------------------------------------------------------------
            // Implement here.
            //-------------------------------------------------------------------
            //-------------------------------------------------------------------
            // Hints:
            //-------------------------------------------------------------------
            // check collision between camera and the player.
            // find the nearest collision point to the player
            // shift the camera position to the nearest intersected point
            //-------------------------------------------------------------------


            //Making the Vectors and variables(radius,direction,maxdistance) for the spherecast.
            // Player position as the origin
            Vector3 player = mPlayerTransform.position;
            // Camera position
            Vector3 cam = mCameraTransform.position;

            // direction should be from player to camera due to player being the subject ,so the vector should go to mPlayer to mCamera
            // This should be continously updated as it is place in update for the object lifecycle
            // looking for vector representation from cam to player to normalise into current distance to use for direction checking
            
            Vector3 currentCameraToPlayer = (cam - player);
            float currentDistance = currentCameraToPlayer.magnitude;

            // radius is determined by simply making checking the Magnitude of the cameraToPlayer as to adjust it when the spherecast is used
            // generally,it is usually bad to implement it like this, as mPlayer and mCamera is constant.But since it will be repositioned,its
            // fine
            float radiusOfSphereCast = sphereRadius;
            // Max Spherecast should be determined simply by the ideal distance of the max range it can help readjust the camera,
            // it is already done in the top part of the code.It is not initialised here due to it needing to stop it from re-initialising in the function scope
            // Layermask should be determined by at GameConstants,for now  I will simply pass it over to his script
            
            // hit var
            RaycastHit hit;
            // This part here is to set the base for the camera position if nothing it blocking
            Vector3 playerPos = mPlayerTransform.position;
            Vector3 toDesired = desiredPosition - playerPos;
            float desiredDistance = toDesired.magnitude;
            if (desiredDistance < 0.0001f)
                return;

            float allowedDistance = desiredDistance;


            // dir is normalised for spherecast, This is basically a if statement wrapped in a variable where it checks the float of current distance that assumes cam is facing player and to guard against the 0.001f for errors.
            //else the camera simply just moves forward Since,there is no collision
            Vector3 dir = currentDistance > 0.0001f ? currentCameraToPlayer / currentDistance : mCameraTransform.forward;
            //This part here now handles the variables for the later dampening and logic

            // This part here is the spherecast for unity It should be on hit it starts to dampen in and out. There is also a planned offset to stop it from colliding too much;
            // Spherecast is primarily chosen as raycast has a higher chance of overlapping the colliders between the wall and the raycast itself and cause clipping



            int obstacleMask = LayerMask.GetMask("Obstacle");
            if (Physics.SphereCast(origin: player,
                radius: radiusOfSphereCast,
                direction: dir,
                hitInfo: out hit,
                maxDistance: desiredDistance,
                layerMask: obstacleMask))
            {
                Vector3 pointOutside = hit.point + hit.normal * collisionSkin; // On collision,it simply takes the vector point of collision and surface of when the ray is hit
                                                                               //to be add together and have a 0.2f add as the vector offset
                allowedDistance = Vector3.Distance(player, pointOutside);
                allowedDistance = Mathf.Max(allowedDistance, 0.1f);   //It is then put into Mathf as a way to check if something is hit else,0.1 is used instead for camera without collision with objects

            }
            ;
            float newDistance;
            if (allowedDistance < currentDistance)
            {
                newDistance = allowedDistance; // We pass the var to new distance to stop it from reintialising in update              
            }
            else
            {
                float t = 1f - Mathf.Exp(-easeSpeed * Time.deltaTime);  // done to be outside of frames and to do a ease in deceleration in t for the lerp
                newDistance = Mathf.Lerp(currentDistance, allowedDistance, t);// becuase of the t manipulation,instead of it moving smoothly with lerp it moves as a ease in deceleration
            }

            mCameraTransform.position = player + dir * newDistance; // This is the readjustmnet part of the cam that moves the player to a new scaled vector via newDistance(dir) in a math representation



        }
        public abstract void Update();
    }
}
