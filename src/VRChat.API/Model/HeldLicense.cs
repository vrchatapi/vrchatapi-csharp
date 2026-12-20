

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
    /// HeldLicense
    /// </summary>
    [DataContract(Name = "HeldLicense")]
    public partial class HeldLicense : IEquatable<HeldLicense>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets ForAction
        /// </summary>
        [DataMember(Name = "forAction", IsRequired = true, EmitDefaultValue = true)]
        public LicenseAction ForAction { get; set; }

        /// <summary>
        /// Gets or Sets ForType
        /// </summary>
        [DataMember(Name = "forType", IsRequired = true, EmitDefaultValue = true)]
        public LicenseType ForType { get; set; }

        /// <summary>
        /// Gets or Sets ProductType
        /// </summary>
        [DataMember(Name = "productType", IsRequired = true, EmitDefaultValue = true)]
        public ProductType ProductType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="HeldLicense" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected HeldLicense() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="HeldLicense" /> class.
        /// </summary>
        /// <param name="forAction">forAction (required).</param>
        /// <param name="forId">The ID of what the license is for, of the type given by &#x60;forType&#x60;. (required).</param>
        /// <param name="forName">forName (required).</param>
        /// <param name="forType">forType (required).</param>
        /// <param name="created">created (required).</param>
        /// <param name="id">id (required).</param>
        /// <param name="isActive">isActive (required).</param>
        /// <param name="isCurrent">isCurrent (required).</param>
        /// <param name="licenseHolderDisplayName">licenseHolderDisplayName (required).</param>
        /// <param name="licenseHolderId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed. (required).</param>
        /// <param name="licenseHolderType">licenseHolderType (required).</param>
        /// <param name="notes">notes (required).</param>
        /// <param name="ownerDisplayName">ownerDisplayName (required).</param>
        /// <param name="ownerId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed. (required).</param>
        /// <param name="productId">productId (required).</param>
        /// <param name="productType">productType (required).</param>
        /// <param name="tags">tags (required).</param>
        /// <param name="untilDate">untilDate (required).</param>
        public HeldLicense(LicenseAction forAction = default, string forId = default, string forName = default, LicenseType forType = default, DateTime created = default, string id = default, bool isActive = default, bool isCurrent = default, string licenseHolderDisplayName = default, string licenseHolderId = default, string licenseHolderType = default, List<Object> notes = default, string ownerDisplayName = default, string ownerId = default, string productId = default, ProductType productType = default, List<string> tags = default, DateTime untilDate = default)
        {
            this.ForAction = forAction;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ForId = forId;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ForName = forName;
            this.ForType = forType;
            this.Created = created;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Id = id;
            this.IsActive = isActive;
            this.IsCurrent = isCurrent;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.LicenseHolderDisplayName = licenseHolderDisplayName;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.LicenseHolderId = licenseHolderId;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.LicenseHolderType = licenseHolderType;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Notes = notes;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.OwnerDisplayName = ownerDisplayName;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.OwnerId = ownerId;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ProductId = productId;
            this.ProductType = productType;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Tags = tags;
            this.UntilDate = untilDate;
        }

        /// <summary>
        /// The ID of what the license is for, of the type given by &#x60;forType&#x60;.
        /// </summary>
        /// <value>The ID of what the license is for, of the type given by &#x60;forType&#x60;.</value>
        [DataMember(Name = "forId", IsRequired = true, EmitDefaultValue = true)]
        public string ForId { get; set; }

        /// <summary>
        /// Gets or Sets ForName
        /// </summary>
        [DataMember(Name = "forName", IsRequired = true, EmitDefaultValue = true)]
        public string ForName { get; set; }

        /// <summary>
        /// Gets or Sets Created
        /// </summary>
        [DataMember(Name = "created", IsRequired = true, EmitDefaultValue = true)]
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or Sets IsActive
        /// </summary>
        [DataMember(Name = "isActive", IsRequired = true, EmitDefaultValue = true)]
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or Sets IsCurrent
        /// </summary>
        [DataMember(Name = "isCurrent", IsRequired = true, EmitDefaultValue = true)]
        public bool IsCurrent { get; set; }

        /// <summary>
        /// Gets or Sets LicenseHolderDisplayName
        /// </summary>
        [DataMember(Name = "licenseHolderDisplayName", IsRequired = true, EmitDefaultValue = true)]
        public string LicenseHolderDisplayName { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "licenseHolderId", IsRequired = true, EmitDefaultValue = true)]
        public string LicenseHolderId { get; set; }

        /// <summary>
        /// Gets or Sets LicenseHolderType
        /// </summary>
        [DataMember(Name = "licenseHolderType", IsRequired = true, EmitDefaultValue = true)]
        public string LicenseHolderType { get; set; }

        /// <summary>
        /// Gets or Sets Notes
        /// </summary>
        [DataMember(Name = "notes", IsRequired = true, EmitDefaultValue = true)]
        public List<Object> Notes { get; set; }

        /// <summary>
        /// Gets or Sets OwnerDisplayName
        /// </summary>
        [DataMember(Name = "ownerDisplayName", IsRequired = true, EmitDefaultValue = true)]
        public string OwnerDisplayName { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "ownerId", IsRequired = true, EmitDefaultValue = true)]
        public string OwnerId { get; set; }

        /// <summary>
        /// Gets or Sets ProductId
        /// </summary>
        [DataMember(Name = "productId", IsRequired = true, EmitDefaultValue = true)]
        public string ProductId { get; set; }

        /// <summary>
        /// Gets or Sets Tags
        /// </summary>
        [DataMember(Name = "tags", IsRequired = true, EmitDefaultValue = true)]
        public List<string> Tags { get; set; }

        /// <summary>
        /// Gets or Sets UntilDate
        /// </summary>
        [DataMember(Name = "untilDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime UntilDate { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class HeldLicense {\n");
            sb.Append("  ForAction: ").Append(ForAction).Append("\n");
            sb.Append("  ForId: ").Append(ForId).Append("\n");
            sb.Append("  ForName: ").Append(ForName).Append("\n");
            sb.Append("  ForType: ").Append(ForType).Append("\n");
            sb.Append("  Created: ").Append(Created).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  IsActive: ").Append(IsActive).Append("\n");
            sb.Append("  IsCurrent: ").Append(IsCurrent).Append("\n");
            sb.Append("  LicenseHolderDisplayName: ").Append(LicenseHolderDisplayName).Append("\n");
            sb.Append("  LicenseHolderId: ").Append(LicenseHolderId).Append("\n");
            sb.Append("  LicenseHolderType: ").Append(LicenseHolderType).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  OwnerDisplayName: ").Append(OwnerDisplayName).Append("\n");
            sb.Append("  OwnerId: ").Append(OwnerId).Append("\n");
            sb.Append("  ProductId: ").Append(ProductId).Append("\n");
            sb.Append("  ProductType: ").Append(ProductType).Append("\n");
            sb.Append("  Tags: ").Append(Tags).Append("\n");
            sb.Append("  UntilDate: ").Append(UntilDate).Append("\n");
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
            return this.Equals(input as HeldLicense);
        }

        /// <summary>
        /// Returns true if HeldLicense instances are equal
        /// </summary>
        /// <param name="input">Instance of HeldLicense to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(HeldLicense input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.ForAction == input.ForAction ||
                    this.ForAction.Equals(input.ForAction)
                ) && 
                (
                    this.ForId == input.ForId ||
                    (this.ForId != null &&
                    this.ForId.Equals(input.ForId))
                ) && 
                (
                    this.ForName == input.ForName ||
                    (this.ForName != null &&
                    this.ForName.Equals(input.ForName))
                ) && 
                (
                    this.ForType == input.ForType ||
                    this.ForType.Equals(input.ForType)
                ) && 
                (
                    this.Created == input.Created ||
                    this.Created.Equals(input.Created)
                ) && 
                (
                    this.Id == input.Id ||
                    (this.Id != null &&
                    this.Id.Equals(input.Id))
                ) && 
                (
                    this.IsActive == input.IsActive ||
                    this.IsActive.Equals(input.IsActive)
                ) && 
                (
                    this.IsCurrent == input.IsCurrent ||
                    this.IsCurrent.Equals(input.IsCurrent)
                ) && 
                (
                    this.LicenseHolderDisplayName == input.LicenseHolderDisplayName ||
                    (this.LicenseHolderDisplayName != null &&
                    this.LicenseHolderDisplayName.Equals(input.LicenseHolderDisplayName))
                ) && 
                (
                    this.LicenseHolderId == input.LicenseHolderId ||
                    (this.LicenseHolderId != null &&
                    this.LicenseHolderId.Equals(input.LicenseHolderId))
                ) && 
                (
                    this.LicenseHolderType == input.LicenseHolderType ||
                    (this.LicenseHolderType != null &&
                    this.LicenseHolderType.Equals(input.LicenseHolderType))
                ) && 
                (
                    this.Notes == input.Notes ||
                    this.Notes != null &&
                    input.Notes != null &&
                    this.Notes.SequenceEqual(input.Notes)
                ) && 
                (
                    this.OwnerDisplayName == input.OwnerDisplayName ||
                    (this.OwnerDisplayName != null &&
                    this.OwnerDisplayName.Equals(input.OwnerDisplayName))
                ) && 
                (
                    this.OwnerId == input.OwnerId ||
                    (this.OwnerId != null &&
                    this.OwnerId.Equals(input.OwnerId))
                ) && 
                (
                    this.ProductId == input.ProductId ||
                    (this.ProductId != null &&
                    this.ProductId.Equals(input.ProductId))
                ) && 
                (
                    this.ProductType == input.ProductType ||
                    this.ProductType.Equals(input.ProductType)
                ) && 
                (
                    this.Tags == input.Tags ||
                    this.Tags != null &&
                    input.Tags != null &&
                    this.Tags.SequenceEqual(input.Tags)
                ) && 
                (
                    this.UntilDate == input.UntilDate ||
                    this.UntilDate.Equals(input.UntilDate)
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
                hashCode = (hashCode * 59) + this.ForAction.GetHashCode();
                if (this.ForId != null)
                {
                    hashCode = (hashCode * 59) + this.ForId.GetHashCode();
                }
                if (this.ForName != null)
                {
                    hashCode = (hashCode * 59) + this.ForName.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.ForType.GetHashCode();
                hashCode = (hashCode * 59) + this.Created.GetHashCode();
                if (this.Id != null)
                {
                    hashCode = (hashCode * 59) + this.Id.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.IsActive.GetHashCode();
                hashCode = (hashCode * 59) + this.IsCurrent.GetHashCode();
                if (this.LicenseHolderDisplayName != null)
                {
                    hashCode = (hashCode * 59) + this.LicenseHolderDisplayName.GetHashCode();
                }
                if (this.LicenseHolderId != null)
                {
                    hashCode = (hashCode * 59) + this.LicenseHolderId.GetHashCode();
                }
                if (this.LicenseHolderType != null)
                {
                    hashCode = (hashCode * 59) + this.LicenseHolderType.GetHashCode();
                }
                if (this.Notes != null)
                {
                    hashCode = (hashCode * 59) + this.Notes.GetHashCode();
                }
                if (this.OwnerDisplayName != null)
                {
                    hashCode = (hashCode * 59) + this.OwnerDisplayName.GetHashCode();
                }
                if (this.OwnerId != null)
                {
                    hashCode = (hashCode * 59) + this.OwnerId.GetHashCode();
                }
                if (this.ProductId != null)
                {
                    hashCode = (hashCode * 59) + this.ProductId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.ProductType.GetHashCode();
                if (this.Tags != null)
                {
                    hashCode = (hashCode * 59) + this.Tags.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.UntilDate.GetHashCode();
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
            // ForId (string) minLength
            if (this.ForId != null && this.ForId.Length < 1)
            {
                yield return new ValidationResult("Invalid value for ForId, length must be greater than 1.", new [] { "ForId" });
            }

            // ForName (string) minLength
            if (this.ForName != null && this.ForName.Length < 1)
            {
                yield return new ValidationResult("Invalid value for ForName, length must be greater than 1.", new [] { "ForName" });
            }

            yield break;
        }
    }

}
