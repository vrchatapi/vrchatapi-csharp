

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
    /// Age verification status of the user.  If the user is not age verified, the status is always &#x60;hidden&#x60; and cannot be changed. If the user is age verified and is 18+, the status can be changed to either &#x60;hidden&#x60; or &#x60;plus18&#x60;. The current user profile can be checked reliably for 18+ status using the &#x60;isAdult&#x60; member.  Older responses carried a third value, &#x60;verified&#x60;, which VRChat no longer returns. 
    /// </summary>
    /// <value>Age verification status of the user.  If the user is not age verified, the status is always &#x60;hidden&#x60; and cannot be changed. If the user is age verified and is 18+, the status can be changed to either &#x60;hidden&#x60; or &#x60;plus18&#x60;. The current user profile can be checked reliably for 18+ status using the &#x60;isAdult&#x60; member.  Older responses carried a third value, &#x60;verified&#x60;, which VRChat no longer returns. </value>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum AgeVerificationStatus
    {
        /// <summary>
        /// Enum plus18 for value: 18+
        /// </summary>
        [EnumMember(Value = "18+")]
        plus18 = 1,

        /// <summary>
        /// Enum hidden for value: hidden
        /// </summary>
        [EnumMember(Value = "hidden")]
        hidden = 2
    }

}
