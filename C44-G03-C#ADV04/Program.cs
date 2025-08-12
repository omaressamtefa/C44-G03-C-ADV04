namespace C44_G03_CADV04
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 2, 3, 3, 4 };
            Dictionary<string, int> dict = new Dictionary<string, int> { { "key1", 10 }, { "key2", 20 }, { "key3", 15 } };
            Dictionary<string, string> dictStr = new Dictionary<string, string> { { "key1", "apple" }, { "key2", "banana" }, { "key3", "apple" } };
            string[] strs = { "eat", "tea", "tan", "ate", "nat", "bat" };
            int[] missingArr = { 1, 3, 4, 5 };
            List<int> listWithDuplicates = new List<int> { 1, 2, 2, 3, 4, 4 };
            Dictionary<string, int> swapDict = new Dictionary<string, int> { { "apple", 1 }, { "banana", 2 } };
            HashSet<int> set1 = new HashSet<int> { 1, 2, 3 };
            HashSet<int> set2 = new HashSet<int> { 3, 4, 5 };
            Dictionary<string, int> charDict = new Dictionary<string, int> { { "apple", 1 }, { "animal", 2 }, { "airport", 3 } };
            SortedSet<int> sortedSet = new SortedSet<int> { 5, 10, 15, 20 };
            SortedList<int, int> sortedList = new SortedList<int, int> { { 1, 2 }, { 2, 4 }, { 3, 5 }, { 4, 6 } };

            #region Count Frequency of Elements in Array
            Console.WriteLine("Frequency:");
            foreach (var kvp in Solution.CountFrequency(arr))
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
            Console.WriteLine("------------------------");
            #endregion

            #region Find Key with Highest Value
            Console.WriteLine("Key with highest value: " + Solution.FindKeyWithHighestValue(dict));
            Console.WriteLine("------------------------");
            #endregion

            #region Find Keys with Target Value
            Console.WriteLine("Keys with target value 'apple':");
            Solution.FindKeysWithTargetValue(dictStr, "apple");
            Console.WriteLine("------------------------");
            #endregion

            #region Group Anagrams
            Console.WriteLine("Anagram groups:");
            foreach (var group in Solution.GroupAnagrams(strs))
            {
                Console.WriteLine(string.Join(", ", group));
            }
            Console.WriteLine("------------------------");
            #endregion

            #region Check for Duplicates
            Console.WriteLine("Contains duplicates: " + Solution.ContainsDuplicates(arr));
            Console.WriteLine("------------------------");
            #endregion

            #region SortedDictionary Operations
            Console.WriteLine("Managing Students:");
            Solution.ManageStudents();
            Console.WriteLine("------------------------");
            #endregion

            #region Employee Directory with SortedList
            Console.WriteLine("Managing Employees:");
            Solution.ManageEmployees();
            Console.WriteLine("------------------------");
            #endregion

            #region Find Missing Numbers
            Console.WriteLine("Missing numbers: " + string.Join(", ", Solution.FindMissingNumbers(missingArr, 5)));
            Console.WriteLine("------------------------");
            #endregion

            #region Create HashSet with Unique Values
            Console.WriteLine("Unique values: " + string.Join(", ", Solution.GetUniqueValues(listWithDuplicates)));
            Console.WriteLine("------------------------");
            #endregion

            #region Swap Keys and Values in Hashtable
            Console.WriteLine("Swapped Key-Value pairs:");
            foreach (var kvp in Solution.SwapKeyValue(swapDict))
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
            Console.WriteLine("------------------------");
            #endregion

            #region Find Union of Two Sets
            Console.WriteLine("Union: " + string.Join(", ", Solution.UnionOfSets(set1, set2)));
            Console.WriteLine("------------------------");
            #endregion

            #region Count Keys Starting with TargetChar
            Console.WriteLine("Keys starting with 'a': " + Solution.CountKeysStartingWithChar(charDict, 'a'));
            Console.WriteLine("------------------------");
            #endregion

            #region Find Elements Greater Than Target in SortedSet
            Console.WriteLine("Elements greater than 10: " + string.Join(", ", Solution.FindElementsGreaterThanTarget(sortedSet, 10)));
            Console.WriteLine("------------------------");
            #endregion

            #region Find Keys with Even Values in SortedList
            Console.WriteLine("Keys with even values: " + string.Join(", ", Solution.FindKeysWithEvenValues(sortedList)));
            Console.WriteLine("------------------------");
            #endregion
        }
    }
}