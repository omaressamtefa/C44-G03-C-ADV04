namespace C44_G03_CADV04
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Solution
    {
        #region Count Frequency of Elements in Array
        public static Dictionary<int, int> CountFrequency(int[] arr)
        {
            Dictionary<int, int> frequency = new Dictionary<int, int>();
            foreach (int num in arr)
            {
                if (frequency.ContainsKey(num))
                    frequency[num]++;
                else
                    frequency[num] = 1;
            }
            return frequency;
        }
        #endregion

        #region Find Key with Highest Value
        public static string FindKeyWithHighestValue(Dictionary<string, int> dict)
        {
            return dict.Aggregate((x, y) => x.Value > y.Value ? x : y).Key;
        }
        #endregion

        #region Find Keys with Target Value
        public static void FindKeysWithTargetValue(Dictionary<string, string> dict, string targetValue)
        {
            var keys = dict.Where(kv => kv.Value == targetValue).Select(kv => kv.Key).ToList();
            if (keys.Count == 0)
                Console.WriteLine("Key not found");
            else
                foreach (var key in keys)
                    Console.WriteLine(key);
        }
        #endregion

        #region Group Anagrams
        public static List<List<string>> GroupAnagrams(string[] strs)
        {
            var anagramGroups = new Dictionary<string, List<string>>();
            foreach (string str in strs)
            {
                char[] chars = str.ToLower().ToCharArray();
                Array.Sort(chars);
                string sortedStr = new string(chars);
                if (!anagramGroups.ContainsKey(sortedStr))
                    anagramGroups[sortedStr] = new List<string>();
                anagramGroups[sortedStr].Add(str);
            }
            return anagramGroups.Values.ToList();
        }
        #endregion

        #region Check for Duplicates
        public static bool ContainsDuplicates(int[] arr)
        {
            HashSet<int> set = new HashSet<int>();
            foreach (int num in arr)
            {
                if (!set.Add(num))
                    return true;
            }
            return false;
        }
        #endregion

        #region SortedDictionary Operations
        public static void ManageStudents()
        {
            SortedDictionary<int, string> students = new SortedDictionary<int, string>();
            students.Add(1, "Omar");
            students.Add(2, "Ali");
            students.Add(3, "Mahmoud");
            students.Remove(2);
            Console.WriteLine(students[1]);
        }
        #endregion

        #region Employee Directory with SortedList
        public static void ManageEmployees()
        {
            SortedList<int, string> employees = new SortedList<int, string>();
            employees.Add(1001, "Omar essam");
            employees.Add(1002, "Omar Ali");
            employees.Add(1003, "Ahmed Wael");
            foreach (var employee in employees)
            {
                Console.WriteLine($"{employee.Key}: {employee.Value}");
            }
        }
        #endregion

        #region Find Missing Numbers
        public static List<int> FindMissingNumbers(int[] arr, int n)
        {
            HashSet<int> set = new HashSet<int>(arr);
            List<int> missing = new List<int>();
            for (int i = 1; i <= n; i++)
            {
                if (!set.Contains(i))
                    missing.Add(i);
            }
            return missing;
        }
        #endregion

        #region Create HashSet with Unique Values
        public static HashSet<int> GetUniqueValues(List<int> list)
        {
            return new HashSet<int>(list);
        }
        #endregion

        #region Swap Keys and Values in Hashtable
        public static Dictionary<int, string> SwapKeyValue(Dictionary<string, int> dict)
        {
            return dict.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);
        }
        #endregion

        #region Find Union of Two Sets
        public static HashSet<int> UnionOfSets(HashSet<int> set1, HashSet<int> set2)
        {
            HashSet<int> union = new HashSet<int>(set1);
            union.UnionWith(set2);
            return union;
        }
        #endregion

        #region Count Keys Starting with TargetChar
        public static int CountKeysStartingWithChar(Dictionary<string, int> dict, char targetChar)
        {
            return dict.Count(kv => kv.Key.ToLower().StartsWith(targetChar.ToString().ToLower()));
        }
        #endregion

        #region Find Elements Greater Than Target in SortedSet
        public static List<int> FindElementsGreaterThanTarget(SortedSet<int> sortedSet, int target)
        {
            return sortedSet.Where(x => x > target).ToList();
        }
        #endregion

        #region Find Keys with Even Values in SortedList
        public static List<int> FindKeysWithEvenValues(SortedList<int, int> sortedList)
        {
            return sortedList.Where(kv => kv.Value % 2 == 0).Select(kv => kv.Key).ToList();
        }
        #endregion
    }
}