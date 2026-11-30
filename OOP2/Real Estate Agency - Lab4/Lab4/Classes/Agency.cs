using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab4.Classes
{
    /// <summary>
    /// Represents a real estate agency.
    /// </summary>
    public class Agency
    {
        public string AgencyName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        private List<RealEstate> Properties;
        public Agency(string agencyName, string address, string phoneNumber, List<RealEstate> properties)
        {
            AgencyName = agencyName;
            Address = address;
            PhoneNumber = phoneNumber;
            Properties = properties;
        }
        /// <summary>
        /// Returns list of properties.
        /// </summary>
        /// <returns>All RealEstate objects</returns>
        public List<RealEstate> GetProperties()
        {
            return new List<RealEstate>(Properties);
        }
        /// <summary>
        /// Returns formatted agency information.
        /// </summary>
        /// <returns>Formated string</returns>
        public override string ToString()
        {
            return $"Agentūra: {AgencyName}\nAdresas: {Address}\nTelefonas: {PhoneNumber}";
        }
    }
}