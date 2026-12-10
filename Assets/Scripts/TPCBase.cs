using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static UnityEngine.Audio.GeneratorInstance;

namespace PGGE
{
    // The base class for all third-person camera controllers
    public abstract class TPCBase
    {
        protected Transform mCameraTransform;
        protected Transform mPlayerTransform;
        protected int mObstacle;
        
        protected float currentDesiredDistance;

        //This is to simply a way to initialised the ideal vector on intialisation of scene via protected, while not needing a object in scene to instantiate it.
        // Do note that defaultOrbitDistance is place in PlayerMovement simply because it is the script that intialises the variables and allow for real time edits in the editor.during debugging.
        [SerializeField] protected float collisionSkin = 0.2f;   // offset from wall
        [SerializeField] protected float sphereRadius = 0.25f;   // spherecast radius
        [SerializeField] protected float easeSpeed = 8f;         // how fast to catch up
        protected virtual void Start()
        {
            currentDesiredDistance = PlayerMovement.defaultOrbitDistance;
        }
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
        public LayerMask Obstacle
        {
            get
            {
                return mObstacle = LayerMask.GetMask("Obstacle");
            }
        }

        public TPCBase(Transform cameraTransform, Transform playerTransform)
        {
            mCameraTransform = cameraTransform;
            mPlayerTransform = playerTransform;
        }


        public void RepositionCamera()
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
            Vector3 currentCameraToPlayer = cam - player;
            // dir is normalised for spherecast,however 
            Vector3 dir = currentCameraToPlayer.normalized;
            // radius is determined by simply making checking the Magnitude of the cameraToPlayer as to adjust it when the spherecast is used
            // generally,it is usually bad to implement it like this, as mPlayer and mCamera is constant.But since it will be repositioned,its
            // fine
            float radiusOfSphereCast = sphereRadius;
            // Max Spherecast should be determined simply by the ideal distance of the max range it can help readjust the camera,
            // it is already done in the top part of the code.It is not initialised here due to it needing to stop it from re-initialising in the function scope
            // Layermask should be determined by at GameConstants,for now  I will simply pass it over to his script
            int obstacle = PlayerMovement.Obstacle;
            // hit var
            RaycastHit hit;
            // This part here is to set the base for the camera position if nothing it blocking
            float targetDistance = currentDesiredDistance;
            // This part here is the spherecast for unity It should be on hit it starts to dampen in and out. There is also a planned offset to stop it from colliding too much;
            // Spherecast is primarily chosen as raycast has a higher chance of overlapping the colliders between the wall and the raycast itself and cause clipping
            if (Physics.SphereCast(origin: player,
                radius: radiusOfSphereCast,
                direction: dir,
                hitInfo: out hit,
                maxDistance: currentDesiredDistance,
                layerMask: obstacle))
            {
                targetDistance = Mathf.Max(hit.distance - collisionSkin, 0.1f);
            }
            ;
            float t = 1f - Mathf.Exp(-easeSpeed * Time.deltaTime); // frame-rate independent
                                                                   // Apply ease-in-out curve to t for a softer feel
            float eased = Mathf.SmoothStep(0f, 1f, t);
            currentDesiredDistance = Mathf.Lerp(currentDesiredDistance, targetDistance, eased);

            
            mCameraTransform.position = player + dir * currentDesiredDistance;


        }
        public abstract void Update();
    }
}
