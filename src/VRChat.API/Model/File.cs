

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
    /// File
    /// </summary>
    [DataContract(Name = "File")]
    public partial class File : IEquatable<File>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets AnimationStyle
        /// </summary>
        [DataMember(Name = "animationStyle", EmitDefaultValue = true)]
        public ImageAnimationStyle? AnimationStyle { get; set; }

        /// <summary>
        /// Gets or Sets LoopStyle
        /// </summary>
        [DataMember(Name = "loopStyle", EmitDefaultValue = false)]
        public ImageLoopStyle? LoopStyle { get; set; }

        /// <summary>
        /// Gets or Sets MaskTag
        /// </summary>
        [DataMember(Name = "maskTag", EmitDefaultValue = false)]
        public ImageMask? MaskTag { get; set; }

        /// <summary>
        /// Gets or Sets MimeType
        /// </summary>
        [DataMember(Name = "mimeType", IsRequired = true, EmitDefaultValue = true)]
        public MIMEType MimeType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="File" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected File() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="File" /> class.
        /// </summary>
        /// <param name="animationStyle">animationStyle.</param>
        /// <param name="extension">extension (required).</param>
        /// <param name="frames">The number of frames for animated spritesheet images..</param>
        /// <param name="framesOverTime">The frames per second for animated spritesheet images..</param>
        /// <param name="id">id (required).</param>
        /// <param name="loopStyle">loopStyle.</param>
        /// <param name="maskTag">maskTag.</param>
        /// <param name="mimeType">mimeType (required).</param>
        /// <param name="modifiedThumbnailFileName">modifiedThumbnailFileName.</param>
        /// <param name="name">name (required).</param>
        /// <param name="order">order.</param>
        /// <param name="ownerId">A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed. (required).</param>
        /// <param name="tags">tags (required).</param>
        /// <param name="versions">versions (required).</param>
        public File(ImageAnimationStyle? animationStyle = default, string extension = default, int frames = default, int framesOverTime = default, string id = default, ImageLoopStyle? loopStyle = default, ImageMask? maskTag = default, MIMEType mimeType = default, string modifiedThumbnailFileName = default, string name = default, int order = default, string ownerId = default, List<string> tags = default, List<FileVersion> versions = default)
        {
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Extension = extension;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Id = id;
            this.MimeType = mimeType;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Name = name;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.OwnerId = ownerId;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Tags = tags;
            // Allow null values for required properties to handle unexpected API responses gracefully
            this.Versions = versions;
            this.AnimationStyle = animationStyle;
            this.Frames = frames;
            this.FramesOverTime = framesOverTime;
            this.LoopStyle = loopStyle;
            this.MaskTag = maskTag;
            this.ModifiedThumbnailFileName = modifiedThumbnailFileName;
            this.Order = order;
        }

        /// <summary>
        /// Gets or Sets Extension
        /// </summary>
        [DataMember(Name = "extension", IsRequired = true, EmitDefaultValue = true)]
        public string Extension { get; set; }

        /// <summary>
        /// The number of frames for animated spritesheet images.
        /// </summary>
        /// <value>The number of frames for animated spritesheet images.</value>
        [DataMember(Name = "frames", EmitDefaultValue = false)]
        public int Frames { get; set; }

        /// <summary>
        /// The frames per second for animated spritesheet images.
        /// </summary>
        /// <value>The frames per second for animated spritesheet images.</value>
        [DataMember(Name = "framesOverTime", EmitDefaultValue = false)]
        public int FramesOverTime { get; set; }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or Sets ModifiedThumbnailFileName
        /// </summary>
        [DataMember(Name = "modifiedThumbnailFileName", EmitDefaultValue = false)]
        public string ModifiedThumbnailFileName { get; set; }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets Order
        /// </summary>
        [DataMember(Name = "order", EmitDefaultValue = false)]
        public int Order { get; set; }

        /// <summary>
        /// A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.
        /// </summary>
        /// <value>A users unique ID, usually in the form of &#x60;usr_c1644b5b-3ca4-45b4-97c6-a2a0de70d469&#x60;. Legacy players can have old IDs in the form of &#x60;8JoV9XEdpo&#x60;. The ID can never be changed.</value>
        [DataMember(Name = "ownerId", IsRequired = true, EmitDefaultValue = true)]
        public string OwnerId { get; set; }

        /// <summary>
        /// Gets or Sets Tags
        /// </summary>
        [DataMember(Name = "tags", IsRequired = true, EmitDefaultValue = true)]
        public List<string> Tags { get; set; }

        /// <summary>
        /// Gets or Sets Versions
        /// </summary>
        [DataMember(Name = "versions", IsRequired = true, EmitDefaultValue = true)]
        public List<FileVersion> Versions { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class File {\n");
            sb.Append("  AnimationStyle: ").Append(AnimationStyle).Append("\n");
            sb.Append("  Extension: ").Append(Extension).Append("\n");
            sb.Append("  Frames: ").Append(Frames).Append("\n");
            sb.Append("  FramesOverTime: ").Append(FramesOverTime).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  LoopStyle: ").Append(LoopStyle).Append("\n");
            sb.Append("  MaskTag: ").Append(MaskTag).Append("\n");
            sb.Append("  MimeType: ").Append(MimeType).Append("\n");
            sb.Append("  ModifiedThumbnailFileName: ").Append(ModifiedThumbnailFileName).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Order: ").Append(Order).Append("\n");
            sb.Append("  OwnerId: ").Append(OwnerId).Append("\n");
            sb.Append("  Tags: ").Append(Tags).Append("\n");
            sb.Append("  Versions: ").Append(Versions).Append("\n");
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
            return this.Equals(input as File);
        }

        /// <summary>
        /// Returns true if File instances are equal
        /// </summary>
        /// <param name="input">Instance of File to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(File input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.AnimationStyle == input.AnimationStyle ||
                    this.AnimationStyle.Equals(input.AnimationStyle)
                ) && 
                (
                    this.Extension == input.Extension ||
                    (this.Extension != null &&
                    this.Extension.Equals(input.Extension))
                ) && 
                (
                    this.Frames == input.Frames ||
                    this.Frames.Equals(input.Frames)
                ) && 
                (
                    this.FramesOverTime == input.FramesOverTime ||
                    this.FramesOverTime.Equals(input.FramesOverTime)
                ) && 
                (
                    this.Id == input.Id ||
                    (this.Id != null &&
                    this.Id.Equals(input.Id))
                ) && 
                (
                    this.LoopStyle == input.LoopStyle ||
                    this.LoopStyle.Equals(input.LoopStyle)
                ) && 
                (
                    this.MaskTag == input.MaskTag ||
                    this.MaskTag.Equals(input.MaskTag)
                ) && 
                (
                    this.MimeType == input.MimeType ||
                    this.MimeType.Equals(input.MimeType)
                ) && 
                (
                    this.ModifiedThumbnailFileName == input.ModifiedThumbnailFileName ||
                    (this.ModifiedThumbnailFileName != null &&
                    this.ModifiedThumbnailFileName.Equals(input.ModifiedThumbnailFileName))
                ) && 
                (
                    this.Name == input.Name ||
                    (this.Name != null &&
                    this.Name.Equals(input.Name))
                ) && 
                (
                    this.Order == input.Order ||
                    this.Order.Equals(input.Order)
                ) && 
                (
                    this.OwnerId == input.OwnerId ||
                    (this.OwnerId != null &&
                    this.OwnerId.Equals(input.OwnerId))
                ) && 
                (
                    this.Tags == input.Tags ||
                    this.Tags != null &&
                    input.Tags != null &&
                    this.Tags.SequenceEqual(input.Tags)
                ) && 
                (
                    this.Versions == input.Versions ||
                    this.Versions != null &&
                    input.Versions != null &&
                    this.Versions.SequenceEqual(input.Versions)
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
                hashCode = (hashCode * 59) + this.AnimationStyle.GetHashCode();
                if (this.Extension != null)
                {
                    hashCode = (hashCode * 59) + this.Extension.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Frames.GetHashCode();
                hashCode = (hashCode * 59) + this.FramesOverTime.GetHashCode();
                if (this.Id != null)
                {
                    hashCode = (hashCode * 59) + this.Id.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.LoopStyle.GetHashCode();
                hashCode = (hashCode * 59) + this.MaskTag.GetHashCode();
                hashCode = (hashCode * 59) + this.MimeType.GetHashCode();
                if (this.ModifiedThumbnailFileName != null)
                {
                    hashCode = (hashCode * 59) + this.ModifiedThumbnailFileName.GetHashCode();
                }
                if (this.Name != null)
                {
                    hashCode = (hashCode * 59) + this.Name.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Order.GetHashCode();
                if (this.OwnerId != null)
                {
                    hashCode = (hashCode * 59) + this.OwnerId.GetHashCode();
                }
                if (this.Tags != null)
                {
                    hashCode = (hashCode * 59) + this.Tags.GetHashCode();
                }
                if (this.Versions != null)
                {
                    hashCode = (hashCode * 59) + this.Versions.GetHashCode();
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
            // Extension (string) minLength
            if (this.Extension != null && this.Extension.Length < 1)
            {
                yield return new ValidationResult("Invalid value for Extension, length must be greater than 1.", new [] { "Extension" });
            }

            // Frames (int) maximum
            if (this.Frames > (int)64)
            {
                yield return new ValidationResult("Invalid value for Frames, must be a value less than or equal to 64.", new [] { "Frames" });
            }

            // Frames (int) minimum
            if (this.Frames < (int)2)
            {
                yield return new ValidationResult("Invalid value for Frames, must be a value greater than or equal to 2.", new [] { "Frames" });
            }

            // FramesOverTime (int) maximum
            if (this.FramesOverTime > (int)64)
            {
                yield return new ValidationResult("Invalid value for FramesOverTime, must be a value less than or equal to 64.", new [] { "FramesOverTime" });
            }

            // FramesOverTime (int) minimum
            if (this.FramesOverTime < (int)1)
            {
                yield return new ValidationResult("Invalid value for FramesOverTime, must be a value greater than or equal to 1.", new [] { "FramesOverTime" });
            }

            // Name (string) minLength
            if (this.Name != null && this.Name.Length < 0)
            {
                yield return new ValidationResult("Invalid value for Name, length must be greater than 0.", new [] { "Name" });
            }

            yield break;
        }
    }

}
