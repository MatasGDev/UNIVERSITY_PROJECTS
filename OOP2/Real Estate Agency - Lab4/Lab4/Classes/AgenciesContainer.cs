using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab4.Classes
{
    /// <summary>
    /// Container class that holds information about agencies
    /// </summary>
    public class AgenciesContainer : IEnumerable<Agency>
    {
        private List<Agency> allAgencies;

        public AgenciesContainer()
        {
            allAgencies = new List<Agency>();
        }
        /// <summary>
        /// Adds an agency to the container
        /// </summary>
        /// <param name="agency"></param>
        public void Add(Agency agency)
        {
            allAgencies.Add(agency);
        }
        /// <summary>
        /// Gets all agencies from the container
        /// </summary>
        /// <returns>Returns all agencies</returns>
        public List<Agency> GetAllAgencies()
        {
            return new List<Agency>(allAgencies);
        }
        /// <summary>
        /// Gets all properties from every agency in the container
        /// </summary>
        /// <returns>Returns all properties</returns>
        /// <exception cref="Exception"></exception>
        public List<RealEstate> GetAllRealEstates()
        {
            if (allAgencies == null || allAgencies.Count == 0)
            {
                throw new Exception("The agency container is empty. No data available to process.");
            }
            List<RealEstate> allRealEstates = new List<RealEstate>();

            foreach (Agency agency in allAgencies)
            {
                allRealEstates.AddRange(agency.GetProperties());
            }

            return allRealEstates;
        }
        /// <summary>
        /// Gets duplicate real estate objects.
        /// </summary>
        /// <returns>Duplicates</returns>
        public List<RealEstate> GetDuplicates()
        {
            List<RealEstate> duplicates = new List<RealEstate>();
            List<RealEstate> all = GetAllRealEstates();

            for (int i = 0; i < all.Count; i++)
            {
                for (int j = i + 1; j < all.Count; j++)
                {
                    if (all[i].Equals(all[j]))
                    {
                        duplicates.Add(all[i]);
                        break;
                    }
                }
            }
            return duplicates;
        }
        /// <summary>
        /// Removes duplicate real estate objects.
        /// </summary>
        /// <returns>No duplicates List</returns>
        public List<RealEstate> RemoveDuplicates()
        {
            List<RealEstate> unique = new List<RealEstate>();
            List<RealEstate> all = GetAllRealEstates();

            foreach (RealEstate estate in all)
            {
                bool exists = false;

                foreach (RealEstate item in unique)
                {
                    if (estate.Equals(item))
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    unique.Add(estate);
                }
            }

            return unique;
        }
        /// <summary>
        /// Gets unique districts.
        /// </summary>
        /// <returns>All unique districts of the container</returns>
        public List<string> GetUniqueDistricts()
        {
            HashSet<string> districts = new HashSet<string>();
            foreach (RealEstate estate in GetAllRealEstates())
            {
                districts.Add(estate.District);
            }
            return new List<string>(districts);
        }
        IEnumerator<Agency> IEnumerable<Agency>.GetEnumerator()
        {
            return allAgencies.GetEnumerator();
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return allAgencies.GetEnumerator();
        }
    }
}