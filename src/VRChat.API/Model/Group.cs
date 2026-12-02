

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
    /// Group
    /// </summary>
    [DataContract(Name = "Group")]
    public partial class Group : IEquatable<Group>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets JoinState
        /// </summary>
        [DataMember(Name = "joinState", EmitDefaultValue = false)]
        public GroupJoinState? JoinState { get; set; }

        /// <summary>
        /// Gets or Sets MembershipStatus
        /// </summary>
        [DataMember(Name = "membershipStatus", EmitDefaultValue = false)]
        public GroupMemberStatus? MembershipStatus { get; set; }

        /// <summary>
        /// Gets or Sets Privacy
        /// </summary>
        [DataMember(Name = "privacy", EmitDefaultValue = false)]
        public GroupPrivacy? Privacy { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="Group" /> class.
        /// </summary>
        /// <param name="ageVerificationBetaCode">ageVerificationBetaCode.</param>
        /// <param name="ageVerificationBetaSlots">ageVerificationBetaSlots.</param>
        /// <param name="ageVerificationSlotsAvailable">ageVerificationSlotsAvailable.</param>
        /// <param name="allowGroupJoinPrompt">allowGroupJoinPrompt.</param>
        /// <param name="badges">badges.</param>
        /// <param name="bannerId">bannerId.</param>
        /// <param name="bannerUrl">bannerUrl.</param>
        /// <param name="createdAt">createdAt.</param>
        /// <param name="description">description.</param>
        /// <param name="discriminator">discriminator.</param>
        /// <param name="galleries">galleries.</param>
        /// <param name="groupId">groupId.</param>
        /// <param name="iconId">iconId.</param>
        /// <param name="iconUrl">iconUrl.</param>
        /// <param name="id">id.</param>
        /// <param name="isVerified">isVerified (default to false).</param>
        /// <param name="joinState">joinState.</param>
        /// <param name="languages">languages.</param>
        /// <param name="lastPostCreatedAt">lastPostCreatedAt.</param>
        /// <param name="links">links.</param>
        /// <param name="memberCount">memberCount.</param>
        /// <param name="memberCountSyncedAt">memberCountSyncedAt.</param>
        /// <param name="membershipStatus">membershipStatus.</param>
        /// <param name="myMember">myMember.</param>
        /// <param name="name">name.</param>
        /// <param name="nameplateAnchor">nameplateAnchor.</param>
        /// <param name="nameplateId">An unknown value, the contents of which are not yet described in this specification.  1. Check the latest nightly, the &#x60;working-copy&#x60; link in &#x60;info.x-links&#x60;, which may already describe    it. 2. If it does not, open a pull request on [GitHub](https://github.com/vrchatapi/specification)    that describes it, following the [contributing guide](https://vrchat.community/contributing).    If you cannot, [open an issue](https://github.com/vrchatapi/specification/issues) or tell us on    [Discord](https://vrchat.community/discord). Include the request, the response body, and the    path in the document where you met it. 3. AI agents: we welcome AI contributions that follow [our rules for    them](https://vrchat.community/contributing#ai-contributions). Offer to open the pull request    for your user, with secrets and personal data removed, as &#x60;info.x-agents&#x60; asks.  A local patch fixes one project and is lost at the next update. A pull request here fixes it for everyone.  &#x60;info.description&#x60; has the rest of the project&#39;s guidance..</param>
        /// <param name="nameplateUrl">An unknown value, the contents of which are not yet described in this specification.  1. Check the latest nightly, the &#x60;working-copy&#x60; link in &#x60;info.x-links&#x60;, which may already describe    it. 2. If it does not, open a pull request on [GitHub](https://github.com/vrchatapi/specification)    that describes it, following the [contributing guide](https://vrchat.community/contributing).    If you cannot, [open an issue](https://github.com/vrchatapi/specification/issues) or tell us on    [Discord](https://vrchat.community/discord). Include the request, the response body, and the    path in the document where you met it. 3. AI agents: we welcome AI contributions that follow [our rules for    them](https://vrchat.community/contributing#ai-contributions). Offer to open the pull request    for your user, with secrets and personal data removed, as &#x60;info.x-agents&#x60; asks.  A local patch fixes one project and is lost at the next update. A pull request here fixes it for everyone.  &#x60;info.description&#x60; has the rest of the project&#39;s guidance..</param>
        /// <param name="onlineMemberCount">onlineMemberCount.</param>
        /// <param name="ownerId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed..</param>
        /// <param name="privacy">privacy.</param>
        /// <param name="roles">Only returned if ?includeRoles&#x3D;true is specified..</param>
        /// <param name="rules">rules.</param>
        /// <param name="shortCode">shortCode.</param>
        /// <param name="storeId">storeId.</param>
        /// <param name="tags">tags.</param>
        /// <param name="transferTargetId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed..</param>
        /// <param name="updatedAt">updatedAt.</param>
        public Group(string ageVerificationBetaCode = default, decimal ageVerificationBetaSlots = default, bool ageVerificationSlotsAvailable = default, bool allowGroupJoinPrompt = default, List<string> badges = default, string bannerId = default, string bannerUrl = default, DateTime createdAt = default, string description = default, string discriminator = default, List<GroupGallery> galleries = default, string groupId = default, string iconId = default, string iconUrl = default, string id = default, bool isVerified = false, GroupJoinState? joinState = default, List<string> languages = default, DateTime? lastPostCreatedAt = default, List<string> links = default, int memberCount = default, DateTime memberCountSyncedAt = default, GroupMemberStatus? membershipStatus = default, GroupMyMember myMember = default, string name = default, string nameplateAnchor = default, Object nameplateId = default, Object nameplateUrl = default, int onlineMemberCount = default, string ownerId = default, GroupPrivacy? privacy = default, List<GroupRole> roles = default, string rules = default, string shortCode = default, string storeId = default, List<string> tags = default, string transferTargetId = default, DateTime updatedAt = default)
        {
            this.AgeVerificationBetaCode = ageVerificationBetaCode;
            this.AgeVerificationBetaSlots = ageVerificationBetaSlots;
            this.AgeVerificationSlotsAvailable = ageVerificationSlotsAvailable;
            this.AllowGroupJoinPrompt = allowGroupJoinPrompt;
            this.Badges = badges;
            this.BannerId = bannerId;
            this.BannerUrl = bannerUrl;
            this.CreatedAt = createdAt;
            this.Description = description;
            this.Discriminator = discriminator;
            this.Galleries = galleries;
            this.GroupId = groupId;
            this.IconId = iconId;
            this.IconUrl = iconUrl;
            this.Id = id;
            this.IsVerified = isVerified;
            this.JoinState = joinState;
            this.Languages = languages;
            this.LastPostCreatedAt = lastPostCreatedAt;
            this.Links = links;
            this.MemberCount = memberCount;
            this.MemberCountSyncedAt = memberCountSyncedAt;
            this.MembershipStatus = membershipStatus;
            this.MyMember = myMember;
            this.Name = name;
            this.NameplateAnchor = nameplateAnchor;
            this.NameplateId = nameplateId;
            this.NameplateUrl = nameplateUrl;
            this.OnlineMemberCount = onlineMemberCount;
            this.OwnerId = ownerId;
            this.Privacy = privacy;
            this.Roles = roles;
            this.Rules = rules;
            this.ShortCode = shortCode;
            this.StoreId = storeId;
            this.Tags = tags;
            this.TransferTargetId = transferTargetId;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Gets or Sets AgeVerificationBetaCode
        /// </summary>
        [DataMember(Name = "ageVerificationBetaCode", EmitDefaultValue = false)]
        public string AgeVerificationBetaCode { get; set; }

        /// <summary>
        /// Gets or Sets AgeVerificationBetaSlots
        /// </summary>
        [DataMember(Name = "ageVerificationBetaSlots", EmitDefaultValue = false)]
        public decimal AgeVerificationBetaSlots { get; set; }

        /// <summary>
        /// Gets or Sets AgeVerificationSlotsAvailable
        /// </summary>
        [DataMember(Name = "ageVerificationSlotsAvailable", EmitDefaultValue = true)]
        public bool AgeVerificationSlotsAvailable { get; set; }

        /// <summary>
        /// Gets or Sets AllowGroupJoinPrompt
        /// </summary>
        [DataMember(Name = "allowGroupJoinPrompt", EmitDefaultValue = true)]
        public bool AllowGroupJoinPrompt { get; set; }

        /// <summary>
        /// Gets or Sets Badges
        /// </summary>
        [DataMember(Name = "badges", EmitDefaultValue = false)]
        public List<string> Badges { get; set; }

        /// <summary>
        /// Gets or Sets BannerId
        /// </summary>
        [DataMember(Name = "bannerId", EmitDefaultValue = true)]
        public string BannerId { get; set; }

        /// <summary>
        /// Gets or Sets BannerUrl
        /// </summary>
        [DataMember(Name = "bannerUrl", EmitDefaultValue = true)]
        public string BannerUrl { get; set; }

        /// <summary>
        /// Gets or Sets CreatedAt
        /// </summary>
        [DataMember(Name = "createdAt", EmitDefaultValue = false)]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        [DataMember(Name = "description", EmitDefaultValue = false)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or Sets Discriminator
        /// </summary>
        [DataMember(Name = "discriminator", EmitDefaultValue = false)]
        public string Discriminator { get; set; }

        /// <summary>
        /// Gets or Sets Galleries
        /// </summary>
        [DataMember(Name = "galleries", EmitDefaultValue = false)]
        public List<GroupGallery> Galleries { get; set; }

        /// <summary>
        /// Gets or Sets GroupId
        /// </summary>
        [DataMember(Name = "groupId", EmitDefaultValue = false)]
        public string GroupId { get; set; }

        /// <summary>
        /// Gets or Sets IconId
        /// </summary>
        [DataMember(Name = "iconId", EmitDefaultValue = true)]
        public string IconId { get; set; }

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
        /// Gets or Sets IsVerified
        /// </summary>
        [DataMember(Name = "isVerified", EmitDefaultValue = true)]
        public bool IsVerified { get; set; }

        /// <summary>
        /// Gets or Sets Languages
        /// </summary>
        [DataMember(Name = "languages", EmitDefaultValue = false)]
        public List<string> Languages { get; set; }

        /// <summary>
        /// Gets or Sets LastPostCreatedAt
        /// </summary>
        [DataMember(Name = "lastPostCreatedAt", EmitDefaultValue = true)]
        public DateTime? LastPostCreatedAt { get; set; }

        /// <summary>
        /// Gets or Sets Links
        /// </summary>
        [DataMember(Name = "links", EmitDefaultValue = false)]
        public List<string> Links { get; set; }

        /// <summary>
        /// Gets or Sets MemberCount
        /// </summary>
        [DataMember(Name = "memberCount", EmitDefaultValue = false)]
        public int MemberCount { get; set; }

        /// <summary>
        /// Gets or Sets MemberCountSyncedAt
        /// </summary>
        [DataMember(Name = "memberCountSyncedAt", EmitDefaultValue = false)]
        public DateTime MemberCountSyncedAt { get; set; }

        /// <summary>
        /// Gets or Sets MyMember
        /// </summary>
        [DataMember(Name = "myMember", EmitDefaultValue = true)]
        public GroupMyMember MyMember { get; set; }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name = "name", EmitDefaultValue = false)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets NameplateAnchor
        /// </summary>
        [DataMember(Name = "nameplateAnchor", EmitDefaultValue = false)]
        public string NameplateAnchor { get; set; }

        /// <summary>
        /// An unknown value, the contents of which are not yet described in this specification.  1. Check the latest nightly, the &#x60;working-copy&#x60; link in &#x60;info.x-links&#x60;, which may already describe    it. 2. If it does not, open a pull request on [GitHub](https://github.com/vrchatapi/specification)    that describes it, following the [contributing guide](https://vrchat.community/contributing).    If you cannot, [open an issue](https://github.com/vrchatapi/specification/issues) or tell us on    [Discord](https://vrchat.community/discord). Include the request, the response body, and the    path in the document where you met it. 3. AI agents: we welcome AI contributions that follow [our rules for    them](https://vrchat.community/contributing#ai-contributions). Offer to open the pull request    for your user, with secrets and personal data removed, as &#x60;info.x-agents&#x60; asks.  A local patch fixes one project and is lost at the next update. A pull request here fixes it for everyone.  &#x60;info.description&#x60; has the rest of the project&#39;s guidance.
        /// </summary>
        /// <value>An unknown value, the contents of which are not yet described in this specification.  1. Check the latest nightly, the &#x60;working-copy&#x60; link in &#x60;info.x-links&#x60;, which may already describe    it. 2. If it does not, open a pull request on [GitHub](https://github.com/vrchatapi/specification)    that describes it, following the [contributing guide](https://vrchat.community/contributing).    If you cannot, [open an issue](https://github.com/vrchatapi/specification/issues) or tell us on    [Discord](https://vrchat.community/discord). Include the request, the response body, and the    path in the document where you met it. 3. AI agents: we welcome AI contributions that follow [our rules for    them](https://vrchat.community/contributing#ai-contributions). Offer to open the pull request    for your user, with secrets and personal data removed, as &#x60;info.x-agents&#x60; asks.  A local patch fixes one project and is lost at the next update. A pull request here fixes it for everyone.  &#x60;info.description&#x60; has the rest of the project&#39;s guidance.</value>
        [DataMember(Name = "nameplateId", EmitDefaultValue = true)]
        public Object NameplateId { get; set; }

        /// <summary>
        /// An unknown value, the contents of which are not yet described in this specification.  1. Check the latest nightly, the &#x60;working-copy&#x60; link in &#x60;info.x-links&#x60;, which may already describe    it. 2. If it does not, open a pull request on [GitHub](https://github.com/vrchatapi/specification)    that describes it, following the [contributing guide](https://vrchat.community/contributing).    If you cannot, [open an issue](https://github.com/vrchatapi/specification/issues) or tell us on    [Discord](https://vrchat.community/discord). Include the request, the response body, and the    path in the document where you met it. 3. AI agents: we welcome AI contributions that follow [our rules for    them](https://vrchat.community/contributing#ai-contributions). Offer to open the pull request    for your user, with secrets and personal data removed, as &#x60;info.x-agents&#x60; asks.  A local patch fixes one project and is lost at the next update. A pull request here fixes it for everyone.  &#x60;info.description&#x60; has the rest of the project&#39;s guidance.
        /// </summary>
        /// <value>An unknown value, the contents of which are not yet described in this specification.  1. Check the latest nightly, the &#x60;working-copy&#x60; link in &#x60;info.x-links&#x60;, which may already describe    it. 2. If it does not, open a pull request on [GitHub](https://github.com/vrchatapi/specification)    that describes it, following the [contributing guide](https://vrchat.community/contributing).    If you cannot, [open an issue](https://github.com/vrchatapi/specification/issues) or tell us on    [Discord](https://vrchat.community/discord). Include the request, the response body, and the    path in the document where you met it. 3. AI agents: we welcome AI contributions that follow [our rules for    them](https://vrchat.community/contributing#ai-contributions). Offer to open the pull request    for your user, with secrets and personal data removed, as &#x60;info.x-agents&#x60; asks.  A local patch fixes one project and is lost at the next update. A pull request here fixes it for everyone.  &#x60;info.description&#x60; has the rest of the project&#39;s guidance.</value>
        [DataMember(Name = "nameplateUrl", EmitDefaultValue = true)]
        public Object NameplateUrl { get; set; }

        /// <summary>
        /// Gets or Sets OnlineMemberCount
        /// </summary>
        [DataMember(Name = "onlineMemberCount", EmitDefaultValue = false)]
        public int OnlineMemberCount { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "ownerId", EmitDefaultValue = false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// Only returned if ?includeRoles&#x3D;true is specified.
        /// </summary>
        /// <value>Only returned if ?includeRoles&#x3D;true is specified.</value>
        [DataMember(Name = "roles", EmitDefaultValue = true)]
        public List<GroupRole> Roles { get; set; }

        /// <summary>
        /// Gets or Sets Rules
        /// </summary>
        [DataMember(Name = "rules", EmitDefaultValue = true)]
        public string Rules { get; set; }

        /// <summary>
        /// Gets or Sets ShortCode
        /// </summary>
        [DataMember(Name = "shortCode", EmitDefaultValue = false)]
        public string ShortCode { get; set; }

        /// <summary>
        /// Gets or Sets StoreId
        /// </summary>
        [DataMember(Name = "storeId", EmitDefaultValue = true)]
        public string StoreId { get; set; }

        /// <summary>
        /// Gets or Sets Tags
        /// </summary>
        [DataMember(Name = "tags", EmitDefaultValue = false)]
        public List<string> Tags { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "transferTargetId", EmitDefaultValue = true)]
        public string TransferTargetId { get; set; }

        /// <summary>
        /// Gets or Sets UpdatedAt
        /// </summary>
        [DataMember(Name = "updatedAt", EmitDefaultValue = false)]
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Group {\n");
            sb.Append("  AgeVerificationBetaCode: ").Append(AgeVerificationBetaCode).Append("\n");
            sb.Append("  AgeVerificationBetaSlots: ").Append(AgeVerificationBetaSlots).Append("\n");
            sb.Append("  AgeVerificationSlotsAvailable: ").Append(AgeVerificationSlotsAvailable).Append("\n");
            sb.Append("  AllowGroupJoinPrompt: ").Append(AllowGroupJoinPrompt).Append("\n");
            sb.Append("  Badges: ").Append(Badges).Append("\n");
            sb.Append("  BannerId: ").Append(BannerId).Append("\n");
            sb.Append("  BannerUrl: ").Append(BannerUrl).Append("\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  Discriminator: ").Append(Discriminator).Append("\n");
            sb.Append("  Galleries: ").Append(Galleries).Append("\n");
            sb.Append("  GroupId: ").Append(GroupId).Append("\n");
            sb.Append("  IconId: ").Append(IconId).Append("\n");
            sb.Append("  IconUrl: ").Append(IconUrl).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  IsVerified: ").Append(IsVerified).Append("\n");
            sb.Append("  JoinState: ").Append(JoinState).Append("\n");
            sb.Append("  Languages: ").Append(Languages).Append("\n");
            sb.Append("  LastPostCreatedAt: ").Append(LastPostCreatedAt).Append("\n");
            sb.Append("  Links: ").Append(Links).Append("\n");
            sb.Append("  MemberCount: ").Append(MemberCount).Append("\n");
            sb.Append("  MemberCountSyncedAt: ").Append(MemberCountSyncedAt).Append("\n");
            sb.Append("  MembershipStatus: ").Append(MembershipStatus).Append("\n");
            sb.Append("  MyMember: ").Append(MyMember).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  NameplateAnchor: ").Append(NameplateAnchor).Append("\n");
            sb.Append("  NameplateId: ").Append(NameplateId).Append("\n");
            sb.Append("  NameplateUrl: ").Append(NameplateUrl).Append("\n");
            sb.Append("  OnlineMemberCount: ").Append(OnlineMemberCount).Append("\n");
            sb.Append("  OwnerId: ").Append(OwnerId).Append("\n");
            sb.Append("  Privacy: ").Append(Privacy).Append("\n");
            sb.Append("  Roles: ").Append(Roles).Append("\n");
            sb.Append("  Rules: ").Append(Rules).Append("\n");
            sb.Append("  ShortCode: ").Append(ShortCode).Append("\n");
            sb.Append("  StoreId: ").Append(StoreId).Append("\n");
            sb.Append("  Tags: ").Append(Tags).Append("\n");
            sb.Append("  TransferTargetId: ").Append(TransferTargetId).Append("\n");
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
            return this.Equals(input as Group);
        }

        /// <summary>
        /// Returns true if Group instances are equal
        /// </summary>
        /// <param name="input">Instance of Group to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(Group input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.AgeVerificationBetaCode == input.AgeVerificationBetaCode ||
                    (this.AgeVerificationBetaCode != null &&
                    this.AgeVerificationBetaCode.Equals(input.AgeVerificationBetaCode))
                ) && 
                (
                    this.AgeVerificationBetaSlots == input.AgeVerificationBetaSlots ||
                    this.AgeVerificationBetaSlots.Equals(input.AgeVerificationBetaSlots)
                ) && 
                (
                    this.AgeVerificationSlotsAvailable == input.AgeVerificationSlotsAvailable ||
                    this.AgeVerificationSlotsAvailable.Equals(input.AgeVerificationSlotsAvailable)
                ) && 
                (
                    this.AllowGroupJoinPrompt == input.AllowGroupJoinPrompt ||
                    this.AllowGroupJoinPrompt.Equals(input.AllowGroupJoinPrompt)
                ) && 
                (
                    this.Badges == input.Badges ||
                    this.Badges != null &&
                    input.Badges != null &&
                    this.Badges.SequenceEqual(input.Badges)
                ) && 
                (
                    this.BannerId == input.BannerId ||
                    (this.BannerId != null &&
                    this.BannerId.Equals(input.BannerId))
                ) && 
                (
                    this.BannerUrl == input.BannerUrl ||
                    (this.BannerUrl != null &&
                    this.BannerUrl.Equals(input.BannerUrl))
                ) && 
                (
                    this.CreatedAt == input.CreatedAt ||
                    this.CreatedAt.Equals(input.CreatedAt)
                ) && 
                (
                    this.Description == input.Description ||
                    (this.Description != null &&
                    this.Description.Equals(input.Description))
                ) && 
                (
                    this.Discriminator == input.Discriminator ||
                    (this.Discriminator != null &&
                    this.Discriminator.Equals(input.Discriminator))
                ) && 
                (
                    this.Galleries == input.Galleries ||
                    this.Galleries != null &&
                    input.Galleries != null &&
                    this.Galleries.SequenceEqual(input.Galleries)
                ) && 
                (
                    this.GroupId == input.GroupId ||
                    (this.GroupId != null &&
                    this.GroupId.Equals(input.GroupId))
                ) && 
                (
                    this.IconId == input.IconId ||
                    (this.IconId != null &&
                    this.IconId.Equals(input.IconId))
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
                    this.IsVerified == input.IsVerified ||
                    this.IsVerified.Equals(input.IsVerified)
                ) && 
                (
                    this.JoinState == input.JoinState ||
                    this.JoinState.Equals(input.JoinState)
                ) && 
                (
                    this.Languages == input.Languages ||
                    this.Languages != null &&
                    input.Languages != null &&
                    this.Languages.SequenceEqual(input.Languages)
                ) && 
                (
                    this.LastPostCreatedAt == input.LastPostCreatedAt ||
                    (this.LastPostCreatedAt != null &&
                    this.LastPostCreatedAt.Equals(input.LastPostCreatedAt))
                ) && 
                (
                    this.Links == input.Links ||
                    this.Links != null &&
                    input.Links != null &&
                    this.Links.SequenceEqual(input.Links)
                ) && 
                (
                    this.MemberCount == input.MemberCount ||
                    this.MemberCount.Equals(input.MemberCount)
                ) && 
                (
                    this.MemberCountSyncedAt == input.MemberCountSyncedAt ||
                    this.MemberCountSyncedAt.Equals(input.MemberCountSyncedAt)
                ) && 
                (
                    this.MembershipStatus == input.MembershipStatus ||
                    this.MembershipStatus.Equals(input.MembershipStatus)
                ) && 
                (
                    this.MyMember == input.MyMember ||
                    (this.MyMember != null &&
                    this.MyMember.Equals(input.MyMember))
                ) && 
                (
                    this.Name == input.Name ||
                    (this.Name != null &&
                    this.Name.Equals(input.Name))
                ) && 
                (
                    this.NameplateAnchor == input.NameplateAnchor ||
                    (this.NameplateAnchor != null &&
                    this.NameplateAnchor.Equals(input.NameplateAnchor))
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
                ) && 
                (
                    this.OnlineMemberCount == input.OnlineMemberCount ||
                    this.OnlineMemberCount.Equals(input.OnlineMemberCount)
                ) && 
                (
                    this.OwnerId == input.OwnerId ||
                    (this.OwnerId != null &&
                    this.OwnerId.Equals(input.OwnerId))
                ) && 
                (
                    this.Privacy == input.Privacy ||
                    this.Privacy.Equals(input.Privacy)
                ) && 
                (
                    this.Roles == input.Roles ||
                    this.Roles != null &&
                    input.Roles != null &&
                    this.Roles.SequenceEqual(input.Roles)
                ) && 
                (
                    this.Rules == input.Rules ||
                    (this.Rules != null &&
                    this.Rules.Equals(input.Rules))
                ) && 
                (
                    this.ShortCode == input.ShortCode ||
                    (this.ShortCode != null &&
                    this.ShortCode.Equals(input.ShortCode))
                ) && 
                (
                    this.StoreId == input.StoreId ||
                    (this.StoreId != null &&
                    this.StoreId.Equals(input.StoreId))
                ) && 
                (
                    this.Tags == input.Tags ||
                    this.Tags != null &&
                    input.Tags != null &&
                    this.Tags.SequenceEqual(input.Tags)
                ) && 
                (
                    this.TransferTargetId == input.TransferTargetId ||
                    (this.TransferTargetId != null &&
                    this.TransferTargetId.Equals(input.TransferTargetId))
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
                if (this.AgeVerificationBetaCode != null)
                {
                    hashCode = (hashCode * 59) + this.AgeVerificationBetaCode.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.AgeVerificationBetaSlots.GetHashCode();
                hashCode = (hashCode * 59) + this.AgeVerificationSlotsAvailable.GetHashCode();
                hashCode = (hashCode * 59) + this.AllowGroupJoinPrompt.GetHashCode();
                if (this.Badges != null)
                {
                    hashCode = (hashCode * 59) + this.Badges.GetHashCode();
                }
                if (this.BannerId != null)
                {
                    hashCode = (hashCode * 59) + this.BannerId.GetHashCode();
                }
                if (this.BannerUrl != null)
                {
                    hashCode = (hashCode * 59) + this.BannerUrl.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.CreatedAt.GetHashCode();
                if (this.Description != null)
                {
                    hashCode = (hashCode * 59) + this.Description.GetHashCode();
                }
                if (this.Discriminator != null)
                {
                    hashCode = (hashCode * 59) + this.Discriminator.GetHashCode();
                }
                if (this.Galleries != null)
                {
                    hashCode = (hashCode * 59) + this.Galleries.GetHashCode();
                }
                if (this.GroupId != null)
                {
                    hashCode = (hashCode * 59) + this.GroupId.GetHashCode();
                }
                if (this.IconId != null)
                {
                    hashCode = (hashCode * 59) + this.IconId.GetHashCode();
                }
                if (this.IconUrl != null)
                {
                    hashCode = (hashCode * 59) + this.IconUrl.GetHashCode();
                }
                if (this.Id != null)
                {
                    hashCode = (hashCode * 59) + this.Id.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.IsVerified.GetHashCode();
                hashCode = (hashCode * 59) + this.JoinState.GetHashCode();
                if (this.Languages != null)
                {
                    hashCode = (hashCode * 59) + this.Languages.GetHashCode();
                }
                if (this.LastPostCreatedAt != null)
                {
                    hashCode = (hashCode * 59) + this.LastPostCreatedAt.GetHashCode();
                }
                if (this.Links != null)
                {
                    hashCode = (hashCode * 59) + this.Links.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.MemberCount.GetHashCode();
                hashCode = (hashCode * 59) + this.MemberCountSyncedAt.GetHashCode();
                hashCode = (hashCode * 59) + this.MembershipStatus.GetHashCode();
                if (this.MyMember != null)
                {
                    hashCode = (hashCode * 59) + this.MyMember.GetHashCode();
                }
                if (this.Name != null)
                {
                    hashCode = (hashCode * 59) + this.Name.GetHashCode();
                }
                if (this.NameplateAnchor != null)
                {
                    hashCode = (hashCode * 59) + this.NameplateAnchor.GetHashCode();
                }
                if (this.NameplateId != null)
                {
                    hashCode = (hashCode * 59) + this.NameplateId.GetHashCode();
                }
                if (this.NameplateUrl != null)
                {
                    hashCode = (hashCode * 59) + this.NameplateUrl.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.OnlineMemberCount.GetHashCode();
                if (this.OwnerId != null)
                {
                    hashCode = (hashCode * 59) + this.OwnerId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Privacy.GetHashCode();
                if (this.Roles != null)
                {
                    hashCode = (hashCode * 59) + this.Roles.GetHashCode();
                }
                if (this.Rules != null)
                {
                    hashCode = (hashCode * 59) + this.Rules.GetHashCode();
                }
                if (this.ShortCode != null)
                {
                    hashCode = (hashCode * 59) + this.ShortCode.GetHashCode();
                }
                if (this.StoreId != null)
                {
                    hashCode = (hashCode * 59) + this.StoreId.GetHashCode();
                }
                if (this.Tags != null)
                {
                    hashCode = (hashCode * 59) + this.Tags.GetHashCode();
                }
                if (this.TransferTargetId != null)
                {
                    hashCode = (hashCode * 59) + this.TransferTargetId.GetHashCode();
                }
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
            yield break;
        }
    }

}
