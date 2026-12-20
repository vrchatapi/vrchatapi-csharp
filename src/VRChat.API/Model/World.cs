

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
    /// World
    /// </summary>
    [DataContract(Name = "World")]
    public partial class World : IEquatable<World>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets ReleaseStatus
        /// </summary>
        [DataMember(Name = "releaseStatus", IsRequired = true, EmitDefaultValue = true)]
        public ReleaseStatus ReleaseStatus { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="World" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected World() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="World" /> class.
        /// </summary>
        /// <param name="aiDisclosure">The author&#39;s account of how AI was used in the world. Empty when the author gave none. (required).</param>
        /// <param name="authorIconUrl">authorIconUrl.</param>
        /// <param name="authorId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed. (required).</param>
        /// <param name="authorName">authorName (required).</param>
        /// <param name="capacity">capacity (required).</param>
        /// <param name="createdAt">createdAt (required).</param>
        /// <param name="defaultContentSettings">defaultContentSettings.</param>
        /// <param name="description">description (required).</param>
        /// <param name="disabledPropAbilities">disabledPropAbilities.</param>
        /// <param name="favorites">favorites (default to 0).</param>
        /// <param name="featured">featured (required) (default to false).</param>
        /// <param name="heat">heat (required) (default to 0).</param>
        /// <param name="id">WorldID be \&quot;offline\&quot; on User profiles if you are not friends with that user. (required).</param>
        /// <param name="imageUrl">imageUrl (required).</param>
        /// <param name="instanceNames">The display name of each instance, keyed by instance ID..</param>
        /// <param name="instances">Will always be an empty list when unauthenticated..</param>
        /// <param name="isHypeTrainEligible">isHypeTrainEligible.</param>
        /// <param name="labsPublicationDate">labsPublicationDate (required).</param>
        /// <param name="majorUpdatedAt">majorUpdatedAt (required).</param>
        /// <param name="name">name (required).</param>
        /// <param name="varNamespace">varNamespace.</param>
        /// <param name="occupants">Will always be &#x60;0&#x60; when unauthenticated. (default to 0).</param>
        /// <param name="organization">organization (required) (default to &quot;vrchat&quot;).</param>
        /// <param name="pendingUpload">pendingUpload.</param>
        /// <param name="popularity">popularity (required) (default to 0).</param>
        /// <param name="previewYoutubeId">previewYoutubeId.</param>
        /// <param name="privateOccupants">Will always be &#x60;0&#x60; when unauthenticated. (default to 0).</param>
        /// <param name="publicOccupants">Will always be &#x60;0&#x60; when unauthenticated. (default to 0).</param>
        /// <param name="publicationDate">publicationDate (required).</param>
        /// <param name="recommendedCapacity">recommendedCapacity (required).</param>
        /// <param name="releaseStatus">releaseStatus (required).</param>
        /// <param name="slimInstances">slimInstances.</param>
        /// <param name="storeId">storeId.</param>
        /// <param name="supportedPlatforms">supportedPlatforms (required).</param>
        /// <param name="tags">tags (required).</param>
        /// <param name="thumbnailImageUrl">thumbnailImageUrl (required).</param>
        /// <param name="udonProducts">udonProducts.</param>
        /// <param name="unityPackages">Empty if unauthenticated..</param>
        /// <param name="updatedAt">updatedAt (required).</param>
        /// <param name="urlList">urlList.</param>
        /// <param name="varVersion">varVersion (required) (default to 0).</param>
        /// <param name="visits">visits (required) (default to 0).</param>
        public World(string aiDisclosure = default, string authorIconUrl = default, string authorId = default, string authorName = default, int capacity = default, DateTime createdAt = default, InstanceContentSettings defaultContentSettings = default, string description = default, List<string> disabledPropAbilities = default, int favorites = 0, bool featured = false, int heat = 0, string id = default, string imageUrl = default, Dictionary<string, string> instanceNames = default, List<List<Object>> instances = default, bool isHypeTrainEligible = default, string labsPublicationDate = default, DateTime majorUpdatedAt = default, string name = default, string varNamespace = default, int occupants = 0, string organization = @"vrchat", bool pendingUpload = default, int popularity = 0, string previewYoutubeId = default, int privateOccupants = 0, int publicOccupants = 0, string publicationDate = default, int recommendedCapacity = default, ReleaseStatus releaseStatus = default, List<WorldSlimInstance> slimInstances = default, string storeId = default, List<string> supportedPlatforms = default, List<string> tags = default, string thumbnailImageUrl = default, List<string> udonProducts = default, List<UnityPackage> unityPackages = default, DateTime updatedAt = default, List<string> urlList = default, int varVersion = 0, int visits = 0)
        {
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.AiDisclosure = aiDisclosure;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.AuthorId = authorId;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.AuthorName = authorName;
            this.Capacity = capacity;
            this.CreatedAt = createdAt;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Description = description;
            this.Featured = featured;
            this.Heat = heat;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Id = id;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ImageUrl = imageUrl;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.LabsPublicationDate = labsPublicationDate;
            this.MajorUpdatedAt = majorUpdatedAt;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Name = name;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Organization = organization;
            this.Popularity = popularity;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.PublicationDate = publicationDate;
            this.RecommendedCapacity = recommendedCapacity;
            this.ReleaseStatus = releaseStatus;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.SupportedPlatforms = supportedPlatforms;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Tags = tags;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.ThumbnailImageUrl = thumbnailImageUrl;
            this.UpdatedAt = updatedAt;
            this.VarVersion = varVersion;
            this.Visits = visits;
            this.AuthorIconUrl = authorIconUrl;
            this.DefaultContentSettings = defaultContentSettings;
            this.DisabledPropAbilities = disabledPropAbilities;
            this.Favorites = favorites;
            this.InstanceNames = instanceNames;
            this.Instances = instances;
            this.IsHypeTrainEligible = isHypeTrainEligible;
            this.Namespace = varNamespace;
            this.Occupants = occupants;
            this.PendingUpload = pendingUpload;
            this.PreviewYoutubeId = previewYoutubeId;
            this.PrivateOccupants = privateOccupants;
            this.PublicOccupants = publicOccupants;
            this.SlimInstances = slimInstances;
            this.StoreId = storeId;
            this.UdonProducts = udonProducts;
            this.UnityPackages = unityPackages;
            this.UrlList = urlList;
        }

        /// <summary>
        /// The author&#39;s account of how AI was used in the world. Empty when the author gave none.
        /// </summary>
        /// <value>The author&#39;s account of how AI was used in the world. Empty when the author gave none.</value>
        [DataMember(Name = "aiDisclosure", IsRequired = true, EmitDefaultValue = true)]
        public string AiDisclosure { get; set; }

        /// <summary>
        /// Gets or Sets AuthorIconUrl
        /// </summary>
        [DataMember(Name = "authorIconUrl", EmitDefaultValue = false)]
        public string AuthorIconUrl { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "authorId", IsRequired = true, EmitDefaultValue = true)]
        public string AuthorId { get; set; }

        /// <summary>
        /// Gets or Sets AuthorName
        /// </summary>
        [DataMember(Name = "authorName", IsRequired = true, EmitDefaultValue = true)]
        public string AuthorName { get; set; }

        /// <summary>
        /// Gets or Sets Capacity
        /// </summary>
        [DataMember(Name = "capacity", IsRequired = true, EmitDefaultValue = true)]
        public int Capacity { get; set; }

        /// <summary>
        /// Gets or Sets CreatedAt
        /// </summary>
        [DataMember(Name = "created_at", IsRequired = true, EmitDefaultValue = true)]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or Sets DefaultContentSettings
        /// </summary>
        [DataMember(Name = "defaultContentSettings", EmitDefaultValue = false)]
        public InstanceContentSettings DefaultContentSettings { get; set; }

        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        [DataMember(Name = "description", IsRequired = true, EmitDefaultValue = true)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or Sets DisabledPropAbilities
        /// </summary>
        [DataMember(Name = "disabledPropAbilities", EmitDefaultValue = false)]
        public List<string> DisabledPropAbilities { get; set; }

        /// <summary>
        /// Gets or Sets Favorites
        /// </summary>
        [DataMember(Name = "favorites", EmitDefaultValue = false)]
        public int Favorites { get; set; }

        /// <summary>
        /// Gets or Sets Featured
        /// </summary>
        [DataMember(Name = "featured", IsRequired = true, EmitDefaultValue = true)]
        public bool Featured { get; set; }

        /// <summary>
        /// Gets or Sets Heat
        /// </summary>
        [DataMember(Name = "heat", IsRequired = true, EmitDefaultValue = true)]
        public int Heat { get; set; }

        /// <summary>
        /// WorldID be \&quot;offline\&quot; on User profiles if you are not friends with that user.
        /// </summary>
        /// <value>WorldID be \&quot;offline\&quot; on User profiles if you are not friends with that user.</value>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or Sets ImageUrl
        /// </summary>
        [DataMember(Name = "imageUrl", IsRequired = true, EmitDefaultValue = true)]
        public string ImageUrl { get; set; }

        /// <summary>
        /// The display name of each instance, keyed by instance ID.
        /// </summary>
        /// <value>The display name of each instance, keyed by instance ID.</value>
        [DataMember(Name = "instanceNames", EmitDefaultValue = false)]
        public Dictionary<string, string> InstanceNames { get; set; }

        /// <summary>
        /// Will always be an empty list when unauthenticated.
        /// </summary>
        /// <value>Will always be an empty list when unauthenticated.</value>
        [DataMember(Name = "instances", EmitDefaultValue = false)]
        public List<List<Object>> Instances { get; set; }

        /// <summary>
        /// Gets or Sets IsHypeTrainEligible
        /// </summary>
        [DataMember(Name = "isHypeTrainEligible", EmitDefaultValue = true)]
        public bool IsHypeTrainEligible { get; set; }

        /// <summary>
        /// Gets or Sets LabsPublicationDate
        /// </summary>
        [DataMember(Name = "labsPublicationDate", IsRequired = true, EmitDefaultValue = true)]
        public string LabsPublicationDate { get; set; }

        /// <summary>
        /// Gets or Sets MajorUpdatedAt
        /// </summary>
        [DataMember(Name = "major_updated_at", IsRequired = true, EmitDefaultValue = true)]
        public DateTime MajorUpdatedAt { get; set; }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets Namespace
        /// </summary>
        [DataMember(Name = "namespace", EmitDefaultValue = false)]
        public string Namespace { get; set; }

        /// <summary>
        /// Will always be &#x60;0&#x60; when unauthenticated.
        /// </summary>
        /// <value>Will always be &#x60;0&#x60; when unauthenticated.</value>
        [DataMember(Name = "occupants", EmitDefaultValue = false)]
        public int Occupants { get; set; }

        /// <summary>
        /// Gets or Sets Organization
        /// </summary>
        [DataMember(Name = "organization", IsRequired = true, EmitDefaultValue = true)]
        public string Organization { get; set; }

        /// <summary>
        /// Gets or Sets PendingUpload
        /// </summary>
        [DataMember(Name = "pendingUpload", EmitDefaultValue = true)]
        public bool PendingUpload { get; set; }

        /// <summary>
        /// Gets or Sets Popularity
        /// </summary>
        [DataMember(Name = "popularity", IsRequired = true, EmitDefaultValue = true)]
        public int Popularity { get; set; }

        /// <summary>
        /// Gets or Sets PreviewYoutubeId
        /// </summary>
        [DataMember(Name = "previewYoutubeId", EmitDefaultValue = true)]
        public string PreviewYoutubeId { get; set; }

        /// <summary>
        /// Will always be &#x60;0&#x60; when unauthenticated.
        /// </summary>
        /// <value>Will always be &#x60;0&#x60; when unauthenticated.</value>
        [DataMember(Name = "privateOccupants", EmitDefaultValue = false)]
        public int PrivateOccupants { get; set; }

        /// <summary>
        /// Will always be &#x60;0&#x60; when unauthenticated.
        /// </summary>
        /// <value>Will always be &#x60;0&#x60; when unauthenticated.</value>
        [DataMember(Name = "publicOccupants", EmitDefaultValue = false)]
        public int PublicOccupants { get; set; }

        /// <summary>
        /// Gets or Sets PublicationDate
        /// </summary>
        [DataMember(Name = "publicationDate", IsRequired = true, EmitDefaultValue = true)]
        public string PublicationDate { get; set; }

        /// <summary>
        /// Gets or Sets RecommendedCapacity
        /// </summary>
        [DataMember(Name = "recommendedCapacity", IsRequired = true, EmitDefaultValue = true)]
        public int RecommendedCapacity { get; set; }

        /// <summary>
        /// Gets or Sets SlimInstances
        /// </summary>
        [DataMember(Name = "slimInstances", EmitDefaultValue = false)]
        public List<WorldSlimInstance> SlimInstances { get; set; }

        /// <summary>
        /// Gets or Sets StoreId
        /// </summary>
        [DataMember(Name = "storeId", EmitDefaultValue = false)]
        public string StoreId { get; set; }

        /// <summary>
        /// Gets or Sets SupportedPlatforms
        /// </summary>
        [DataMember(Name = "supportedPlatforms", IsRequired = true, EmitDefaultValue = true)]
        public List<string> SupportedPlatforms { get; set; }

        /// <summary>
        /// Gets or Sets Tags
        /// </summary>
        [DataMember(Name = "tags", IsRequired = true, EmitDefaultValue = true)]
        public List<string> Tags { get; set; }

        /// <summary>
        /// Gets or Sets ThumbnailImageUrl
        /// </summary>
        [DataMember(Name = "thumbnailImageUrl", IsRequired = true, EmitDefaultValue = true)]
        public string ThumbnailImageUrl { get; set; }

        /// <summary>
        /// Gets or Sets UdonProducts
        /// </summary>
        [DataMember(Name = "udonProducts", EmitDefaultValue = false)]
        public List<string> UdonProducts { get; set; }

        /// <summary>
        /// Empty if unauthenticated.
        /// </summary>
        /// <value>Empty if unauthenticated.</value>
        [DataMember(Name = "unityPackages", EmitDefaultValue = false)]
        public List<UnityPackage> UnityPackages { get; set; }

        /// <summary>
        /// Gets or Sets UpdatedAt
        /// </summary>
        [DataMember(Name = "updated_at", IsRequired = true, EmitDefaultValue = true)]
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Gets or Sets UrlList
        /// </summary>
        [DataMember(Name = "urlList", EmitDefaultValue = false)]
        public List<string> UrlList { get; set; }

        /// <summary>
        /// Gets or Sets VarVersion
        /// </summary>
        [DataMember(Name = "version", IsRequired = true, EmitDefaultValue = true)]
        public int VarVersion { get; set; }

        /// <summary>
        /// Gets or Sets Visits
        /// </summary>
        [DataMember(Name = "visits", IsRequired = true, EmitDefaultValue = true)]
        public int Visits { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class World {\n");
            sb.Append("  AiDisclosure: ").Append(AiDisclosure).Append("\n");
            sb.Append("  AuthorIconUrl: ").Append(AuthorIconUrl).Append("\n");
            sb.Append("  AuthorId: ").Append(AuthorId).Append("\n");
            sb.Append("  AuthorName: ").Append(AuthorName).Append("\n");
            sb.Append("  Capacity: ").Append(Capacity).Append("\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  DefaultContentSettings: ").Append(DefaultContentSettings).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  DisabledPropAbilities: ").Append(DisabledPropAbilities).Append("\n");
            sb.Append("  Favorites: ").Append(Favorites).Append("\n");
            sb.Append("  Featured: ").Append(Featured).Append("\n");
            sb.Append("  Heat: ").Append(Heat).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  ImageUrl: ").Append(ImageUrl).Append("\n");
            sb.Append("  InstanceNames: ").Append(InstanceNames).Append("\n");
            sb.Append("  Instances: ").Append(Instances).Append("\n");
            sb.Append("  IsHypeTrainEligible: ").Append(IsHypeTrainEligible).Append("\n");
            sb.Append("  LabsPublicationDate: ").Append(LabsPublicationDate).Append("\n");
            sb.Append("  MajorUpdatedAt: ").Append(MajorUpdatedAt).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Namespace: ").Append(Namespace).Append("\n");
            sb.Append("  Occupants: ").Append(Occupants).Append("\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  PendingUpload: ").Append(PendingUpload).Append("\n");
            sb.Append("  Popularity: ").Append(Popularity).Append("\n");
            sb.Append("  PreviewYoutubeId: ").Append(PreviewYoutubeId).Append("\n");
            sb.Append("  PrivateOccupants: ").Append(PrivateOccupants).Append("\n");
            sb.Append("  PublicOccupants: ").Append(PublicOccupants).Append("\n");
            sb.Append("  PublicationDate: ").Append(PublicationDate).Append("\n");
            sb.Append("  RecommendedCapacity: ").Append(RecommendedCapacity).Append("\n");
            sb.Append("  ReleaseStatus: ").Append(ReleaseStatus).Append("\n");
            sb.Append("  SlimInstances: ").Append(SlimInstances).Append("\n");
            sb.Append("  StoreId: ").Append(StoreId).Append("\n");
            sb.Append("  SupportedPlatforms: ").Append(SupportedPlatforms).Append("\n");
            sb.Append("  Tags: ").Append(Tags).Append("\n");
            sb.Append("  ThumbnailImageUrl: ").Append(ThumbnailImageUrl).Append("\n");
            sb.Append("  UdonProducts: ").Append(UdonProducts).Append("\n");
            sb.Append("  UnityPackages: ").Append(UnityPackages).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  UrlList: ").Append(UrlList).Append("\n");
            sb.Append("  VarVersion: ").Append(VarVersion).Append("\n");
            sb.Append("  Visits: ").Append(Visits).Append("\n");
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
            return this.Equals(input as World);
        }

        /// <summary>
        /// Returns true if World instances are equal
        /// </summary>
        /// <param name="input">Instance of World to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(World input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.AiDisclosure == input.AiDisclosure ||
                    (this.AiDisclosure != null &&
                    this.AiDisclosure.Equals(input.AiDisclosure))
                ) && 
                (
                    this.AuthorIconUrl == input.AuthorIconUrl ||
                    (this.AuthorIconUrl != null &&
                    this.AuthorIconUrl.Equals(input.AuthorIconUrl))
                ) && 
                (
                    this.AuthorId == input.AuthorId ||
                    (this.AuthorId != null &&
                    this.AuthorId.Equals(input.AuthorId))
                ) && 
                (
                    this.AuthorName == input.AuthorName ||
                    (this.AuthorName != null &&
                    this.AuthorName.Equals(input.AuthorName))
                ) && 
                (
                    this.Capacity == input.Capacity ||
                    this.Capacity.Equals(input.Capacity)
                ) && 
                (
                    this.CreatedAt == input.CreatedAt ||
                    this.CreatedAt.Equals(input.CreatedAt)
                ) && 
                (
                    this.DefaultContentSettings == input.DefaultContentSettings ||
                    (this.DefaultContentSettings != null &&
                    this.DefaultContentSettings.Equals(input.DefaultContentSettings))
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
                    this.Favorites == input.Favorites ||
                    this.Favorites.Equals(input.Favorites)
                ) && 
                (
                    this.Featured == input.Featured ||
                    this.Featured.Equals(input.Featured)
                ) && 
                (
                    this.Heat == input.Heat ||
                    this.Heat.Equals(input.Heat)
                ) && 
                (
                    this.Id == input.Id ||
                    (this.Id != null &&
                    this.Id.Equals(input.Id))
                ) && 
                (
                    this.ImageUrl == input.ImageUrl ||
                    (this.ImageUrl != null &&
                    this.ImageUrl.Equals(input.ImageUrl))
                ) && 
                (
                    this.InstanceNames == input.InstanceNames ||
                    this.InstanceNames != null &&
                    input.InstanceNames != null &&
                    this.InstanceNames.SequenceEqual(input.InstanceNames)
                ) && 
                (
                    this.Instances == input.Instances ||
                    this.Instances != null &&
                    input.Instances != null &&
                    this.Instances.SequenceEqual(input.Instances)
                ) && 
                (
                    this.IsHypeTrainEligible == input.IsHypeTrainEligible ||
                    this.IsHypeTrainEligible.Equals(input.IsHypeTrainEligible)
                ) && 
                (
                    this.LabsPublicationDate == input.LabsPublicationDate ||
                    (this.LabsPublicationDate != null &&
                    this.LabsPublicationDate.Equals(input.LabsPublicationDate))
                ) && 
                (
                    this.MajorUpdatedAt == input.MajorUpdatedAt ||
                    this.MajorUpdatedAt.Equals(input.MajorUpdatedAt)
                ) && 
                (
                    this.Name == input.Name ||
                    (this.Name != null &&
                    this.Name.Equals(input.Name))
                ) && 
                (
                    this.Namespace == input.Namespace ||
                    (this.Namespace != null &&
                    this.Namespace.Equals(input.Namespace))
                ) && 
                (
                    this.Occupants == input.Occupants ||
                    this.Occupants.Equals(input.Occupants)
                ) && 
                (
                    this.Organization == input.Organization ||
                    (this.Organization != null &&
                    this.Organization.Equals(input.Organization))
                ) && 
                (
                    this.PendingUpload == input.PendingUpload ||
                    this.PendingUpload.Equals(input.PendingUpload)
                ) && 
                (
                    this.Popularity == input.Popularity ||
                    this.Popularity.Equals(input.Popularity)
                ) && 
                (
                    this.PreviewYoutubeId == input.PreviewYoutubeId ||
                    (this.PreviewYoutubeId != null &&
                    this.PreviewYoutubeId.Equals(input.PreviewYoutubeId))
                ) && 
                (
                    this.PrivateOccupants == input.PrivateOccupants ||
                    this.PrivateOccupants.Equals(input.PrivateOccupants)
                ) && 
                (
                    this.PublicOccupants == input.PublicOccupants ||
                    this.PublicOccupants.Equals(input.PublicOccupants)
                ) && 
                (
                    this.PublicationDate == input.PublicationDate ||
                    (this.PublicationDate != null &&
                    this.PublicationDate.Equals(input.PublicationDate))
                ) && 
                (
                    this.RecommendedCapacity == input.RecommendedCapacity ||
                    this.RecommendedCapacity.Equals(input.RecommendedCapacity)
                ) && 
                (
                    this.ReleaseStatus == input.ReleaseStatus ||
                    this.ReleaseStatus.Equals(input.ReleaseStatus)
                ) && 
                (
                    this.SlimInstances == input.SlimInstances ||
                    this.SlimInstances != null &&
                    input.SlimInstances != null &&
                    this.SlimInstances.SequenceEqual(input.SlimInstances)
                ) && 
                (
                    this.StoreId == input.StoreId ||
                    (this.StoreId != null &&
                    this.StoreId.Equals(input.StoreId))
                ) && 
                (
                    this.SupportedPlatforms == input.SupportedPlatforms ||
                    this.SupportedPlatforms != null &&
                    input.SupportedPlatforms != null &&
                    this.SupportedPlatforms.SequenceEqual(input.SupportedPlatforms)
                ) && 
                (
                    this.Tags == input.Tags ||
                    this.Tags != null &&
                    input.Tags != null &&
                    this.Tags.SequenceEqual(input.Tags)
                ) && 
                (
                    this.ThumbnailImageUrl == input.ThumbnailImageUrl ||
                    (this.ThumbnailImageUrl != null &&
                    this.ThumbnailImageUrl.Equals(input.ThumbnailImageUrl))
                ) && 
                (
                    this.UdonProducts == input.UdonProducts ||
                    this.UdonProducts != null &&
                    input.UdonProducts != null &&
                    this.UdonProducts.SequenceEqual(input.UdonProducts)
                ) && 
                (
                    this.UnityPackages == input.UnityPackages ||
                    this.UnityPackages != null &&
                    input.UnityPackages != null &&
                    this.UnityPackages.SequenceEqual(input.UnityPackages)
                ) && 
                (
                    this.UpdatedAt == input.UpdatedAt ||
                    this.UpdatedAt.Equals(input.UpdatedAt)
                ) && 
                (
                    this.UrlList == input.UrlList ||
                    this.UrlList != null &&
                    input.UrlList != null &&
                    this.UrlList.SequenceEqual(input.UrlList)
                ) && 
                (
                    this.VarVersion == input.VarVersion ||
                    this.VarVersion.Equals(input.VarVersion)
                ) && 
                (
                    this.Visits == input.Visits ||
                    this.Visits.Equals(input.Visits)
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
                if (this.AiDisclosure != null)
                {
                    hashCode = (hashCode * 59) + this.AiDisclosure.GetHashCode();
                }
                if (this.AuthorIconUrl != null)
                {
                    hashCode = (hashCode * 59) + this.AuthorIconUrl.GetHashCode();
                }
                if (this.AuthorId != null)
                {
                    hashCode = (hashCode * 59) + this.AuthorId.GetHashCode();
                }
                if (this.AuthorName != null)
                {
                    hashCode = (hashCode * 59) + this.AuthorName.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Capacity.GetHashCode();
                hashCode = (hashCode * 59) + this.CreatedAt.GetHashCode();
                if (this.DefaultContentSettings != null)
                {
                    hashCode = (hashCode * 59) + this.DefaultContentSettings.GetHashCode();
                }
                if (this.Description != null)
                {
                    hashCode = (hashCode * 59) + this.Description.GetHashCode();
                }
                if (this.DisabledPropAbilities != null)
                {
                    hashCode = (hashCode * 59) + this.DisabledPropAbilities.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Favorites.GetHashCode();
                hashCode = (hashCode * 59) + this.Featured.GetHashCode();
                hashCode = (hashCode * 59) + this.Heat.GetHashCode();
                if (this.Id != null)
                {
                    hashCode = (hashCode * 59) + this.Id.GetHashCode();
                }
                if (this.ImageUrl != null)
                {
                    hashCode = (hashCode * 59) + this.ImageUrl.GetHashCode();
                }
                if (this.InstanceNames != null)
                {
                    hashCode = (hashCode * 59) + this.InstanceNames.GetHashCode();
                }
                if (this.Instances != null)
                {
                    hashCode = (hashCode * 59) + this.Instances.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.IsHypeTrainEligible.GetHashCode();
                if (this.LabsPublicationDate != null)
                {
                    hashCode = (hashCode * 59) + this.LabsPublicationDate.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.MajorUpdatedAt.GetHashCode();
                if (this.Name != null)
                {
                    hashCode = (hashCode * 59) + this.Name.GetHashCode();
                }
                if (this.Namespace != null)
                {
                    hashCode = (hashCode * 59) + this.Namespace.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Occupants.GetHashCode();
                if (this.Organization != null)
                {
                    hashCode = (hashCode * 59) + this.Organization.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.PendingUpload.GetHashCode();
                hashCode = (hashCode * 59) + this.Popularity.GetHashCode();
                if (this.PreviewYoutubeId != null)
                {
                    hashCode = (hashCode * 59) + this.PreviewYoutubeId.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.PrivateOccupants.GetHashCode();
                hashCode = (hashCode * 59) + this.PublicOccupants.GetHashCode();
                if (this.PublicationDate != null)
                {
                    hashCode = (hashCode * 59) + this.PublicationDate.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.RecommendedCapacity.GetHashCode();
                hashCode = (hashCode * 59) + this.ReleaseStatus.GetHashCode();
                if (this.SlimInstances != null)
                {
                    hashCode = (hashCode * 59) + this.SlimInstances.GetHashCode();
                }
                if (this.StoreId != null)
                {
                    hashCode = (hashCode * 59) + this.StoreId.GetHashCode();
                }
                if (this.SupportedPlatforms != null)
                {
                    hashCode = (hashCode * 59) + this.SupportedPlatforms.GetHashCode();
                }
                if (this.Tags != null)
                {
                    hashCode = (hashCode * 59) + this.Tags.GetHashCode();
                }
                if (this.ThumbnailImageUrl != null)
                {
                    hashCode = (hashCode * 59) + this.ThumbnailImageUrl.GetHashCode();
                }
                if (this.UdonProducts != null)
                {
                    hashCode = (hashCode * 59) + this.UdonProducts.GetHashCode();
                }
                if (this.UnityPackages != null)
                {
                    hashCode = (hashCode * 59) + this.UnityPackages.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.UpdatedAt.GetHashCode();
                if (this.UrlList != null)
                {
                    hashCode = (hashCode * 59) + this.UrlList.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.VarVersion.GetHashCode();
                hashCode = (hashCode * 59) + this.Visits.GetHashCode();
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
            // AiDisclosure (string) maxLength
            if (this.AiDisclosure != null && this.AiDisclosure.Length > 512)
            {
                yield return new ValidationResult("Invalid value for AiDisclosure, length must be less than 512.", new [] { "AiDisclosure" });
            }

            // AuthorName (string) minLength
            if (this.AuthorName != null && this.AuthorName.Length < 1)
            {
                yield return new ValidationResult("Invalid value for AuthorName, length must be greater than 1.", new [] { "AuthorName" });
            }

            // Description (string) minLength
            if (this.Description != null && this.Description.Length < 0)
            {
                yield return new ValidationResult("Invalid value for Description, length must be greater than 0.", new [] { "Description" });
            }

            // Favorites (int) minimum
            if (this.Favorites < (int)0)
            {
                yield return new ValidationResult("Invalid value for Favorites, must be a value greater than or equal to 0.", new [] { "Favorites" });
            }

            // Heat (int) minimum
            if (this.Heat < (int)0)
            {
                yield return new ValidationResult("Invalid value for Heat, must be a value greater than or equal to 0.", new [] { "Heat" });
            }

            // ImageUrl (string) minLength
            if (this.ImageUrl != null && this.ImageUrl.Length < 1)
            {
                yield return new ValidationResult("Invalid value for ImageUrl, length must be greater than 1.", new [] { "ImageUrl" });
            }

            // LabsPublicationDate (string) minLength
            if (this.LabsPublicationDate != null && this.LabsPublicationDate.Length < 1)
            {
                yield return new ValidationResult("Invalid value for LabsPublicationDate, length must be greater than 1.", new [] { "LabsPublicationDate" });
            }

            // Name (string) minLength
            if (this.Name != null && this.Name.Length < 0)
            {
                yield return new ValidationResult("Invalid value for Name, length must be greater than 0.", new [] { "Name" });
            }

            // Occupants (int) minimum
            if (this.Occupants < (int)0)
            {
                yield return new ValidationResult("Invalid value for Occupants, must be a value greater than or equal to 0.", new [] { "Occupants" });
            }

            // Organization (string) minLength
            if (this.Organization != null && this.Organization.Length < 1)
            {
                yield return new ValidationResult("Invalid value for Organization, length must be greater than 1.", new [] { "Organization" });
            }

            // Popularity (int) minimum
            if (this.Popularity < (int)0)
            {
                yield return new ValidationResult("Invalid value for Popularity, must be a value greater than or equal to 0.", new [] { "Popularity" });
            }

            // PrivateOccupants (int) minimum
            if (this.PrivateOccupants < (int)0)
            {
                yield return new ValidationResult("Invalid value for PrivateOccupants, must be a value greater than or equal to 0.", new [] { "PrivateOccupants" });
            }

            // PublicOccupants (int) minimum
            if (this.PublicOccupants < (int)0)
            {
                yield return new ValidationResult("Invalid value for PublicOccupants, must be a value greater than or equal to 0.", new [] { "PublicOccupants" });
            }

            // PublicationDate (string) minLength
            if (this.PublicationDate != null && this.PublicationDate.Length < 1)
            {
                yield return new ValidationResult("Invalid value for PublicationDate, length must be greater than 1.", new [] { "PublicationDate" });
            }

            // ThumbnailImageUrl (string) minLength
            if (this.ThumbnailImageUrl != null && this.ThumbnailImageUrl.Length < 1)
            {
                yield return new ValidationResult("Invalid value for ThumbnailImageUrl, length must be greater than 1.", new [] { "ThumbnailImageUrl" });
            }

            // VarVersion (int) minimum
            if (this.VarVersion < (int)0)
            {
                yield return new ValidationResult("Invalid value for VarVersion, must be a value greater than or equal to 0.", new [] { "VarVersion" });
            }

            // Visits (int) minimum
            if (this.Visits < (int)0)
            {
                yield return new ValidationResult("Invalid value for Visits, must be a value greater than or equal to 0.", new [] { "Visits" });
            }

            yield break;
        }
    }

}
