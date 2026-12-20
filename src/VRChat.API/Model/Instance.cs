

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
    /// * &#x60;hidden&#x60; field is only present if InstanceType is &#x60;hidden&#x60; aka \&quot;Friends+\&quot;, and is instance creator. * &#x60;friends&#x60; field is only present if InstanceType is &#x60;friends&#x60; aka \&quot;Friends\&quot;, and is instance creator. * &#x60;private&#x60; field is only present if InstanceType is &#x60;private&#x60; aka \&quot;Invite\&quot; or \&quot;Invite+\&quot;, and is instance creator.
    /// </summary>
    [DataContract(Name = "Instance")]
    public partial class Instance : IEquatable<Instance>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets GroupAccessType
        /// </summary>
        [DataMember(Name = "groupAccessType", EmitDefaultValue = false)]
        public GroupAccessType? GroupAccessType { get; set; }

        /// <summary>
        /// Gets or Sets PhotonRegion
        /// </summary>
        [DataMember(Name = "photonRegion", IsRequired = true, EmitDefaultValue = true)]
        public Region PhotonRegion { get; set; }

        /// <summary>
        /// Gets or Sets Region
        /// </summary>
        [DataMember(Name = "region", IsRequired = true, EmitDefaultValue = true)]
        public InstanceRegion Region { get; set; }

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        public InstanceType Type { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="Instance" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Instance() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Instance" /> class.
        /// </summary>
        /// <param name="accessType">&#x60;type&#x60;, &#x60;groupAccessType&#x60; and &#x60;canRequestInvite&#x60; folded into one value.  | &#x60;type&#x60; | &#x60;groupAccessType&#x60; | &#x60;canRequestInvite&#x60; | &#x60;accessType&#x60; | | - -- | - -- | - -- | - -- | | &#x60;public&#x60; | | | &#x60;public&#x60; | | &#x60;friends&#x60; | | | &#x60;friends&#x60; | | &#x60;hidden&#x60; | | | &#x60;friendsPlus&#x60; | | &#x60;private&#x60; | | &#x60;false&#x60; | &#x60;invite&#x60; | | &#x60;private&#x60; | | &#x60;true&#x60; | &#x60;invitePlus&#x60; | | &#x60;group&#x60; | &#x60;public&#x60; | | &#x60;groupPublic&#x60; | | &#x60;group&#x60; | &#x60;plus&#x60; | | &#x60;groupPlus&#x60; | | &#x60;group&#x60; | &#x60;members&#x60; | | &#x60;group&#x60; | (required).</param>
        /// <param name="active">active (default to true).</param>
        /// <param name="ageGate">ageGate.</param>
        /// <param name="calendarEntryId">calendarEntryId.</param>
        /// <param name="canRequestInvite">canRequestInvite (default to true).</param>
        /// <param name="capacity">capacity.</param>
        /// <param name="categoryId">categoryId.</param>
        /// <param name="clientNumber">Always returns \&quot;unknown\&quot;. (required).</param>
        /// <param name="closedAt">closedAt.</param>
        /// <param name="contentSettings">contentSettings.</param>
        /// <param name="creationLanguages">The &#x60;languages&#x60; the instance was created with..</param>
        /// <param name="creatorId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed..</param>
        /// <param name="description">description.</param>
        /// <param name="disabledPropAbilities">disabledPropAbilities.</param>
        /// <param name="displayName">displayName.</param>
        /// <param name="displayVibeId">displayVibeId.</param>
        /// <param name="dominantLanguage">Empty while the instance has no users..</param>
        /// <param name="friendIcons">The &#x60;iconUrl&#x60; of each entry in &#x60;friendOccupants&#x60;, in the same order..</param>
        /// <param name="friendOccupants">friendOccupants.</param>
        /// <param name="friends">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed..</param>
        /// <param name="full">full (required) (default to false).</param>
        /// <param name="gameServerVersion">gameServerVersion.</param>
        /// <param name="groupAccessType">groupAccessType.</param>
        /// <param name="hardClose">hardClose.</param>
        /// <param name="hasCapacityForYou">hasCapacityForYou.</param>
        /// <param name="hidden">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed..</param>
        /// <param name="hypeTrain">hypeTrain.</param>
        /// <param name="id">InstanceID can be \&quot;offline\&quot; on User profiles if you are not friends with that user and \&quot;private\&quot; if you are friends and user is in private instance. (required).</param>
        /// <param name="instanceId">InstanceID can be \&quot;offline\&quot; on User profiles if you are not friends with that user and \&quot;private\&quot; if you are friends and user is in private instance. (required).</param>
        /// <param name="instancePersistenceEnabled">instancePersistenceEnabled.</param>
        /// <param name="languageRatio">languageRatio.</param>
        /// <param name="languages">The keys of languageRatio, ordered by their share of the instance..</param>
        /// <param name="languagesIso639">languagesIso639.</param>
        /// <param name="location">Represents a unique location, consisting of a world identifier and an instance identifier, or \&quot;offline\&quot; if the user is not on your friends list. (required).</param>
        /// <param name="minimumAvatarPerformance">minimumAvatarPerformance.</param>
        /// <param name="nUsers">nUsers (required).</param>
        /// <param name="name">name (required).</param>
        /// <param name="nonce">nonce.</param>
        /// <param name="ownerId">A groupId if the instance type is \&quot;group\&quot;, null if instance type is public, or a userId otherwise.</param>
        /// <param name="permanent">permanent (required) (default to false).</param>
        /// <param name="photonRegion">photonRegion (required).</param>
        /// <param name="platforms">platforms (required).</param>
        /// <param name="playerPersistenceEnabled">playerPersistenceEnabled.</param>
        /// <param name="varPrivate">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed..</param>
        /// <param name="queueEnabled">queueEnabled (required).</param>
        /// <param name="queueSize">queueSize (required).</param>
        /// <param name="recommendedCapacity">recommendedCapacity (required).</param>
        /// <param name="region">region (required).</param>
        /// <param name="roleRestricted">roleRestricted.</param>
        /// <param name="secureName">secureName (required).</param>
        /// <param name="shortName">shortName.</param>
        /// <param name="strict">strict (required).</param>
        /// <param name="tags">The tags array on Instances usually contain the language tags of the people in the instance.  (required).</param>
        /// <param name="type">type (required).</param>
        /// <param name="userCount">userCount (required).</param>
        /// <param name="userIcons">userIcons.</param>
        /// <param name="users">The users field is present on instances created by the requesting user..</param>
        /// <param name="vibeIds">vibeIds.</param>
        /// <param name="world">world (required).</param>
        /// <param name="worldId">WorldID be \&quot;offline\&quot; on User profiles if you are not friends with that user. (required).</param>
        public Instance(string accessType = default, bool active = true, bool? ageGate = default, string calendarEntryId = default, bool canRequestInvite = true, int capacity = default, string categoryId = default, string clientNumber = default, DateTime? closedAt = default, InstanceContentSettings contentSettings = default, List<string> creationLanguages = default, string creatorId = default, string description = default, List<string> disabledPropAbilities = default, string displayName = default, string displayVibeId = default, string dominantLanguage = default, List<string> friendIcons = default, List<InstanceFriendOccupant> friendOccupants = default, string friends = default, bool full = false, int? gameServerVersion = default, GroupAccessType? groupAccessType = default, bool? hardClose = default, bool hasCapacityForYou = default, string hidden = default, InstanceHypeTrain hypeTrain = default, string id = default, string instanceId = default, bool? instancePersistenceEnabled = default, Dictionary<string, Object> languageRatio = default, List<string> languages = default, List<string> languagesIso639 = default, string location = default, string minimumAvatarPerformance = default, int nUsers = default, string name = default, string nonce = default, string ownerId = default, bool permanent = false, Region photonRegion = default, InstancePlatforms platforms = default, bool? playerPersistenceEnabled = default, string varPrivate = default, bool queueEnabled = default, int queueSize = default, int recommendedCapacity = default, InstanceRegion region = default, bool roleRestricted = default, string secureName = default, string shortName = default, bool strict = default, List<string> tags = default, InstanceType type = default, int userCount = default, List<string> userIcons = default, List<LimitedUserInstance> users = default, List<string> vibeIds = default, World world = default, string worldId = default)
        {
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.AccessType = accessType;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ClientNumber = clientNumber;
            this.Full = full;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Id = id;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.InstanceId = instanceId;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Location = location;
            this.NUsers = nUsers;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Name = name;
            this.Permanent = permanent;
            this.PhotonRegion = photonRegion;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Platforms = platforms;
            this.QueueEnabled = queueEnabled;
            this.QueueSize = queueSize;
            this.RecommendedCapacity = recommendedCapacity;
            this.Region = region;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.SecureName = secureName;
            this.Strict = strict;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Tags = tags;
            this.Type = type;
            this.UserCount = userCount;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.World = world;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.WorldId = worldId;
            this.Active = active;
            this.AgeGate = ageGate;
            this.CalendarEntryId = calendarEntryId;
            this.CanRequestInvite = canRequestInvite;
            this.Capacity = capacity;
            this.CategoryId = categoryId;
            this.ClosedAt = closedAt;
            this.ContentSettings = contentSettings;
            this.CreationLanguages = creationLanguages;
            this.CreatorId = creatorId;
            this.Description = description;
            this.DisabledPropAbilities = disabledPropAbilities;
            this.DisplayName = displayName;
            this.DisplayVibeId = displayVibeId;
            this.DominantLanguage = dominantLanguage;
            this.FriendIcons = friendIcons;
            this.FriendOccupants = friendOccupants;
            this.Friends = friends;
            this.GameServerVersion = gameServerVersion;
            this.GroupAccessType = groupAccessType;
            this.HardClose = hardClose;
            this.HasCapacityForYou = hasCapacityForYou;
            this.Hidden = hidden;
            this.HypeTrain = hypeTrain;
            this.InstancePersistenceEnabled = instancePersistenceEnabled;
            this.LanguageRatio = languageRatio;
            this.Languages = languages;
            this.LanguagesIso639 = languagesIso639;
            this.MinimumAvatarPerformance = minimumAvatarPerformance;
            this.Nonce = nonce;
            this.OwnerId = ownerId;
            this.PlayerPersistenceEnabled = playerPersistenceEnabled;
            this.Private = varPrivate;
            this.RoleRestricted = roleRestricted;
            this.ShortName = shortName;
            this.UserIcons = userIcons;
            this.Users = users;
            this.VibeIds = vibeIds;
        }

        /// <summary>
        /// &#x60;type&#x60;, &#x60;groupAccessType&#x60; and &#x60;canRequestInvite&#x60; folded into one value.  | &#x60;type&#x60; | &#x60;groupAccessType&#x60; | &#x60;canRequestInvite&#x60; | &#x60;accessType&#x60; | | - -- | - -- | - -- | - -- | | &#x60;public&#x60; | | | &#x60;public&#x60; | | &#x60;friends&#x60; | | | &#x60;friends&#x60; | | &#x60;hidden&#x60; | | | &#x60;friendsPlus&#x60; | | &#x60;private&#x60; | | &#x60;false&#x60; | &#x60;invite&#x60; | | &#x60;private&#x60; | | &#x60;true&#x60; | &#x60;invitePlus&#x60; | | &#x60;group&#x60; | &#x60;public&#x60; | | &#x60;groupPublic&#x60; | | &#x60;group&#x60; | &#x60;plus&#x60; | | &#x60;groupPlus&#x60; | | &#x60;group&#x60; | &#x60;members&#x60; | | &#x60;group&#x60; |
        /// </summary>
        /// <value>&#x60;type&#x60;, &#x60;groupAccessType&#x60; and &#x60;canRequestInvite&#x60; folded into one value.  | &#x60;type&#x60; | &#x60;groupAccessType&#x60; | &#x60;canRequestInvite&#x60; | &#x60;accessType&#x60; | | - -- | - -- | - -- | - -- | | &#x60;public&#x60; | | | &#x60;public&#x60; | | &#x60;friends&#x60; | | | &#x60;friends&#x60; | | &#x60;hidden&#x60; | | | &#x60;friendsPlus&#x60; | | &#x60;private&#x60; | | &#x60;false&#x60; | &#x60;invite&#x60; | | &#x60;private&#x60; | | &#x60;true&#x60; | &#x60;invitePlus&#x60; | | &#x60;group&#x60; | &#x60;public&#x60; | | &#x60;groupPublic&#x60; | | &#x60;group&#x60; | &#x60;plus&#x60; | | &#x60;groupPlus&#x60; | | &#x60;group&#x60; | &#x60;members&#x60; | | &#x60;group&#x60; |</value>
        [DataMember(Name = "accessType", IsRequired = true, EmitDefaultValue = true)]
        public string AccessType { get; set; }

        /// <summary>
        /// Gets or Sets Active
        /// </summary>
        [DataMember(Name = "active", EmitDefaultValue = true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or Sets AgeGate
        /// </summary>
        [DataMember(Name = "ageGate", EmitDefaultValue = true)]
        public bool? AgeGate { get; set; }

        /// <summary>
        /// Gets or Sets CalendarEntryId
        /// </summary>
        [DataMember(Name = "calendarEntryId", EmitDefaultValue = true)]
        public string CalendarEntryId { get; set; }

        /// <summary>
        /// Gets or Sets CanRequestInvite
        /// </summary>
        [DataMember(Name = "canRequestInvite", EmitDefaultValue = true)]
        public bool CanRequestInvite { get; set; }

        /// <summary>
        /// Gets or Sets Capacity
        /// </summary>
        [DataMember(Name = "capacity", EmitDefaultValue = false)]
        public int Capacity { get; set; }

        /// <summary>
        /// Gets or Sets CategoryId
        /// </summary>
        [DataMember(Name = "categoryId", EmitDefaultValue = true)]
        public string CategoryId { get; set; }

        /// <summary>
        /// Always returns \&quot;unknown\&quot;.
        /// </summary>
        /// <value>Always returns \&quot;unknown\&quot;.</value>
        [DataMember(Name = "clientNumber", IsRequired = true, EmitDefaultValue = true)]
        [Obsolete]
        public string ClientNumber { get; set; }

        /// <summary>
        /// Gets or Sets ClosedAt
        /// </summary>
        [DataMember(Name = "closedAt", EmitDefaultValue = true)]
        public DateTime? ClosedAt { get; set; }

        /// <summary>
        /// Gets or Sets ContentSettings
        /// </summary>
        [DataMember(Name = "contentSettings", EmitDefaultValue = false)]
        public InstanceContentSettings ContentSettings { get; set; }

        /// <summary>
        /// The &#x60;languages&#x60; the instance was created with.
        /// </summary>
        /// <value>The &#x60;languages&#x60; the instance was created with.</value>
        [DataMember(Name = "creationLanguages", EmitDefaultValue = false)]
        public List<string> CreationLanguages { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "creatorId", EmitDefaultValue = true)]
        public string CreatorId { get; set; }

        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        [DataMember(Name = "description", EmitDefaultValue = true)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or Sets DisabledPropAbilities
        /// </summary>
        [DataMember(Name = "disabledPropAbilities", EmitDefaultValue = false)]
        public List<string> DisabledPropAbilities { get; set; }

        /// <summary>
        /// Gets or Sets DisplayName
        /// </summary>
        [DataMember(Name = "displayName", EmitDefaultValue = true)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or Sets DisplayVibeId
        /// </summary>
        [DataMember(Name = "displayVibeId", EmitDefaultValue = true)]
        public string DisplayVibeId { get; set; }

        /// <summary>
        /// Empty while the instance has no users.
        /// </summary>
        /// <value>Empty while the instance has no users.</value>
        [DataMember(Name = "dominantLanguage", EmitDefaultValue = true)]
        public string DominantLanguage { get; set; }

        /// <summary>
        /// The &#x60;iconUrl&#x60; of each entry in &#x60;friendOccupants&#x60;, in the same order.
        /// </summary>
        /// <value>The &#x60;iconUrl&#x60; of each entry in &#x60;friendOccupants&#x60;, in the same order.</value>
        [DataMember(Name = "friendIcons", EmitDefaultValue = false)]
        public List<string> FriendIcons { get; set; }

        /// <summary>
        /// Gets or Sets FriendOccupants
        /// </summary>
        [DataMember(Name = "friendOccupants", EmitDefaultValue = false)]
        public List<InstanceFriendOccupant> FriendOccupants { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "friends", EmitDefaultValue = false)]
        public string Friends { get; set; }

        /// <summary>
        /// Gets or Sets Full
        /// </summary>
        [DataMember(Name = "full", IsRequired = true, EmitDefaultValue = true)]
        public bool Full { get; set; }

        /// <summary>
        /// Gets or Sets GameServerVersion
        /// </summary>
        [DataMember(Name = "gameServerVersion", EmitDefaultValue = true)]
        public int? GameServerVersion { get; set; }

        /// <summary>
        /// Gets or Sets HardClose
        /// </summary>
        [DataMember(Name = "hardClose", EmitDefaultValue = true)]
        public bool? HardClose { get; set; }

        /// <summary>
        /// Gets or Sets HasCapacityForYou
        /// </summary>
        [DataMember(Name = "hasCapacityForYou", EmitDefaultValue = true)]
        public bool HasCapacityForYou { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "hidden", EmitDefaultValue = false)]
        public string Hidden { get; set; }

        /// <summary>
        /// Gets or Sets HypeTrain
        /// </summary>
        [DataMember(Name = "hypeTrain", EmitDefaultValue = false)]
        public InstanceHypeTrain HypeTrain { get; set; }

        /// <summary>
        /// InstanceID can be \&quot;offline\&quot; on User profiles if you are not friends with that user and \&quot;private\&quot; if you are friends and user is in private instance.
        /// </summary>
        /// <value>InstanceID can be \&quot;offline\&quot; on User profiles if you are not friends with that user and \&quot;private\&quot; if you are friends and user is in private instance.</value>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        public string Id { get; set; }

        /// <summary>
        /// InstanceID can be \&quot;offline\&quot; on User profiles if you are not friends with that user and \&quot;private\&quot; if you are friends and user is in private instance.
        /// </summary>
        /// <value>InstanceID can be \&quot;offline\&quot; on User profiles if you are not friends with that user and \&quot;private\&quot; if you are friends and user is in private instance.</value>
        [DataMember(Name = "instanceId", IsRequired = true, EmitDefaultValue = true)]
        public string InstanceId { get; set; }

        /// <summary>
        /// Gets or Sets InstancePersistenceEnabled
        /// </summary>
        [DataMember(Name = "instancePersistenceEnabled", EmitDefaultValue = true)]
        public bool? InstancePersistenceEnabled { get; set; }

        /// <summary>
        /// Gets or Sets LanguageRatio
        /// </summary>
        [DataMember(Name = "languageRatio", EmitDefaultValue = false)]
        public Dictionary<string, Object> LanguageRatio { get; set; }

        /// <summary>
        /// The keys of languageRatio, ordered by their share of the instance.
        /// </summary>
        /// <value>The keys of languageRatio, ordered by their share of the instance.</value>
        [DataMember(Name = "languages", EmitDefaultValue = false)]
        public List<string> Languages { get; set; }

        /// <summary>
        /// Gets or Sets LanguagesIso639
        /// </summary>
        [DataMember(Name = "languagesIso639", EmitDefaultValue = false)]
        public List<string> LanguagesIso639 { get; set; }

        /// <summary>
        /// Represents a unique location, consisting of a world identifier and an instance identifier, or \&quot;offline\&quot; if the user is not on your friends list.
        /// </summary>
        /// <value>Represents a unique location, consisting of a world identifier and an instance identifier, or \&quot;offline\&quot; if the user is not on your friends list.</value>
        [DataMember(Name = "location", IsRequired = true, EmitDefaultValue = true)]
        public string Location { get; set; }

        /// <summary>
        /// Gets or Sets MinimumAvatarPerformance
        /// </summary>
        [DataMember(Name = "minimumAvatarPerformance", EmitDefaultValue = true)]
        public string MinimumAvatarPerformance { get; set; }

        /// <summary>
        /// Gets or Sets NUsers
        /// </summary>
        [DataMember(Name = "n_users", IsRequired = true, EmitDefaultValue = true)]
        public int NUsers { get; set; }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets Nonce
        /// </summary>
        [DataMember(Name = "nonce", EmitDefaultValue = false)]
        public string Nonce { get; set; }

        /// <summary>
        /// A groupId if the instance type is \&quot;group\&quot;, null if instance type is public, or a userId otherwise
        /// </summary>
        /// <value>A groupId if the instance type is \&quot;group\&quot;, null if instance type is public, or a userId otherwise</value>
        [DataMember(Name = "ownerId", EmitDefaultValue = true)]
        public string OwnerId { get; set; }

        /// <summary>
        /// Gets or Sets Permanent
        /// </summary>
        [DataMember(Name = "permanent", IsRequired = true, EmitDefaultValue = true)]
        public bool Permanent { get; set; }

        /// <summary>
        /// Gets or Sets Platforms
        /// </summary>
        [DataMember(Name = "platforms", IsRequired = true, EmitDefaultValue = true)]
        public InstancePlatforms Platforms { get; set; }

        /// <summary>
        /// Gets or Sets PlayerPersistenceEnabled
        /// </summary>
        [DataMember(Name = "playerPersistenceEnabled", EmitDefaultValue = true)]
        public bool? PlayerPersistenceEnabled { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "private", EmitDefaultValue = false)]
        public string Private { get; set; }

        /// <summary>
        /// Gets or Sets QueueEnabled
        /// </summary>
        [DataMember(Name = "queueEnabled", IsRequired = true, EmitDefaultValue = true)]
        public bool QueueEnabled { get; set; }

        /// <summary>
        /// Gets or Sets QueueSize
        /// </summary>
        [DataMember(Name = "queueSize", IsRequired = true, EmitDefaultValue = true)]
        public int QueueSize { get; set; }

        /// <summary>
        /// Gets or Sets RecommendedCapacity
        /// </summary>
        [DataMember(Name = "recommendedCapacity", IsRequired = true, EmitDefaultValue = true)]
        public int RecommendedCapacity { get; set; }

        /// <summary>
        /// Gets or Sets RoleRestricted
        /// </summary>
        [DataMember(Name = "roleRestricted", EmitDefaultValue = true)]
        public bool RoleRestricted { get; set; }

        /// <summary>
        /// Gets or Sets SecureName
        /// </summary>
        [DataMember(Name = "secureName", IsRequired = true, EmitDefaultValue = true)]
        public string SecureName { get; set; }

        /// <summary>
        /// Gets or Sets ShortName
        /// </summary>
        [DataMember(Name = "shortName", EmitDefaultValue = true)]
        public string ShortName { get; set; }

        /// <summary>
        /// Gets or Sets Strict
        /// </summary>
        [DataMember(Name = "strict", IsRequired = true, EmitDefaultValue = true)]
        public bool Strict { get; set; }

        /// <summary>
        /// The tags array on Instances usually contain the language tags of the people in the instance. 
        /// </summary>
        /// <value>The tags array on Instances usually contain the language tags of the people in the instance. </value>
        [DataMember(Name = "tags", IsRequired = true, EmitDefaultValue = true)]
        public List<string> Tags { get; set; }

        /// <summary>
        /// Gets or Sets UserCount
        /// </summary>
        [DataMember(Name = "userCount", IsRequired = true, EmitDefaultValue = true)]
        public int UserCount { get; set; }

        /// <summary>
        /// Gets or Sets UserIcons
        /// </summary>
        [DataMember(Name = "userIcons", EmitDefaultValue = false)]
        public List<string> UserIcons { get; set; }

        /// <summary>
        /// The users field is present on instances created by the requesting user.
        /// </summary>
        /// <value>The users field is present on instances created by the requesting user.</value>
        [DataMember(Name = "users", EmitDefaultValue = false)]
        public List<LimitedUserInstance> Users { get; set; }

        /// <summary>
        /// Gets or Sets VibeIds
        /// </summary>
        [DataMember(Name = "vibeIds", EmitDefaultValue = false)]
        public List<string> VibeIds { get; set; }

        /// <summary>
        /// Gets or Sets World
        /// </summary>
        [DataMember(Name = "world", IsRequired = true, EmitDefaultValue = true)]
        public World World { get; set; }

        /// <summary>
        /// WorldID be \&quot;offline\&quot; on User profiles if you are not friends with that user.
        /// </summary>
        /// <value>WorldID be \&quot;offline\&quot; on User profiles if you are not friends with that user.</value>
        [DataMember(Name = "worldId", IsRequired = true, EmitDefaultValue = true)]
        public string WorldId { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Instance {\n");
            sb.Append("  AccessType: ").Append(AccessType).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  AgeGate: ").Append(AgeGate).Append("\n");
            sb.Append("  CalendarEntryId: ").Append(CalendarEntryId).Append("\n");
            sb.Append("  CanRequestInvite: ").Append(CanRequestInvite).Append("\n");
            sb.Append("  Capacity: ").Append(Capacity).Append("\n");
            sb.Append("  CategoryId: ").Append(CategoryId).Append("\n");
            sb.Append("  ClientNumber: ").Append(ClientNumber).Append("\n");
            sb.Append("  ClosedAt: ").Append(ClosedAt).Append("\n");
            sb.Append("  ContentSettings: ").Append(ContentSettings).Append("\n");
            sb.Append("  CreationLanguages: ").Append(CreationLanguages).Append("\n");
            sb.Append("  CreatorId: ").Append(CreatorId).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  DisabledPropAbilities: ").Append(DisabledPropAbilities).Append("\n");
            sb.Append("  DisplayName: ").Append(DisplayName).Append("\n");
            sb.Append("  DisplayVibeId: ").Append(DisplayVibeId).Append("\n");
            sb.Append("  DominantLanguage: ").Append(DominantLanguage).Append("\n");
            sb.Append("  FriendIcons: ").Append(FriendIcons).Append("\n");
            sb.Append("  FriendOccupants: ").Append(FriendOccupants).Append("\n");
            sb.Append("  Friends: ").Append(Friends).Append("\n");
            sb.Append("  Full: ").Append(Full).Append("\n");
            sb.Append("  GameServerVersion: ").Append(GameServerVersion).Append("\n");
            sb.Append("  GroupAccessType: ").Append(GroupAccessType).Append("\n");
            sb.Append("  HardClose: ").Append(HardClose).Append("\n");
            sb.Append("  HasCapacityForYou: ").Append(HasCapacityForYou).Append("\n");
            sb.Append("  Hidden: ").Append(Hidden).Append("\n");
            sb.Append("  HypeTrain: ").Append(HypeTrain).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  InstanceId: ").Append(InstanceId).Append("\n");
            sb.Append("  InstancePersistenceEnabled: ").Append(InstancePersistenceEnabled).Append("\n");
            sb.Append("  LanguageRatio: ").Append(LanguageRatio).Append("\n");
            sb.Append("  Languages: ").Append(Languages).Append("\n");
            sb.Append("  LanguagesIso639: ").Append(LanguagesIso639).Append("\n");
            sb.Append("  Location: ").Append(Location).Append("\n");
            sb.Append("  MinimumAvatarPerformance: ").Append(MinimumAvatarPerformance).Append("\n");
            sb.Append("  NUsers: ").Append(NUsers).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Nonce: ").Append(Nonce).Append("\n");
            sb.Append("  OwnerId: ").Append(OwnerId).Append("\n");
            sb.Append("  Permanent: ").Append(Permanent).Append("\n");
            sb.Append("  PhotonRegion: ").Append(PhotonRegion).Append("\n");
            sb.Append("  Platforms: ").Append(Platforms).Append("\n");
            sb.Append("  PlayerPersistenceEnabled: ").Append(PlayerPersistenceEnabled).Append("\n");
            sb.Append("  Private: ").Append(Private).Append("\n");
            sb.Append("  QueueEnabled: ").Append(QueueEnabled).Append("\n");
            sb.Append("  QueueSize: ").Append(QueueSize).Append("\n");
            sb.Append("  RecommendedCapacity: ").Append(RecommendedCapacity).Append("\n");
            sb.Append("  Region: ").Append(Region).Append("\n");
            sb.Append("  RoleRestricted: ").Append(RoleRestricted).Append("\n");
            sb.Append("  SecureName: ").Append(SecureName).Append("\n");
            sb.Append("  ShortName: ").Append(ShortName).Append("\n");
            sb.Append("  Strict: ").Append(Strict).Append("\n");
            sb.Append("  Tags: ").Append(Tags).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  UserCount: ").Append(UserCount).Append("\n");
            sb.Append("  UserIcons: ").Append(UserIcons).Append("\n");
            sb.Append("  Users: ").Append(Users).Append("\n");
            sb.Append("  VibeIds: ").Append(VibeIds).Append("\n");
            sb.Append("  World: ").Append(World).Append("\n");
            sb.Append("  WorldId: ").Append(WorldId).Append("\n");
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
            return this.Equals(input as Instance);
        }

        /// <summary>
        /// Returns true if Instance instances are equal
        /// </summary>
        /// <param name="input">Instance of Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(Instance input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.AccessType == input.AccessType ||
                    (this.AccessType != null &&
                    this.AccessType.Equals(input.AccessType))
                ) && 
                (
                    this.Active == input.Active ||
                    this.Active.Equals(input.Active)
                ) && 
                (
                    this.AgeGate == input.AgeGate ||
                    (this.AgeGate != null &&
                    this.AgeGate.Equals(input.AgeGate))
                ) && 
                (
                    this.CalendarEntryId == input.CalendarEntryId ||
                    (this.CalendarEntryId != null &&
                    this.CalendarEntryId.Equals(input.CalendarEntryId))
                ) && 
                (
                    this.CanRequestInvite == input.CanRequestInvite ||
                    this.CanRequestInvite.Equals(input.CanRequestInvite)
                ) && 
                (
                    this.Capacity == input.Capacity ||
                    this.Capacity.Equals(input.Capacity)
                ) && 
                (
                    this.CategoryId == input.CategoryId ||
                    (this.CategoryId != null &&
                    this.CategoryId.Equals(input.CategoryId))
                ) && 
                (
                    this.ClientNumber == input.ClientNumber ||
                    (this.ClientNumber != null &&
                    this.ClientNumber.Equals(input.ClientNumber))
                ) && 
                (
                    this.ClosedAt == input.ClosedAt ||
                    (this.ClosedAt != null &&
                    this.ClosedAt.Equals(input.ClosedAt))
                ) && 
                (
                    this.ContentSettings == input.ContentSettings ||
                    (this.ContentSettings != null &&
                    this.ContentSettings.Equals(input.ContentSettings))
                ) && 
                (
                    this.CreationLanguages == input.CreationLanguages ||
                    this.CreationLanguages != null &&
                    input.CreationLanguages != null &&
                    this.CreationLanguages.SequenceEqual(input.CreationLanguages)
                ) && 
                (
                    this.CreatorId == input.CreatorId ||
                    (this.CreatorId != null &&
                    this.CreatorId.Equals(input.CreatorId))
                ) && 
                (
                    this.Description == input.Description ||
                    (this.Description != null &&
                    this.Description.Equals(input.Description))
                ) && 
                (
                    this.DisabledPropAbilities == input.DisabledPropAbilities ||
                    this.DisabledPropAbilities != null &&
                    input.DisabledPropAbilities != null &&
                    this.DisabledPropAbilities.SequenceEqual(input.DisabledPropAbilities)
                ) && 
                (
                    this.DisplayName == input.DisplayName ||
                    (this.DisplayName != null &&
                    this.DisplayName.Equals(input.DisplayName))
                ) && 
                (
                    this.DisplayVibeId == input.DisplayVibeId ||
                    (this.DisplayVibeId != null &&
                    this.DisplayVibeId.Equals(input.DisplayVibeId))
                ) && 
                (
                    this.DominantLanguage == input.DominantLanguage ||
                    (this.DominantLanguage != null &&
                    this.DominantLanguage.Equals(input.DominantLanguage))
                ) && 
                (
                    this.FriendIcons == input.FriendIcons ||
                    this.FriendIcons != null &&
                    input.FriendIcons != null &&
                    this.FriendIcons.SequenceEqual(input.FriendIcons)
                ) && 
                (
                    this.FriendOccupants == input.FriendOccupants ||
                    this.FriendOccupants != null &&
                    input.FriendOccupants != null &&
                    this.FriendOccupants.SequenceEqual(input.FriendOccupants)
                ) && 
                (
                    this.Friends == input.Friends ||
                    (this.Friends != null &&
                    this.Friends.Equals(input.Friends))
                ) && 
                (
                    this.Full == input.Full ||
                    this.Full.Equals(input.Full)
                ) && 
                (
                    this.GameServerVersion == input.GameServerVersion ||
                    (this.GameServerVersion != null &&
                    this.GameServerVersion.Equals(input.GameServerVersion))
                ) && 
                (
                    this.GroupAccessType == input.GroupAccessType ||
                    this.GroupAccessType.Equals(input.GroupAccessType)
                ) && 
                (
                    this.HardClose == input.HardClose ||
                    (this.HardClose != null &&
                    this.HardClose.Equals(input.HardClose))
                ) && 
                (
                    this.HasCapacityForYou == input.HasCapacityForYou ||
                    this.HasCapacityForYou.Equals(input.HasCapacityForYou)
                ) && 
                (
                    this.Hidden == input.Hidden ||
                    (this.Hidden != null &&
                    this.Hidden.Equals(input.Hidden))
                ) && 
                (
                    this.HypeTrain == input.HypeTrain ||
                    (this.HypeTrain != null &&
                    this.HypeTrain.Equals(input.HypeTrain))
                ) && 
                (
                    this.Id == input.Id ||
                    (this.Id != null &&
                    this.Id.Equals(input.Id))
                ) && 
                (
                    this.InstanceId == input.InstanceId ||
                    (this.InstanceId != null &&
                    this.InstanceId.Equals(input.InstanceId))
                ) && 
                (
                    this.InstancePersistenceEnabled == input.InstancePersistenceEnabled ||
                    (this.InstancePersistenceEnabled != null &&
                    this.InstancePersistenceEnabled.Equals(input.InstancePersistenceEnabled))
                ) && 
                (
                    this.LanguageRatio == input.LanguageRatio ||
                    this.LanguageRatio != null &&
                    input.LanguageRatio != null &&
                    this.LanguageRatio.SequenceEqual(input.LanguageRatio)
                ) && 
                (
                    this.Languages == input.Languages ||
                    this.Languages != null &&
                    input.Languages != null &&
                    this.Languages.SequenceEqual(input.Languages)
                ) && 
                (
                    this.LanguagesIso639 == input.LanguagesIso639 ||
                    this.LanguagesIso639 != null &&
                    input.LanguagesIso639 != null &&
                    this.LanguagesIso639.SequenceEqual(input.LanguagesIso639)
                ) && 
                (
                    this.Location == input.Location ||
                    (this.Location != null &&
                    this.Location.Equals(input.Location))
                ) && 
                (
                    this.MinimumAvatarPerformance == input.MinimumAvatarPerformance ||
                    (this.MinimumAvatarPerformance != null &&
                    this.MinimumAvatarPerformance.Equals(input.MinimumAvatarPerformance))
                ) && 
                (
                    this.NUsers == input.NUsers ||
                    this.NUsers.Equals(input.NUsers)
                ) && 
                (
                    this.Name == input.Name ||
                    (this.Name != null &&
                    this.Name.Equals(input.Name))
                ) && 
                (
                    this.Nonce == input.Nonce ||
                    (this.Nonce != null &&
                    this.Nonce.Equals(input.Nonce))
                ) && 
                (
                    this.OwnerId == input.OwnerId ||
                    (this.OwnerId != null &&
                    this.OwnerId.Equals(input.OwnerId))
                ) && 
                (
                    this.Permanent == input.Permanent ||
                    this.Permanent.Equals(input.Permanent)
                ) && 
                (
                    this.PhotonRegion == input.PhotonRegion ||
                    this.PhotonRegion.Equals(input.PhotonRegion)
                ) && 
                (
                    this.Platforms == input.Platforms ||
                    (this.Platforms != null &&
                    this.Platforms.Equals(input.Platforms))
                ) && 
                (
                    this.PlayerPersistenceEnabled == input.PlayerPersistenceEnabled ||
                    (this.PlayerPersistenceEnabled != null &&
                    this.PlayerPersistenceEnabled.Equals(input.PlayerPersistenceEnabled))
                ) && 
                (
                    this.Private == input.Private ||
                    (this.Private != null &&
                    this.Private.Equals(input.Private))
                ) && 
                (
                    this.QueueEnabled == input.QueueEnabled ||
                    this.QueueEnabled.Equals(input.QueueEnabled)
                ) && 
                (
                    this.QueueSize == input.QueueSize ||
                    this.QueueSize.Equals(input.QueueSize)
                ) && 
                (
                    this.RecommendedCapacity == input.RecommendedCapacity ||
                    this.RecommendedCapacity.Equals(input.RecommendedCapacity)
                ) && 
                (
                    this.Region == input.Region ||
                    this.Region.Equals(input.Region)
                ) && 
                (
                    this.RoleRestricted == input.RoleRestricted ||
                    this.RoleRestricted.Equals(input.RoleRestricted)
                ) && 
                (
                    this.SecureName == input.SecureName ||
                    (this.SecureName != null &&
                    this.SecureName.Equals(input.SecureName))
                ) && 
                (
                    this.ShortName == input.ShortName ||
                    (this.ShortName != null &&
                    this.ShortName.Equals(input.ShortName))
                ) && 
                (
                    this.Strict == input.Strict ||
                    this.Strict.Equals(input.Strict)
                ) && 
                (
                    this.Tags == input.Tags ||
                    this.Tags != null &&
                    input.Tags != null &&
                    this.Tags.SequenceEqual(input.Tags)
                ) && 
                (
                    this.Type == input.Type ||
                    this.Type.Equals(input.Type)
                ) && 
                (
                    this.UserCount == input.UserCount ||
                    this.UserCount.Equals(input.UserCount)
                ) && 
                (
                    this.UserIcons == input.UserIcons ||
                    this.UserIcons != null &&
                    input.UserIcons != null &&
                    this.UserIcons.SequenceEqual(input.UserIcons)
                ) && 
                (
                    this.Users == input.Users ||
                    this.Users != null &&
                    input.Users != null &&
                    this.Users.SequenceEqual(input.Users)
                ) && 
                (
                    this.VibeIds == input.VibeIds ||
                    this.VibeIds != null &&
                    input.VibeIds != null &&
                    this.VibeIds.SequenceEqual(input.VibeIds)
                ) && 
                (
                    this.World == input.World ||
                    (this.World != null &&
                    this.World.Equals(input.World))
                ) && 
                (
                    this.WorldId == input.WorldId ||
                    (this.WorldId != null &&
                    this.WorldId.Equals(input.WorldId))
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
                if (this.AccessType != null)
                {
                    hashCode = (hashCode * 59) + this.AccessType.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Active.GetHashCode();
                if (this.AgeGate != null)
                {
                    hashCode = (hashCode * 59) + this.AgeGate.GetHashCode();
                }
                if (this.CalendarEntryId != null)
                {
                    hashCode = (hashCode * 59) + this.CalendarEntryId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.CanRequestInvite.GetHashCode();
                hashCode = (hashCode * 59) + this.Capacity.GetHashCode();
                if (this.CategoryId != null)
                {
                    hashCode = (hashCode * 59) + this.CategoryId.GetHashCode();
                }
                if (this.ClientNumber != null)
                {
                    hashCode = (hashCode * 59) + this.ClientNumber.GetHashCode();
                }
                if (this.ClosedAt != null)
                {
                    hashCode = (hashCode * 59) + this.ClosedAt.GetHashCode();
                }
                if (this.ContentSettings != null)
                {
                    hashCode = (hashCode * 59) + this.ContentSettings.GetHashCode();
                }
                if (this.CreationLanguages != null)
                {
                    hashCode = (hashCode * 59) + this.CreationLanguages.GetHashCode();
                }
                if (this.CreatorId != null)
                {
                    hashCode = (hashCode * 59) + this.CreatorId.GetHashCode();
                }
                if (this.Description != null)
                {
                    hashCode = (hashCode * 59) + this.Description.GetHashCode();
                }
                if (this.DisabledPropAbilities != null)
                {
                    hashCode = (hashCode * 59) + this.DisabledPropAbilities.GetHashCode();
                }
                if (this.DisplayName != null)
                {
                    hashCode = (hashCode * 59) + this.DisplayName.GetHashCode();
                }
                if (this.DisplayVibeId != null)
                {
                    hashCode = (hashCode * 59) + this.DisplayVibeId.GetHashCode();
                }
                if (this.DominantLanguage != null)
                {
                    hashCode = (hashCode * 59) + this.DominantLanguage.GetHashCode();
                }
                if (this.FriendIcons != null)
                {
                    hashCode = (hashCode * 59) + this.FriendIcons.GetHashCode();
                }
                if (this.FriendOccupants != null)
                {
                    hashCode = (hashCode * 59) + this.FriendOccupants.GetHashCode();
                }
                if (this.Friends != null)
                {
                    hashCode = (hashCode * 59) + this.Friends.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Full.GetHashCode();
                if (this.GameServerVersion != null)
                {
                    hashCode = (hashCode * 59) + this.GameServerVersion.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.GroupAccessType.GetHashCode();
                if (this.HardClose != null)
                {
                    hashCode = (hashCode * 59) + this.HardClose.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.HasCapacityForYou.GetHashCode();
                if (this.Hidden != null)
                {
                    hashCode = (hashCode * 59) + this.Hidden.GetHashCode();
                }
                if (this.HypeTrain != null)
                {
                    hashCode = (hashCode * 59) + this.HypeTrain.GetHashCode();
                }
                if (this.Id != null)
                {
                    hashCode = (hashCode * 59) + this.Id.GetHashCode();
                }
                if (this.InstanceId != null)
                {
                    hashCode = (hashCode * 59) + this.InstanceId.GetHashCode();
                }
                if (this.InstancePersistenceEnabled != null)
                {
                    hashCode = (hashCode * 59) + this.InstancePersistenceEnabled.GetHashCode();
                }
                if (this.LanguageRatio != null)
                {
                    hashCode = (hashCode * 59) + this.LanguageRatio.GetHashCode();
                }
                if (this.Languages != null)
                {
                    hashCode = (hashCode * 59) + this.Languages.GetHashCode();
                }
                if (this.LanguagesIso639 != null)
                {
                    hashCode = (hashCode * 59) + this.LanguagesIso639.GetHashCode();
                }
                if (this.Location != null)
                {
                    hashCode = (hashCode * 59) + this.Location.GetHashCode();
                }
                if (this.MinimumAvatarPerformance != null)
                {
                    hashCode = (hashCode * 59) + this.MinimumAvatarPerformance.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.NUsers.GetHashCode();
                if (this.Name != null)
                {
                    hashCode = (hashCode * 59) + this.Name.GetHashCode();
                }
                if (this.Nonce != null)
                {
                    hashCode = (hashCode * 59) + this.Nonce.GetHashCode();
                }
                if (this.OwnerId != null)
                {
                    hashCode = (hashCode * 59) + this.OwnerId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Permanent.GetHashCode();
                hashCode = (hashCode * 59) + this.PhotonRegion.GetHashCode();
                if (this.Platforms != null)
                {
                    hashCode = (hashCode * 59) + this.Platforms.GetHashCode();
                }
                if (this.PlayerPersistenceEnabled != null)
                {
                    hashCode = (hashCode * 59) + this.PlayerPersistenceEnabled.GetHashCode();
                }
                if (this.Private != null)
                {
                    hashCode = (hashCode * 59) + this.Private.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.QueueEnabled.GetHashCode();
                hashCode = (hashCode * 59) + this.QueueSize.GetHashCode();
                hashCode = (hashCode * 59) + this.RecommendedCapacity.GetHashCode();
                hashCode = (hashCode * 59) + this.Region.GetHashCode();
                hashCode = (hashCode * 59) + this.RoleRestricted.GetHashCode();
                if (this.SecureName != null)
                {
                    hashCode = (hashCode * 59) + this.SecureName.GetHashCode();
                }
                if (this.ShortName != null)
                {
                    hashCode = (hashCode * 59) + this.ShortName.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Strict.GetHashCode();
                if (this.Tags != null)
                {
                    hashCode = (hashCode * 59) + this.Tags.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Type.GetHashCode();
                hashCode = (hashCode * 59) + this.UserCount.GetHashCode();
                if (this.UserIcons != null)
                {
                    hashCode = (hashCode * 59) + this.UserIcons.GetHashCode();
                }
                if (this.Users != null)
                {
                    hashCode = (hashCode * 59) + this.Users.GetHashCode();
                }
                if (this.VibeIds != null)
                {
                    hashCode = (hashCode * 59) + this.VibeIds.GetHashCode();
                }
                if (this.World != null)
                {
                    hashCode = (hashCode * 59) + this.World.GetHashCode();
                }
                if (this.WorldId != null)
                {
                    hashCode = (hashCode * 59) + this.WorldId.GetHashCode();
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
            // Capacity (int) minimum
            if (this.Capacity < (int)0)
            {
                yield return new ValidationResult("Invalid value for Capacity, must be a value greater than or equal to 0.", new [] { "Capacity" });
            }

            // ClientNumber (string) minLength
            if (this.ClientNumber != null && this.ClientNumber.Length < 1)
            {
                yield return new ValidationResult("Invalid value for ClientNumber, length must be greater than 1.", new [] { "ClientNumber" });
            }

            // NUsers (int) minimum
            if (this.NUsers < (int)0)
            {
                yield return new ValidationResult("Invalid value for NUsers, must be a value greater than or equal to 0.", new [] { "NUsers" });
            }

            // Name (string) minLength
            if (this.Name != null && this.Name.Length < 1)
            {
                yield return new ValidationResult("Invalid value for Name, length must be greater than 1.", new [] { "Name" });
            }

            // QueueSize (int) minimum
            if (this.QueueSize < (int)0)
            {
                yield return new ValidationResult("Invalid value for QueueSize, must be a value greater than or equal to 0.", new [] { "QueueSize" });
            }

            // RecommendedCapacity (int) minimum
            if (this.RecommendedCapacity < (int)0)
            {
                yield return new ValidationResult("Invalid value for RecommendedCapacity, must be a value greater than or equal to 0.", new [] { "RecommendedCapacity" });
            }

            // SecureName (string) minLength
            if (this.SecureName != null && this.SecureName.Length < 1)
            {
                yield return new ValidationResult("Invalid value for SecureName, length must be greater than 1.", new [] { "SecureName" });
            }

            // ShortName (string) minLength
            if (this.ShortName != null && this.ShortName.Length < 1)
            {
                yield return new ValidationResult("Invalid value for ShortName, length must be greater than 1.", new [] { "ShortName" });
            }

            // UserCount (int) minimum
            if (this.UserCount < (int)0)
            {
                yield return new ValidationResult("Invalid value for UserCount, must be a value greater than or equal to 0.", new [] { "UserCount" });
            }

            yield break;
        }
    }

}
