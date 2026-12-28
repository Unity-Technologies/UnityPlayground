using Playground.UserInterface;
using Playground.Utilities;
using UnityEngine;

namespace Playground.Attributes
{
    [AddComponentMenu("Playground/Attributes/Collectable")]
    public class CollectableAttribute : MonoBehaviour
    {
        public int pointsWorth = 1;

        private UIScript userInterface;


        //This will create a dialog window asking for which Collider2D to add
        private void Reset()
        {
            Utils.Collider2DDialogWindow(gameObject, true);
        }

        private void Start()
        {
            // Find the UI in the scene and store a reference for later use
            userInterface = FindAnyObjectByType<UIScript>();
        }


        // This function gets called every time this object collides with another
        private void OnTriggerEnter2D(Collider2D otherCollider)
        {
            string playerTag = otherCollider.gameObject.tag;

            // is the other object a player?
            if (playerTag == "Player" || playerTag == "Player2")
            {
                if (userInterface != null)
                {
                    // add one point
                    int playerId = playerTag == "Player" ? 0 : 1;
                    userInterface.AddPoints(playerId, pointsWorth);
                }

                // then destroy this object
                Destroy(gameObject);
            }
        }
    }
}