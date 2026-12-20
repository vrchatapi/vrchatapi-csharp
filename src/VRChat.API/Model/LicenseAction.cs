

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
    /// Defines LicenseAction
    /// </summary>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum LicenseAction
    {
        /// <summary>
        /// Enum Have for value: have
        /// </summary>
        [EnumMember(Value = "have")]
        Have = 1,

        /// <summary>
        /// Enum Interest for value: interest
        /// </summary>
        [EnumMember(Value = "interest")]
        Interest = 2,

        /// <summary>
        /// Enum Wear for value: wear
        /// </summary>
        [EnumMember(Value = "wear")]
        Wear = 3
    }

}
