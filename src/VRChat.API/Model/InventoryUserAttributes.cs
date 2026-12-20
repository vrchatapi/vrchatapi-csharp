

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
    /// InventoryUserAttributes
    /// </summary>
    [DataContract(Name = "InventoryUserAttributes")]
    public partial class InventoryUserAttributes : IEquatable<InventoryUserAttributes>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InventoryUserAttributes" /> class.
        /// </summary>
        /// <param name="companionOffset">companionOffset.</param>
        /// <param name="primary">Six hexadecimal digits after a &#x60;#&#x60;..</param>
        /// <param name="primaryColor">Six hexadecimal digits after a &#x60;#&#x60;..</param>
        /// <param name="secondaryColor">Six hexadecimal digits after a &#x60;#&#x60;..</param>
        /// <param name="trailColor">Six hexadecimal digits after a &#x60;#&#x60;..</param>
        public InventoryUserAttributes(string companionOffset = default, string primary = default, string primaryColor = default, string secondaryColor = default, string trailColor = default)
        {
            this.CompanionOffset = companionOffset;
            this.Primary = primary;
            this.PrimaryColor = primaryColor;
            this.SecondaryColor = secondaryColor;
            this.TrailColor = trailColor;
        }

        /// <summary>
        /// Gets or Sets CompanionOffset
        /// </summary>
        [DataMember(Name = "companionOffset", EmitDefaultValue = false)]
        public string CompanionOffset { get; set; }

        /// <summary>
        /// Six hexadecimal digits after a &#x60;#&#x60;.
        /// </summary>
        /// <value>Six hexadecimal digits after a &#x60;#&#x60;.</value>
        [DataMember(Name = "primary", EmitDefaultValue = false)]
        public string Primary { get; set; }

        /// <summary>
        /// Six hexadecimal digits after a &#x60;#&#x60;.
        /// </summary>
        /// <value>Six hexadecimal digits after a &#x60;#&#x60;.</value>
        [DataMember(Name = "primaryColor", EmitDefaultValue = false)]
        public string PrimaryColor { get; set; }

        /// <summary>
        /// Six hexadecimal digits after a &#x60;#&#x60;.
        /// </summary>
        /// <value>Six hexadecimal digits after a &#x60;#&#x60;.</value>
        [DataMember(Name = "secondaryColor", EmitDefaultValue = false)]
        public string SecondaryColor { get; set; }

        /// <summary>
        /// Six hexadecimal digits after a &#x60;#&#x60;.
        /// </summary>
        /// <value>Six hexadecimal digits after a &#x60;#&#x60;.</value>
        [DataMember(Name = "trailColor", EmitDefaultValue = false)]
        public string TrailColor { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class InventoryUserAttributes {\n");
            sb.Append("  CompanionOffset: ").Append(CompanionOffset).Append("\n");
            sb.Append("  Primary: ").Append(Primary).Append("\n");
            sb.Append("  PrimaryColor: ").Append(PrimaryColor).Append("\n");
            sb.Append("  SecondaryColor: ").Append(SecondaryColor).Append("\n");
            sb.Append("  TrailColor: ").Append(TrailColor).Append("\n");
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
            return this.Equals(input as InventoryUserAttributes);
        }

        /// <summary>
        /// Returns true if InventoryUserAttributes instances are equal
        /// </summary>
        /// <param name="input">Instance of InventoryUserAttributes to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(InventoryUserAttributes input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.CompanionOffset == input.CompanionOffset ||
                    (this.CompanionOffset != null &&
                    this.CompanionOffset.Equals(input.CompanionOffset))
                ) && 
                (
                    this.Primary == input.Primary ||
                    (this.Primary != null &&
                    this.Primary.Equals(input.Primary))
                ) && 
                (
                    this.PrimaryColor == input.PrimaryColor ||
                    (this.PrimaryColor != null &&
                    this.PrimaryColor.Equals(input.PrimaryColor))
                ) && 
                (
                    this.SecondaryColor == input.SecondaryColor ||
                    (this.SecondaryColor != null &&
                    this.SecondaryColor.Equals(input.SecondaryColor))
                ) && 
                (
                    this.TrailColor == input.TrailColor ||
                    (this.TrailColor != null &&
                    this.TrailColor.Equals(input.TrailColor))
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
                if (this.CompanionOffset != null)
                {
                    hashCode = (hashCode * 59) + this.CompanionOffset.GetHashCode();
                }
                if (this.Primary != null)
                {
                    hashCode = (hashCode * 59) + this.Primary.GetHashCode();
                }
                if (this.PrimaryColor != null)
                {
                    hashCode = (hashCode * 59) + this.PrimaryColor.GetHashCode();
                }
                if (this.SecondaryColor != null)
                {
                    hashCode = (hashCode * 59) + this.SecondaryColor.GetHashCode();
                }
                if (this.TrailColor != null)
                {
                    hashCode = (hashCode * 59) + this.TrailColor.GetHashCode();
                }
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
            if (this.Primary != null) {
                // Primary (string) pattern
                Regex regexPrimary = new Regex(@"^#[0-9A-Fa-f]{6}$", RegexOptions.CultureInvariant);
                if (!regexPrimary.Match(this.Primary).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for Primary, must match a pattern of " + regexPrimary, new [] { "Primary" });
                }
            }

            if (this.PrimaryColor != null) {
                // PrimaryColor (string) pattern
                Regex regexPrimaryColor = new Regex(@"^#[0-9A-Fa-f]{6}$", RegexOptions.CultureInvariant);
                if (!regexPrimaryColor.Match(this.PrimaryColor).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for PrimaryColor, must match a pattern of " + regexPrimaryColor, new [] { "PrimaryColor" });
                }
            }

            if (this.SecondaryColor != null) {
                // SecondaryColor (string) pattern
                Regex regexSecondaryColor = new Regex(@"^#[0-9A-Fa-f]{6}$", RegexOptions.CultureInvariant);
                if (!regexSecondaryColor.Match(this.SecondaryColor).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for SecondaryColor, must match a pattern of " + regexSecondaryColor, new [] { "SecondaryColor" });
                }
            }

            if (this.TrailColor != null) {
                // TrailColor (string) pattern
                Regex regexTrailColor = new Regex(@"^#[0-9A-Fa-f]{6}$", RegexOptions.CultureInvariant);
                if (!regexTrailColor.Match(this.TrailColor).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for TrailColor, must match a pattern of " + regexTrailColor, new [] { "TrailColor" });
                }
            }

            yield break;
        }
    }

}
