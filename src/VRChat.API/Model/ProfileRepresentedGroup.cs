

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
    /// ProfileRepresentedGroup
    /// </summary>
    [DataContract(Name = "ProfileRepresentedGroup")]
    public partial class ProfileRepresentedGroup : IEquatable<ProfileRepresentedGroup>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets NameplateAnchor
        /// </summary>
        [DataMember(Name = "nameplateAnchor", EmitDefaultValue = false)]
        public GroupNameplateAnchor? NameplateAnchor { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileRepresentedGroup" /> class.
        /// </summary>
        /// <param name="bannerUrl">bannerUrl.</param>
        /// <param name="iconUrl">iconUrl.</param>
        /// <param name="id">id.</param>
        /// <param name="name">name.</param>
        /// <param name="nameplateAnchor">nameplateAnchor.</param>
        /// <param name="nameplateUrl">nameplateUrl.</param>
        public ProfileRepresentedGroup(string bannerUrl = default, string iconUrl = default, string id = default, string name = default, GroupNameplateAnchor? nameplateAnchor = default, string nameplateUrl = default)
        {
            this.BannerUrl = bannerUrl;
            this.IconUrl = iconUrl;
            this.Id = id;
            this.Name = name;
            this.NameplateAnchor = nameplateAnchor;
            this.NameplateUrl = nameplateUrl;
        }

        /// <summary>
        /// Gets or Sets BannerUrl
        /// </summary>
        [DataMember(Name = "bannerUrl", EmitDefaultValue = true)]
        public string BannerUrl { get; set; }

        /// <summary>
        /// Gets or Sets IconUrl
        /// </summary>
        [DataMember(Name = "iconUrl", EmitDefaultValue = true)]
        public string IconUrl { get; set; }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [DataMember(Name = "id", EmitDefaultValue = false)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name = "name", EmitDefaultValue = false)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets NameplateUrl
        /// </summary>
        [DataMember(Name = "nameplateUrl", EmitDefaultValue = true)]
        public string NameplateUrl { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ProfileRepresentedGroup {\n");
            sb.Append("  BannerUrl: ").Append(BannerUrl).Append("\n");
            sb.Append("  IconUrl: ").Append(IconUrl).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  NameplateAnchor: ").Append(NameplateAnchor).Append("\n");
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
            return this.Equals(input as ProfileRepresentedGroup);
        }

        /// <summary>
        /// Returns true if ProfileRepresentedGroup instances are equal
        /// </summary>
        /// <param name="input">Instance of ProfileRepresentedGroup to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ProfileRepresentedGroup input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.BannerUrl == input.BannerUrl ||
                    (this.BannerUrl != null &&
                    this.BannerUrl.Equals(input.BannerUrl))
                ) && 
                (
                    this.IconUrl == input.IconUrl ||
                    (this.IconUrl != null &&
                    this.IconUrl.Equals(input.IconUrl))
                ) && 
                (
                    this.Id == input.Id ||
                    (this.Id != null &&
                    this.Id.Equals(input.Id))
                ) && 
                (
                    this.Name == input.Name ||
                    (this.Name != null &&
                    this.Name.Equals(input.Name))
                ) && 
                (
                    this.NameplateAnchor == input.NameplateAnchor ||
                    this.NameplateAnchor.Equals(input.NameplateAnchor)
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
                if (this.BannerUrl != null)
                {
                    hashCode = (hashCode * 59) + this.BannerUrl.GetHashCode();
                }
                if (this.IconUrl != null)
                {
                    hashCode = (hashCode * 59) + this.IconUrl.GetHashCode();
                }
                if (this.Id != null)
                {
                    hashCode = (hashCode * 59) + this.Id.GetHashCode();
                }
                if (this.Name != null)
                {
                    hashCode = (hashCode * 59) + this.Name.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.NameplateAnchor.GetHashCode();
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
