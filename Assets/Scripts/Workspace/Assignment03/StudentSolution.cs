using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AssignmentSystem.Services;
using UnityEngine;
using Debug = AssignmentSystem.Services.AssignmentDebugConsole;

namespace Assignment03
{
    public class StudentSolution : IAssignment
    {
        #region Lecture

        public void LCT01_SyntaxLinkedList()
        {
            LinkedList<string> linkedList = new LinkedList<string>();

            linkedList.AddLast("Node 1");
            linkedList.AddLast("Node 2");
            linkedList.AddFirst("Node 0");

            LCT01_PrintLinkedList(linkedList);

            LinkedListNode<string> firstNode = linkedList.First;
            Debug.Log(firstNode.Value);

            LinkedListNode<string> lastNode = linkedList.Last;
            Debug.Log(lastNode.Value);

            LinkedListNode<string> node1 = linkedList.Find("Node 1");
            Debug.Log(node1.Previous.Value);
            Debug.Log(node1.Next.Value);

            if (firstNode.Previous == null)
            {
                Debug.Log("firstNode.Previous is null");
            }

            if (lastNode.Next == null)
            {
                Debug.Log("lastNode.Next is null");
            }

            linkedList.AddAfter(node1, "Node 1.5");
            linkedList.AddBefore(node1, "Node 0.5");

            LCT01_PrintLinkedList(linkedList);

            linkedList.RemoveFirst();
            LCT01_PrintLinkedList(linkedList);

            linkedList.Remove("Node 2");
            LCT01_PrintLinkedList(linkedList);
        }

        private void LCT01_PrintLinkedList(LinkedList<string> linkedList)
        {
            Debug.Log("LinkedList...");
            foreach (var node in linkedList)
            {
                Debug.Log(node);
            }
        }

        public void LCT02_SyntaxHashTable()
        {
            Hashtable hashtable = new Hashtable();

            hashtable.Add(1, "Apple");
            hashtable.Add(2, "Banana");
            hashtable.Add("bad-fruit", "Rotten Tomato");

            string fruit1 = (string)hashtable[1];
            string fruit2 = (string)hashtable[2];
            string badFruit = (string)hashtable["bad-fruit"];

            Debug.Log($"fruit1: {fruit1}");
            Debug.Log($"fruit2: {fruit2}");
            Debug.Log($"badFruit: {badFruit}");

            LCT02_PrintHashTable(hashtable);

            int key = 2;
            if (hashtable.ContainsKey(key))
            {
                Debug.Log($"found {key}");
            }
            else
            {
                Debug.Log($"not found {key}");
            }

            int keyToRemove = 1;
            hashtable.Remove(keyToRemove);
            LCT02_PrintHashTable(hashtable);
        }

        public void LCT02_PrintHashTable(Hashtable hashtable)
        {
            Debug.Log("table ...");
            foreach (DictionaryEntry entry in hashtable)
            {
                Debug.Log($"Key: {entry.Key}, Value: {entry.Value}");
            }
        }

        public void LCT03_SyntaxDictionary()
        {
            Dictionary<string, int> dict = new Dictionary<string, int>();
            dict["apple"] = 1;
            dict["banana"] = 2;

            foreach (var kv in dict)
            {
                Debug.Log($"{kv.Key}:{kv.Value}");
            }
        }

        #endregion

        #region Assignment

        public void AS01_CountWords(string[] words)
        {
            Dictionary<string, int> dict = new Dictionary<string, int>();

            foreach (var w in words)
            {
                if (dict.ContainsKey(w))
                    dict[w]++;
                else
                    dict[w] = 1;
            }

            foreach (var kv in dict)
            {
                Debug.Log($"word: '{kv.Key}' count: {kv.Value}");
            }
        }

        public void AS02_CountNumber(int[] numbers)
        {
            Dictionary<int, int> dict = new Dictionary<int, int>();

            foreach (var n in numbers)
            {
                if (dict.ContainsKey(n))
                    dict[n]++;
                else
                    dict[n] = 1;
            }

            foreach (var kv in dict)
            {
                Debug.Log($"number: {kv.Key} count: {kv.Value}");
            }
        }

        public void AS03_CheckValidBrackets(string input)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in input)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0)
                    {
                        Debug.Log("Invalid");
                        return;
                    }

                    char top = stack.Pop();

                    if ((c == ')' && top != '(') ||
                        (c == '}' && top != '{') ||
                        (c == ']' && top != '['))
                    {
                        Debug.Log("Invalid");
                        return;
                    }
                }
            }

            Debug.Log(stack.Count == 0 ? "Valid" : "Invalid");
        }

        public void AS04_PrintReverseLinkedList(LinkedList<int> list)
        {
            if (list == null || list.Count == 0)
            {
                Debug.Log("List is empty");
                return;
            }

            var node = list.Last;
            while (node != null)
            {
                Debug.Log(node.Value);
                node = node.Previous;
            }
        }

        public void AS05_FindMiddleElement(LinkedList<string> list)
        {
            if (list == null || list.Count == 0)
            {
                Debug.Log("List is empty");
                return;
            }

            var slow = list.First;
            var fast = list.First;

            while (fast != null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;
            }

            Debug.Log(slow.Value);
        }

        public void AS06_MergeDictionaries(Dictionary<string, int> dict1, Dictionary<string, int> dict2)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();

            foreach (var kv in dict1)
            {
                result[kv.Key] = kv.Value;
            }

            foreach (var kv in dict2)
            {
                if (result.ContainsKey(kv.Key))
                    result[kv.Key] += kv.Value;
                else
                    result[kv.Key] = kv.Value;
            }

            foreach (var kv in result)
            {
                Debug.Log($"Key: {kv.Key}, Value: {kv.Value}");
            }
        }

        public void AS07_RemoveDuplicatesFromLinkedList(LinkedList<int> list)
        {
            HashSet<int> set = new HashSet<int>();
            var node = list.First;

            while (node != null)
            {
                var next = node.Next;

                if (set.Contains(node.Value))
                {
                    list.Remove(node);
                }
                else
                {
                    set.Add(node.Value);
                }

                node = next;
            }

            foreach (var n in list)
            {
                Debug.Log(n);
            }
        }

        public void AS08_TopFrequentNumber(int[] numbers)
        {
            if (numbers.Length == 0)
            {
                Debug.Log("Input array is empty");
                return;
            }

            Dictionary<int, int> dict = new Dictionary<int, int>();

            foreach (var n in numbers)
            {
                if (dict.ContainsKey(n))
                    dict[n]++;
                else
                    dict[n] = 1;
            }

            int maxKey = numbers[0];
            int maxCount = dict[maxKey];

            foreach (var n in numbers)
            {
                if (dict[n] > maxCount)
                {
                    maxCount = dict[n];
                    maxKey = n;
                }
            }

            Debug.Log($"{maxKey} count: {maxCount}");
        }

        public void AS09_PlayerInventory(Dictionary<string, int> inventory, string itemName, int quantity)
        {
            if (inventory == null)
            {
                Debug.Log("Inventory is null");
                return;
            }

            if (inventory.ContainsKey(itemName))
            {
                inventory[itemName] += quantity;
            }
            else
            {
                inventory[itemName] = quantity;
            }

            Debug.Log($"Item: {itemName}, Quantity: {inventory[itemName]}");
        }

        #endregion

        #region Extra

        public void EX01_GameEventQueue(LinkedList<GameEvent> eventQueue)
        {
            if (eventQueue == null || eventQueue.Count == 0)
            {
                Debug.Log("Event queue is empty");
                return;
            }

            while (eventQueue.Count > 0)
            {
                GameEvent currentEvent = eventQueue.First.Value;
                string eventText = "";
                string eventType = "";

                var fields = currentEvent.GetType().GetFields();
                foreach (var field in fields)
                {
                    if (field.FieldType == typeof(string))
                    {
                        string value = field.GetValue(currentEvent) as string;
                        if (string.IsNullOrEmpty(value)) continue;

                        if (field.Name.ToLower().Contains("type"))
                            eventType = value;
                        else if (string.IsNullOrEmpty(eventText))
                            eventText = value;
                    }
                }

                var properties = currentEvent.GetType().GetProperties();
                foreach (var property in properties)
                {
                    if (property.PropertyType == typeof(string))
                    {
                        string value = property.GetValue(currentEvent) as string;
                        if (string.IsNullOrEmpty(value)) continue;

                        if (property.Name.ToLower().Contains("type") && string.IsNullOrEmpty(eventType))
                            eventType = value;
                        else if (string.IsNullOrEmpty(eventText))
                            eventText = value;
                    }
                }

                Debug.Log($"Processing event: {eventText}");
                eventQueue.RemoveFirst();
                Debug.Log($"Remaining events in queue: {eventQueue.Count}");

                if (eventQueue.Count > 0)
                {
                    if (eventType == "enemy")
                        Debug.Log($"Enemy event processed - {eventText}");
                    else if (eventType == "powerup")
                        Debug.Log($"Power-up event processed - {eventText}");
                    else if (eventType == "level")
                        Debug.Log($"Level event processed - {eventText}");
                    else if (eventType == "achievement")
                        Debug.Log($"Achievement unlocked - {eventText}");
                }
            }
        }

        public void EX02_PlayerStatsTracker(Dictionary<string, int> playerStats, string statName, int value)
        {
            if (playerStats.ContainsKey(statName))
            {
                playerStats[statName] += value;
            }
            else
            {
                playerStats[statName] = value;
            }

            Debug.Log($"{statName}:{playerStats[statName]}");
        }

        #endregion
    }
}