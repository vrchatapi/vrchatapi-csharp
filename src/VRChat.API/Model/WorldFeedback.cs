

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
    /// WorldFeedback
    /// </summary>
    [DataContract(Name = "WorldFeedback")]
    public partial class WorldFeedback : IEquatable<WorldFeedback>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WorldFeedback" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected WorldFeedback() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="WorldFeedback" /> class.
        /// </summary>
        /// <param name="reportCount">reportCount (required).</param>
        /// <param name="reportReasons">reportReasons (required).</param>
        /// <param name="reportScore">reportScore (required).</param>
        public WorldFeedback(int reportCount = default, List<Object> reportReasons = default, decimal reportScore = default)
        {
            this.ReportCount = reportCount;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ReportReasons = reportReasons;
            this.ReportScore = reportScore;
        }

        /// <summary>
        /// Gets or Sets ReportCount
        /// </summary>
        [DataMember(Name = "reportCount", IsRequired = true, EmitDefaultValue = true)]
        public int ReportCount { get; set; }

        /// <summary>
        /// Gets or Sets ReportReasons
        /// </summary>
        [DataMember(Name = "reportReasons", IsRequired = true, EmitDefaultValue = true)]
        public List<Object> ReportReasons { get; set; }

        /// <summary>
        /// Gets or Sets ReportScore
        /// </summary>
        [DataMember(Name = "reportScore", IsRequired = true, EmitDefaultValue = true)]
        public decimal ReportScore { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class WorldFeedback {\n");
            sb.Append("  ReportCount: ").Append(ReportCount).Append("\n");
            sb.Append("  ReportReasons: ").Append(ReportReasons).Append("\n");
            sb.Append("  ReportScore: ").Append(ReportScore).Append("\n");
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
            return this.Equals(input as WorldFeedback);
        }

        /// <summary>
        /// Returns true if WorldFeedback instances are equal
        /// </summary>
        /// <param name="input">Instance of WorldFeedback to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WorldFeedback input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.ReportCount == input.ReportCount ||
                    this.ReportCount.Equals(input.ReportCount)
                ) && 
                (
                    this.ReportReasons == input.ReportReasons ||
                    this.ReportReasons != null &&
                    input.ReportReasons != null &&
                    this.ReportReasons.SequenceEqual(input.ReportReasons)
                ) && 
                (
                    this.ReportScore == input.ReportScore ||
                    this.ReportScore.Equals(input.ReportScore)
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
                hashCode = (hashCode * 59) + this.ReportCount.GetHashCode();
                if (this.ReportReasons != null)
                {
                    hashCode = (hashCode * 59) + this.ReportReasons.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.ReportScore.GetHashCode();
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
