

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
    /// Defines LicenseType
    /// </summary>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum LicenseType
    {
        /// <summary>
        /// Enum Avatar for value: avatar
        /// </summary>
        [EnumMember(Value = "avatar")]
        Avatar = 1,

        /// <summary>
        /// Enum Item for value: item
        /// </summary>
        [EnumMember(Value = "item")]
        Item = 2,

        /// <summary>
        /// Enum LicenseGroup for value: licenseGroup
        /// </summary>
        [EnumMember(Value = "licenseGroup")]
        LicenseGroup = 3,

        /// <summary>
        /// Enum Permission for value: permission
        /// </summary>
        [EnumMember(Value = "permission")]
        Permission = 4,

        /// <summary>
        /// Enum Product for value: product
        /// </summary>
        [EnumMember(Value = "product")]
        Product = 5,

        /// <summary>
        /// Enum Role for value: role
        /// </summary>
        [EnumMember(Value = "role")]
        Role = 6
    }

}
