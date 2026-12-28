using Playground.BaseClasses;
using Playground.Utilities;
using UnityEngine;

namespace Playground.Conditions
{
    [AddComponentMenu("Playground/Conditions/Condition Collision")]
    [RequireComponent(typeof(Collider2D))]
    public class ConditionCollision : ConditionBase
    {
        //This will create a dialog window asking for which Collider2D to add
        private void Reset()
        {
            Utils.Collider2DDialogWindow(gameObject);
        }

        // This function will be called when something touches the trigger collider
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.CompareTag(filterTag)
                || !filterByTag)
                ExecuteAllActions(collision.gameObject);
        }
    }
}