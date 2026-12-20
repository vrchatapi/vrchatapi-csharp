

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
    /// ProductPurchase
    /// </summary>
    [DataContract(Name = "ProductPurchase")]
    public partial class ProductPurchase : IEquatable<ProductPurchase>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets ListingType
        /// </summary>
        [DataMember(Name = "listingType", IsRequired = true, EmitDefaultValue = true)]
        public ProductListingType ListingType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ProductPurchase" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ProductPurchase() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ProductPurchase" /> class.
        /// </summary>
        /// <param name="buyerDisplayName">buyerDisplayName (required).</param>
        /// <param name="buyerId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed. (required).</param>
        /// <param name="firstParty">firstParty.</param>
        /// <param name="isBuyer">isBuyer (required).</param>
        /// <param name="isGift">isGift (required).</param>
        /// <param name="isReceiver">isReceiver (required).</param>
        /// <param name="isSeller">isSeller (required).</param>
        /// <param name="ledgerTransactionId">ledgerTransactionId.</param>
        /// <param name="listingCurrentlyAvailable">listingCurrentlyAvailable (required).</param>
        /// <param name="listingDescription">listingDescription.</param>
        /// <param name="listingDisplayName">listingDisplayName (required).</param>
        /// <param name="listingId">listingId (required).</param>
        /// <param name="listingImageId">listingImageId (required).</param>
        /// <param name="listingSubtitle">listingSubtitle.</param>
        /// <param name="listingType">listingType (required).</param>
        /// <param name="products">products (required).</param>
        /// <param name="purchaseActive">purchaseActive (required).</param>
        /// <param name="purchaseContext">purchaseContext (required).</param>
        /// <param name="purchaseCurrentStatus">purchaseCurrentStatus (required).</param>
        /// <param name="purchaseDate">purchaseDate (required).</param>
        /// <param name="purchaseDuration">purchaseDuration.</param>
        /// <param name="purchaseDurationType">purchaseDurationType.</param>
        /// <param name="purchaseEndDate">purchaseEndDate (required).</param>
        /// <param name="purchaseFee">purchaseFee.</param>
        /// <param name="purchaseId">purchaseId (required).</param>
        /// <param name="purchaseLatest">purchaseLatest (required).</param>
        /// <param name="purchaseOriginalEndDate">purchaseOriginalEndDate.</param>
        /// <param name="purchasePrice">purchasePrice (required).</param>
        /// <param name="purchaseQuantity">purchaseQuantity (required).</param>
        /// <param name="purchaseStartDate">purchaseStartDate (required).</param>
        /// <param name="purchaseToken">purchaseToken.</param>
        /// <param name="purchaseType">purchaseType (required).</param>
        /// <param name="purchaseUnitPrice">purchaseUnitPrice (required).</param>
        /// <param name="purchaseValue">purchaseValue.</param>
        /// <param name="receiverDisplayName">receiverDisplayName (required).</param>
        /// <param name="receiverId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed. (required).</param>
        /// <param name="recurrable">recurrable (required).</param>
        /// <param name="refundLedgerTransactionId">refundLedgerTransactionId.</param>
        /// <param name="refundReason">refundReason.</param>
        /// <param name="refundReasonType">refundReasonType.</param>
        /// <param name="refundStatus">refundStatus.</param>
        /// <param name="refundTokens">refundTokens.</param>
        /// <param name="refundType">refundType.</param>
        /// <param name="refundable">refundable (required).</param>
        /// <param name="refunded">refunded.</param>
        /// <param name="refundedBy">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed..</param>
        /// <param name="refundedOn">refundedOn.</param>
        /// <param name="refundedStacks">refundedStacks.</param>
        /// <param name="sellerDisplayName">sellerDisplayName (required).</param>
        /// <param name="sellerId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed. (required).</param>
        /// <param name="stackDuration">stackDuration.</param>
        /// <param name="stackDurationType">stackDurationType.</param>
        /// <param name="stackPrice">stackPrice.</param>
        /// <param name="stackQuantity">stackQuantity.</param>
        /// <param name="stackQuantityConsumed">stackQuantityConsumed.</param>
        /// <param name="stackQuantityConsumedAtPurchase">stackQuantityConsumedAtPurchase.</param>
        /// <param name="stackQuantityUnconsumed">stackQuantityUnconsumed.</param>
        /// <param name="stackQuantityUnconsumedAtPurchase">stackQuantityUnconsumedAtPurchase.</param>
        /// <param name="stackQuantityVoided">stackQuantityVoided.</param>
        /// <param name="stackable">stackable (required).</param>
        /// <param name="voided">voided.</param>
        /// <param name="voidedBy">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed..</param>
        /// <param name="voidedCompletely">voidedCompletely.</param>
        /// <param name="voidedOn">voidedOn.</param>
        /// <param name="voidedStacks">voidedStacks.</param>
        /// <param name="willRecur">willRecur (required).</param>
        public ProductPurchase(string buyerDisplayName = default, string buyerId = default, bool firstParty = default, bool isBuyer = default, bool isGift = default, bool isReceiver = default, bool isSeller = default, int ledgerTransactionId = default, bool listingCurrentlyAvailable = default, string listingDescription = default, string listingDisplayName = default, string listingId = default, string listingImageId = default, string listingSubtitle = default, ProductListingType listingType = default, List<ProductPurchaseProduct> products = default, bool purchaseActive = default, ProductPurchaseContext purchaseContext = default, string purchaseCurrentStatus = default, DateTime purchaseDate = default, int purchaseDuration = default, string purchaseDurationType = default, DateTime? purchaseEndDate = default, int purchaseFee = default, string purchaseId = default, bool purchaseLatest = default, DateTime purchaseOriginalEndDate = default, int purchasePrice = default, int purchaseQuantity = default, DateTime? purchaseStartDate = default, Object purchaseToken = default, string purchaseType = default, int purchaseUnitPrice = default, int purchaseValue = default, string receiverDisplayName = default, string receiverId = default, bool recurrable = default, int refundLedgerTransactionId = default, string refundReason = default, string refundReasonType = default, string refundStatus = default, int refundTokens = default, string refundType = default, bool refundable = default, bool refunded = default, string refundedBy = default, DateTime refundedOn = default, List<string> refundedStacks = default, string sellerDisplayName = default, string sellerId = default, int stackDuration = default, string stackDurationType = default, int stackPrice = default, int stackQuantity = default, int stackQuantityConsumed = default, int stackQuantityConsumedAtPurchase = default, int stackQuantityUnconsumed = default, int stackQuantityUnconsumedAtPurchase = default, int stackQuantityVoided = default, bool stackable = default, bool voided = default, string voidedBy = default, bool voidedCompletely = default, DateTime voidedOn = default, List<string> voidedStacks = default, bool willRecur = default)
        {
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.BuyerDisplayName = buyerDisplayName;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.BuyerId = buyerId;
            this.IsBuyer = isBuyer;
            this.IsGift = isGift;
            this.IsReceiver = isReceiver;
            this.IsSeller = isSeller;
            this.ListingCurrentlyAvailable = listingCurrentlyAvailable;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ListingDisplayName = listingDisplayName;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ListingId = listingId;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ListingImageId = listingImageId;
            this.ListingType = listingType;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Products = products;
            this.PurchaseActive = purchaseActive;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.PurchaseContext = purchaseContext;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.PurchaseCurrentStatus = purchaseCurrentStatus;
            this.PurchaseDate = purchaseDate;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.PurchaseEndDate = purchaseEndDate;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.PurchaseId = purchaseId;
            this.PurchaseLatest = purchaseLatest;
            this.PurchasePrice = purchasePrice;
            this.PurchaseQuantity = purchaseQuantity;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.PurchaseStartDate = purchaseStartDate;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.PurchaseType = purchaseType;
            this.PurchaseUnitPrice = purchaseUnitPrice;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ReceiverDisplayName = receiverDisplayName;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ReceiverId = receiverId;
            this.Recurrable = recurrable;
            this.Refundable = refundable;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.SellerDisplayName = sellerDisplayName;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.SellerId = sellerId;
            this.Stackable = stackable;
            this.WillRecur = willRecur;
            this.FirstParty = firstParty;
            this.LedgerTransactionId = ledgerTransactionId;
            this.ListingDescription = listingDescription;
            this.ListingSubtitle = listingSubtitle;
            this.PurchaseDuration = purchaseDuration;
            this.PurchaseDurationType = purchaseDurationType;
            this.PurchaseFee = purchaseFee;
            this.PurchaseOriginalEndDate = purchaseOriginalEndDate;
            this.PurchaseToken = purchaseToken;
            this.PurchaseValue = purchaseValue;
            this.RefundLedgerTransactionId = refundLedgerTransactionId;
            this.RefundReason = refundReason;
            this.RefundReasonType = refundReasonType;
            this.RefundStatus = refundStatus;
            this.RefundTokens = refundTokens;
            this.RefundType = refundType;
            this.Refunded = refunded;
            this.RefundedBy = refundedBy;
            this.RefundedOn = refundedOn;
            this.RefundedStacks = refundedStacks;
            this.StackDuration = stackDuration;
            this.StackDurationType = stackDurationType;
            this.StackPrice = stackPrice;
            this.StackQuantity = stackQuantity;
            this.StackQuantityConsumed = stackQuantityConsumed;
            this.StackQuantityConsumedAtPurchase = stackQuantityConsumedAtPurchase;
            this.StackQuantityUnconsumed = stackQuantityUnconsumed;
            this.StackQuantityUnconsumedAtPurchase = stackQuantityUnconsumedAtPurchase;
            this.StackQuantityVoided = stackQuantityVoided;
            this.Voided = voided;
            this.VoidedBy = voidedBy;
            this.VoidedCompletely = voidedCompletely;
            this.VoidedOn = voidedOn;
            this.VoidedStacks = voidedStacks;
        }

        /// <summary>
        /// Gets or Sets BuyerDisplayName
        /// </summary>
        [DataMember(Name = "buyerDisplayName", IsRequired = true, EmitDefaultValue = true)]
        public string BuyerDisplayName { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "buyerId", IsRequired = true, EmitDefaultValue = true)]
        public string BuyerId { get; set; }

        /// <summary>
        /// Gets or Sets FirstParty
        /// </summary>
        [DataMember(Name = "firstParty", EmitDefaultValue = true)]
        public bool FirstParty { get; set; }

        /// <summary>
        /// Gets or Sets IsBuyer
        /// </summary>
        [DataMember(Name = "isBuyer", IsRequired = true, EmitDefaultValue = true)]
        public bool IsBuyer { get; set; }

        /// <summary>
        /// Gets or Sets IsGift
        /// </summary>
        [DataMember(Name = "isGift", IsRequired = true, EmitDefaultValue = true)]
        public bool IsGift { get; set; }

        /// <summary>
        /// Gets or Sets IsReceiver
        /// </summary>
        [DataMember(Name = "isReceiver", IsRequired = true, EmitDefaultValue = true)]
        public bool IsReceiver { get; set; }

        /// <summary>
        /// Gets or Sets IsSeller
        /// </summary>
        [DataMember(Name = "isSeller", IsRequired = true, EmitDefaultValue = true)]
        public bool IsSeller { get; set; }

        /// <summary>
        /// Gets or Sets LedgerTransactionId
        /// </summary>
        [DataMember(Name = "ledgerTransactionId", EmitDefaultValue = false)]
        public int LedgerTransactionId { get; set; }

        /// <summary>
        /// Gets or Sets ListingCurrentlyAvailable
        /// </summary>
        [DataMember(Name = "listingCurrentlyAvailable", IsRequired = true, EmitDefaultValue = true)]
        public bool ListingCurrentlyAvailable { get; set; }

        /// <summary>
        /// Gets or Sets ListingDescription
        /// </summary>
        [DataMember(Name = "listingDescription", EmitDefaultValue = false)]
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
        /// Gets or Sets ListingSubtitle
        /// </summary>
        [DataMember(Name = "listingSubtitle", EmitDefaultValue = false)]
        public string ListingSubtitle { get; set; }

        /// <summary>
        /// Gets or Sets Products
        /// </summary>
        [DataMember(Name = "products", IsRequired = true, EmitDefaultValue = true)]
        public List<ProductPurchaseProduct> Products { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseActive
        /// </summary>
        [DataMember(Name = "purchaseActive", IsRequired = true, EmitDefaultValue = true)]
        public bool PurchaseActive { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseContext
        /// </summary>
        [DataMember(Name = "purchaseContext", IsRequired = true, EmitDefaultValue = true)]
        public ProductPurchaseContext PurchaseContext { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseCurrentStatus
        /// </summary>
        [DataMember(Name = "purchaseCurrentStatus", IsRequired = true, EmitDefaultValue = true)]
        public string PurchaseCurrentStatus { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseDate
        /// </summary>
        [DataMember(Name = "purchaseDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime PurchaseDate { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseDuration
        /// </summary>
        [DataMember(Name = "purchaseDuration", EmitDefaultValue = false)]
        public int PurchaseDuration { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseDurationType
        /// </summary>
        [DataMember(Name = "purchaseDurationType", EmitDefaultValue = false)]
        public string PurchaseDurationType { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseEndDate
        /// </summary>
        [DataMember(Name = "purchaseEndDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime? PurchaseEndDate { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseFee
        /// </summary>
        [DataMember(Name = "purchaseFee", EmitDefaultValue = false)]
        public int PurchaseFee { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseId
        /// </summary>
        [DataMember(Name = "purchaseId", IsRequired = true, EmitDefaultValue = true)]
        public string PurchaseId { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseLatest
        /// </summary>
        [DataMember(Name = "purchaseLatest", IsRequired = true, EmitDefaultValue = true)]
        public bool PurchaseLatest { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseOriginalEndDate
        /// </summary>
        [DataMember(Name = "purchaseOriginalEndDate", EmitDefaultValue = false)]
        public DateTime PurchaseOriginalEndDate { get; set; }

        /// <summary>
        /// Gets or Sets PurchasePrice
        /// </summary>
        [DataMember(Name = "purchasePrice", IsRequired = true, EmitDefaultValue = true)]
        public int PurchasePrice { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseQuantity
        /// </summary>
        [DataMember(Name = "purchaseQuantity", IsRequired = true, EmitDefaultValue = true)]
        public int PurchaseQuantity { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseStartDate
        /// </summary>
        [DataMember(Name = "purchaseStartDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime? PurchaseStartDate { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseToken
        /// </summary>
        [DataMember(Name = "purchaseToken", EmitDefaultValue = true)]
        public Object PurchaseToken { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseType
        /// </summary>
        [DataMember(Name = "purchaseType", IsRequired = true, EmitDefaultValue = true)]
        public string PurchaseType { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseUnitPrice
        /// </summary>
        [DataMember(Name = "purchaseUnitPrice", IsRequired = true, EmitDefaultValue = true)]
        public int PurchaseUnitPrice { get; set; }

        /// <summary>
        /// Gets or Sets PurchaseValue
        /// </summary>
        [DataMember(Name = "purchaseValue", EmitDefaultValue = false)]
        public int PurchaseValue { get; set; }

        /// <summary>
        /// Gets or Sets ReceiverDisplayName
        /// </summary>
        [DataMember(Name = "receiverDisplayName", IsRequired = true, EmitDefaultValue = true)]
        public string ReceiverDisplayName { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "receiverId", IsRequired = true, EmitDefaultValue = true)]
        public string ReceiverId { get; set; }

        /// <summary>
        /// Gets or Sets Recurrable
        /// </summary>
        [DataMember(Name = "recurrable", IsRequired = true, EmitDefaultValue = true)]
        public bool Recurrable { get; set; }

        /// <summary>
        /// Gets or Sets RefundLedgerTransactionId
        /// </summary>
        [DataMember(Name = "refundLedgerTransactionId", EmitDefaultValue = false)]
        public int RefundLedgerTransactionId { get; set; }

        /// <summary>
        /// Gets or Sets RefundReason
        /// </summary>
        [DataMember(Name = "refundReason", EmitDefaultValue = false)]
        public string RefundReason { get; set; }

        /// <summary>
        /// Gets or Sets RefundReasonType
        /// </summary>
        [DataMember(Name = "refundReasonType", EmitDefaultValue = false)]
        public string RefundReasonType { get; set; }

        /// <summary>
        /// Gets or Sets RefundStatus
        /// </summary>
        [DataMember(Name = "refundStatus", EmitDefaultValue = false)]
        public string RefundStatus { get; set; }

        /// <summary>
        /// Gets or Sets RefundTokens
        /// </summary>
        [DataMember(Name = "refundTokens", EmitDefaultValue = false)]
        public int RefundTokens { get; set; }

        /// <summary>
        /// Gets or Sets RefundType
        /// </summary>
        [DataMember(Name = "refundType", EmitDefaultValue = false)]
        public string RefundType { get; set; }

        /// <summary>
        /// Gets or Sets Refundable
        /// </summary>
        [DataMember(Name = "refundable", IsRequired = true, EmitDefaultValue = true)]
        public bool Refundable { get; set; }

        /// <summary>
        /// Gets or Sets Refunded
        /// </summary>
        [DataMember(Name = "refunded", EmitDefaultValue = true)]
        public bool Refunded { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "refundedBy", EmitDefaultValue = false)]
        public string RefundedBy { get; set; }

        /// <summary>
        /// Gets or Sets RefundedOn
        /// </summary>
        [DataMember(Name = "refundedOn", EmitDefaultValue = false)]
        public DateTime RefundedOn { get; set; }

        /// <summary>
        /// Gets or Sets RefundedStacks
        /// </summary>
        [DataMember(Name = "refundedStacks", EmitDefaultValue = false)]
        public List<string> RefundedStacks { get; set; }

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
        /// Gets or Sets StackDuration
        /// </summary>
        [DataMember(Name = "stackDuration", EmitDefaultValue = false)]
        public int StackDuration { get; set; }

        /// <summary>
        /// Gets or Sets StackDurationType
        /// </summary>
        [DataMember(Name = "stackDurationType", EmitDefaultValue = false)]
        public string StackDurationType { get; set; }

        /// <summary>
        /// Gets or Sets StackPrice
        /// </summary>
        [DataMember(Name = "stackPrice", EmitDefaultValue = false)]
        public int StackPrice { get; set; }

        /// <summary>
        /// Gets or Sets StackQuantity
        /// </summary>
        [DataMember(Name = "stackQuantity", EmitDefaultValue = false)]
        public int StackQuantity { get; set; }

        /// <summary>
        /// Gets or Sets StackQuantityConsumed
        /// </summary>
        [DataMember(Name = "stackQuantityConsumed", EmitDefaultValue = false)]
        public int StackQuantityConsumed { get; set; }

        /// <summary>
        /// Gets or Sets StackQuantityConsumedAtPurchase
        /// </summary>
        [DataMember(Name = "stackQuantityConsumedAtPurchase", EmitDefaultValue = false)]
        public int StackQuantityConsumedAtPurchase { get; set; }

        /// <summary>
        /// Gets or Sets StackQuantityUnconsumed
        /// </summary>
        [DataMember(Name = "stackQuantityUnconsumed", EmitDefaultValue = false)]
        public int StackQuantityUnconsumed { get; set; }

        /// <summary>
        /// Gets or Sets StackQuantityUnconsumedAtPurchase
        /// </summary>
        [DataMember(Name = "stackQuantityUnconsumedAtPurchase", EmitDefaultValue = false)]
        public int StackQuantityUnconsumedAtPurchase { get; set; }

        /// <summary>
        /// Gets or Sets StackQuantityVoided
        /// </summary>
        [DataMember(Name = "stackQuantityVoided", EmitDefaultValue = false)]
        public int StackQuantityVoided { get; set; }

        /// <summary>
        /// Gets or Sets Stackable
        /// </summary>
        [DataMember(Name = "stackable", IsRequired = true, EmitDefaultValue = true)]
        public bool Stackable { get; set; }

        /// <summary>
        /// Gets or Sets Voided
        /// </summary>
        [DataMember(Name = "voided", EmitDefaultValue = true)]
        public bool Voided { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "voidedBy", EmitDefaultValue = false)]
        public string VoidedBy { get; set; }

        /// <summary>
        /// Gets or Sets VoidedCompletely
        /// </summary>
        [DataMember(Name = "voidedCompletely", EmitDefaultValue = true)]
        public bool VoidedCompletely { get; set; }

        /// <summary>
        /// Gets or Sets VoidedOn
        /// </summary>
        [DataMember(Name = "voidedOn", EmitDefaultValue = false)]
        public DateTime VoidedOn { get; set; }

        /// <summary>
        /// Gets or Sets VoidedStacks
        /// </summary>
        [DataMember(Name = "voidedStacks", EmitDefaultValue = false)]
        public List<string> VoidedStacks { get; set; }

        /// <summary>
        /// Gets or Sets WillRecur
        /// </summary>
        [DataMember(Name = "willRecur", IsRequired = true, EmitDefaultValue = true)]
        public bool WillRecur { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ProductPurchase {\n");
            sb.Append("  BuyerDisplayName: ").Append(BuyerDisplayName).Append("\n");
            sb.Append("  BuyerId: ").Append(BuyerId).Append("\n");
            sb.Append("  FirstParty: ").Append(FirstParty).Append("\n");
            sb.Append("  IsBuyer: ").Append(IsBuyer).Append("\n");
            sb.Append("  IsGift: ").Append(IsGift).Append("\n");
            sb.Append("  IsReceiver: ").Append(IsReceiver).Append("\n");
            sb.Append("  IsSeller: ").Append(IsSeller).Append("\n");
            sb.Append("  LedgerTransactionId: ").Append(LedgerTransactionId).Append("\n");
            sb.Append("  ListingCurrentlyAvailable: ").Append(ListingCurrentlyAvailable).Append("\n");
            sb.Append("  ListingDescription: ").Append(ListingDescription).Append("\n");
            sb.Append("  ListingDisplayName: ").Append(ListingDisplayName).Append("\n");
            sb.Append("  ListingId: ").Append(ListingId).Append("\n");
            sb.Append("  ListingImageId: ").Append(ListingImageId).Append("\n");
            sb.Append("  ListingSubtitle: ").Append(ListingSubtitle).Append("\n");
            sb.Append("  ListingType: ").Append(ListingType).Append("\n");
            sb.Append("  Products: ").Append(Products).Append("\n");
            sb.Append("  PurchaseActive: ").Append(PurchaseActive).Append("\n");
            sb.Append("  PurchaseContext: ").Append(PurchaseContext).Append("\n");
            sb.Append("  PurchaseCurrentStatus: ").Append(PurchaseCurrentStatus).Append("\n");
            sb.Append("  PurchaseDate: ").Append(PurchaseDate).Append("\n");
            sb.Append("  PurchaseDuration: ").Append(PurchaseDuration).Append("\n");
            sb.Append("  PurchaseDurationType: ").Append(PurchaseDurationType).Append("\n");
            sb.Append("  PurchaseEndDate: ").Append(PurchaseEndDate).Append("\n");
            sb.Append("  PurchaseFee: ").Append(PurchaseFee).Append("\n");
            sb.Append("  PurchaseId: ").Append(PurchaseId).Append("\n");
            sb.Append("  PurchaseLatest: ").Append(PurchaseLatest).Append("\n");
            sb.Append("  PurchaseOriginalEndDate: ").Append(PurchaseOriginalEndDate).Append("\n");
            sb.Append("  PurchasePrice: ").Append(PurchasePrice).Append("\n");
            sb.Append("  PurchaseQuantity: ").Append(PurchaseQuantity).Append("\n");
            sb.Append("  PurchaseStartDate: ").Append(PurchaseStartDate).Append("\n");
            sb.Append("  PurchaseToken: ").Append(PurchaseToken).Append("\n");
            sb.Append("  PurchaseType: ").Append(PurchaseType).Append("\n");
            sb.Append("  PurchaseUnitPrice: ").Append(PurchaseUnitPrice).Append("\n");
            sb.Append("  PurchaseValue: ").Append(PurchaseValue).Append("\n");
            sb.Append("  ReceiverDisplayName: ").Append(ReceiverDisplayName).Append("\n");
            sb.Append("  ReceiverId: ").Append(ReceiverId).Append("\n");
            sb.Append("  Recurrable: ").Append(Recurrable).Append("\n");
            sb.Append("  RefundLedgerTransactionId: ").Append(RefundLedgerTransactionId).Append("\n");
            sb.Append("  RefundReason: ").Append(RefundReason).Append("\n");
            sb.Append("  RefundReasonType: ").Append(RefundReasonType).Append("\n");
            sb.Append("  RefundStatus: ").Append(RefundStatus).Append("\n");
            sb.Append("  RefundTokens: ").Append(RefundTokens).Append("\n");
            sb.Append("  RefundType: ").Append(RefundType).Append("\n");
            sb.Append("  Refundable: ").Append(Refundable).Append("\n");
            sb.Append("  Refunded: ").Append(Refunded).Append("\n");
            sb.Append("  RefundedBy: ").Append(RefundedBy).Append("\n");
            sb.Append("  RefundedOn: ").Append(RefundedOn).Append("\n");
            sb.Append("  RefundedStacks: ").Append(RefundedStacks).Append("\n");
            sb.Append("  SellerDisplayName: ").Append(SellerDisplayName).Append("\n");
            sb.Append("  SellerId: ").Append(SellerId).Append("\n");
            sb.Append("  StackDuration: ").Append(StackDuration).Append("\n");
            sb.Append("  StackDurationType: ").Append(StackDurationType).Append("\n");
            sb.Append("  StackPrice: ").Append(StackPrice).Append("\n");
            sb.Append("  StackQuantity: ").Append(StackQuantity).Append("\n");
            sb.Append("  StackQuantityConsumed: ").Append(StackQuantityConsumed).Append("\n");
            sb.Append("  StackQuantityConsumedAtPurchase: ").Append(StackQuantityConsumedAtPurchase).Append("\n");
            sb.Append("  StackQuantityUnconsumed: ").Append(StackQuantityUnconsumed).Append("\n");
            sb.Append("  StackQuantityUnconsumedAtPurchase: ").Append(StackQuantityUnconsumedAtPurchase).Append("\n");
            sb.Append("  StackQuantityVoided: ").Append(StackQuantityVoided).Append("\n");
            sb.Append("  Stackable: ").Append(Stackable).Append("\n");
            sb.Append("  Voided: ").Append(Voided).Append("\n");
            sb.Append("  VoidedBy: ").Append(VoidedBy).Append("\n");
            sb.Append("  VoidedCompletely: ").Append(VoidedCompletely).Append("\n");
            sb.Append("  VoidedOn: ").Append(VoidedOn).Append("\n");
            sb.Append("  VoidedStacks: ").Append(VoidedStacks).Append("\n");
            sb.Append("  WillRecur: ").Append(WillRecur).Append("\n");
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
            return this.Equals(input as ProductPurchase);
        }

        /// <summary>
        /// Returns true if ProductPurchase instances are equal
        /// </summary>
        /// <param name="input">Instance of ProductPurchase to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ProductPurchase input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.BuyerDisplayName == input.BuyerDisplayName ||
                    (this.BuyerDisplayName != null &&
                    this.BuyerDisplayName.Equals(input.BuyerDisplayName))
                ) && 
                (
                    this.BuyerId == input.BuyerId ||
                    (this.BuyerId != null &&
                    this.BuyerId.Equals(input.BuyerId))
                ) && 
                (
                    this.FirstParty == input.FirstParty ||
                    this.FirstParty.Equals(input.FirstParty)
                ) && 
                (
                    this.IsBuyer == input.IsBuyer ||
                    this.IsBuyer.Equals(input.IsBuyer)
                ) && 
                (
                    this.IsGift == input.IsGift ||
                    this.IsGift.Equals(input.IsGift)
                ) && 
                (
                    this.IsReceiver == input.IsReceiver ||
                    this.IsReceiver.Equals(input.IsReceiver)
                ) && 
                (
                    this.IsSeller == input.IsSeller ||
                    this.IsSeller.Equals(input.IsSeller)
                ) && 
                (
                    this.LedgerTransactionId == input.LedgerTransactionId ||
                    this.LedgerTransactionId.Equals(input.LedgerTransactionId)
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
                    this.ListingSubtitle == input.ListingSubtitle ||
                    (this.ListingSubtitle != null &&
                    this.ListingSubtitle.Equals(input.ListingSubtitle))
                ) && 
                (
                    this.ListingType == input.ListingType ||
                    this.ListingType.Equals(input.ListingType)
                ) && 
                (
                    this.Products == input.Products ||
                    this.Products != null &&
                    input.Products != null &&
                    this.Products.SequenceEqual(input.Products)
                ) && 
                (
                    this.PurchaseActive == input.PurchaseActive ||
                    this.PurchaseActive.Equals(input.PurchaseActive)
                ) && 
                (
                    this.PurchaseContext == input.PurchaseContext ||
                    (this.PurchaseContext != null &&
                    this.PurchaseContext.Equals(input.PurchaseContext))
                ) && 
                (
                    this.PurchaseCurrentStatus == input.PurchaseCurrentStatus ||
                    (this.PurchaseCurrentStatus != null &&
                    this.PurchaseCurrentStatus.Equals(input.PurchaseCurrentStatus))
                ) && 
                (
                    this.PurchaseDate == input.PurchaseDate ||
                    this.PurchaseDate.Equals(input.PurchaseDate)
                ) && 
                (
                    this.PurchaseDuration == input.PurchaseDuration ||
                    this.PurchaseDuration.Equals(input.PurchaseDuration)
                ) && 
                (
                    this.PurchaseDurationType == input.PurchaseDurationType ||
                    (this.PurchaseDurationType != null &&
                    this.PurchaseDurationType.Equals(input.PurchaseDurationType))
                ) && 
                (
                    this.PurchaseEndDate == input.PurchaseEndDate ||
                    (this.PurchaseEndDate != null &&
                    this.PurchaseEndDate.Equals(input.PurchaseEndDate))
                ) && 
                (
                    this.PurchaseFee == input.PurchaseFee ||
                    this.PurchaseFee.Equals(input.PurchaseFee)
                ) && 
                (
                    this.PurchaseId == input.PurchaseId ||
                    (this.PurchaseId != null &&
                    this.PurchaseId.Equals(input.PurchaseId))
                ) && 
                (
                    this.PurchaseLatest == input.PurchaseLatest ||
                    this.PurchaseLatest.Equals(input.PurchaseLatest)
                ) && 
                (
                    this.PurchaseOriginalEndDate == input.PurchaseOriginalEndDate ||
                    this.PurchaseOriginalEndDate.Equals(input.PurchaseOriginalEndDate)
                ) && 
                (
                    this.PurchasePrice == input.PurchasePrice ||
                    this.PurchasePrice.Equals(input.PurchasePrice)
                ) && 
                (
                    this.PurchaseQuantity == input.PurchaseQuantity ||
                    this.PurchaseQuantity.Equals(input.PurchaseQuantity)
                ) && 
                (
                    this.PurchaseStartDate == input.PurchaseStartDate ||
                    (this.PurchaseStartDate != null &&
                    this.PurchaseStartDate.Equals(input.PurchaseStartDate))
                ) && 
                (
                    this.PurchaseToken == input.PurchaseToken ||
                    (this.PurchaseToken != null &&
                    this.PurchaseToken.Equals(input.PurchaseToken))
                ) && 
                (
                    this.PurchaseType == input.PurchaseType ||
                    (this.PurchaseType != null &&
                    this.PurchaseType.Equals(input.PurchaseType))
                ) && 
                (
                    this.PurchaseUnitPrice == input.PurchaseUnitPrice ||
                    this.PurchaseUnitPrice.Equals(input.PurchaseUnitPrice)
                ) && 
                (
                    this.PurchaseValue == input.PurchaseValue ||
                    this.PurchaseValue.Equals(input.PurchaseValue)
                ) && 
                (
                    this.ReceiverDisplayName == input.ReceiverDisplayName ||
                    (this.ReceiverDisplayName != null &&
                    this.ReceiverDisplayName.Equals(input.ReceiverDisplayName))
                ) && 
                (
                    this.ReceiverId == input.ReceiverId ||
                    (this.ReceiverId != null &&
                    this.ReceiverId.Equals(input.ReceiverId))
                ) && 
                (
                    this.Recurrable == input.Recurrable ||
                    this.Recurrable.Equals(input.Recurrable)
                ) && 
                (
                    this.RefundLedgerTransactionId == input.RefundLedgerTransactionId ||
                    this.RefundLedgerTransactionId.Equals(input.RefundLedgerTransactionId)
                ) && 
                (
                    this.RefundReason == input.RefundReason ||
                    (this.RefundReason != null &&
                    this.RefundReason.Equals(input.RefundReason))
                ) && 
                (
                    this.RefundReasonType == input.RefundReasonType ||
                    (this.RefundReasonType != null &&
                    this.RefundReasonType.Equals(input.RefundReasonType))
                ) && 
                (
                    this.RefundStatus == input.RefundStatus ||
                    (this.RefundStatus != null &&
                    this.RefundStatus.Equals(input.RefundStatus))
                ) && 
                (
                    this.RefundTokens == input.RefundTokens ||
                    this.RefundTokens.Equals(input.RefundTokens)
                ) && 
                (
                    this.RefundType == input.RefundType ||
                    (this.RefundType != null &&
                    this.RefundType.Equals(input.RefundType))
                ) && 
                (
                    this.Refundable == input.Refundable ||
                    this.Refundable.Equals(input.Refundable)
                ) && 
                (
                    this.Refunded == input.Refunded ||
                    this.Refunded.Equals(input.Refunded)
                ) && 
                (
                    this.RefundedBy == input.RefundedBy ||
                    (this.RefundedBy != null &&
                    this.RefundedBy.Equals(input.RefundedBy))
                ) && 
                (
                    this.RefundedOn == input.RefundedOn ||
                    this.RefundedOn.Equals(input.RefundedOn)
                ) && 
                (
                    this.RefundedStacks == input.RefundedStacks ||
                    this.RefundedStacks != null &&
                    input.RefundedStacks != null &&
                    this.RefundedStacks.SequenceEqual(input.RefundedStacks)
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
                    this.StackDuration == input.StackDuration ||
                    this.StackDuration.Equals(input.StackDuration)
                ) && 
                (
                    this.StackDurationType == input.StackDurationType ||
                    (this.StackDurationType != null &&
                    this.StackDurationType.Equals(input.StackDurationType))
                ) && 
                (
                    this.StackPrice == input.StackPrice ||
                    this.StackPrice.Equals(input.StackPrice)
                ) && 
                (
                    this.StackQuantity == input.StackQuantity ||
                    this.StackQuantity.Equals(input.StackQuantity)
                ) && 
                (
                    this.StackQuantityConsumed == input.StackQuantityConsumed ||
                    this.StackQuantityConsumed.Equals(input.StackQuantityConsumed)
                ) && 
                (
                    this.StackQuantityConsumedAtPurchase == input.StackQuantityConsumedAtPurchase ||
                    this.StackQuantityConsumedAtPurchase.Equals(input.StackQuantityConsumedAtPurchase)
                ) && 
                (
                    this.StackQuantityUnconsumed == input.StackQuantityUnconsumed ||
                    this.StackQuantityUnconsumed.Equals(input.StackQuantityUnconsumed)
                ) && 
                (
                    this.StackQuantityUnconsumedAtPurchase == input.StackQuantityUnconsumedAtPurchase ||
                    this.StackQuantityUnconsumedAtPurchase.Equals(input.StackQuantityUnconsumedAtPurchase)
                ) && 
                (
                    this.StackQuantityVoided == input.StackQuantityVoided ||
                    this.StackQuantityVoided.Equals(input.StackQuantityVoided)
                ) && 
                (
                    this.Stackable == input.Stackable ||
                    this.Stackable.Equals(input.Stackable)
                ) && 
                (
                    this.Voided == input.Voided ||
                    this.Voided.Equals(input.Voided)
                ) && 
                (
                    this.VoidedBy == input.VoidedBy ||
                    (this.VoidedBy != null &&
                    this.VoidedBy.Equals(input.VoidedBy))
                ) && 
                (
                    this.VoidedCompletely == input.VoidedCompletely ||
                    this.VoidedCompletely.Equals(input.VoidedCompletely)
                ) && 
                (
                    this.VoidedOn == input.VoidedOn ||
                    this.VoidedOn.Equals(input.VoidedOn)
                ) && 
                (
                    this.VoidedStacks == input.VoidedStacks ||
                    this.VoidedStacks != null &&
                    input.VoidedStacks != null &&
                    this.VoidedStacks.SequenceEqual(input.VoidedStacks)
                ) && 
                (
                    this.WillRecur == input.WillRecur ||
                    this.WillRecur.Equals(input.WillRecur)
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
                if (this.BuyerDisplayName != null)
                {
                    hashCode = (hashCode * 59) + this.BuyerDisplayName.GetHashCode();
                }
                if (this.BuyerId != null)
                {
                    hashCode = (hashCode * 59) + this.BuyerId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.FirstParty.GetHashCode();
                hashCode = (hashCode * 59) + this.IsBuyer.GetHashCode();
                hashCode = (hashCode * 59) + this.IsGift.GetHashCode();
                hashCode = (hashCode * 59) + this.IsReceiver.GetHashCode();
                hashCode = (hashCode * 59) + this.IsSeller.GetHashCode();
                hashCode = (hashCode * 59) + this.LedgerTransactionId.GetHashCode();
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
                if (this.ListingSubtitle != null)
                {
                    hashCode = (hashCode * 59) + this.ListingSubtitle.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.ListingType.GetHashCode();
                if (this.Products != null)
                {
                    hashCode = (hashCode * 59) + this.Products.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.PurchaseActive.GetHashCode();
                if (this.PurchaseContext != null)
                {
                    hashCode = (hashCode * 59) + this.PurchaseContext.GetHashCode();
                }
                if (this.PurchaseCurrentStatus != null)
                {
                    hashCode = (hashCode * 59) + this.PurchaseCurrentStatus.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.PurchaseDate.GetHashCode();
                hashCode = (hashCode * 59) + this.PurchaseDuration.GetHashCode();
                if (this.PurchaseDurationType != null)
                {
                    hashCode = (hashCode * 59) + this.PurchaseDurationType.GetHashCode();
                }
                if (this.PurchaseEndDate != null)
                {
                    hashCode = (hashCode * 59) + this.PurchaseEndDate.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.PurchaseFee.GetHashCode();
                if (this.PurchaseId != null)
                {
                    hashCode = (hashCode * 59) + this.PurchaseId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.PurchaseLatest.GetHashCode();
                hashCode = (hashCode * 59) + this.PurchaseOriginalEndDate.GetHashCode();
                hashCode = (hashCode * 59) + this.PurchasePrice.GetHashCode();
                hashCode = (hashCode * 59) + this.PurchaseQuantity.GetHashCode();
                if (this.PurchaseStartDate != null)
                {
                    hashCode = (hashCode * 59) + this.PurchaseStartDate.GetHashCode();
                }
                if (this.PurchaseToken != null)
                {
                    hashCode = (hashCode * 59) + this.PurchaseToken.GetHashCode();
                }
                if (this.PurchaseType != null)
                {
                    hashCode = (hashCode * 59) + this.PurchaseType.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.PurchaseUnitPrice.GetHashCode();
                hashCode = (hashCode * 59) + this.PurchaseValue.GetHashCode();
                if (this.ReceiverDisplayName != null)
                {
                    hashCode = (hashCode * 59) + this.ReceiverDisplayName.GetHashCode();
                }
                if (this.ReceiverId != null)
                {
                    hashCode = (hashCode * 59) + this.ReceiverId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Recurrable.GetHashCode();
                hashCode = (hashCode * 59) + this.RefundLedgerTransactionId.GetHashCode();
                if (this.RefundReason != null)
                {
                    hashCode = (hashCode * 59) + this.RefundReason.GetHashCode();
                }
                if (this.RefundReasonType != null)
                {
                    hashCode = (hashCode * 59) + this.RefundReasonType.GetHashCode();
                }
                if (this.RefundStatus != null)
                {
                    hashCode = (hashCode * 59) + this.RefundStatus.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.RefundTokens.GetHashCode();
                if (this.RefundType != null)
                {
                    hashCode = (hashCode * 59) + this.RefundType.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Refundable.GetHashCode();
                hashCode = (hashCode * 59) + this.Refunded.GetHashCode();
                if (this.RefundedBy != null)
                {
                    hashCode = (hashCode * 59) + this.RefundedBy.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.RefundedOn.GetHashCode();
                if (this.RefundedStacks != null)
                {
                    hashCode = (hashCode * 59) + this.RefundedStacks.GetHashCode();
                }
                if (this.SellerDisplayName != null)
                {
                    hashCode = (hashCode * 59) + this.SellerDisplayName.GetHashCode();
                }
                if (this.SellerId != null)
                {
                    hashCode = (hashCode * 59) + this.SellerId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.StackDuration.GetHashCode();
                if (this.StackDurationType != null)
                {
                    hashCode = (hashCode * 59) + this.StackDurationType.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.StackPrice.GetHashCode();
                hashCode = (hashCode * 59) + this.StackQuantity.GetHashCode();
                hashCode = (hashCode * 59) + this.StackQuantityConsumed.GetHashCode();
                hashCode = (hashCode * 59) + this.StackQuantityConsumedAtPurchase.GetHashCode();
                hashCode = (hashCode * 59) + this.StackQuantityUnconsumed.GetHashCode();
                hashCode = (hashCode * 59) + this.StackQuantityUnconsumedAtPurchase.GetHashCode();
                hashCode = (hashCode * 59) + this.StackQuantityVoided.GetHashCode();
                hashCode = (hashCode * 59) + this.Stackable.GetHashCode();
                hashCode = (hashCode * 59) + this.Voided.GetHashCode();
                if (this.VoidedBy != null)
                {
                    hashCode = (hashCode * 59) + this.VoidedBy.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.VoidedCompletely.GetHashCode();
                hashCode = (hashCode * 59) + this.VoidedOn.GetHashCode();
                if (this.VoidedStacks != null)
                {
                    hashCode = (hashCode * 59) + this.VoidedStacks.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.WillRecur.GetHashCode();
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
