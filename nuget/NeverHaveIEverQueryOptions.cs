using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.NeverHaveIEver
{
    /// <summary>
    /// Query options for the Never Have I Ever API
    /// </summary>
    public class NeverHaveIEverQueryOptions
    {
        /// <summary>
        /// Include mature (18+) and relationship-focused statements
        /// </summary>
        [JsonProperty("adult")]
        public bool? Adult { get; set; }
    }
}
