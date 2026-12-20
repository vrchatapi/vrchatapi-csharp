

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
using System.Reflection;

namespace VRChat.API.Model
{
    /// <summary>
    /// AssignedPermissions
    /// </summary>
    [JsonConverter(typeof(AssignedPermissionsJsonConverter))]
    [DataContract(Name = "AssignedPermissions")]
    public partial class AssignedPermissions : AbstractOpenAPISchema, IEquatable<AssignedPermissions>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AssignedPermissions" /> class
        /// with the <see cref="List{Permission}" /> class
        /// </summary>
        /// <param name="actualInstance">An instance of List&lt;Permission&gt;.</param>
        public AssignedPermissions(List<Permission> actualInstance)
        {
            this.IsNullable = false;
            this.SchemaType= "oneOf";
            this.ActualInstance = actualInstance;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignedPermissions" /> class
        /// with the <see cref="Dictionary{string, CondensedPermissionsValue}" /> class
        /// </summary>
        /// <param name="actualInstance">An instance of Dictionary&lt;string, CondensedPermissionsValue&gt;.</param>
        public AssignedPermissions(Dictionary<string, CondensedPermissionsValue> actualInstance)
        {
            this.IsNullable = false;
            this.SchemaType= "oneOf";
            this.ActualInstance = actualInstance;
        }


        private Object _actualInstance;

        /// <summary>
        /// Gets or Sets ActualInstance
        /// </summary>
        public override Object ActualInstance
        {
            get
            {
                return _actualInstance;
            }
            set
            {
                if (value.GetType() == typeof(Dictionary<string, CondensedPermissionsValue>) || value is Dictionary<string, CondensedPermissionsValue>)
                {
                    this._actualInstance = value;
                }
                else if (value.GetType() == typeof(List<Permission>) || value is List<Permission>)
                {
                    this._actualInstance = value;
                }
                else
                {
                    // Allow setting unknown types to handle unexpected responses gracefully
                    System.Diagnostics.Debug.WriteLine(string.Format("Warning: Setting ActualInstance to a type not in oneOf schema: {0}", value?.GetType()?.Name ?? "null"));
                    this._actualInstance = value;
                }
            }
        }

        
        /// <summary>
        /// Converts to the <c>List&lt;Permission&gt;</c> this instance holds, throwing <see cref="InvalidCastException"/> when it holds another type.
        /// </summary>
        public static implicit operator List<Permission>(AssignedPermissions value) => (List<Permission>)value?.ActualInstance;
        

        

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AssignedPermissions {\n");
            sb.Append("  ActualInstance: ").Append(this.ActualInstance).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public override string ToJson()
        {
            return JsonConvert.SerializeObject(this.ActualInstance, AssignedPermissions.SerializerSettings);
        }

        /// <summary>
        /// Converts the JSON string into an instance of AssignedPermissions
        /// </summary>
        /// <param name="jsonString">JSON string</param>
        /// <returns>An instance of AssignedPermissions</returns>
        public static AssignedPermissions FromJson(string jsonString)
        {
            AssignedPermissions newAssignedPermissions = null;

            if (string.IsNullOrEmpty(jsonString))
            {
                return newAssignedPermissions;
            }
            int match = 0;
            List<string> matchedTypes = new List<string>();

            try
            {
                // if it does not contains "AdditionalProperties", use SerializerSettings to deserialize
                if (typeof(Dictionary<string, CondensedPermissionsValue>).GetProperty("AdditionalProperties") == null)
                {
                    newAssignedPermissions = new AssignedPermissions(JsonConvert.DeserializeObject<Dictionary<string, CondensedPermissionsValue>>(jsonString, AssignedPermissions.SerializerSettings));
                }
                else
                {
                    newAssignedPermissions = new AssignedPermissions(JsonConvert.DeserializeObject<Dictionary<string, CondensedPermissionsValue>>(jsonString, AssignedPermissions.AdditionalPropertiesSerializerSettings));
                }
                matchedTypes.Add("Dictionary<string, CondensedPermissionsValue>");
                match++;
            }
            catch (Exception exception)
            {
                // deserialization failed, try the next one
                System.Diagnostics.Debug.WriteLine(string.Format("Failed to deserialize `{0}` into Dictionary<string, CondensedPermissionsValue>: {1}", jsonString, exception.ToString()));
            }

            try
            {
                // if it does not contains "AdditionalProperties", use SerializerSettings to deserialize
                if (typeof(List<Permission>).GetProperty("AdditionalProperties") == null)
                {
                    newAssignedPermissions = new AssignedPermissions(JsonConvert.DeserializeObject<List<Permission>>(jsonString, AssignedPermissions.SerializerSettings));
                }
                else
                {
                    newAssignedPermissions = new AssignedPermissions(JsonConvert.DeserializeObject<List<Permission>>(jsonString, AssignedPermissions.AdditionalPropertiesSerializerSettings));
                }
                matchedTypes.Add("List<Permission>");
                match++;
            }
            catch (Exception exception)
            {
                // deserialization failed, try the next one
                System.Diagnostics.Debug.WriteLine(string.Format("Failed to deserialize `{0}` into List<Permission>: {1}", jsonString, exception.ToString()));
            }

            if (match == 0)
            {
                // No match found, return null to handle unexpected responses gracefully
                System.Diagnostics.Debug.WriteLine(string.Format("The JSON string `{0}` cannot be deserialized into any schema defined.", jsonString));
                return null;
            }
            else if (match > 1)
            {
                // Multiple matches found, use the first match and log a warning
                System.Diagnostics.Debug.WriteLine(string.Format("The JSON string `{0}` matches more than one schema: {1}. Using the first match.", jsonString, String.Join(",", matchedTypes)));
            }

            // deserialization is considered successful at this point if no exception has been thrown.
            return newAssignedPermissions;
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        /// <param name="input">Object to be compared</param>
        /// <returns>Boolean</returns>
        public override bool Equals(object input)
        {
            return this.Equals(input as AssignedPermissions);
        }

        /// <summary>
        /// Returns true if AssignedPermissions instances are equal
        /// </summary>
        /// <param name="input">Instance of AssignedPermissions to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AssignedPermissions input)
        {
            if (input == null)
                return false;

            return this.ActualInstance.Equals(input.ActualInstance);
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
                if (this.ActualInstance != null)
                    hashCode = hashCode * 59 + this.ActualInstance.GetHashCode();
                return hashCode;
            }
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }

    /// <summary>
    /// Custom JSON converter for AssignedPermissions
    /// </summary>
    public class AssignedPermissionsJsonConverter : JsonConverter
    {
        /// <summary>
        /// To write the JSON string
        /// </summary>
        /// <param name="writer">JSON writer</param>
        /// <param name="value">Object to be converted into a JSON string</param>
        /// <param name="serializer">JSON Serializer</param>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            writer.WriteRawValue((string)(typeof(AssignedPermissions).GetMethod("ToJson").Invoke(value, null)));
        }

        /// <summary>
        /// To convert a JSON string into an object
        /// </summary>
        /// <param name="reader">JSON reader</param>
        /// <param name="objectType">Object type</param>
        /// <param name="existingValue">Existing value</param>
        /// <param name="serializer">JSON Serializer</param>
        /// <returns>The object converted from the JSON string</returns>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            switch(reader.TokenType) 
            {
                case JsonToken.StartObject:
                    return AssignedPermissions.FromJson(JObject.Load(reader).ToString(Formatting.None));
                case JsonToken.StartArray:
                    return AssignedPermissions.FromJson(JArray.Load(reader).ToString(Formatting.None));
                default:
                    return null;
            }
        }

        /// <summary>
        /// Check if the object can be converted
        /// </summary>
        /// <param name="objectType">Object type</param>
        /// <returns>True if the object can be converted</returns>
        public override bool CanConvert(Type objectType)
        {
            return false;
        }
    }

}
