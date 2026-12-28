using Playground.UserInterface;
using Playground.Utilities;
using UnityEngine;

namespace Playground.Attributes
{
    [AddComponentMenu("Playground/Attributes/Resource")]
    [RequireComponent(typeof(SpriteRenderer))]
    public class ResourceAttribute : MonoBehaviour
    {
        public int
            resourceIndex; //the "type of resource", this index points to the array in the centralised InventoryResources ScriptableObject

        public int amount = 1;

        private UIScript userInterface;


        //This will create a dialog window asking for which Collider2D to add
        private void Reset()
        {
            Utils.Collider2DDialogWindow(gameObject, true);
        }


        // Start is called at the beginning
        private void Start()
        {
            // Find the UI in the scene and store a reference for later use
            userInterface = FindAnyObjectByType<UIScript>();
        }


        private void OnTriggerEnter2D(Collider2D otherCollider)
        {
            // is the other object a player?
            if (otherCollider.CompareTag("Player")
                || otherCollider.CompareTag("Player2"))
            {
                if (userInterface != null)
                    userInterface.AddResource(resourceIndex, amount, GetComponent<SpriteRenderer>().sprite);
                else
                    Debug.LogWarning(
                        "User Interface is not in the scene, so the resource cannot be displayed and put in the inventory.");

                Destroy(gameObject);
            }
        }
    }
}