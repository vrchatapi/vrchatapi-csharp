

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
    /// UpdateInstanceRequest
    /// </summary>
    [DataContract(Name = "UpdateInstanceRequest")]
    public partial class UpdateInstanceRequest : IEquatable<UpdateInstanceRequest>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateInstanceRequest" /> class.
        /// </summary>
        /// <param name="calendarEntryId">Calendar event to link to the instance. Send null to remove the current link..</param>
        /// <param name="displayName">The name shown for the instance. &#x60;null&#x60; is refused; an empty string sets it to &#x60;\&quot;\&quot;&#x60;..</param>
        public UpdateInstanceRequest(string calendarEntryId = default, string displayName = default)
        {
            this.CalendarEntryId = calendarEntryId;
            this.DisplayName = displayName;
        }

        /// <summary>
        /// Calendar event to link to the instance. Send null to remove the current link.
        /// </summary>
        /// <value>Calendar event to link to the instance. Send null to remove the current link.</value>
        [DataMember(Name = "calendarEntryId", EmitDefaultValue = true)]
        public string CalendarEntryId { get; set; }

        /// <summary>
        /// The name shown for the instance. &#x60;null&#x60; is refused; an empty string sets it to &#x60;\&quot;\&quot;&#x60;.
        /// </summary>
        /// <value>The name shown for the instance. &#x60;null&#x60; is refused; an empty string sets it to &#x60;\&quot;\&quot;&#x60;.</value>
        [DataMember(Name = "displayName", EmitDefaultValue = false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UpdateInstanceRequest {\n");
            sb.Append("  CalendarEntryId: ").Append(CalendarEntryId).Append("\n");
            sb.Append("  DisplayName: ").Append(DisplayName).Append("\n");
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
            return this.Equals(input as UpdateInstanceRequest);
        }

        /// <summary>
        /// Returns true if UpdateInstanceRequest instances are equal
        /// </summary>
        /// <param name="input">Instance of UpdateInstanceRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(UpdateInstanceRequest input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.CalendarEntryId == input.CalendarEntryId ||
                    (this.CalendarEntryId != null &&
                    this.CalendarEntryId.Equals(input.CalendarEntryId))
                ) && 
                (
                    this.DisplayName == input.DisplayName ||
                    (this.DisplayName != null &&
                    this.DisplayName.Equals(input.DisplayName))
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
                if (this.CalendarEntryId != null)
                {
                    hashCode = (hashCode * 59) + this.CalendarEntryId.GetHashCode();
                }
                if (this.DisplayName != null)
                {
                    hashCode = (hashCode * 59) + this.DisplayName.GetHashCode();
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
