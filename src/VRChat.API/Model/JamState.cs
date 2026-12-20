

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
    /// Defines JamState
    /// </summary>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum JamState
    {
        /// <summary>
        /// Enum Announced for value: announced
        /// </summary>
        [EnumMember(Value = "announced")]
        Announced = 1,

        /// <summary>
        /// Enum Closed for value: closed
        /// </summary>
        [EnumMember(Value = "closed")]
        Closed = 2,

        /// <summary>
        /// Enum SubmissionsClosed for value: submissions_closed
        /// </summary>
        [EnumMember(Value = "submissions_closed")]
        SubmissionsClosed = 3,

        /// <summary>
        /// Enum SubmissionsOpen for value: submissions_open
        /// </summary>
        [EnumMember(Value = "submissions_open")]
        SubmissionsOpen = 4,

        /// <summary>
        /// Enum WinnersSelected for value: winners_selected
        /// </summary>
        [EnumMember(Value = "winners_selected")]
        WinnersSelected = 5
    }

}
