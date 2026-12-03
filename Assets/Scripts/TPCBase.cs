using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PGGE
{
    // The base class for all third-person camera controllers
    public abstract class TPCBase
    {
        protected Transform mCameraTransform;
        protected Transform mPlayerTransform;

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


            Vector3 cameraPosition = CameraTransform.position;
            Vector3 playerPosition = PlayerTransform.position;
            Ray ray = new Ray(origin: cameraPosition, direction: -cameraPosition ); //This is to create ray for raycasting later, I put it here
            RaycastHit hit; //for easy reference
            //float radius = Vector3.Normalize(cameraPosition) / Vector3.Normalize(playerPosition);

            
            //if (Physics.SphereCast(ray, radius,out hit))
            //{

            //}

        }
        public abstract void Update();
    }
}
