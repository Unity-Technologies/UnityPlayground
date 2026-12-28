using Playground.Utilities;
using UnityEngine;

namespace Playground.Attributes
{
    [AddComponentMenu("Playground/Attributes/Bullet")]
    public class BulletAttribute : MonoBehaviour
    {
        [HideInInspector] public int playerId;

        // This will create a dialog window asking for which Collider2D to add
        private void Reset()
        {
            Utils.Collider2DDialogWindow(gameObject, true);
        }
    }
}