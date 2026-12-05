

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
    /// GroupNameplate
    /// </summary>
    [DataContract(Name = "GroupNameplate")]
    public partial class GroupNameplate : IEquatable<GroupNameplate>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets NameplateAnchor
        /// </summary>
        [DataMember(Name = "nameplateAnchor", IsRequired = true, EmitDefaultValue = true)]
        public GroupNameplateAnchor NameplateAnchor { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="GroupNameplate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected GroupNameplate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="GroupNameplate" /> class.
        /// </summary>
        /// <param name="nameplateAnchor">nameplateAnchor (required).</param>
        /// <param name="nameplateId">nameplateId (required).</param>
        /// <param name="nameplateUrl">nameplateUrl (required).</param>
        public GroupNameplate(GroupNameplateAnchor nameplateAnchor = default, string nameplateId = default, string nameplateUrl = default)
        {
            this.NameplateAnchor = nameplateAnchor;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.NameplateId = nameplateId;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.NameplateUrl = nameplateUrl;
        }

        /// <summary>
        /// Gets or Sets NameplateId
        /// </summary>
        [DataMember(Name = "nameplateId", IsRequired = true, EmitDefaultValue = true)]
        public string NameplateId { get; set; }

        /// <summary>
        /// Gets or Sets NameplateUrl
        /// </summary>
        [DataMember(Name = "nameplateUrl", IsRequired = true, EmitDefaultValue = true)]
        public string NameplateUrl { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class GroupNameplate {\n");
            sb.Append("  NameplateAnchor: ").Append(NameplateAnchor).Append("\n");
            sb.Append("  NameplateId: ").Append(NameplateId).Append("\n");
            sb.Append("  NameplateUrl: ").Append(NameplateUrl).Append("\n");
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
            return this.Equals(input as GroupNameplate);
        }

        /// <summary>
        /// Returns true if GroupNameplate instances are equal
        /// </summary>
        /// <param name="input">Instance of GroupNameplate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(GroupNameplate input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.NameplateAnchor == input.NameplateAnchor ||
                    this.NameplateAnchor.Equals(input.NameplateAnchor)
                ) && 
                (
                    this.NameplateId == input.NameplateId ||
                    (this.NameplateId != null &&
                    this.NameplateId.Equals(input.NameplateId))
                ) && 
                (
                    this.NameplateUrl == input.NameplateUrl ||
                    (this.NameplateUrl != null &&
                    this.NameplateUrl.Equals(input.NameplateUrl))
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
                hashCode = (hashCode * 59) + this.NameplateAnchor.GetHashCode();
                if (this.NameplateId != null)
                {
                    hashCode = (hashCode * 59) + this.NameplateId.GetHashCode();
                }
                if (this.NameplateUrl != null)
                {
                    hashCode = (hashCode * 59) + this.NameplateUrl.GetHashCode();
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
            yield break;
        }
    }

}
