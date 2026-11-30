using System;
using System.Collections.Generic;
using System.Web;

namespace Lab4.Classes
{
    public static class TaskUtils
    {
        /// <summary>
        /// Returns the most common property type in an agency.
        /// </summary>
        /// <param name="agency"></param>
        /// <returns>Type name and its count as a formatted string.</returns>
        public static string GetAgencyMostPopularType(Agency agency)
        {
            List<RealEstate> properties = agency.GetProperties();
            if (properties.Count == 0)
            {
                throw new Exception($"Agency {agency.AgencyName} does not contain anything.");
            }

            List<string> types = new List<string>();
            List<int> counts = new List<int>();

            CountPropertyTypes(properties, types, counts);

            int maxVal = GetMax(counts);
            int winnersCount = CountOccurrences(counts, maxVal);
            int winnerIdx = GetIndexByValue(counts, maxVal);

            if (winnersCount > 1)
            {
                return $"Visi tipai siūlomi po lygiai;{maxVal}";
            }

            return $"{types[winnerIdx]};{counts[winnerIdx]}";
        }

        /// <summary>
        /// Counts occurrences of each property type.
        /// </summary>
        /// <param name="properties"></param>
        /// <param name="types"></param>
        /// <param name="counts"></param>
        private static void CountPropertyTypes(List<RealEstate> properties, List<string> types, List<int> counts)
        {
            if (properties == null)
            {
                throw new ArgumentNullException();
            }

            foreach (RealEstate re in properties)
            {
                int index = types.IndexOf(re.Type);
                if (index >= 0)
                {
                    counts[index]++;
                }
                else
                {
                    types.Add(re.Type);
                    counts.Add(1);
                }
            }
        }

        /// <summary>
        /// Finds maximum value in a list.
        /// </summary>
        /// <param name="values"></param>
        /// <returns>Maximum integer value.</returns>
        private static int GetMax(List<int> values)
        {
            if (values.Count == 0) return 0;
            int max = values[0];
            foreach (int val in values)
            {
                if (val > max) max = val;
            }
            return max;
        }

        /// <summary>
        /// Counts how many times a value appears in a list.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="target"></param>
        /// <returns>Number of occurrences.</returns>
        private static int CountOccurrences(List<int> values, int target)
        {
            int count = 0;
            foreach (int val in values)
            {
                if (val == target) count++;
            }
            return count;
        }

        /// <summary>
        /// Finds index of a value in a list.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="target"></param>
        /// <returns>Index of first match or -1 if not found.</returns>
        private static int GetIndexByValue(List<int> values, int target)
        {
            for (int i = 0; i < values.Count; i++)
            {
                if (values[i] == target) return i;
            }
            return -1;
        }

        /// <summary>
        /// Returns list of properties of type T that exceed given area.
        /// </summary>
        /// <param name="allRealEstates"></param>
        /// <param name="area"></param>
        /// <returns>Filtered list of real estate objects.</returns>
        public static List<T> GetBigProperties<T>(List<RealEstate> allRealEstates, double area) where T : RealEstate
        {
            if (area < 0)
            {
                throw new ArgumentException("Area cannot be negative.");
            }
            List<T> result = new List<T>();
            foreach (RealEstate re in allRealEstates)
            {
                if (re is T typedEstate && re.Area > area)
                {
                    result.Add(typedEstate);
                }
            }
            return result;
        }

        /// <summary>
        /// Sorts properties using selection sort by CompareTo method.
        /// </summary>
        /// <param name="properties"></param>
        public static void SortProperties<T>(List<T> properties) where T : RealEstate
        {
            for (int i = 0; i < properties.Count - 1; i++)
            {
                int bestIdx = i;
                for (int j = i + 1; j < properties.Count; j++)
                {
                    if (properties[j].CompareTo(properties[bestIdx]) > 0)
                    {
                        bestIdx = j;
                    }
                }
                Swap(properties, i, bestIdx);
            }
        }

        /// <summary>
        /// Swaps two elements in a list.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="a"></param>
        /// <param name="b"></param>
        private static void Swap<T>(List<T> list, int a, int b)
        {
            T temp = list[a];
            list[a] = list[b];
            list[b] = temp;
        }
    }
}