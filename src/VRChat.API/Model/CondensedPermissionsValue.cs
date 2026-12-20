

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
    /// CondensedPermissionsValue
    /// </summary>
    [JsonConverter(typeof(CondensedPermissionsValueJsonConverter))]
    [DataContract(Name = "CondensedPermissionsValue")]
    public partial class CondensedPermissionsValue : AbstractOpenAPISchema, IEquatable<CondensedPermissionsValue>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CondensedPermissionsValue" /> class
        /// with the <see cref="bool" /> class
        /// </summary>
        /// <param name="actualInstance">An instance of bool.</param>
        public CondensedPermissionsValue(bool actualInstance)
        {
            IsNullable = false;
            SchemaType= "anyOf";
            ActualInstance = actualInstance;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CondensedPermissionsValue" /> class
        /// with the <see cref="int" /> class
        /// </summary>
        /// <param name="actualInstance">An instance of int.</param>
        public CondensedPermissionsValue(int actualInstance)
        {
            IsNullable = false;
            SchemaType= "anyOf";
            ActualInstance = actualInstance;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CondensedPermissionsValue" /> class
        /// with the <see cref="PermissionData" /> class
        /// </summary>
        /// <param name="actualInstance">An instance of PermissionData.</param>
        public CondensedPermissionsValue(PermissionData actualInstance)
        {
            IsNullable = false;
            SchemaType= "anyOf";
            ActualInstance = actualInstance;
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
                if (value.GetType() == typeof(PermissionData))
                {
                    _actualInstance = value;
                }
                else if (value.GetType() == typeof(bool))
                {
                    _actualInstance = value;
                }
                else if (value.GetType() == typeof(int))
                {
                    _actualInstance = value;
                }
                else
                {
                    // Allow setting unknown types to handle unexpected responses gracefully
                    System.Diagnostics.Debug.WriteLine(string.Format("Warning: Setting ActualInstance to a type not in anyOf schema: {0}", value?.GetType()?.Name ?? "null"));
                    _actualInstance = value;
                }
            }
        }

        
        /// <summary>
        /// Converts to the <c>bool</c> this instance holds, throwing <see cref="InvalidCastException"/> when it holds another type.
        /// </summary>
        public static implicit operator bool(CondensedPermissionsValue value) => (bool)value?.ActualInstance;
        

        
        /// <summary>
        /// Converts to the <c>int</c> this instance holds, throwing <see cref="InvalidCastException"/> when it holds another type.
        /// </summary>
        public static implicit operator int(CondensedPermissionsValue value) => (int)value?.ActualInstance;
        

        
        /// <summary>
        /// Converts to the <c>PermissionData</c> this instance holds, throwing <see cref="InvalidCastException"/> when it holds another type.
        /// </summary>
        public static implicit operator PermissionData(CondensedPermissionsValue value) => (PermissionData)value?.ActualInstance;
        

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CondensedPermissionsValue {\n");
            sb.Append("  ActualInstance: ").Append(ActualInstance).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public override string ToJson()
        {
            return JsonConvert.SerializeObject(ActualInstance, CondensedPermissionsValue.SerializerSettings);
        }

        /// <summary>
        /// Converts the JSON string into an instance of CondensedPermissionsValue
        /// </summary>
        /// <param name="jsonString">JSON string</param>
        /// <returns>An instance of CondensedPermissionsValue</returns>
        public static CondensedPermissionsValue FromJson(string jsonString)
        {
            CondensedPermissionsValue newCondensedPermissionsValue = null;

            if (string.IsNullOrEmpty(jsonString))
            {
                return newCondensedPermissionsValue;
            }

            try
            {
                newCondensedPermissionsValue = new CondensedPermissionsValue(JsonConvert.DeserializeObject<PermissionData>(jsonString, CondensedPermissionsValue.SerializerSettings));
                // deserialization is considered successful at this point if no exception has been thrown.
                return newCondensedPermissionsValue;
            }
            catch (Exception exception)
            {
                // deserialization failed, try the next one
                System.Diagnostics.Debug.WriteLine(string.Format("Failed to deserialize `{0}` into PermissionData: {1}", jsonString, exception.ToString()));
            }

            try
            {
                newCondensedPermissionsValue = new CondensedPermissionsValue(JsonConvert.DeserializeObject<bool>(jsonString, CondensedPermissionsValue.SerializerSettings));
                // deserialization is considered successful at this point if no exception has been thrown.
                return newCondensedPermissionsValue;
            }
            catch (Exception exception)
            {
                // deserialization failed, try the next one
                System.Diagnostics.Debug.WriteLine(string.Format("Failed to deserialize `{0}` into bool: {1}", jsonString, exception.ToString()));
            }

            try
            {
                newCondensedPermissionsValue = new CondensedPermissionsValue(JsonConvert.DeserializeObject<int>(jsonString, CondensedPermissionsValue.SerializerSettings));
                // deserialization is considered successful at this point if no exception has been thrown.
                return newCondensedPermissionsValue;
            }
            catch (Exception exception)
            {
                // deserialization failed, try the next one
                System.Diagnostics.Debug.WriteLine(string.Format("Failed to deserialize `{0}` into int: {1}", jsonString, exception.ToString()));
            }

            // no match found, return null to handle unexpected responses gracefully
            System.Diagnostics.Debug.WriteLine(string.Format("The JSON string `{0}` cannot be deserialized into any schema defined.", jsonString));
            return null;
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        /// <param name="input">Object to be compared</param>
        /// <returns>Boolean</returns>
        public override bool Equals(object input)
        {
            return Equals(input as CondensedPermissionsValue);
        }

        /// <summary>
        /// Returns true if CondensedPermissionsValue instances are equal
        /// </summary>
        /// <param name="input">Instance of CondensedPermissionsValue to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CondensedPermissionsValue input)
        {
            if (input == null)
                return false;

            return ActualInstance.Equals(input.ActualInstance);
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
                if (ActualInstance != null)
                    hashCode = hashCode * 59 + ActualInstance.GetHashCode();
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
    /// Custom JSON converter for CondensedPermissionsValue
    /// </summary>
    public class CondensedPermissionsValueJsonConverter : JsonConverter
    {
        /// <summary>
        /// To write the JSON string
        /// </summary>
        /// <param name="writer">JSON writer</param>
        /// <param name="value">Object to be converted into a JSON string</param>
        /// <param name="serializer">JSON Serializer</param>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            writer.WriteRawValue((string)(typeof(CondensedPermissionsValue).GetMethod("ToJson").Invoke(value, null)));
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
                case JsonToken.Boolean: 
                    return new CondensedPermissionsValue(Convert.ToBoolean(reader.Value));
                case JsonToken.Integer: 
                    return new CondensedPermissionsValue(Convert.ToInt32(reader.Value));
                case JsonToken.StartObject:
                    return CondensedPermissionsValue.FromJson(JObject.Load(reader).ToString(Formatting.None));
                case JsonToken.StartArray:
                    return CondensedPermissionsValue.FromJson(JArray.Load(reader).ToString(Formatting.None));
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
