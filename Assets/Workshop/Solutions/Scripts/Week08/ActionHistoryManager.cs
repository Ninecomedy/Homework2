using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace Solution
{
    public class ActionHistoryManager : MonoBehaviour
    {
        // 1. Undo System using Stack
        private Stack<Vector2> undoStack = new Stack<Vector2>();
        private Stack<Vector2> redoStack = new Stack<Vector2>();


        // 2. Auto-Move System using Queue

        private Queue<Vector2> autoMoveQueue = new Queue<Vector2>();

        #region "This Is undoStack Function"

        /// Saves the current player state (position) to the undo stack.
        public void SaveStateForUndo(Vector2 currentPosition)
        {
            if (undoStack.Count == 0 || !undoStack.Peek().Equals(currentPosition)) 
            {
                undoStack.Push(currentPosition);
                Debug.Log($"Saved state for undo: {currentPosition}. Stack size: {undoStack.Count}");

                if (redoStack.Count > 0)
                {
                    redoStack.Clear();
                    Debug.Log("Cleared redo stack due to new action.");
                }
                Debug.Log($"State Save Position : {currentPosition}");
            }
        }
        /// Reverts the player's state to the previous one using the undo stack.
        /// </summary>
        public void UndoLastMove(OOPPlayer player)
        {
           if (undoStack.Count > 1)
            {
                Vector2 CurrentPosition = undoStack.Pop();
                redoStack.Push(CurrentPosition);

                Vector2 previousState = undoStack.Peek();
                transform.position = previousState;

                int toX = (int)transform.position.x;
                int toY = (int)transform.position.y;

                player.UpdatePosition(toX, toY);
                Debug.Log($"Undo Success!");
            }
        }
        public void RedoLastMove(OOPPlayer player)
        {
            if (redoStack.Count > 0)
            {
                Vector2 stateToRedo = redoStack.Pop();

                undoStack.Push(stateToRedo);

                transform.position = stateToRedo;

                int toX = (int)transform.position.x;
                int toY = (int)transform.position.y;

                player.UpdatePosition(toX, toY);
                Debug.Log($"Redo Success!");
            }
            else
            {
                Debug.Log("No moves to redo.");
            }
        }
        #endregion

        #region "This Is autoMoveQueue Function"

        public void StartAutoMoveSequence(OOPPlayer player)
        {
            List<Vector2> Sequence = new List<Vector2>
            {
                Vector2.right,
                Vector2.up,
                Vector2.up,
                Vector2.up,
                Vector2.right,
                Vector2.right,
                Vector2.right,
                Vector2.up,
                Vector2.up,
                Vector2.up,
                Vector2.right,
                Vector2.right,
                Vector2.right,
                Vector2.up,
            };
           
            player.isAutoMoving = true;
            StartCoroutine(ProcessAutoMoveSequence(Sequence, player));
        }
        public IEnumerator ProcessAutoMoveSequence(List<Vector2> moves, OOPPlayer player)
        {

            // 1. เตรียม Queue: ล้าง Queue เดิมและเพิ่มลำดับการเคลื่อนที่ใหม่
            autoMoveQueue.Clear();

            // 2. ประมวลผล Queue ทีละขั้นตอน
            foreach (var move in moves)
            {
                autoMoveQueue.Enqueue(move);
            }
            Debug.Log($"Auto move sequence started with {autoMoveQueue.Count} steps");
            while (autoMoveQueue.Count > 0)
            {
                Vector2 nextDirection = autoMoveQueue.Dequeue();
                player.Move(nextDirection);
                Debug.Log($"Auto-moved to {nextDirection}. Remaining steps: {autoMoveQueue.Count}");
                yield return new WaitForSeconds(0.5f); // Simulate time delay between moves
            }

            player.isAutoMoving = false;
            Debug.Log("Auto-move sequence finished.");
        }

        #endregion

    }
}

