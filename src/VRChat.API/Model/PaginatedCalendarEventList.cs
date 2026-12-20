

#pragma warning disable CS0612
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using FileParameter = VRChat.API.Client.FileParameter;
using OpenAPIDateConverter = VRChat.API.Client.OpenAPIDateConverter;

namespace VRChat.API.Model
{
    /// <summary>
    /// An offset-based list of CalendarEvents
    /// </summary>
    [DataContract(Name = "PaginatedCalendarEventList")]
    public partial class PaginatedCalendarEventList : IEquatable<PaginatedCalendarEventList>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PaginatedCalendarEventList" /> class.
        /// </summary>
        /// <param name="hasNext">Whether there are more results after this page..</param>
        /// <param name="nextCursor">The cursor for the next page..</param>
        /// <param name="results">results.</param>
        /// <param name="totalCount">The total number of results that the query would return if there were no pagination..</param>
        public PaginatedCalendarEventList(bool hasNext = default, string nextCursor = default, List<CalendarEvent> results = default, int totalCount = default)
        {
            this.HasNext = hasNext;
            this.NextCursor = nextCursor;
            this.Results = results;
            this.TotalCount = totalCount;
        }

        /// <summary>
        /// Whether there are more results after this page.
        /// </summary>
        /// <value>Whether there are more results after this page.</value>
        [DataMember(Name = "hasNext", EmitDefaultValue = true)]
        public bool HasNext { get; set; }

        /// <summary>
        /// The cursor for the next page.
        /// </summary>
        /// <value>The cursor for the next page.</value>
        [DataMember(Name = "nextCursor", EmitDefaultValue = false)]
        public string NextCursor { get; set; }

        /// <summary>
        /// Gets or Sets Results
        /// </summary>
        [DataMember(Name = "results", EmitDefaultValue = false)]
        public List<CalendarEvent> Results { get; set; }

        /// <summary>
        /// The total number of results that the query would return if there were no pagination.
        /// </summary>
        /// <value>The total number of results that the query would return if there were no pagination.</value>
        [DataMember(Name = "totalCount", EmitDefaultValue = false)]
        public int TotalCount { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class PaginatedCalendarEventList {\n");
            sb.Append("  HasNext: ").Append(HasNext).Append("\n");
            sb.Append("  NextCursor: ").Append(NextCursor).Append("\n");
            sb.Append("  Results: ").Append(Results).Append("\n");
            sb.Append("  TotalCount: ").Append(TotalCount).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public virtual string ToJson()
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(this, Newtonsoft.Json.Formatting.Indented);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        /// <param name="input">Object to be compared</param>
        /// <returns>Boolean</returns>
        public override bool Equals(object input)
        {
            return this.Equals(input as PaginatedCalendarEventList);
        }

        /// <summary>
        /// Returns true if PaginatedCalendarEventList instances are equal
        /// </summary>
        /// <param name="input">Instance of PaginatedCalendarEventList to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PaginatedCalendarEventList input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.HasNext == input.HasNext ||
                    this.HasNext.Equals(input.HasNext)
                ) && 
                (
                    this.NextCursor == input.NextCursor ||
                    (this.NextCursor != null &&
                    this.NextCursor.Equals(input.NextCursor))
                ) && 
                (
                    this.Results == input.Results ||
                    this.Results != null &&
                    input.Results != null &&
                    this.Results.SequenceEqual(input.Results)
                ) && 
                (
                    this.TotalCount == input.TotalCount ||
                    this.TotalCount.Equals(input.TotalCount)
                );
        }

        /// <summary>
        /// Gets the hash code
        /// </summary>
        /// <returns>Hash code</returns>
        public override int GetHashCode()
        {
            unchecked // Overflow is fine, just wrap
            {
                int hashCode = 41;
                hashCode = (hashCode * 59) + this.HasNext.GetHashCode();
                if (this.NextCursor != null)
                {
                    hashCode = (hashCode * 59) + this.NextCursor.GetHashCode();
                }
                if (this.Results != null)
                {
                    hashCode = (hashCode * 59) + this.Results.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.TotalCount.GetHashCode();
                return hashCode;
            }
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }

}
