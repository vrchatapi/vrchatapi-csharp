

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
    /// PastDisplayName
    /// </summary>
    [DataContract(Name = "PastDisplayName")]
    public partial class PastDisplayName : IEquatable<PastDisplayName>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PastDisplayName" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected PastDisplayName() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="PastDisplayName" /> class.
        /// </summary>
        /// <param name="displayName">displayName (required).</param>
        /// <param name="overrideCooldown">overrideCooldown (required).</param>
        /// <param name="reverted">reverted (required).</param>
        /// <param name="updatedAt">updatedAt (required).</param>
        public PastDisplayName(string displayName = default, bool overrideCooldown = default, bool reverted = default, DateTime updatedAt = default)
        {
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.DisplayName = displayName;
            this.OverrideCooldown = overrideCooldown;
            this.Reverted = reverted;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Gets or Sets DisplayName
        /// </summary>
        [DataMember(Name = "displayName", IsRequired = true, EmitDefaultValue = true)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or Sets OverrideCooldown
        /// </summary>
        [DataMember(Name = "overrideCooldown", IsRequired = true, EmitDefaultValue = true)]
        public bool OverrideCooldown { get; set; }

        /// <summary>
        /// Gets or Sets Reverted
        /// </summary>
        [DataMember(Name = "reverted", IsRequired = true, EmitDefaultValue = true)]
        public bool Reverted { get; set; }

        /// <summary>
        /// Gets or Sets UpdatedAt
        /// </summary>
        [DataMember(Name = "updated_at", IsRequired = true, EmitDefaultValue = true)]
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class PastDisplayName {\n");
            sb.Append("  DisplayName: ").Append(DisplayName).Append("\n");
            sb.Append("  OverrideCooldown: ").Append(OverrideCooldown).Append("\n");
            sb.Append("  Reverted: ").Append(Reverted).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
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
            return this.Equals(input as PastDisplayName);
        }

        /// <summary>
        /// Returns true if PastDisplayName instances are equal
        /// </summary>
        /// <param name="input">Instance of PastDisplayName to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PastDisplayName input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.DisplayName == input.DisplayName ||
                    (this.DisplayName != null &&
                    this.DisplayName.Equals(input.DisplayName))
                ) && 
                (
                    this.OverrideCooldown == input.OverrideCooldown ||
                    this.OverrideCooldown.Equals(input.OverrideCooldown)
                ) && 
                (
                    this.Reverted == input.Reverted ||
                    this.Reverted.Equals(input.Reverted)
                ) && 
                (
                    this.UpdatedAt == input.UpdatedAt ||
                    this.UpdatedAt.Equals(input.UpdatedAt)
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
                if (this.DisplayName != null)
                {
                    hashCode = (hashCode * 59) + this.DisplayName.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.OverrideCooldown.GetHashCode();
                hashCode = (hashCode * 59) + this.Reverted.GetHashCode();
                hashCode = (hashCode * 59) + this.UpdatedAt.GetHashCode();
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
            // DisplayName (string) minLength
            if (this.DisplayName != null && this.DisplayName.Length < 1)
            {
                yield return new ValidationResult("Invalid value for DisplayName, length must be greater than 1.", new [] { "DisplayName" });
            }

            yield break;
        }
    }

}
