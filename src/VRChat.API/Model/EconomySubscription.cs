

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
    /// EconomySubscription
    /// </summary>
    [DataContract(Name = "EconomySubscription")]
    public partial class EconomySubscription : IEquatable<EconomySubscription>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets ListingType
        /// </summary>
        [DataMember(Name = "listingType", IsRequired = true, EmitDefaultValue = true)]
        public ProductListingType ListingType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="EconomySubscription" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected EconomySubscription() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="EconomySubscription" /> class.
        /// </summary>
        /// <param name="groupIcon">groupIcon (required).</param>
        /// <param name="groupId">groupId (required).</param>
        /// <param name="groupName">groupName (required).</param>
        /// <param name="listingCurrentlyAvailable">listingCurrentlyAvailable (required).</param>
        /// <param name="listingDescription">listingDescription (required).</param>
        /// <param name="listingDisplayName">listingDisplayName (required).</param>
        /// <param name="listingId">listingId (required).</param>
        /// <param name="listingImageId">listingImageId (required).</param>
        /// <param name="listingType">listingType (required).</param>
        /// <param name="sellerDisplayName">sellerDisplayName (required).</param>
        /// <param name="sellerId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed. (required).</param>
        /// <param name="subscriptionExpiry">subscriptionExpiry (required).</param>
        /// <param name="subscriptionFirstStarted">subscriptionFirstStarted (required).</param>
        public EconomySubscription(string groupIcon = default, string groupId = default, string groupName = default, bool listingCurrentlyAvailable = default, string listingDescription = default, string listingDisplayName = default, string listingId = default, string listingImageId = default, ProductListingType listingType = default, string sellerDisplayName = default, string sellerId = default, DateTime subscriptionExpiry = default, DateTime subscriptionFirstStarted = default)
        {
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.GroupIcon = groupIcon;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.GroupId = groupId;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.GroupName = groupName;
            this.ListingCurrentlyAvailable = listingCurrentlyAvailable;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ListingDescription = listingDescription;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ListingDisplayName = listingDisplayName;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ListingId = listingId;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ListingImageId = listingImageId;
            this.ListingType = listingType;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.SellerDisplayName = sellerDisplayName;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.SellerId = sellerId;
            this.SubscriptionExpiry = subscriptionExpiry;
            this.SubscriptionFirstStarted = subscriptionFirstStarted;
        }

        /// <summary>
        /// Gets or Sets GroupIcon
        /// </summary>
        [DataMember(Name = "groupIcon", IsRequired = true, EmitDefaultValue = true)]
        public string GroupIcon { get; set; }

        /// <summary>
        /// Gets or Sets GroupId
        /// </summary>
        [DataMember(Name = "groupId", IsRequired = true, EmitDefaultValue = true)]
        public string GroupId { get; set; }

        /// <summary>
        /// Gets or Sets GroupName
        /// </summary>
        [DataMember(Name = "groupName", IsRequired = true, EmitDefaultValue = true)]
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or Sets ListingCurrentlyAvailable
        /// </summary>
        [DataMember(Name = "listingCurrentlyAvailable", IsRequired = true, EmitDefaultValue = true)]
        public bool ListingCurrentlyAvailable { get; set; }

        /// <summary>
        /// Gets or Sets ListingDescription
        /// </summary>
        [DataMember(Name = "listingDescription", IsRequired = true, EmitDefaultValue = true)]
        public string ListingDescription { get; set; }

        /// <summary>
        /// Gets or Sets ListingDisplayName
        /// </summary>
        [DataMember(Name = "listingDisplayName", IsRequired = true, EmitDefaultValue = true)]
        public string ListingDisplayName { get; set; }

        /// <summary>
        /// Gets or Sets ListingId
        /// </summary>
        [DataMember(Name = "listingId", IsRequired = true, EmitDefaultValue = true)]
        public string ListingId { get; set; }

        /// <summary>
        /// Gets or Sets ListingImageId
        /// </summary>
        [DataMember(Name = "listingImageId", IsRequired = true, EmitDefaultValue = true)]
        public string ListingImageId { get; set; }

        /// <summary>
        /// Gets or Sets SellerDisplayName
        /// </summary>
        [DataMember(Name = "sellerDisplayName", IsRequired = true, EmitDefaultValue = true)]
        public string SellerDisplayName { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "sellerId", IsRequired = true, EmitDefaultValue = true)]
        public string SellerId { get; set; }

        /// <summary>
        /// Gets or Sets SubscriptionExpiry
        /// </summary>
        [DataMember(Name = "subscriptionExpiry", IsRequired = true, EmitDefaultValue = true)]
        public DateTime SubscriptionExpiry { get; set; }

        /// <summary>
        /// Gets or Sets SubscriptionFirstStarted
        /// </summary>
        [DataMember(Name = "subscriptionFirstStarted", IsRequired = true, EmitDefaultValue = true)]
        public DateTime SubscriptionFirstStarted { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class EconomySubscription {\n");
            sb.Append("  GroupIcon: ").Append(GroupIcon).Append("\n");
            sb.Append("  GroupId: ").Append(GroupId).Append("\n");
            sb.Append("  GroupName: ").Append(GroupName).Append("\n");
            sb.Append("  ListingCurrentlyAvailable: ").Append(ListingCurrentlyAvailable).Append("\n");
            sb.Append("  ListingDescription: ").Append(ListingDescription).Append("\n");
            sb.Append("  ListingDisplayName: ").Append(ListingDisplayName).Append("\n");
            sb.Append("  ListingId: ").Append(ListingId).Append("\n");
            sb.Append("  ListingImageId: ").Append(ListingImageId).Append("\n");
            sb.Append("  ListingType: ").Append(ListingType).Append("\n");
            sb.Append("  SellerDisplayName: ").Append(SellerDisplayName).Append("\n");
            sb.Append("  SellerId: ").Append(SellerId).Append("\n");
            sb.Append("  SubscriptionExpiry: ").Append(SubscriptionExpiry).Append("\n");
            sb.Append("  SubscriptionFirstStarted: ").Append(SubscriptionFirstStarted).Append("\n");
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
            return this.Equals(input as EconomySubscription);
        }

        /// <summary>
        /// Returns true if EconomySubscription instances are equal
        /// </summary>
        /// <param name="input">Instance of EconomySubscription to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EconomySubscription input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.GroupIcon == input.GroupIcon ||
                    (this.GroupIcon != null &&
                    this.GroupIcon.Equals(input.GroupIcon))
                ) && 
                (
                    this.GroupId == input.GroupId ||
                    (this.GroupId != null &&
                    this.GroupId.Equals(input.GroupId))
                ) && 
                (
                    this.GroupName == input.GroupName ||
                    (this.GroupName != null &&
                    this.GroupName.Equals(input.GroupName))
                ) && 
                (
                    this.ListingCurrentlyAvailable == input.ListingCurrentlyAvailable ||
                    this.ListingCurrentlyAvailable.Equals(input.ListingCurrentlyAvailable)
                ) && 
                (
                    this.ListingDescription == input.ListingDescription ||
                    (this.ListingDescription != null &&
                    this.ListingDescription.Equals(input.ListingDescription))
                ) && 
                (
                    this.ListingDisplayName == input.ListingDisplayName ||
                    (this.ListingDisplayName != null &&
                    this.ListingDisplayName.Equals(input.ListingDisplayName))
                ) && 
                (
                    this.ListingId == input.ListingId ||
                    (this.ListingId != null &&
                    this.ListingId.Equals(input.ListingId))
                ) && 
                (
                    this.ListingImageId == input.ListingImageId ||
                    (this.ListingImageId != null &&
                    this.ListingImageId.Equals(input.ListingImageId))
                ) && 
                (
                    this.ListingType == input.ListingType ||
                    this.ListingType.Equals(input.ListingType)
                ) && 
                (
                    this.SellerDisplayName == input.SellerDisplayName ||
                    (this.SellerDisplayName != null &&
                    this.SellerDisplayName.Equals(input.SellerDisplayName))
                ) && 
                (
                    this.SellerId == input.SellerId ||
                    (this.SellerId != null &&
                    this.SellerId.Equals(input.SellerId))
                ) && 
                (
                    this.SubscriptionExpiry == input.SubscriptionExpiry ||
                    this.SubscriptionExpiry.Equals(input.SubscriptionExpiry)
                ) && 
                (
                    this.SubscriptionFirstStarted == input.SubscriptionFirstStarted ||
                    this.SubscriptionFirstStarted.Equals(input.SubscriptionFirstStarted)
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
                if (this.GroupIcon != null)
                {
                    hashCode = (hashCode * 59) + this.GroupIcon.GetHashCode();
                }
                if (this.GroupId != null)
                {
                    hashCode = (hashCode * 59) + this.GroupId.GetHashCode();
                }
                if (this.GroupName != null)
                {
                    hashCode = (hashCode * 59) + this.GroupName.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.ListingCurrentlyAvailable.GetHashCode();
                if (this.ListingDescription != null)
                {
                    hashCode = (hashCode * 59) + this.ListingDescription.GetHashCode();
                }
                if (this.ListingDisplayName != null)
                {
                    hashCode = (hashCode * 59) + this.ListingDisplayName.GetHashCode();
                }
                if (this.ListingId != null)
                {
                    hashCode = (hashCode * 59) + this.ListingId.GetHashCode();
                }
                if (this.ListingImageId != null)
                {
                    hashCode = (hashCode * 59) + this.ListingImageId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.ListingType.GetHashCode();
                if (this.SellerDisplayName != null)
                {
                    hashCode = (hashCode * 59) + this.SellerDisplayName.GetHashCode();
                }
                if (this.SellerId != null)
                {
                    hashCode = (hashCode * 59) + this.SellerId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.SubscriptionExpiry.GetHashCode();
                hashCode = (hashCode * 59) + this.SubscriptionFirstStarted.GetHashCode();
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
