using System;
using System.Collections.Generic;
using UnityEngine;
using Debug = AssignmentSystem.Services.AssignmentDebugConsole;

namespace Assignment08
{
    public class StudentSolution : IAssignment
    {
        class Action
        {
            public string Name;
            public int Value;
        }

        #region Lecture

        public void LCT01_StackSyntax()
        {
            Stack<int> stack = new Stack<int>();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);
            Debug.Log($"Count: {stack.Count}");

            var popped = stack.Pop();
            Debug.Log($"Popped: {popped}");

            var top = stack.Peek();
            Debug.Log($"Peek: {top}");
            Debug.Log($"Count after peek: {stack.Count}");
        }

        public void LCT02_QueueSyntax()
        {
            Queue<int> queue = new Queue<int>();

            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);

            Debug.Log("Count: " + queue.Count);

            int dequeued = queue.Dequeue();
            Debug.Log("Dequeue: " + dequeued);
            Debug.Log("Peek: " + queue.Peek());
            Debug.Log("Count after dequeue: " + queue.Count);
        }

        public void LCT03_ActionStack()
        {
            Action action1 = new Action { Name = "Action 1" };
            Action action2 = new Action { Name = "Action 2" };
            Action action3 = new Action { Name = "Action 3" };

            Stack<Action> stack = new Stack<Action>();

            stack.Push(action1);
            stack.Push(action2);
            stack.Push(action3);

            while (stack.Count > 0)
            {
                Action action = stack.Pop();
                Debug.Log("Executing " + action.Name);
            }
        }

        public void LCT04_ActionQueue()
        {
            Action action1 = new Action { Name = "Action 1" };
            Action action2 = new Action { Name = "Action 2" };
            Action action3 = new Action { Name = "Action 3" };

            Queue<Action> actionQueue = new Queue<Action>();
            actionQueue.Enqueue(action1);
            actionQueue.Enqueue(action2);
            actionQueue.Enqueue(action3);

            while (actionQueue.Count > 0)
            {
                var action = actionQueue.Dequeue();
                Debug.Log($"Executing {action.Name}");
            }
        }

        #endregion

        #region Assignment

        public void ASN01_ReverseString(string str)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in str)
            {
                stack.Push(c);
            }

            string reversed = "";

            while (stack.Count > 0)
            {
                reversed += stack.Pop();
            }

            Debug.Log(reversed);
        }

        public void ASN02_StackPalindrome(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                Debug.Log("is a palindrome");
                return;
            }

            str = str.ToLower();

            Stack<char> stack = new Stack<char>();
            int mid = str.Length / 2;

            for (int i = 0; i < mid; i++)
            {
                stack.Push(str[i]);
            }

            int start = str.Length % 2 == 0 ? mid : mid + 1;
            bool isPalindrome = true;

            for (int i = start; i < str.Length; i++)
            {
                if (stack.Pop() != str[i])
                {
                    isPalindrome = false;
                    break;
                }
            }

            if (isPalindrome)
            {
                Debug.Log("is a palindrome");
            }
            else
            {
                Debug.Log("is not a palindrome");
            }
        }

        #endregion

        #region Extra

        public void EX01_ParenthesesChecker(string str)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in str)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0)
                    {
                        Debug.Log("Unbalanced");
                        return;
                    }

                    char top = stack.Pop();

                    if ((c == ')' && top != '(') ||
                        (c == '}' && top != '{') ||
                        (c == ']' && top != '['))
                    {
                        Debug.Log("Unbalanced");
                        return;
                    }
                }
            }

            if (stack.Count == 0)
            {
                Debug.Log("Balanced");
            }
            else
            {
                Debug.Log("Unbalanced");
            }
        }

        #endregion
    }
}