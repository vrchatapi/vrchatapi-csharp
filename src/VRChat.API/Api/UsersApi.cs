

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using VRChat.API.Client;
using VRChat.API.Model;

namespace VRChat.API.Api
{

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IUsersApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Add User Tags
        /// </summary>
        /// <remarks>
        /// Adds tags to the user&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <returns>CurrentUser</returns>
        CurrentUser AddTags(string userId, ChangeUserTagsRequest changeUserTagsRequest);

        /// <summary>
        /// Add User Tags
        /// </summary>
        /// <remarks>
        /// Adds tags to the user&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <returns>ApiResponse of CurrentUser</returns>
        ApiResponse<CurrentUser> AddTagsWithHttpInfo(string userId, ChangeUserTagsRequest changeUserTagsRequest);
        /// <summary>
        /// Check User Persistence Exists
        /// </summary>
        /// <remarks>
        /// Checks whether the user has persistence data for a given world
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns></returns>
        void CheckUserPersistenceExists(string userId, string worldId);

        /// <summary>
        /// Check User Persistence Exists
        /// </summary>
        /// <remarks>
        /// Checks whether the user has persistence data for a given world
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> CheckUserPersistenceExistsWithHttpInfo(string userId, string worldId);
        /// <summary>
        /// Clear User Tutorials
        /// </summary>
        /// <remarks>
        /// Clears every tutorial the user completed on a platform, whatever &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; name, and returns the current user. Tutorials of other kinds, such as &#x60;platform-agnostic:custom:onboarding-tutorial-world:v1&#x60;, stay completed.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>CurrentUser</returns>
        CurrentUser ClearUserTutorials(string userId, string? xPlatform = default, string? xStore = default);

        /// <summary>
        /// Clear User Tutorials
        /// </summary>
        /// <remarks>
        /// Clears every tutorial the user completed on a platform, whatever &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; name, and returns the current user. Tutorials of other kinds, such as &#x60;platform-agnostic:custom:onboarding-tutorial-world:v1&#x60;, stay completed.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>ApiResponse of CurrentUser</returns>
        ApiResponse<CurrentUser> ClearUserTutorialsWithHttpInfo(string userId, string? xPlatform = default, string? xStore = default);
        /// <summary>
        /// Complete User Tutorial
        /// </summary>
        /// <remarks>
        /// Marks the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; completed, and returns the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>CurrentUser</returns>
        CurrentUser CompleteUserTutorial(string userId, string? xPlatform = default, string? xStore = default);

        /// <summary>
        /// Complete User Tutorial
        /// </summary>
        /// <remarks>
        /// Marks the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; completed, and returns the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>ApiResponse of CurrentUser</returns>
        ApiResponse<CurrentUser> CompleteUserTutorialWithHttpInfo(string userId, string? xPlatform = default, string? xStore = default);
        /// <summary>
        /// Create Profile Theme
        /// </summary>
        /// <remarks>
        /// Creates a profile theme owned by the current user. &#x60;updateProfile&#x60; selects it by &#x60;themeId&#x60;, and its response lists the user&#39;s themes.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createProfileThemeRequest"></param>
        /// <returns>ProfileTheme</returns>
        ProfileTheme CreateProfileTheme(CreateProfileThemeRequest createProfileThemeRequest);

        /// <summary>
        /// Create Profile Theme
        /// </summary>
        /// <remarks>
        /// Creates a profile theme owned by the current user. &#x60;updateProfile&#x60; selects it by &#x60;themeId&#x60;, and its response lists the user&#39;s themes.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createProfileThemeRequest"></param>
        /// <returns>ApiResponse of ProfileTheme</returns>
        ApiResponse<ProfileTheme> CreateProfileThemeWithHttpInfo(CreateProfileThemeRequest createProfileThemeRequest);
        /// <summary>
        /// Delete All User Persistence Data
        /// </summary>
        /// <remarks>
        /// Deletes all of the user&#39;s persistence data for every world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns></returns>
        void DeleteAllUserPersistenceData(string userId);

        /// <summary>
        /// Delete All User Persistence Data
        /// </summary>
        /// <remarks>
        /// Deletes all of the user&#39;s persistence data for every world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> DeleteAllUserPersistenceDataWithHttpInfo(string userId);
        /// <summary>
        /// Delete Profile Theme
        /// </summary>
        /// <remarks>
        /// Deletes a profile theme owned by the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <returns>string</returns>
        string DeleteProfileTheme(string themeId);

        /// <summary>
        /// Delete Profile Theme
        /// </summary>
        /// <remarks>
        /// Deletes a profile theme owned by the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <returns>ApiResponse of string</returns>
        ApiResponse<string> DeleteProfileThemeWithHttpInfo(string themeId);
        /// <summary>
        /// Delete User Persistence
        /// </summary>
        /// <remarks>
        /// Deletes the user&#39;s persistence data for a given world
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns></returns>
        void DeleteUserPersistence(string userId, string worldId);

        /// <summary>
        /// Delete User Persistence
        /// </summary>
        /// <remarks>
        /// Deletes the user&#39;s persistence data for a given world
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> DeleteUserPersistenceWithHttpInfo(string userId, string worldId);
        /// <summary>
        /// Get Age Verification Status
        /// </summary>
        /// <remarks>
        /// Get the currently authenticated user&#39;s age verification status.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>AgeVerificationStatusResult</returns>
        AgeVerificationStatusResult GetAgeVerificationStatus();

        /// <summary>
        /// Get Age Verification Status
        /// </summary>
        /// <remarks>
        /// Get the currently authenticated user&#39;s age verification status.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of AgeVerificationStatusResult</returns>
        ApiResponse<AgeVerificationStatusResult> GetAgeVerificationStatusWithHttpInfo();
        /// <summary>
        /// Get User Group Blocks
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has blocked.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>List&lt;Group&gt;</returns>
        List<Group> GetBlockedGroups(string userId);

        /// <summary>
        /// Get User Group Blocks
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has blocked.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        ApiResponse<List<Group>> GetBlockedGroupsWithHttpInfo(string userId);
        /// <summary>
        /// Get User Group Invited
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has been invited to.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>List&lt;Group&gt;</returns>
        List<Group> GetInvitedGroups(string userId);

        /// <summary>
        /// Get User Group Invited
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has been invited to.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        ApiResponse<List<Group>> GetInvitedGroupsWithHttpInfo(string userId);
        /// <summary>
        /// Get User Mutual Friends
        /// </summary>
        /// <remarks>
        /// Gets a list of mutual friends between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;MutualFriend&gt;</returns>
        List<MutualFriend> GetMutualFriends(string userId, int? n = default, int? offset = default);

        /// <summary>
        /// Get User Mutual Friends
        /// </summary>
        /// <remarks>
        /// Gets a list of mutual friends between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;MutualFriend&gt;</returns>
        ApiResponse<List<MutualFriend>> GetMutualFriendsWithHttpInfo(string userId, int? n = default, int? offset = default);
        /// <summary>
        /// Get User Mutual Groups
        /// </summary>
        /// <remarks>
        /// Gets a list of mutual groups between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;LimitedUserGroups&gt;</returns>
        List<LimitedUserGroups> GetMutualGroups(string userId, int? n = default, int? offset = default);

        /// <summary>
        /// Get User Mutual Groups
        /// </summary>
        /// <remarks>
        /// Gets a list of mutual groups between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;LimitedUserGroups&gt;</returns>
        ApiResponse<List<LimitedUserGroups>> GetMutualGroupsWithHttpInfo(string userId, int? n = default, int? offset = default);
        /// <summary>
        /// Get User Mutuals
        /// </summary>
        /// <remarks>
        /// Gets the counts of mutuals between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>Mutuals</returns>
        Mutuals GetMutuals(string userId);

        /// <summary>
        /// Get User Mutuals
        /// </summary>
        /// <remarks>
        /// Gets the counts of mutuals between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of Mutuals</returns>
        ApiResponse<Mutuals> GetMutualsWithHttpInfo(string userId);
        /// <summary>
        /// Get Private Profile
        /// </summary>
        /// <remarks>
        /// Get profile information visible to the currently authenticated user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>PrivateProfile</returns>
        PrivateProfile GetPrivateProfile(string userId);

        /// <summary>
        /// Get Private Profile
        /// </summary>
        /// <remarks>
        /// Get profile information visible to the currently authenticated user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of PrivateProfile</returns>
        ApiResponse<PrivateProfile> GetPrivateProfileWithHttpInfo(string userId);
        /// <summary>
        /// Get Public Profile
        /// </summary>
        /// <remarks>
        /// Get a user&#39;s public profile information.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="asSelf">Include the properties VRChat shows a user on their own profile. Ignored for any other user. (optional)</param>
        /// <param name="withGroupsAndWorlds">Include &#x60;groups&#x60;, &#x60;publicWorlds&#x60;, &#x60;totalPublicWorldsCount&#x60; and &#x60;worldFavoriteLists&#x60; in the response. (optional)</param>
        /// <returns>PublicProfile</returns>
        PublicProfile GetPublicProfile(string userId, bool? asSelf = default, bool? withGroupsAndWorlds = default);

        /// <summary>
        /// Get Public Profile
        /// </summary>
        /// <remarks>
        /// Get a user&#39;s public profile information.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="asSelf">Include the properties VRChat shows a user on their own profile. Ignored for any other user. (optional)</param>
        /// <param name="withGroupsAndWorlds">Include &#x60;groups&#x60;, &#x60;publicWorlds&#x60;, &#x60;totalPublicWorldsCount&#x60; and &#x60;worldFavoriteLists&#x60; in the response. (optional)</param>
        /// <returns>ApiResponse of PublicProfile</returns>
        ApiResponse<PublicProfile> GetPublicProfileWithHttpInfo(string userId, bool? asSelf = default, bool? withGroupsAndWorlds = default);
        /// <summary>
        /// Get User by ID
        /// </summary>
        /// <remarks>
        /// Get public user information about a specific user using their ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>UserResponse</returns>
        UserResponse GetUser(string userId);

        /// <summary>
        /// Get User by ID
        /// </summary>
        /// <remarks>
        /// Get public user information about a specific user using their ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of UserResponse</returns>
        ApiResponse<UserResponse> GetUserWithHttpInfo(string userId);
        /// <summary>
        /// Get user&#39;s permissions for all joined groups.
        /// </summary>
        /// <remarks>
        /// Returns a mapping of GroupIDs to arrays of GroupPermissions.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupIds">Comma-separated (no spaces!) list of GroupIDs to retrieve permissions for. (optional)</param>
        /// <returns>Dictionary&lt;string, List&lt;GroupPermissions&gt;&gt;</returns>
        Dictionary<string, List<GroupPermissions>> GetUserAllGroupPermissions(string userId, string? groupIds = default);

        /// <summary>
        /// Get user&#39;s permissions for all joined groups.
        /// </summary>
        /// <remarks>
        /// Returns a mapping of GroupIDs to arrays of GroupPermissions.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupIds">Comma-separated (no spaces!) list of GroupIDs to retrieve permissions for. (optional)</param>
        /// <returns>ApiResponse of Dictionary&lt;string, List&lt;GroupPermissions&gt;&gt;</returns>
        ApiResponse<Dictionary<string, List<GroupPermissions>>> GetUserAllGroupPermissionsWithHttpInfo(string userId, string? groupIds = default);
        /// <summary>
        /// Get User by Username
        /// </summary>
        /// <remarks>
        /// Get public user information about a specific user using their name.  VRChat no longer returns the usernames of other users, and this endpoint now requires admin credentials. [See issue by Tupper for more information](https://github.com/pypy-vrc/VRCX/issues/429).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="username">Username of the user</param>
        /// <returns>UserResponse</returns>
        [Obsolete]
        UserResponse GetUserByName(string username);

        /// <summary>
        /// Get User by Username
        /// </summary>
        /// <remarks>
        /// Get public user information about a specific user using their name.  VRChat no longer returns the usernames of other users, and this endpoint now requires admin credentials. [See issue by Tupper for more information](https://github.com/pypy-vrc/VRCX/issues/429).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="username">Username of the user</param>
        /// <returns>ApiResponse of UserResponse</returns>
        [Obsolete]
        ApiResponse<UserResponse> GetUserByNameWithHttpInfo(string username);
        /// <summary>
        /// Get User Client Config
        /// </summary>
        /// <remarks>
        /// Get the client settings VRChat stores against a user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>UserClientConfig</returns>
        UserClientConfig GetUserClientConfig(string userId);

        /// <summary>
        /// Get User Client Config
        /// </summary>
        /// <remarks>
        /// Get the client settings VRChat stores against a user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of UserClientConfig</returns>
        ApiResponse<UserClientConfig> GetUserClientConfigWithHttpInfo(string userId);
        /// <summary>
        /// Get User Feedback
        /// </summary>
        /// <remarks>
        /// Get user&#39;s submitted feedback. VRChat staff note that [moderation reports](https://vrchat.community/reference/get-moderation-reports) replace the feedback system in [Feedback deprecated](https://github.com/vrchatapi/specification/issues/535), December 5, 2025.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;Feedback&gt;</returns>
        [Obsolete]
        List<Feedback> GetUserFeedback(string userId, string? contentId = default, int? n = default, int? offset = default);

        /// <summary>
        /// Get User Feedback
        /// </summary>
        /// <remarks>
        /// Get user&#39;s submitted feedback. VRChat staff note that [moderation reports](https://vrchat.community/reference/get-moderation-reports) replace the feedback system in [Feedback deprecated](https://github.com/vrchatapi/specification/issues/535), December 5, 2025.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;Feedback&gt;</returns>
        [Obsolete]
        ApiResponse<List<Feedback>> GetUserFeedbackWithHttpInfo(string userId, string? contentId = default, int? n = default, int? offset = default);
        /// <summary>
        /// Get User Group Instances
        /// </summary>
        /// <remarks>
        /// Returns a list of group instances for a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>UserGroupInstanceListResponse</returns>
        UserGroupInstanceListResponse GetUserGroupInstances(string userId);

        /// <summary>
        /// Get User Group Instances
        /// </summary>
        /// <remarks>
        /// Returns a list of group instances for a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of UserGroupInstanceListResponse</returns>
        ApiResponse<UserGroupInstanceListResponse> GetUserGroupInstancesWithHttpInfo(string userId);
        /// <summary>
        /// Get User Group Instances for a specific Group
        /// </summary>
        /// <remarks>
        /// Returns a list of a group&#39;s instances for a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>UserGroupInstanceListResponse</returns>
        UserGroupInstanceListResponse GetUserGroupInstancesForGroup(string userId, string groupId);

        /// <summary>
        /// Get User Group Instances for a specific Group
        /// </summary>
        /// <remarks>
        /// Returns a list of a group&#39;s instances for a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of UserGroupInstanceListResponse</returns>
        ApiResponse<UserGroupInstanceListResponse> GetUserGroupInstancesForGroupWithHttpInfo(string userId, string groupId);
        /// <summary>
        /// Get User Group Requests
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has requested to be invited into.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>List&lt;Group&gt;</returns>
        List<Group> GetUserGroupRequests(string userId);

        /// <summary>
        /// Get User Group Requests
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has requested to be invited into.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        ApiResponse<List<Group>> GetUserGroupRequestsWithHttpInfo(string userId);
        /// <summary>
        /// Get User Groups
        /// </summary>
        /// <remarks>
        /// Get user&#39;s public groups
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>List&lt;LimitedUserGroups&gt;</returns>
        List<LimitedUserGroups> GetUserGroups(string userId);

        /// <summary>
        /// Get User Groups
        /// </summary>
        /// <remarks>
        /// Get user&#39;s public groups
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of List&lt;LimitedUserGroups&gt;</returns>
        ApiResponse<List<LimitedUserGroups>> GetUserGroupsWithHttpInfo(string userId);
        /// <summary>
        /// Get User Note
        /// </summary>
        /// <remarks>
        /// Get a particular user note
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userNoteId">Must be a valid user note ID.</param>
        /// <returns>UserNote</returns>
        UserNote GetUserNote(string userNoteId);

        /// <summary>
        /// Get User Note
        /// </summary>
        /// <remarks>
        /// Get a particular user note
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userNoteId">Must be a valid user note ID.</param>
        /// <returns>ApiResponse of UserNote</returns>
        ApiResponse<UserNote> GetUserNoteWithHttpInfo(string userNoteId);
        /// <summary>
        /// Get User Notes
        /// </summary>
        /// <remarks>
        /// Get recently updated user notes
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;UserNote&gt;</returns>
        List<UserNote> GetUserNotes(int? n = default, int? offset = default);

        /// <summary>
        /// Get User Notes
        /// </summary>
        /// <remarks>
        /// Get recently updated user notes
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;UserNote&gt;</returns>
        ApiResponse<List<UserNote>> GetUserNotesWithHttpInfo(int? n = default, int? offset = default);
        /// <summary>
        /// Get user&#39;s current represented group
        /// </summary>
        /// <remarks>
        /// Returns the current group that the user is currently representing
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>RepresentedGroup</returns>
        RepresentedGroup GetUserRepresentedGroup(string userId);

        /// <summary>
        /// Get user&#39;s current represented group
        /// </summary>
        /// <remarks>
        /// Returns the current group that the user is currently representing
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of RepresentedGroup</returns>
        ApiResponse<RepresentedGroup> GetUserRepresentedGroupWithHttpInfo(string userId);
        /// <summary>
        /// Get User Tutorial Status
        /// </summary>
        /// <remarks>
        /// Gets the status of completed or outstanding tutorials for the specified user. &#x60;tutorialKey&#x60; and &#x60;completed&#x60; describe the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>TutorialStatus</returns>
        TutorialStatus GetUserTutorialStatus(string userId, string? xPlatform = default, string? xStore = default);

        /// <summary>
        /// Get User Tutorial Status
        /// </summary>
        /// <remarks>
        /// Gets the status of completed or outstanding tutorials for the specified user. &#x60;tutorialKey&#x60; and &#x60;completed&#x60; describe the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>ApiResponse of TutorialStatus</returns>
        ApiResponse<TutorialStatus> GetUserTutorialStatusWithHttpInfo(string userId, string? xPlatform = default, string? xStore = default);
        /// <summary>
        /// Remove User Tags
        /// </summary>
        /// <remarks>
        /// Removes tags from the user&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <returns>CurrentUser</returns>
        CurrentUser RemoveTags(string userId, ChangeUserTagsRequest changeUserTagsRequest);

        /// <summary>
        /// Remove User Tags
        /// </summary>
        /// <remarks>
        /// Removes tags from the user&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <returns>ApiResponse of CurrentUser</returns>
        ApiResponse<CurrentUser> RemoveTagsWithHttpInfo(string userId, ChangeUserTagsRequest changeUserTagsRequest);
        /// <summary>
        /// Search All Users
        /// </summary>
        /// <remarks>
        /// Search and list any users by text query
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="search">Searches by &#x60;displayName&#x60;. Will return empty array if search query is empty or missing. (optional)</param>
        /// <param name="developerType">Active user by developer type, none for normal users and internal for moderators (optional)</param>
        /// <param name="sort">The order to return users in. (optional)</param>
        /// <param name="customFields">A comma-separated list of field names. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <returns>List&lt;LimitedUserSearch&gt;</returns>
        List<LimitedUserSearch> SearchUsers(string? search = default, string? developerType = default, UserSearchSort? sort = default, string? customFields = default, bool? fuzzy = default, int? n = default, int? offset = default, bool? isInternalVariant = default);

        /// <summary>
        /// Search All Users
        /// </summary>
        /// <remarks>
        /// Search and list any users by text query
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="search">Searches by &#x60;displayName&#x60;. Will return empty array if search query is empty or missing. (optional)</param>
        /// <param name="developerType">Active user by developer type, none for normal users and internal for moderators (optional)</param>
        /// <param name="sort">The order to return users in. (optional)</param>
        /// <param name="customFields">A comma-separated list of field names. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <returns>ApiResponse of List&lt;LimitedUserSearch&gt;</returns>
        ApiResponse<List<LimitedUserSearch>> SearchUsersWithHttpInfo(string? search = default, string? developerType = default, UserSearchSort? sort = default, string? customFields = default, bool? fuzzy = default, int? n = default, int? offset = default, bool? isInternalVariant = default);
        /// <summary>
        /// Update User Badge
        /// </summary>
        /// <remarks>
        /// Updates a user&#39;s badge
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="badgeId">Must be a valid badge ID.</param>
        /// <param name="updateUserBadgeRequest"></param>
        /// <returns></returns>
        void UpdateBadge(string userId, string badgeId, UpdateUserBadgeRequest updateUserBadgeRequest);

        /// <summary>
        /// Update User Badge
        /// </summary>
        /// <remarks>
        /// Updates a user&#39;s badge
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="badgeId">Must be a valid badge ID.</param>
        /// <param name="updateUserBadgeRequest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> UpdateBadgeWithHttpInfo(string userId, string badgeId, UpdateUserBadgeRequest updateUserBadgeRequest);
        /// <summary>
        /// Update Profile
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s profile. &#x60;pronouns&#x60;, &#x60;status&#x60; and &#x60;statusDescription&#x60; are written through &#x60;updateUser&#x60; instead.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateProfileRequest"> (optional)</param>
        /// <returns>PublicProfile</returns>
        PublicProfile UpdateProfile(string userId, UpdateProfileRequest? updateProfileRequest = default);

        /// <summary>
        /// Update Profile
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s profile. &#x60;pronouns&#x60;, &#x60;status&#x60; and &#x60;statusDescription&#x60; are written through &#x60;updateUser&#x60; instead.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateProfileRequest"> (optional)</param>
        /// <returns>ApiResponse of PublicProfile</returns>
        ApiResponse<PublicProfile> UpdateProfileWithHttpInfo(string userId, UpdateProfileRequest? updateProfileRequest = default);
        /// <summary>
        /// Update Profile Theme
        /// </summary>
        /// <remarks>
        /// Updates a profile theme owned by the current user. Properties left out keep their value.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="updateProfileThemeRequest"> (optional)</param>
        /// <returns>string</returns>
        string UpdateProfileTheme(string themeId, UpdateProfileThemeRequest? updateProfileThemeRequest = default);

        /// <summary>
        /// Update Profile Theme
        /// </summary>
        /// <remarks>
        /// Updates a profile theme owned by the current user. Properties left out keep their value.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="updateProfileThemeRequest"> (optional)</param>
        /// <returns>ApiResponse of string</returns>
        ApiResponse<string> UpdateProfileThemeWithHttpInfo(string themeId, UpdateProfileThemeRequest? updateProfileThemeRequest = default);
        /// <summary>
        /// Update User Info
        /// </summary>
        /// <remarks>
        /// Update a users information such as the email and birthday.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserRequest"> (optional)</param>
        /// <returns>CurrentUser</returns>
        CurrentUser UpdateUser(string userId, UpdateUserRequest? updateUserRequest = default);

        /// <summary>
        /// Update User Info
        /// </summary>
        /// <remarks>
        /// Update a users information such as the email and birthday.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserRequest"> (optional)</param>
        /// <returns>ApiResponse of CurrentUser</returns>
        ApiResponse<CurrentUser> UpdateUserWithHttpInfo(string userId, UpdateUserRequest? updateUserRequest = default);
        /// <summary>
        /// Update User Client Config
        /// </summary>
        /// <remarks>
        /// Update the client settings VRChat stores against a user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserClientConfigRequest"> (optional)</param>
        /// <returns>UserClientConfig</returns>
        UserClientConfig UpdateUserClientConfig(string userId, UpdateUserClientConfigRequest? updateUserClientConfigRequest = default);

        /// <summary>
        /// Update User Client Config
        /// </summary>
        /// <remarks>
        /// Update the client settings VRChat stores against a user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserClientConfigRequest"> (optional)</param>
        /// <returns>ApiResponse of UserClientConfig</returns>
        ApiResponse<UserClientConfig> UpdateUserClientConfigWithHttpInfo(string userId, UpdateUserClientConfigRequest? updateUserClientConfigRequest = default);
        /// <summary>
        /// Update User Note
        /// </summary>
        /// <remarks>
        /// Updates the currently authenticated user&#39;s note on a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserNoteRequest"></param>
        /// <returns>UpdateUserNoteResponse</returns>
        UpdateUserNoteResponse UpdateUserNote(UpdateUserNoteRequest updateUserNoteRequest);

        /// <summary>
        /// Update User Note
        /// </summary>
        /// <remarks>
        /// Updates the currently authenticated user&#39;s note on a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserNoteRequest"></param>
        /// <returns>ApiResponse of UpdateUserNoteResponse</returns>
        ApiResponse<UpdateUserNoteResponse> UpdateUserNoteWithHttpInfo(UpdateUserNoteRequest updateUserNoteRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IUsersApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Add User Tags
        /// </summary>
        /// <remarks>
        /// Adds tags to the user&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        System.Threading.Tasks.Task<CurrentUser> AddTagsAsync(string userId, ChangeUserTagsRequest changeUserTagsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add User Tags
        /// </summary>
        /// <remarks>
        /// Adds tags to the user&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        System.Threading.Tasks.Task<ApiResponse<CurrentUser>> AddTagsWithHttpInfoAsync(string userId, ChangeUserTagsRequest changeUserTagsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check User Persistence Exists
        /// </summary>
        /// <remarks>
        /// Checks whether the user has persistence data for a given world
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task CheckUserPersistenceExistsAsync(string userId, string worldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Check User Persistence Exists
        /// </summary>
        /// <remarks>
        /// Checks whether the user has persistence data for a given world
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> CheckUserPersistenceExistsWithHttpInfoAsync(string userId, string worldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clear User Tutorials
        /// </summary>
        /// <remarks>
        /// Clears every tutorial the user completed on a platform, whatever &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; name, and returns the current user. Tutorials of other kinds, such as &#x60;platform-agnostic:custom:onboarding-tutorial-world:v1&#x60;, stay completed.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        System.Threading.Tasks.Task<CurrentUser> ClearUserTutorialsAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Clear User Tutorials
        /// </summary>
        /// <remarks>
        /// Clears every tutorial the user completed on a platform, whatever &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; name, and returns the current user. Tutorials of other kinds, such as &#x60;platform-agnostic:custom:onboarding-tutorial-world:v1&#x60;, stay completed.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        System.Threading.Tasks.Task<ApiResponse<CurrentUser>> ClearUserTutorialsWithHttpInfoAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Complete User Tutorial
        /// </summary>
        /// <remarks>
        /// Marks the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; completed, and returns the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        System.Threading.Tasks.Task<CurrentUser> CompleteUserTutorialAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Complete User Tutorial
        /// </summary>
        /// <remarks>
        /// Marks the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; completed, and returns the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        System.Threading.Tasks.Task<ApiResponse<CurrentUser>> CompleteUserTutorialWithHttpInfoAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Profile Theme
        /// </summary>
        /// <remarks>
        /// Creates a profile theme owned by the current user. &#x60;updateProfile&#x60; selects it by &#x60;themeId&#x60;, and its response lists the user&#39;s themes.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createProfileThemeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ProfileTheme</returns>
        System.Threading.Tasks.Task<ProfileTheme> CreateProfileThemeAsync(CreateProfileThemeRequest createProfileThemeRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Profile Theme
        /// </summary>
        /// <remarks>
        /// Creates a profile theme owned by the current user. &#x60;updateProfile&#x60; selects it by &#x60;themeId&#x60;, and its response lists the user&#39;s themes.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createProfileThemeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ProfileTheme)</returns>
        System.Threading.Tasks.Task<ApiResponse<ProfileTheme>> CreateProfileThemeWithHttpInfoAsync(CreateProfileThemeRequest createProfileThemeRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete All User Persistence Data
        /// </summary>
        /// <remarks>
        /// Deletes all of the user&#39;s persistence data for every world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task DeleteAllUserPersistenceDataAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete All User Persistence Data
        /// </summary>
        /// <remarks>
        /// Deletes all of the user&#39;s persistence data for every world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteAllUserPersistenceDataWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Profile Theme
        /// </summary>
        /// <remarks>
        /// Deletes a profile theme owned by the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of string</returns>
        System.Threading.Tasks.Task<string> DeleteProfileThemeAsync(string themeId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Profile Theme
        /// </summary>
        /// <remarks>
        /// Deletes a profile theme owned by the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (string)</returns>
        System.Threading.Tasks.Task<ApiResponse<string>> DeleteProfileThemeWithHttpInfoAsync(string themeId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete User Persistence
        /// </summary>
        /// <remarks>
        /// Deletes the user&#39;s persistence data for a given world
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task DeleteUserPersistenceAsync(string userId, string worldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete User Persistence
        /// </summary>
        /// <remarks>
        /// Deletes the user&#39;s persistence data for a given world
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteUserPersistenceWithHttpInfoAsync(string userId, string worldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Age Verification Status
        /// </summary>
        /// <remarks>
        /// Get the currently authenticated user&#39;s age verification status.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AgeVerificationStatusResult</returns>
        System.Threading.Tasks.Task<AgeVerificationStatusResult> GetAgeVerificationStatusAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Age Verification Status
        /// </summary>
        /// <remarks>
        /// Get the currently authenticated user&#39;s age verification status.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AgeVerificationStatusResult)</returns>
        System.Threading.Tasks.Task<ApiResponse<AgeVerificationStatusResult>> GetAgeVerificationStatusWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Group Blocks
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has blocked.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        System.Threading.Tasks.Task<List<Group>> GetBlockedGroupsAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Group Blocks
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has blocked.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Group>>> GetBlockedGroupsWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Group Invited
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has been invited to.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        System.Threading.Tasks.Task<List<Group>> GetInvitedGroupsAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Group Invited
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has been invited to.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Group>>> GetInvitedGroupsWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Mutual Friends
        /// </summary>
        /// <remarks>
        /// Gets a list of mutual friends between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;MutualFriend&gt;</returns>
        System.Threading.Tasks.Task<List<MutualFriend>> GetMutualFriendsAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Mutual Friends
        /// </summary>
        /// <remarks>
        /// Gets a list of mutual friends between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;MutualFriend&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<MutualFriend>>> GetMutualFriendsWithHttpInfoAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Mutual Groups
        /// </summary>
        /// <remarks>
        /// Gets a list of mutual groups between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedUserGroups&gt;</returns>
        System.Threading.Tasks.Task<List<LimitedUserGroups>> GetMutualGroupsAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Mutual Groups
        /// </summary>
        /// <remarks>
        /// Gets a list of mutual groups between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedUserGroups&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<LimitedUserGroups>>> GetMutualGroupsWithHttpInfoAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Mutuals
        /// </summary>
        /// <remarks>
        /// Gets the counts of mutuals between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Mutuals</returns>
        System.Threading.Tasks.Task<Mutuals> GetMutualsAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Mutuals
        /// </summary>
        /// <remarks>
        /// Gets the counts of mutuals between the logged in user and the specified user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Mutuals)</returns>
        System.Threading.Tasks.Task<ApiResponse<Mutuals>> GetMutualsWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Private Profile
        /// </summary>
        /// <remarks>
        /// Get profile information visible to the currently authenticated user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PrivateProfile</returns>
        System.Threading.Tasks.Task<PrivateProfile> GetPrivateProfileAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Private Profile
        /// </summary>
        /// <remarks>
        /// Get profile information visible to the currently authenticated user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PrivateProfile)</returns>
        System.Threading.Tasks.Task<ApiResponse<PrivateProfile>> GetPrivateProfileWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Public Profile
        /// </summary>
        /// <remarks>
        /// Get a user&#39;s public profile information.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="asSelf">Include the properties VRChat shows a user on their own profile. Ignored for any other user. (optional)</param>
        /// <param name="withGroupsAndWorlds">Include &#x60;groups&#x60;, &#x60;publicWorlds&#x60;, &#x60;totalPublicWorldsCount&#x60; and &#x60;worldFavoriteLists&#x60; in the response. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PublicProfile</returns>
        System.Threading.Tasks.Task<PublicProfile> GetPublicProfileAsync(string userId, bool? asSelf = default, bool? withGroupsAndWorlds = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Public Profile
        /// </summary>
        /// <remarks>
        /// Get a user&#39;s public profile information.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="asSelf">Include the properties VRChat shows a user on their own profile. Ignored for any other user. (optional)</param>
        /// <param name="withGroupsAndWorlds">Include &#x60;groups&#x60;, &#x60;publicWorlds&#x60;, &#x60;totalPublicWorldsCount&#x60; and &#x60;worldFavoriteLists&#x60; in the response. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PublicProfile)</returns>
        System.Threading.Tasks.Task<ApiResponse<PublicProfile>> GetPublicProfileWithHttpInfoAsync(string userId, bool? asSelf = default, bool? withGroupsAndWorlds = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User by ID
        /// </summary>
        /// <remarks>
        /// Get public user information about a specific user using their ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserResponse</returns>
        System.Threading.Tasks.Task<UserResponse> GetUserAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User by ID
        /// </summary>
        /// <remarks>
        /// Get public user information about a specific user using their ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserResponse)</returns>
        System.Threading.Tasks.Task<ApiResponse<UserResponse>> GetUserWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get user&#39;s permissions for all joined groups.
        /// </summary>
        /// <remarks>
        /// Returns a mapping of GroupIDs to arrays of GroupPermissions.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupIds">Comma-separated (no spaces!) list of GroupIDs to retrieve permissions for. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dictionary&lt;string, List&lt;GroupPermissions&gt;&gt;</returns>
        System.Threading.Tasks.Task<Dictionary<string, List<GroupPermissions>>> GetUserAllGroupPermissionsAsync(string userId, string? groupIds = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get user&#39;s permissions for all joined groups.
        /// </summary>
        /// <remarks>
        /// Returns a mapping of GroupIDs to arrays of GroupPermissions.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupIds">Comma-separated (no spaces!) list of GroupIDs to retrieve permissions for. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dictionary&lt;string, List&lt;GroupPermissions&gt;&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<Dictionary<string, List<GroupPermissions>>>> GetUserAllGroupPermissionsWithHttpInfoAsync(string userId, string? groupIds = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User by Username
        /// </summary>
        /// <remarks>
        /// Get public user information about a specific user using their name.  VRChat no longer returns the usernames of other users, and this endpoint now requires admin credentials. [See issue by Tupper for more information](https://github.com/pypy-vrc/VRCX/issues/429).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="username">Username of the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserResponse</returns>
        [Obsolete]
        System.Threading.Tasks.Task<UserResponse> GetUserByNameAsync(string username, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User by Username
        /// </summary>
        /// <remarks>
        /// Get public user information about a specific user using their name.  VRChat no longer returns the usernames of other users, and this endpoint now requires admin credentials. [See issue by Tupper for more information](https://github.com/pypy-vrc/VRCX/issues/429).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="username">Username of the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserResponse)</returns>
        [Obsolete]
        System.Threading.Tasks.Task<ApiResponse<UserResponse>> GetUserByNameWithHttpInfoAsync(string username, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Client Config
        /// </summary>
        /// <remarks>
        /// Get the client settings VRChat stores against a user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserClientConfig</returns>
        System.Threading.Tasks.Task<UserClientConfig> GetUserClientConfigAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Client Config
        /// </summary>
        /// <remarks>
        /// Get the client settings VRChat stores against a user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserClientConfig)</returns>
        System.Threading.Tasks.Task<ApiResponse<UserClientConfig>> GetUserClientConfigWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Feedback
        /// </summary>
        /// <remarks>
        /// Get user&#39;s submitted feedback. VRChat staff note that [moderation reports](https://vrchat.community/reference/get-moderation-reports) replace the feedback system in [Feedback deprecated](https://github.com/vrchatapi/specification/issues/535), December 5, 2025.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Feedback&gt;</returns>
        [Obsolete]
        System.Threading.Tasks.Task<List<Feedback>> GetUserFeedbackAsync(string userId, string? contentId = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Feedback
        /// </summary>
        /// <remarks>
        /// Get user&#39;s submitted feedback. VRChat staff note that [moderation reports](https://vrchat.community/reference/get-moderation-reports) replace the feedback system in [Feedback deprecated](https://github.com/vrchatapi/specification/issues/535), December 5, 2025.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Feedback&gt;)</returns>
        [Obsolete]
        System.Threading.Tasks.Task<ApiResponse<List<Feedback>>> GetUserFeedbackWithHttpInfoAsync(string userId, string? contentId = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Group Instances
        /// </summary>
        /// <remarks>
        /// Returns a list of group instances for a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserGroupInstanceListResponse</returns>
        System.Threading.Tasks.Task<UserGroupInstanceListResponse> GetUserGroupInstancesAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Group Instances
        /// </summary>
        /// <remarks>
        /// Returns a list of group instances for a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserGroupInstanceListResponse)</returns>
        System.Threading.Tasks.Task<ApiResponse<UserGroupInstanceListResponse>> GetUserGroupInstancesWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Group Instances for a specific Group
        /// </summary>
        /// <remarks>
        /// Returns a list of a group&#39;s instances for a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserGroupInstanceListResponse</returns>
        System.Threading.Tasks.Task<UserGroupInstanceListResponse> GetUserGroupInstancesForGroupAsync(string userId, string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Group Instances for a specific Group
        /// </summary>
        /// <remarks>
        /// Returns a list of a group&#39;s instances for a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserGroupInstanceListResponse)</returns>
        System.Threading.Tasks.Task<ApiResponse<UserGroupInstanceListResponse>> GetUserGroupInstancesForGroupWithHttpInfoAsync(string userId, string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Group Requests
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has requested to be invited into.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        System.Threading.Tasks.Task<List<Group>> GetUserGroupRequestsAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Group Requests
        /// </summary>
        /// <remarks>
        /// Returns a list of Groups the user has requested to be invited into.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Group>>> GetUserGroupRequestsWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Groups
        /// </summary>
        /// <remarks>
        /// Get user&#39;s public groups
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedUserGroups&gt;</returns>
        System.Threading.Tasks.Task<List<LimitedUserGroups>> GetUserGroupsAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Groups
        /// </summary>
        /// <remarks>
        /// Get user&#39;s public groups
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedUserGroups&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<LimitedUserGroups>>> GetUserGroupsWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Note
        /// </summary>
        /// <remarks>
        /// Get a particular user note
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userNoteId">Must be a valid user note ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserNote</returns>
        System.Threading.Tasks.Task<UserNote> GetUserNoteAsync(string userNoteId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Note
        /// </summary>
        /// <remarks>
        /// Get a particular user note
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userNoteId">Must be a valid user note ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserNote)</returns>
        System.Threading.Tasks.Task<ApiResponse<UserNote>> GetUserNoteWithHttpInfoAsync(string userNoteId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Notes
        /// </summary>
        /// <remarks>
        /// Get recently updated user notes
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;UserNote&gt;</returns>
        System.Threading.Tasks.Task<List<UserNote>> GetUserNotesAsync(int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Notes
        /// </summary>
        /// <remarks>
        /// Get recently updated user notes
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;UserNote&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<UserNote>>> GetUserNotesWithHttpInfoAsync(int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get user&#39;s current represented group
        /// </summary>
        /// <remarks>
        /// Returns the current group that the user is currently representing
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RepresentedGroup</returns>
        System.Threading.Tasks.Task<RepresentedGroup> GetUserRepresentedGroupAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get user&#39;s current represented group
        /// </summary>
        /// <remarks>
        /// Returns the current group that the user is currently representing
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RepresentedGroup)</returns>
        System.Threading.Tasks.Task<ApiResponse<RepresentedGroup>> GetUserRepresentedGroupWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Tutorial Status
        /// </summary>
        /// <remarks>
        /// Gets the status of completed or outstanding tutorials for the specified user. &#x60;tutorialKey&#x60; and &#x60;completed&#x60; describe the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TutorialStatus</returns>
        System.Threading.Tasks.Task<TutorialStatus> GetUserTutorialStatusAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get User Tutorial Status
        /// </summary>
        /// <remarks>
        /// Gets the status of completed or outstanding tutorials for the specified user. &#x60;tutorialKey&#x60; and &#x60;completed&#x60; describe the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TutorialStatus)</returns>
        System.Threading.Tasks.Task<ApiResponse<TutorialStatus>> GetUserTutorialStatusWithHttpInfoAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove User Tags
        /// </summary>
        /// <remarks>
        /// Removes tags from the user&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        System.Threading.Tasks.Task<CurrentUser> RemoveTagsAsync(string userId, ChangeUserTagsRequest changeUserTagsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove User Tags
        /// </summary>
        /// <remarks>
        /// Removes tags from the user&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        System.Threading.Tasks.Task<ApiResponse<CurrentUser>> RemoveTagsWithHttpInfoAsync(string userId, ChangeUserTagsRequest changeUserTagsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search All Users
        /// </summary>
        /// <remarks>
        /// Search and list any users by text query
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="search">Searches by &#x60;displayName&#x60;. Will return empty array if search query is empty or missing. (optional)</param>
        /// <param name="developerType">Active user by developer type, none for normal users and internal for moderators (optional)</param>
        /// <param name="sort">The order to return users in. (optional)</param>
        /// <param name="customFields">A comma-separated list of field names. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedUserSearch&gt;</returns>
        System.Threading.Tasks.Task<List<LimitedUserSearch>> SearchUsersAsync(string? search = default, string? developerType = default, UserSearchSort? sort = default, string? customFields = default, bool? fuzzy = default, int? n = default, int? offset = default, bool? isInternalVariant = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search All Users
        /// </summary>
        /// <remarks>
        /// Search and list any users by text query
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="search">Searches by &#x60;displayName&#x60;. Will return empty array if search query is empty or missing. (optional)</param>
        /// <param name="developerType">Active user by developer type, none for normal users and internal for moderators (optional)</param>
        /// <param name="sort">The order to return users in. (optional)</param>
        /// <param name="customFields">A comma-separated list of field names. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedUserSearch&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<LimitedUserSearch>>> SearchUsersWithHttpInfoAsync(string? search = default, string? developerType = default, UserSearchSort? sort = default, string? customFields = default, bool? fuzzy = default, int? n = default, int? offset = default, bool? isInternalVariant = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update User Badge
        /// </summary>
        /// <remarks>
        /// Updates a user&#39;s badge
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="badgeId">Must be a valid badge ID.</param>
        /// <param name="updateUserBadgeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task UpdateBadgeAsync(string userId, string badgeId, UpdateUserBadgeRequest updateUserBadgeRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update User Badge
        /// </summary>
        /// <remarks>
        /// Updates a user&#39;s badge
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="badgeId">Must be a valid badge ID.</param>
        /// <param name="updateUserBadgeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> UpdateBadgeWithHttpInfoAsync(string userId, string badgeId, UpdateUserBadgeRequest updateUserBadgeRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Profile
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s profile. &#x60;pronouns&#x60;, &#x60;status&#x60; and &#x60;statusDescription&#x60; are written through &#x60;updateUser&#x60; instead.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateProfileRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PublicProfile</returns>
        System.Threading.Tasks.Task<PublicProfile> UpdateProfileAsync(string userId, UpdateProfileRequest? updateProfileRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Profile
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s profile. &#x60;pronouns&#x60;, &#x60;status&#x60; and &#x60;statusDescription&#x60; are written through &#x60;updateUser&#x60; instead.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateProfileRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PublicProfile)</returns>
        System.Threading.Tasks.Task<ApiResponse<PublicProfile>> UpdateProfileWithHttpInfoAsync(string userId, UpdateProfileRequest? updateProfileRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Profile Theme
        /// </summary>
        /// <remarks>
        /// Updates a profile theme owned by the current user. Properties left out keep their value.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="updateProfileThemeRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of string</returns>
        System.Threading.Tasks.Task<string> UpdateProfileThemeAsync(string themeId, UpdateProfileThemeRequest? updateProfileThemeRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Profile Theme
        /// </summary>
        /// <remarks>
        /// Updates a profile theme owned by the current user. Properties left out keep their value.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="updateProfileThemeRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (string)</returns>
        System.Threading.Tasks.Task<ApiResponse<string>> UpdateProfileThemeWithHttpInfoAsync(string themeId, UpdateProfileThemeRequest? updateProfileThemeRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update User Info
        /// </summary>
        /// <remarks>
        /// Update a users information such as the email and birthday.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        System.Threading.Tasks.Task<CurrentUser> UpdateUserAsync(string userId, UpdateUserRequest? updateUserRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update User Info
        /// </summary>
        /// <remarks>
        /// Update a users information such as the email and birthday.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        System.Threading.Tasks.Task<ApiResponse<CurrentUser>> UpdateUserWithHttpInfoAsync(string userId, UpdateUserRequest? updateUserRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update User Client Config
        /// </summary>
        /// <remarks>
        /// Update the client settings VRChat stores against a user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserClientConfigRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserClientConfig</returns>
        System.Threading.Tasks.Task<UserClientConfig> UpdateUserClientConfigAsync(string userId, UpdateUserClientConfigRequest? updateUserClientConfigRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update User Client Config
        /// </summary>
        /// <remarks>
        /// Update the client settings VRChat stores against a user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserClientConfigRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserClientConfig)</returns>
        System.Threading.Tasks.Task<ApiResponse<UserClientConfig>> UpdateUserClientConfigWithHttpInfoAsync(string userId, UpdateUserClientConfigRequest? updateUserClientConfigRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update User Note
        /// </summary>
        /// <remarks>
        /// Updates the currently authenticated user&#39;s note on a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserNoteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UpdateUserNoteResponse</returns>
        System.Threading.Tasks.Task<UpdateUserNoteResponse> UpdateUserNoteAsync(UpdateUserNoteRequest updateUserNoteRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update User Note
        /// </summary>
        /// <remarks>
        /// Updates the currently authenticated user&#39;s note on a user
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserNoteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UpdateUserNoteResponse)</returns>
        System.Threading.Tasks.Task<ApiResponse<UpdateUserNoteResponse>> UpdateUserNoteWithHttpInfoAsync(UpdateUserNoteRequest updateUserNoteRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IUsersApi : IUsersApiSync, IUsersApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class UsersApi : IDisposable, IUsersApi
    {
        private VRChat.API.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public UsersApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public UsersApi(string basePath)
        {
            this.Configuration = VRChat.API.Client.Configuration.MergeConfigurations(
                VRChat.API.Client.GlobalConfiguration.Instance,
                new VRChat.API.Client.Configuration { BasePath = basePath }
            );
            this.ApiClient = new VRChat.API.Client.ApiClient(this.Configuration.BasePath);
            this.Client =  this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            this.ExceptionFactory = VRChat.API.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public UsersApi(VRChat.API.Client.Configuration configuration)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Configuration = VRChat.API.Client.Configuration.MergeConfigurations(
                VRChat.API.Client.GlobalConfiguration.Instance,
                configuration
            );
            this.ApiClient = new VRChat.API.Client.ApiClient(this.Configuration.BasePath);
            this.Client = this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            ExceptionFactory = VRChat.API.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public UsersApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public UsersApi(HttpClient client, string basePath, HttpClientHandler handler = null)
        {
            if (client == null) throw new ArgumentNullException("client");

            this.Configuration = VRChat.API.Client.Configuration.MergeConfigurations(
                VRChat.API.Client.GlobalConfiguration.Instance,
                new VRChat.API.Client.Configuration { BasePath = basePath }
            );
            this.ApiClient = new VRChat.API.Client.ApiClient(client, this.Configuration.BasePath, handler);
            this.Client =  this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            this.ExceptionFactory = VRChat.API.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersApi"/> class using Configuration object.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public UsersApi(HttpClient client, VRChat.API.Client.Configuration configuration, HttpClientHandler handler = null)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");
            if (client == null) throw new ArgumentNullException("client");

            this.Configuration = VRChat.API.Client.Configuration.MergeConfigurations(
                VRChat.API.Client.GlobalConfiguration.Instance,
                configuration
            );
            this.ApiClient = new VRChat.API.Client.ApiClient(client, this.Configuration.BasePath, handler);
            this.Client = this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            ExceptionFactory = VRChat.API.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public UsersApi(VRChat.API.Client.ISynchronousClient client, VRChat.API.Client.IAsynchronousClient asyncClient, VRChat.API.Client.IReadableConfiguration configuration)
        {
            if (client == null) throw new ArgumentNullException("client");
            if (asyncClient == null) throw new ArgumentNullException("asyncClient");
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Client = client;
            this.AsynchronousClient = asyncClient;
            this.Configuration = configuration;
            this.ExceptionFactory = VRChat.API.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Disposes resources if they were created by us
        /// </summary>
        public void Dispose()
        {
            this.ApiClient?.Dispose();
        }

        /// <summary>
        /// Holds the ApiClient if created
        /// </summary>
        public VRChat.API.Client.ApiClient ApiClient { get; set; } = null;

        /// <summary>
        /// The client for accessing this underlying API asynchronously.
        /// </summary>
        public VRChat.API.Client.IAsynchronousClient AsynchronousClient { get; set; }

        /// <summary>
        /// The client for accessing this underlying API synchronously.
        /// </summary>
        public VRChat.API.Client.ISynchronousClient Client { get; set; }

        /// <summary>
        /// Gets the base path of the API client.
        /// </summary>
        /// <value>The base path</value>
        public string GetBasePath()
        {
            return this.Configuration.BasePath;
        }

        /// <summary>
        /// Gets or sets the configuration object
        /// </summary>
        /// <value>An instance of the Configuration</value>
        public VRChat.API.Client.IReadableConfiguration Configuration { get; set; }

        /// <summary>
        /// Provides a factory method hook for the creation of exceptions.
        /// </summary>
        public VRChat.API.Client.ExceptionFactory ExceptionFactory
        {
            get
            {
                if (_exceptionFactory != null && _exceptionFactory.GetInvocationList().Length > 1)
                {
                    throw new InvalidOperationException("Multicast delegate for ExceptionFactory is unsupported.");
                }
                return _exceptionFactory;
            }
            set { _exceptionFactory = value; }
        }

        /// <summary>
        /// Add User Tags Adds tags to the user&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <returns>CurrentUser</returns>
        public CurrentUser AddTags(string userId, ChangeUserTagsRequest changeUserTagsRequest)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = AddTagsWithHttpInfo(userId, changeUserTagsRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddTags", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add User Tags Adds tags to the user&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <returns>ApiResponse of CurrentUser</returns>
        public VRChat.API.Client.ApiResponse<CurrentUser> AddTagsWithHttpInfo(string userId, ChangeUserTagsRequest changeUserTagsRequest)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->AddTags");

            // verify the required parameter 'changeUserTagsRequest' is set
            if (changeUserTagsRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'changeUserTagsRequest' when calling UsersApi->AddTags");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = changeUserTagsRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<CurrentUser>("/users/{userId}/addTags", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Add User Tags Adds tags to the user&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        public async System.Threading.Tasks.Task<CurrentUser> AddTagsAsync(string userId, ChangeUserTagsRequest changeUserTagsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = await AddTagsWithHttpInfoAsync(userId, changeUserTagsRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddTags", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add User Tags Adds tags to the user&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CurrentUser>> AddTagsWithHttpInfoAsync(string userId, ChangeUserTagsRequest changeUserTagsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->AddTags");

            // verify the required parameter 'changeUserTagsRequest' is set
            if (changeUserTagsRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'changeUserTagsRequest' when calling UsersApi->AddTags");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = changeUserTagsRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<CurrentUser>("/users/{userId}/addTags", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Check User Persistence Exists Checks whether the user has persistence data for a given world
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns></returns>
        public void CheckUserPersistenceExists(string userId, string worldId)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = CheckUserPersistenceExistsWithHttpInfo(userId, worldId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CheckUserPersistenceExists", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Check User Persistence Exists Checks whether the user has persistence data for a given world
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> CheckUserPersistenceExistsWithHttpInfo(string userId, string worldId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->CheckUserPersistenceExists");

            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling UsersApi->CheckUserPersistenceExists");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<Object>("/users/{userId}/{worldId}/persist/exists", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Check User Persistence Exists Checks whether the user has persistence data for a given world
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task CheckUserPersistenceExistsAsync(string userId, string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await CheckUserPersistenceExistsWithHttpInfoAsync(userId, worldId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CheckUserPersistenceExists", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Check User Persistence Exists Checks whether the user has persistence data for a given world
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> CheckUserPersistenceExistsWithHttpInfoAsync(string userId, string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->CheckUserPersistenceExists");

            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling UsersApi->CheckUserPersistenceExists");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/users/{userId}/{worldId}/persist/exists", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Clear User Tutorials Clears every tutorial the user completed on a platform, whatever &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; name, and returns the current user. Tutorials of other kinds, such as &#x60;platform-agnostic:custom:onboarding-tutorial-world:v1&#x60;, stay completed.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>CurrentUser</returns>
        public CurrentUser ClearUserTutorials(string userId, string? xPlatform = default, string? xStore = default)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = ClearUserTutorialsWithHttpInfo(userId, xPlatform, xStore);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ClearUserTutorials", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Clear User Tutorials Clears every tutorial the user completed on a platform, whatever &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; name, and returns the current user. Tutorials of other kinds, such as &#x60;platform-agnostic:custom:onboarding-tutorial-world:v1&#x60;, stay completed.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>ApiResponse of CurrentUser</returns>
        public VRChat.API.Client.ApiResponse<CurrentUser> ClearUserTutorialsWithHttpInfo(string userId, string? xPlatform = default, string? xStore = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->ClearUserTutorials");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (xPlatform != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Platform", VRChat.API.Client.ClientUtils.ParameterToString(xPlatform)); // header parameter
            }
            if (xStore != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Store", VRChat.API.Client.ClientUtils.ParameterToString(xStore)); // header parameter
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<CurrentUser>("/users/{userId}/tutorial", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Clear User Tutorials Clears every tutorial the user completed on a platform, whatever &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; name, and returns the current user. Tutorials of other kinds, such as &#x60;platform-agnostic:custom:onboarding-tutorial-world:v1&#x60;, stay completed.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        public async System.Threading.Tasks.Task<CurrentUser> ClearUserTutorialsAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = await ClearUserTutorialsWithHttpInfoAsync(userId, xPlatform, xStore, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ClearUserTutorials", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Clear User Tutorials Clears every tutorial the user completed on a platform, whatever &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; name, and returns the current user. Tutorials of other kinds, such as &#x60;platform-agnostic:custom:onboarding-tutorial-world:v1&#x60;, stay completed.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CurrentUser>> ClearUserTutorialsWithHttpInfoAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->ClearUserTutorials");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (xPlatform != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Platform", VRChat.API.Client.ClientUtils.ParameterToString(xPlatform)); // header parameter
            }
            if (xStore != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Store", VRChat.API.Client.ClientUtils.ParameterToString(xStore)); // header parameter
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<CurrentUser>("/users/{userId}/tutorial", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Complete User Tutorial Marks the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; completed, and returns the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>CurrentUser</returns>
        public CurrentUser CompleteUserTutorial(string userId, string? xPlatform = default, string? xStore = default)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = CompleteUserTutorialWithHttpInfo(userId, xPlatform, xStore);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CompleteUserTutorial", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Complete User Tutorial Marks the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; completed, and returns the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>ApiResponse of CurrentUser</returns>
        public VRChat.API.Client.ApiResponse<CurrentUser> CompleteUserTutorialWithHttpInfo(string userId, string? xPlatform = default, string? xStore = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->CompleteUserTutorial");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (xPlatform != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Platform", VRChat.API.Client.ClientUtils.ParameterToString(xPlatform)); // header parameter
            }
            if (xStore != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Store", VRChat.API.Client.ClientUtils.ParameterToString(xStore)); // header parameter
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<CurrentUser>("/users/{userId}/tutorial", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Complete User Tutorial Marks the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; completed, and returns the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        public async System.Threading.Tasks.Task<CurrentUser> CompleteUserTutorialAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = await CompleteUserTutorialWithHttpInfoAsync(userId, xPlatform, xStore, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CompleteUserTutorial", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Complete User Tutorial Marks the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60; completed, and returns the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CurrentUser>> CompleteUserTutorialWithHttpInfoAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->CompleteUserTutorial");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (xPlatform != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Platform", VRChat.API.Client.ClientUtils.ParameterToString(xPlatform)); // header parameter
            }
            if (xStore != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Store", VRChat.API.Client.ClientUtils.ParameterToString(xStore)); // header parameter
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<CurrentUser>("/users/{userId}/tutorial", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Create Profile Theme Creates a profile theme owned by the current user. &#x60;updateProfile&#x60; selects it by &#x60;themeId&#x60;, and its response lists the user&#39;s themes.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createProfileThemeRequest"></param>
        /// <returns>ProfileTheme</returns>
        public ProfileTheme CreateProfileTheme(CreateProfileThemeRequest createProfileThemeRequest)
        {
            VRChat.API.Client.ApiResponse<ProfileTheme> localVarResponse = CreateProfileThemeWithHttpInfo(createProfileThemeRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateProfileTheme", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create Profile Theme Creates a profile theme owned by the current user. &#x60;updateProfile&#x60; selects it by &#x60;themeId&#x60;, and its response lists the user&#39;s themes.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createProfileThemeRequest"></param>
        /// <returns>ApiResponse of ProfileTheme</returns>
        public VRChat.API.Client.ApiResponse<ProfileTheme> CreateProfileThemeWithHttpInfo(CreateProfileThemeRequest createProfileThemeRequest)
        {
            // verify the required parameter 'createProfileThemeRequest' is set
            if (createProfileThemeRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createProfileThemeRequest' when calling UsersApi->CreateProfileTheme");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = createProfileThemeRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<ProfileTheme>("/profile/theme", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<ProfileTheme>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(ProfileTheme), ex.Message);
            }
        }

        /// <summary>
        /// Create Profile Theme Creates a profile theme owned by the current user. &#x60;updateProfile&#x60; selects it by &#x60;themeId&#x60;, and its response lists the user&#39;s themes.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createProfileThemeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ProfileTheme</returns>
        public async System.Threading.Tasks.Task<ProfileTheme> CreateProfileThemeAsync(CreateProfileThemeRequest createProfileThemeRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<ProfileTheme> localVarResponse = await CreateProfileThemeWithHttpInfoAsync(createProfileThemeRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateProfileTheme", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create Profile Theme Creates a profile theme owned by the current user. &#x60;updateProfile&#x60; selects it by &#x60;themeId&#x60;, and its response lists the user&#39;s themes.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createProfileThemeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ProfileTheme)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<ProfileTheme>> CreateProfileThemeWithHttpInfoAsync(CreateProfileThemeRequest createProfileThemeRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createProfileThemeRequest' is set
            if (createProfileThemeRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createProfileThemeRequest' when calling UsersApi->CreateProfileTheme");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = createProfileThemeRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<ProfileTheme>("/profile/theme", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<ProfileTheme>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(ProfileTheme), ex.Message);
            }
        }

        /// <summary>
        /// Delete All User Persistence Data Deletes all of the user&#39;s persistence data for every world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns></returns>
        public void DeleteAllUserPersistenceData(string userId)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = DeleteAllUserPersistenceDataWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAllUserPersistenceData", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Delete All User Persistence Data Deletes all of the user&#39;s persistence data for every world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> DeleteAllUserPersistenceDataWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->DeleteAllUserPersistenceData");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<Object>("/users/{userId}/persist", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Delete All User Persistence Data Deletes all of the user&#39;s persistence data for every world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task DeleteAllUserPersistenceDataAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await DeleteAllUserPersistenceDataWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAllUserPersistenceData", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Delete All User Persistence Data Deletes all of the user&#39;s persistence data for every world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> DeleteAllUserPersistenceDataWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->DeleteAllUserPersistenceData");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/users/{userId}/persist", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Delete Profile Theme Deletes a profile theme owned by the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <returns>string</returns>
        public string DeleteProfileTheme(string themeId)
        {
            VRChat.API.Client.ApiResponse<string> localVarResponse = DeleteProfileThemeWithHttpInfo(themeId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteProfileTheme", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Profile Theme Deletes a profile theme owned by the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <returns>ApiResponse of string</returns>
        public VRChat.API.Client.ApiResponse<string> DeleteProfileThemeWithHttpInfo(string themeId)
        {
            // verify the required parameter 'themeId' is set
            if (themeId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'themeId' when calling UsersApi->DeleteProfileTheme");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "text/plain",
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("themeId", VRChat.API.Client.ClientUtils.ParameterToString(themeId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<string>("/profile/theme/{themeId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<string>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(string), ex.Message);
            }
        }

        /// <summary>
        /// Delete Profile Theme Deletes a profile theme owned by the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of string</returns>
        public async System.Threading.Tasks.Task<string> DeleteProfileThemeAsync(string themeId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<string> localVarResponse = await DeleteProfileThemeWithHttpInfoAsync(themeId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteProfileTheme", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Profile Theme Deletes a profile theme owned by the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (string)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<string>> DeleteProfileThemeWithHttpInfoAsync(string themeId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'themeId' is set
            if (themeId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'themeId' when calling UsersApi->DeleteProfileTheme");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "text/plain",
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("themeId", VRChat.API.Client.ClientUtils.ParameterToString(themeId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<string>("/profile/theme/{themeId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<string>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(string), ex.Message);
            }
        }

        /// <summary>
        /// Delete User Persistence Deletes the user&#39;s persistence data for a given world
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns></returns>
        public void DeleteUserPersistence(string userId, string worldId)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = DeleteUserPersistenceWithHttpInfo(userId, worldId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteUserPersistence", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Delete User Persistence Deletes the user&#39;s persistence data for a given world
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> DeleteUserPersistenceWithHttpInfo(string userId, string worldId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->DeleteUserPersistence");

            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling UsersApi->DeleteUserPersistence");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<Object>("/users/{userId}/{worldId}/persist", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Delete User Persistence Deletes the user&#39;s persistence data for a given world
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task DeleteUserPersistenceAsync(string userId, string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await DeleteUserPersistenceWithHttpInfoAsync(userId, worldId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteUserPersistence", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Delete User Persistence Deletes the user&#39;s persistence data for a given world
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> DeleteUserPersistenceWithHttpInfoAsync(string userId, string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->DeleteUserPersistence");

            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling UsersApi->DeleteUserPersistence");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/users/{userId}/{worldId}/persist", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Get Age Verification Status Get the currently authenticated user&#39;s age verification status.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>AgeVerificationStatusResult</returns>
        public AgeVerificationStatusResult GetAgeVerificationStatus()
        {
            VRChat.API.Client.ApiResponse<AgeVerificationStatusResult> localVarResponse = GetAgeVerificationStatusWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAgeVerificationStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Age Verification Status Get the currently authenticated user&#39;s age verification status.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of AgeVerificationStatusResult</returns>
        public VRChat.API.Client.ApiResponse<AgeVerificationStatusResult> GetAgeVerificationStatusWithHttpInfo()
        {
            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);


            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<AgeVerificationStatusResult>("/ageVerification/status", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<AgeVerificationStatusResult>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(AgeVerificationStatusResult), ex.Message);
            }
        }

        /// <summary>
        /// Get Age Verification Status Get the currently authenticated user&#39;s age verification status.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AgeVerificationStatusResult</returns>
        public async System.Threading.Tasks.Task<AgeVerificationStatusResult> GetAgeVerificationStatusAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<AgeVerificationStatusResult> localVarResponse = await GetAgeVerificationStatusWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAgeVerificationStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Age Verification Status Get the currently authenticated user&#39;s age verification status.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AgeVerificationStatusResult)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<AgeVerificationStatusResult>> GetAgeVerificationStatusWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
        {

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);


            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<AgeVerificationStatusResult>("/ageVerification/status", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<AgeVerificationStatusResult>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(AgeVerificationStatusResult), ex.Message);
            }
        }

        /// <summary>
        /// Get User Group Blocks Returns a list of Groups the user has blocked.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>List&lt;Group&gt;</returns>
        public List<Group> GetBlockedGroups(string userId)
        {
            VRChat.API.Client.ApiResponse<List<Group>> localVarResponse = GetBlockedGroupsWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBlockedGroups", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Group Blocks Returns a list of Groups the user has blocked.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<Group>> GetBlockedGroupsWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetBlockedGroups");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<List<Group>>("/users/{userId}/groups/userblocked", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Group>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Group>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Group Blocks Returns a list of Groups the user has blocked.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        public async System.Threading.Tasks.Task<List<Group>> GetBlockedGroupsAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<Group>> localVarResponse = await GetBlockedGroupsWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBlockedGroups", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Group Blocks Returns a list of Groups the user has blocked.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<Group>>> GetBlockedGroupsWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetBlockedGroups");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<Group>>("/users/{userId}/groups/userblocked", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Group>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Group>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Group Invited Returns a list of Groups the user has been invited to.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>List&lt;Group&gt;</returns>
        public List<Group> GetInvitedGroups(string userId)
        {
            VRChat.API.Client.ApiResponse<List<Group>> localVarResponse = GetInvitedGroupsWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetInvitedGroups", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Group Invited Returns a list of Groups the user has been invited to.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<Group>> GetInvitedGroupsWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetInvitedGroups");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<List<Group>>("/users/{userId}/groups/invited", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Group>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Group>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Group Invited Returns a list of Groups the user has been invited to.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        public async System.Threading.Tasks.Task<List<Group>> GetInvitedGroupsAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<Group>> localVarResponse = await GetInvitedGroupsWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetInvitedGroups", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Group Invited Returns a list of Groups the user has been invited to.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<Group>>> GetInvitedGroupsWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetInvitedGroups");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<Group>>("/users/{userId}/groups/invited", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Group>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Group>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Mutual Friends Gets a list of mutual friends between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;MutualFriend&gt;</returns>
        public List<MutualFriend> GetMutualFriends(string userId, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<MutualFriend>> localVarResponse = GetMutualFriendsWithHttpInfo(userId, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetMutualFriends", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Mutual Friends Gets a list of mutual friends between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;MutualFriend&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<MutualFriend>> GetMutualFriendsWithHttpInfo(string userId, int? n = default, int? offset = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetMutualFriends");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<List<MutualFriend>>("/users/{userId}/mutuals/friends", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<MutualFriend>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<MutualFriend>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Mutual Friends Gets a list of mutual friends between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;MutualFriend&gt;</returns>
        public async System.Threading.Tasks.Task<List<MutualFriend>> GetMutualFriendsAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<MutualFriend>> localVarResponse = await GetMutualFriendsWithHttpInfoAsync(userId, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetMutualFriends", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Mutual Friends Gets a list of mutual friends between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;MutualFriend&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<MutualFriend>>> GetMutualFriendsWithHttpInfoAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetMutualFriends");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<MutualFriend>>("/users/{userId}/mutuals/friends", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<MutualFriend>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<MutualFriend>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Mutual Groups Gets a list of mutual groups between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;LimitedUserGroups&gt;</returns>
        public List<LimitedUserGroups> GetMutualGroups(string userId, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedUserGroups>> localVarResponse = GetMutualGroupsWithHttpInfo(userId, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetMutualGroups", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Mutual Groups Gets a list of mutual groups between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;LimitedUserGroups&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<LimitedUserGroups>> GetMutualGroupsWithHttpInfo(string userId, int? n = default, int? offset = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetMutualGroups");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<List<LimitedUserGroups>>("/users/{userId}/mutuals/groups", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedUserGroups>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedUserGroups>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Mutual Groups Gets a list of mutual groups between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedUserGroups&gt;</returns>
        public async System.Threading.Tasks.Task<List<LimitedUserGroups>> GetMutualGroupsAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedUserGroups>> localVarResponse = await GetMutualGroupsWithHttpInfoAsync(userId, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetMutualGroups", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Mutual Groups Gets a list of mutual groups between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedUserGroups&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<LimitedUserGroups>>> GetMutualGroupsWithHttpInfoAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetMutualGroups");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<LimitedUserGroups>>("/users/{userId}/mutuals/groups", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedUserGroups>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedUserGroups>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Mutuals Gets the counts of mutuals between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>Mutuals</returns>
        public Mutuals GetMutuals(string userId)
        {
            VRChat.API.Client.ApiResponse<Mutuals> localVarResponse = GetMutualsWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetMutuals", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Mutuals Gets the counts of mutuals between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of Mutuals</returns>
        public VRChat.API.Client.ApiResponse<Mutuals> GetMutualsWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetMutuals");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<Mutuals>("/users/{userId}/mutuals", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Mutuals>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Mutuals), ex.Message);
            }
        }

        /// <summary>
        /// Get User Mutuals Gets the counts of mutuals between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Mutuals</returns>
        public async System.Threading.Tasks.Task<Mutuals> GetMutualsAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Mutuals> localVarResponse = await GetMutualsWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetMutuals", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Mutuals Gets the counts of mutuals between the logged in user and the specified user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Mutuals)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Mutuals>> GetMutualsWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetMutuals");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<Mutuals>("/users/{userId}/mutuals", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Mutuals>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Mutuals), ex.Message);
            }
        }

        /// <summary>
        /// Get Private Profile Get profile information visible to the currently authenticated user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>PrivateProfile</returns>
        public PrivateProfile GetPrivateProfile(string userId)
        {
            VRChat.API.Client.ApiResponse<PrivateProfile> localVarResponse = GetPrivateProfileWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPrivateProfile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Private Profile Get profile information visible to the currently authenticated user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of PrivateProfile</returns>
        public VRChat.API.Client.ApiResponse<PrivateProfile> GetPrivateProfileWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetPrivateProfile");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<PrivateProfile>("/profile/{userId}/private", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PrivateProfile>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PrivateProfile), ex.Message);
            }
        }

        /// <summary>
        /// Get Private Profile Get profile information visible to the currently authenticated user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PrivateProfile</returns>
        public async System.Threading.Tasks.Task<PrivateProfile> GetPrivateProfileAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<PrivateProfile> localVarResponse = await GetPrivateProfileWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPrivateProfile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Private Profile Get profile information visible to the currently authenticated user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PrivateProfile)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<PrivateProfile>> GetPrivateProfileWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetPrivateProfile");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<PrivateProfile>("/profile/{userId}/private", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PrivateProfile>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PrivateProfile), ex.Message);
            }
        }

        /// <summary>
        /// Get Public Profile Get a user&#39;s public profile information.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="asSelf">Include the properties VRChat shows a user on their own profile. Ignored for any other user. (optional)</param>
        /// <param name="withGroupsAndWorlds">Include &#x60;groups&#x60;, &#x60;publicWorlds&#x60;, &#x60;totalPublicWorldsCount&#x60; and &#x60;worldFavoriteLists&#x60; in the response. (optional)</param>
        /// <returns>PublicProfile</returns>
        public PublicProfile GetPublicProfile(string userId, bool? asSelf = default, bool? withGroupsAndWorlds = default)
        {
            VRChat.API.Client.ApiResponse<PublicProfile> localVarResponse = GetPublicProfileWithHttpInfo(userId, asSelf, withGroupsAndWorlds);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPublicProfile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Public Profile Get a user&#39;s public profile information.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="asSelf">Include the properties VRChat shows a user on their own profile. Ignored for any other user. (optional)</param>
        /// <param name="withGroupsAndWorlds">Include &#x60;groups&#x60;, &#x60;publicWorlds&#x60;, &#x60;totalPublicWorldsCount&#x60; and &#x60;worldFavoriteLists&#x60; in the response. (optional)</param>
        /// <returns>ApiResponse of PublicProfile</returns>
        public VRChat.API.Client.ApiResponse<PublicProfile> GetPublicProfileWithHttpInfo(string userId, bool? asSelf = default, bool? withGroupsAndWorlds = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetPublicProfile");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (asSelf != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "asSelf", asSelf));
            }
            if (withGroupsAndWorlds != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "withGroupsAndWorlds", withGroupsAndWorlds));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<PublicProfile>("/profile/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PublicProfile>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PublicProfile), ex.Message);
            }
        }

        /// <summary>
        /// Get Public Profile Get a user&#39;s public profile information.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="asSelf">Include the properties VRChat shows a user on their own profile. Ignored for any other user. (optional)</param>
        /// <param name="withGroupsAndWorlds">Include &#x60;groups&#x60;, &#x60;publicWorlds&#x60;, &#x60;totalPublicWorldsCount&#x60; and &#x60;worldFavoriteLists&#x60; in the response. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PublicProfile</returns>
        public async System.Threading.Tasks.Task<PublicProfile> GetPublicProfileAsync(string userId, bool? asSelf = default, bool? withGroupsAndWorlds = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<PublicProfile> localVarResponse = await GetPublicProfileWithHttpInfoAsync(userId, asSelf, withGroupsAndWorlds, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPublicProfile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Public Profile Get a user&#39;s public profile information.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="asSelf">Include the properties VRChat shows a user on their own profile. Ignored for any other user. (optional)</param>
        /// <param name="withGroupsAndWorlds">Include &#x60;groups&#x60;, &#x60;publicWorlds&#x60;, &#x60;totalPublicWorldsCount&#x60; and &#x60;worldFavoriteLists&#x60; in the response. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PublicProfile)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<PublicProfile>> GetPublicProfileWithHttpInfoAsync(string userId, bool? asSelf = default, bool? withGroupsAndWorlds = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetPublicProfile");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (asSelf != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "asSelf", asSelf));
            }
            if (withGroupsAndWorlds != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "withGroupsAndWorlds", withGroupsAndWorlds));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<PublicProfile>("/profile/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PublicProfile>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PublicProfile), ex.Message);
            }
        }

        /// <summary>
        /// Get User by ID Get public user information about a specific user using their ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>UserResponse</returns>
        public UserResponse GetUser(string userId)
        {
            VRChat.API.Client.ApiResponse<UserResponse> localVarResponse = GetUserWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUser", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User by ID Get public user information about a specific user using their ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of UserResponse</returns>
        public VRChat.API.Client.ApiResponse<UserResponse> GetUserWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUser");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<UserResponse>("/users/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get User by ID Get public user information about a specific user using their ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserResponse</returns>
        public async System.Threading.Tasks.Task<UserResponse> GetUserAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<UserResponse> localVarResponse = await GetUserWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUser", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User by ID Get public user information about a specific user using their ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserResponse)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<UserResponse>> GetUserWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUser");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<UserResponse>("/users/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get user&#39;s permissions for all joined groups. Returns a mapping of GroupIDs to arrays of GroupPermissions.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupIds">Comma-separated (no spaces!) list of GroupIDs to retrieve permissions for. (optional)</param>
        /// <returns>Dictionary&lt;string, List&lt;GroupPermissions&gt;&gt;</returns>
        public Dictionary<string, List<GroupPermissions>> GetUserAllGroupPermissions(string userId, string? groupIds = default)
        {
            VRChat.API.Client.ApiResponse<Dictionary<string, List<GroupPermissions>>> localVarResponse = GetUserAllGroupPermissionsWithHttpInfo(userId, groupIds);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserAllGroupPermissions", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user&#39;s permissions for all joined groups. Returns a mapping of GroupIDs to arrays of GroupPermissions.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupIds">Comma-separated (no spaces!) list of GroupIDs to retrieve permissions for. (optional)</param>
        /// <returns>ApiResponse of Dictionary&lt;string, List&lt;GroupPermissions&gt;&gt;</returns>
        public VRChat.API.Client.ApiResponse<Dictionary<string, List<GroupPermissions>>> GetUserAllGroupPermissionsWithHttpInfo(string userId, string? groupIds = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserAllGroupPermissions");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (groupIds != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "groupIds", groupIds));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<Dictionary<string, List<GroupPermissions>>>("/users/{userId}/groups/permissions", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Dictionary<string, List<GroupPermissions>>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Dictionary<string, List<GroupPermissions>>), ex.Message);
            }
        }

        /// <summary>
        /// Get user&#39;s permissions for all joined groups. Returns a mapping of GroupIDs to arrays of GroupPermissions.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupIds">Comma-separated (no spaces!) list of GroupIDs to retrieve permissions for. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dictionary&lt;string, List&lt;GroupPermissions&gt;&gt;</returns>
        public async System.Threading.Tasks.Task<Dictionary<string, List<GroupPermissions>>> GetUserAllGroupPermissionsAsync(string userId, string? groupIds = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Dictionary<string, List<GroupPermissions>>> localVarResponse = await GetUserAllGroupPermissionsWithHttpInfoAsync(userId, groupIds, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserAllGroupPermissions", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user&#39;s permissions for all joined groups. Returns a mapping of GroupIDs to arrays of GroupPermissions.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupIds">Comma-separated (no spaces!) list of GroupIDs to retrieve permissions for. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dictionary&lt;string, List&lt;GroupPermissions&gt;&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Dictionary<string, List<GroupPermissions>>>> GetUserAllGroupPermissionsWithHttpInfoAsync(string userId, string? groupIds = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserAllGroupPermissions");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (groupIds != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "groupIds", groupIds));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<Dictionary<string, List<GroupPermissions>>>("/users/{userId}/groups/permissions", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Dictionary<string, List<GroupPermissions>>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Dictionary<string, List<GroupPermissions>>), ex.Message);
            }
        }

        /// <summary>
        /// Get User by Username Get public user information about a specific user using their name.  VRChat no longer returns the usernames of other users, and this endpoint now requires admin credentials. [See issue by Tupper for more information](https://github.com/pypy-vrc/VRCX/issues/429).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="username">Username of the user</param>
        /// <returns>UserResponse</returns>
        [Obsolete]
        public UserResponse GetUserByName(string username)
        {
            VRChat.API.Client.ApiResponse<UserResponse> localVarResponse = GetUserByNameWithHttpInfo(username);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserByName", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User by Username Get public user information about a specific user using their name.  VRChat no longer returns the usernames of other users, and this endpoint now requires admin credentials. [See issue by Tupper for more information](https://github.com/pypy-vrc/VRCX/issues/429).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="username">Username of the user</param>
        /// <returns>ApiResponse of UserResponse</returns>
        [Obsolete]
        public VRChat.API.Client.ApiResponse<UserResponse> GetUserByNameWithHttpInfo(string username)
        {
            // verify the required parameter 'username' is set
            if (username == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'username' when calling UsersApi->GetUserByName");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("username", VRChat.API.Client.ClientUtils.ParameterToString(username)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<UserResponse>("/users/{username}/name", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get User by Username Get public user information about a specific user using their name.  VRChat no longer returns the usernames of other users, and this endpoint now requires admin credentials. [See issue by Tupper for more information](https://github.com/pypy-vrc/VRCX/issues/429).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="username">Username of the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserResponse</returns>
        [Obsolete]
        public async System.Threading.Tasks.Task<UserResponse> GetUserByNameAsync(string username, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<UserResponse> localVarResponse = await GetUserByNameWithHttpInfoAsync(username, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserByName", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User by Username Get public user information about a specific user using their name.  VRChat no longer returns the usernames of other users, and this endpoint now requires admin credentials. [See issue by Tupper for more information](https://github.com/pypy-vrc/VRCX/issues/429).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="username">Username of the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserResponse)</returns>
        [Obsolete]
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<UserResponse>> GetUserByNameWithHttpInfoAsync(string username, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'username' is set
            if (username == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'username' when calling UsersApi->GetUserByName");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("username", VRChat.API.Client.ClientUtils.ParameterToString(username)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<UserResponse>("/users/{username}/name", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get User Client Config Get the client settings VRChat stores against a user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>UserClientConfig</returns>
        public UserClientConfig GetUserClientConfig(string userId)
        {
            VRChat.API.Client.ApiResponse<UserClientConfig> localVarResponse = GetUserClientConfigWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserClientConfig", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Client Config Get the client settings VRChat stores against a user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of UserClientConfig</returns>
        public VRChat.API.Client.ApiResponse<UserClientConfig> GetUserClientConfigWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserClientConfig");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<UserClientConfig>("/users/{userId}/clientConfig", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserClientConfig>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserClientConfig), ex.Message);
            }
        }

        /// <summary>
        /// Get User Client Config Get the client settings VRChat stores against a user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserClientConfig</returns>
        public async System.Threading.Tasks.Task<UserClientConfig> GetUserClientConfigAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<UserClientConfig> localVarResponse = await GetUserClientConfigWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserClientConfig", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Client Config Get the client settings VRChat stores against a user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserClientConfig)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<UserClientConfig>> GetUserClientConfigWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserClientConfig");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<UserClientConfig>("/users/{userId}/clientConfig", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserClientConfig>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserClientConfig), ex.Message);
            }
        }

        /// <summary>
        /// Get User Feedback Get user&#39;s submitted feedback. VRChat staff note that [moderation reports](https://vrchat.community/reference/get-moderation-reports) replace the feedback system in [Feedback deprecated](https://github.com/vrchatapi/specification/issues/535), December 5, 2025.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;Feedback&gt;</returns>
        [Obsolete]
        public List<Feedback> GetUserFeedback(string userId, string? contentId = default, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<Feedback>> localVarResponse = GetUserFeedbackWithHttpInfo(userId, contentId, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserFeedback", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Feedback Get user&#39;s submitted feedback. VRChat staff note that [moderation reports](https://vrchat.community/reference/get-moderation-reports) replace the feedback system in [Feedback deprecated](https://github.com/vrchatapi/specification/issues/535), December 5, 2025.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;Feedback&gt;</returns>
        [Obsolete]
        public VRChat.API.Client.ApiResponse<List<Feedback>> GetUserFeedbackWithHttpInfo(string userId, string? contentId = default, int? n = default, int? offset = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserFeedback");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (contentId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "contentId", contentId));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<List<Feedback>>("/users/{userId}/feedback", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Feedback>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Feedback>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Feedback Get user&#39;s submitted feedback. VRChat staff note that [moderation reports](https://vrchat.community/reference/get-moderation-reports) replace the feedback system in [Feedback deprecated](https://github.com/vrchatapi/specification/issues/535), December 5, 2025.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Feedback&gt;</returns>
        [Obsolete]
        public async System.Threading.Tasks.Task<List<Feedback>> GetUserFeedbackAsync(string userId, string? contentId = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<Feedback>> localVarResponse = await GetUserFeedbackWithHttpInfoAsync(userId, contentId, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserFeedback", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Feedback Get user&#39;s submitted feedback. VRChat staff note that [moderation reports](https://vrchat.community/reference/get-moderation-reports) replace the feedback system in [Feedback deprecated](https://github.com/vrchatapi/specification/issues/535), December 5, 2025.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Feedback&gt;)</returns>
        [Obsolete]
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<Feedback>>> GetUserFeedbackWithHttpInfoAsync(string userId, string? contentId = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserFeedback");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (contentId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "contentId", contentId));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<Feedback>>("/users/{userId}/feedback", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Feedback>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Feedback>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Group Instances Returns a list of group instances for a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>UserGroupInstanceListResponse</returns>
        public UserGroupInstanceListResponse GetUserGroupInstances(string userId)
        {
            VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse> localVarResponse = GetUserGroupInstancesWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserGroupInstances", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Group Instances Returns a list of group instances for a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of UserGroupInstanceListResponse</returns>
        public VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse> GetUserGroupInstancesWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserGroupInstances");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<UserGroupInstanceListResponse>("/users/{userId}/instances/groups", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserGroupInstanceListResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get User Group Instances Returns a list of group instances for a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserGroupInstanceListResponse</returns>
        public async System.Threading.Tasks.Task<UserGroupInstanceListResponse> GetUserGroupInstancesAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse> localVarResponse = await GetUserGroupInstancesWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserGroupInstances", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Group Instances Returns a list of group instances for a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserGroupInstanceListResponse)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse>> GetUserGroupInstancesWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserGroupInstances");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<UserGroupInstanceListResponse>("/users/{userId}/instances/groups", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserGroupInstanceListResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get User Group Instances for a specific Group Returns a list of a group&#39;s instances for a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>UserGroupInstanceListResponse</returns>
        public UserGroupInstanceListResponse GetUserGroupInstancesForGroup(string userId, string groupId)
        {
            VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse> localVarResponse = GetUserGroupInstancesForGroupWithHttpInfo(userId, groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserGroupInstancesForGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Group Instances for a specific Group Returns a list of a group&#39;s instances for a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of UserGroupInstanceListResponse</returns>
        public VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse> GetUserGroupInstancesForGroupWithHttpInfo(string userId, string groupId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserGroupInstancesForGroup");

            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling UsersApi->GetUserGroupInstancesForGroup");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<UserGroupInstanceListResponse>("/users/{userId}/instances/groups/{groupId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserGroupInstanceListResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get User Group Instances for a specific Group Returns a list of a group&#39;s instances for a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserGroupInstanceListResponse</returns>
        public async System.Threading.Tasks.Task<UserGroupInstanceListResponse> GetUserGroupInstancesForGroupAsync(string userId, string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse> localVarResponse = await GetUserGroupInstancesForGroupWithHttpInfoAsync(userId, groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserGroupInstancesForGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Group Instances for a specific Group Returns a list of a group&#39;s instances for a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserGroupInstanceListResponse)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse>> GetUserGroupInstancesForGroupWithHttpInfoAsync(string userId, string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserGroupInstancesForGroup");

            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling UsersApi->GetUserGroupInstancesForGroup");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<UserGroupInstanceListResponse>("/users/{userId}/instances/groups/{groupId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserGroupInstanceListResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserGroupInstanceListResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get User Group Requests Returns a list of Groups the user has requested to be invited into.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>List&lt;Group&gt;</returns>
        public List<Group> GetUserGroupRequests(string userId)
        {
            VRChat.API.Client.ApiResponse<List<Group>> localVarResponse = GetUserGroupRequestsWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserGroupRequests", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Group Requests Returns a list of Groups the user has requested to be invited into.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<Group>> GetUserGroupRequestsWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserGroupRequests");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<List<Group>>("/users/{userId}/groups/requested", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Group>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Group>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Group Requests Returns a list of Groups the user has requested to be invited into.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        public async System.Threading.Tasks.Task<List<Group>> GetUserGroupRequestsAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<Group>> localVarResponse = await GetUserGroupRequestsWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserGroupRequests", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Group Requests Returns a list of Groups the user has requested to be invited into.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<Group>>> GetUserGroupRequestsWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserGroupRequests");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<Group>>("/users/{userId}/groups/requested", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Group>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Group>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Groups Get user&#39;s public groups
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>List&lt;LimitedUserGroups&gt;</returns>
        public List<LimitedUserGroups> GetUserGroups(string userId)
        {
            VRChat.API.Client.ApiResponse<List<LimitedUserGroups>> localVarResponse = GetUserGroupsWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserGroups", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Groups Get user&#39;s public groups
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of List&lt;LimitedUserGroups&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<LimitedUserGroups>> GetUserGroupsWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserGroups");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<List<LimitedUserGroups>>("/users/{userId}/groups", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedUserGroups>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedUserGroups>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Groups Get user&#39;s public groups
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedUserGroups&gt;</returns>
        public async System.Threading.Tasks.Task<List<LimitedUserGroups>> GetUserGroupsAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedUserGroups>> localVarResponse = await GetUserGroupsWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserGroups", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Groups Get user&#39;s public groups
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedUserGroups&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<LimitedUserGroups>>> GetUserGroupsWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserGroups");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<LimitedUserGroups>>("/users/{userId}/groups", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedUserGroups>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedUserGroups>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Note Get a particular user note
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userNoteId">Must be a valid user note ID.</param>
        /// <returns>UserNote</returns>
        public UserNote GetUserNote(string userNoteId)
        {
            VRChat.API.Client.ApiResponse<UserNote> localVarResponse = GetUserNoteWithHttpInfo(userNoteId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserNote", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Note Get a particular user note
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userNoteId">Must be a valid user note ID.</param>
        /// <returns>ApiResponse of UserNote</returns>
        public VRChat.API.Client.ApiResponse<UserNote> GetUserNoteWithHttpInfo(string userNoteId)
        {
            // verify the required parameter 'userNoteId' is set
            if (userNoteId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userNoteId' when calling UsersApi->GetUserNote");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userNoteId", VRChat.API.Client.ClientUtils.ParameterToString(userNoteId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<UserNote>("/userNotes/{userNoteId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserNote>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserNote), ex.Message);
            }
        }

        /// <summary>
        /// Get User Note Get a particular user note
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userNoteId">Must be a valid user note ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserNote</returns>
        public async System.Threading.Tasks.Task<UserNote> GetUserNoteAsync(string userNoteId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<UserNote> localVarResponse = await GetUserNoteWithHttpInfoAsync(userNoteId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserNote", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Note Get a particular user note
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userNoteId">Must be a valid user note ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserNote)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<UserNote>> GetUserNoteWithHttpInfoAsync(string userNoteId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userNoteId' is set
            if (userNoteId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userNoteId' when calling UsersApi->GetUserNote");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userNoteId", VRChat.API.Client.ClientUtils.ParameterToString(userNoteId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<UserNote>("/userNotes/{userNoteId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserNote>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserNote), ex.Message);
            }
        }

        /// <summary>
        /// Get User Notes Get recently updated user notes
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;UserNote&gt;</returns>
        public List<UserNote> GetUserNotes(int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<UserNote>> localVarResponse = GetUserNotesWithHttpInfo(n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserNotes", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Notes Get recently updated user notes
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;UserNote&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<UserNote>> GetUserNotesWithHttpInfo(int? n = default, int? offset = default)
        {
            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<List<UserNote>>("/userNotes", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<UserNote>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<UserNote>), ex.Message);
            }
        }

        /// <summary>
        /// Get User Notes Get recently updated user notes
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;UserNote&gt;</returns>
        public async System.Threading.Tasks.Task<List<UserNote>> GetUserNotesAsync(int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<UserNote>> localVarResponse = await GetUserNotesWithHttpInfoAsync(n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserNotes", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Notes Get recently updated user notes
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;UserNote&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<UserNote>>> GetUserNotesWithHttpInfoAsync(int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<UserNote>>("/userNotes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<UserNote>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<UserNote>), ex.Message);
            }
        }

        /// <summary>
        /// Get user&#39;s current represented group Returns the current group that the user is currently representing
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>RepresentedGroup</returns>
        public RepresentedGroup GetUserRepresentedGroup(string userId)
        {
            VRChat.API.Client.ApiResponse<RepresentedGroup> localVarResponse = GetUserRepresentedGroupWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserRepresentedGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user&#39;s current represented group Returns the current group that the user is currently representing
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of RepresentedGroup</returns>
        public VRChat.API.Client.ApiResponse<RepresentedGroup> GetUserRepresentedGroupWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserRepresentedGroup");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<RepresentedGroup>("/users/{userId}/groups/represented", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<RepresentedGroup>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(RepresentedGroup), ex.Message);
            }
        }

        /// <summary>
        /// Get user&#39;s current represented group Returns the current group that the user is currently representing
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RepresentedGroup</returns>
        public async System.Threading.Tasks.Task<RepresentedGroup> GetUserRepresentedGroupAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<RepresentedGroup> localVarResponse = await GetUserRepresentedGroupWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserRepresentedGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user&#39;s current represented group Returns the current group that the user is currently representing
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RepresentedGroup)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<RepresentedGroup>> GetUserRepresentedGroupWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserRepresentedGroup");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<RepresentedGroup>("/users/{userId}/groups/represented", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<RepresentedGroup>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(RepresentedGroup), ex.Message);
            }
        }

        /// <summary>
        /// Get User Tutorial Status Gets the status of completed or outstanding tutorials for the specified user. &#x60;tutorialKey&#x60; and &#x60;completed&#x60; describe the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>TutorialStatus</returns>
        public TutorialStatus GetUserTutorialStatus(string userId, string? xPlatform = default, string? xStore = default)
        {
            VRChat.API.Client.ApiResponse<TutorialStatus> localVarResponse = GetUserTutorialStatusWithHttpInfo(userId, xPlatform, xStore);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserTutorialStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Tutorial Status Gets the status of completed or outstanding tutorials for the specified user. &#x60;tutorialKey&#x60; and &#x60;completed&#x60; describe the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <returns>ApiResponse of TutorialStatus</returns>
        public VRChat.API.Client.ApiResponse<TutorialStatus> GetUserTutorialStatusWithHttpInfo(string userId, string? xPlatform = default, string? xStore = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserTutorialStatus");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (xPlatform != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Platform", VRChat.API.Client.ClientUtils.ParameterToString(xPlatform)); // header parameter
            }
            if (xStore != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Store", VRChat.API.Client.ClientUtils.ParameterToString(xStore)); // header parameter
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<TutorialStatus>("/users/{userId}/tutorial", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<TutorialStatus>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(TutorialStatus), ex.Message);
            }
        }

        /// <summary>
        /// Get User Tutorial Status Gets the status of completed or outstanding tutorials for the specified user. &#x60;tutorialKey&#x60; and &#x60;completed&#x60; describe the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TutorialStatus</returns>
        public async System.Threading.Tasks.Task<TutorialStatus> GetUserTutorialStatusAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<TutorialStatus> localVarResponse = await GetUserTutorialStatusWithHttpInfoAsync(userId, xPlatform, xStore, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserTutorialStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get User Tutorial Status Gets the status of completed or outstanding tutorials for the specified user. &#x60;tutorialKey&#x60; and &#x60;completed&#x60; describe the tutorial named by &#x60;X-Platform&#x60; and &#x60;X-Store&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="xPlatform">The platform the tutorial belongs to. &#x60;standalonewindows&#x60;, &#x60;android&#x60; and &#x60;ios&#x60; are kept; any other value is recorded as &#x60;null&#x60;. (optional)</param>
        /// <param name="xStore">The store the tutorial belongs to, recorded as sent. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TutorialStatus)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<TutorialStatus>> GetUserTutorialStatusWithHttpInfoAsync(string userId, string? xPlatform = default, string? xStore = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->GetUserTutorialStatus");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            if (xPlatform != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Platform", VRChat.API.Client.ClientUtils.ParameterToString(xPlatform)); // header parameter
            }
            if (xStore != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Store", VRChat.API.Client.ClientUtils.ParameterToString(xStore)); // header parameter
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<TutorialStatus>("/users/{userId}/tutorial", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<TutorialStatus>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(TutorialStatus), ex.Message);
            }
        }

        /// <summary>
        /// Remove User Tags Removes tags from the user&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <returns>CurrentUser</returns>
        public CurrentUser RemoveTags(string userId, ChangeUserTagsRequest changeUserTagsRequest)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = RemoveTagsWithHttpInfo(userId, changeUserTagsRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveTags", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove User Tags Removes tags from the user&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <returns>ApiResponse of CurrentUser</returns>
        public VRChat.API.Client.ApiResponse<CurrentUser> RemoveTagsWithHttpInfo(string userId, ChangeUserTagsRequest changeUserTagsRequest)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->RemoveTags");

            // verify the required parameter 'changeUserTagsRequest' is set
            if (changeUserTagsRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'changeUserTagsRequest' when calling UsersApi->RemoveTags");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = changeUserTagsRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<CurrentUser>("/users/{userId}/removeTags", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Remove User Tags Removes tags from the user&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        public async System.Threading.Tasks.Task<CurrentUser> RemoveTagsAsync(string userId, ChangeUserTagsRequest changeUserTagsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = await RemoveTagsWithHttpInfoAsync(userId, changeUserTagsRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveTags", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove User Tags Removes tags from the user&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="changeUserTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CurrentUser>> RemoveTagsWithHttpInfoAsync(string userId, ChangeUserTagsRequest changeUserTagsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->RemoveTags");

            // verify the required parameter 'changeUserTagsRequest' is set
            if (changeUserTagsRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'changeUserTagsRequest' when calling UsersApi->RemoveTags");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = changeUserTagsRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<CurrentUser>("/users/{userId}/removeTags", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Search All Users Search and list any users by text query
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="search">Searches by &#x60;displayName&#x60;. Will return empty array if search query is empty or missing. (optional)</param>
        /// <param name="developerType">Active user by developer type, none for normal users and internal for moderators (optional)</param>
        /// <param name="sort">The order to return users in. (optional)</param>
        /// <param name="customFields">A comma-separated list of field names. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <returns>List&lt;LimitedUserSearch&gt;</returns>
        public List<LimitedUserSearch> SearchUsers(string? search = default, string? developerType = default, UserSearchSort? sort = default, string? customFields = default, bool? fuzzy = default, int? n = default, int? offset = default, bool? isInternalVariant = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedUserSearch>> localVarResponse = SearchUsersWithHttpInfo(search, developerType, sort, customFields, fuzzy, n, offset, isInternalVariant);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchUsers", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search All Users Search and list any users by text query
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="search">Searches by &#x60;displayName&#x60;. Will return empty array if search query is empty or missing. (optional)</param>
        /// <param name="developerType">Active user by developer type, none for normal users and internal for moderators (optional)</param>
        /// <param name="sort">The order to return users in. (optional)</param>
        /// <param name="customFields">A comma-separated list of field names. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <returns>ApiResponse of List&lt;LimitedUserSearch&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<LimitedUserSearch>> SearchUsersWithHttpInfo(string? search = default, string? developerType = default, UserSearchSort? sort = default, string? customFields = default, bool? fuzzy = default, int? n = default, int? offset = default, bool? isInternalVariant = default)
        {
            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (search != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "search", search));
            }
            if (developerType != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "developerType", developerType));
            }
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (customFields != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "customFields", customFields));
            }
            if (fuzzy != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "fuzzy", fuzzy));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (isInternalVariant != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "isInternalVariant", isInternalVariant));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<List<LimitedUserSearch>>("/users", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedUserSearch>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedUserSearch>), ex.Message);
            }
        }

        /// <summary>
        /// Search All Users Search and list any users by text query
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="search">Searches by &#x60;displayName&#x60;. Will return empty array if search query is empty or missing. (optional)</param>
        /// <param name="developerType">Active user by developer type, none for normal users and internal for moderators (optional)</param>
        /// <param name="sort">The order to return users in. (optional)</param>
        /// <param name="customFields">A comma-separated list of field names. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedUserSearch&gt;</returns>
        public async System.Threading.Tasks.Task<List<LimitedUserSearch>> SearchUsersAsync(string? search = default, string? developerType = default, UserSearchSort? sort = default, string? customFields = default, bool? fuzzy = default, int? n = default, int? offset = default, bool? isInternalVariant = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedUserSearch>> localVarResponse = await SearchUsersWithHttpInfoAsync(search, developerType, sort, customFields, fuzzy, n, offset, isInternalVariant, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchUsers", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search All Users Search and list any users by text query
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="search">Searches by &#x60;displayName&#x60;. Will return empty array if search query is empty or missing. (optional)</param>
        /// <param name="developerType">Active user by developer type, none for normal users and internal for moderators (optional)</param>
        /// <param name="sort">The order to return users in. (optional)</param>
        /// <param name="customFields">A comma-separated list of field names. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedUserSearch&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<LimitedUserSearch>>> SearchUsersWithHttpInfoAsync(string? search = default, string? developerType = default, UserSearchSort? sort = default, string? customFields = default, bool? fuzzy = default, int? n = default, int? offset = default, bool? isInternalVariant = default, System.Threading.CancellationToken cancellationToken = default)
        {

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (search != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "search", search));
            }
            if (developerType != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "developerType", developerType));
            }
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (customFields != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "customFields", customFields));
            }
            if (fuzzy != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "fuzzy", fuzzy));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (isInternalVariant != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "isInternalVariant", isInternalVariant));
            }

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<LimitedUserSearch>>("/users", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedUserSearch>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedUserSearch>), ex.Message);
            }
        }

        /// <summary>
        /// Update User Badge Updates a user&#39;s badge
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="badgeId">Must be a valid badge ID.</param>
        /// <param name="updateUserBadgeRequest"></param>
        /// <returns></returns>
        public void UpdateBadge(string userId, string badgeId, UpdateUserBadgeRequest updateUserBadgeRequest)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = UpdateBadgeWithHttpInfo(userId, badgeId, updateUserBadgeRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateBadge", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Update User Badge Updates a user&#39;s badge
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="badgeId">Must be a valid badge ID.</param>
        /// <param name="updateUserBadgeRequest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> UpdateBadgeWithHttpInfo(string userId, string badgeId, UpdateUserBadgeRequest updateUserBadgeRequest)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->UpdateBadge");

            // verify the required parameter 'badgeId' is set
            if (badgeId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'badgeId' when calling UsersApi->UpdateBadge");

            // verify the required parameter 'updateUserBadgeRequest' is set
            if (updateUserBadgeRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'updateUserBadgeRequest' when calling UsersApi->UpdateBadge");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("badgeId", VRChat.API.Client.ClientUtils.ParameterToString(badgeId)); // path parameter
            localVarRequestOptions.Data = updateUserBadgeRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<Object>("/users/{userId}/badges/{badgeId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Update User Badge Updates a user&#39;s badge
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="badgeId">Must be a valid badge ID.</param>
        /// <param name="updateUserBadgeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task UpdateBadgeAsync(string userId, string badgeId, UpdateUserBadgeRequest updateUserBadgeRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await UpdateBadgeWithHttpInfoAsync(userId, badgeId, updateUserBadgeRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateBadge", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Update User Badge Updates a user&#39;s badge
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="badgeId">Must be a valid badge ID.</param>
        /// <param name="updateUserBadgeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> UpdateBadgeWithHttpInfoAsync(string userId, string badgeId, UpdateUserBadgeRequest updateUserBadgeRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->UpdateBadge");

            // verify the required parameter 'badgeId' is set
            if (badgeId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'badgeId' when calling UsersApi->UpdateBadge");

            // verify the required parameter 'updateUserBadgeRequest' is set
            if (updateUserBadgeRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'updateUserBadgeRequest' when calling UsersApi->UpdateBadge");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("badgeId", VRChat.API.Client.ClientUtils.ParameterToString(badgeId)); // path parameter
            localVarRequestOptions.Data = updateUserBadgeRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/users/{userId}/badges/{badgeId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Update Profile Update a user&#39;s profile. &#x60;pronouns&#x60;, &#x60;status&#x60; and &#x60;statusDescription&#x60; are written through &#x60;updateUser&#x60; instead.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateProfileRequest"> (optional)</param>
        /// <returns>PublicProfile</returns>
        public PublicProfile UpdateProfile(string userId, UpdateProfileRequest? updateProfileRequest = default)
        {
            VRChat.API.Client.ApiResponse<PublicProfile> localVarResponse = UpdateProfileWithHttpInfo(userId, updateProfileRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateProfile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Profile Update a user&#39;s profile. &#x60;pronouns&#x60;, &#x60;status&#x60; and &#x60;statusDescription&#x60; are written through &#x60;updateUser&#x60; instead.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateProfileRequest"> (optional)</param>
        /// <returns>ApiResponse of PublicProfile</returns>
        public VRChat.API.Client.ApiResponse<PublicProfile> UpdateProfileWithHttpInfo(string userId, UpdateProfileRequest? updateProfileRequest = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->UpdateProfile");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateProfileRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<PublicProfile>("/profile/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PublicProfile>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PublicProfile), ex.Message);
            }
        }

        /// <summary>
        /// Update Profile Update a user&#39;s profile. &#x60;pronouns&#x60;, &#x60;status&#x60; and &#x60;statusDescription&#x60; are written through &#x60;updateUser&#x60; instead.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateProfileRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PublicProfile</returns>
        public async System.Threading.Tasks.Task<PublicProfile> UpdateProfileAsync(string userId, UpdateProfileRequest? updateProfileRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<PublicProfile> localVarResponse = await UpdateProfileWithHttpInfoAsync(userId, updateProfileRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateProfile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Profile Update a user&#39;s profile. &#x60;pronouns&#x60;, &#x60;status&#x60; and &#x60;statusDescription&#x60; are written through &#x60;updateUser&#x60; instead.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateProfileRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PublicProfile)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<PublicProfile>> UpdateProfileWithHttpInfoAsync(string userId, UpdateProfileRequest? updateProfileRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->UpdateProfile");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateProfileRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<PublicProfile>("/profile/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PublicProfile>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PublicProfile), ex.Message);
            }
        }

        /// <summary>
        /// Update Profile Theme Updates a profile theme owned by the current user. Properties left out keep their value.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="updateProfileThemeRequest"> (optional)</param>
        /// <returns>string</returns>
        public string UpdateProfileTheme(string themeId, UpdateProfileThemeRequest? updateProfileThemeRequest = default)
        {
            VRChat.API.Client.ApiResponse<string> localVarResponse = UpdateProfileThemeWithHttpInfo(themeId, updateProfileThemeRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateProfileTheme", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Profile Theme Updates a profile theme owned by the current user. Properties left out keep their value.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="updateProfileThemeRequest"> (optional)</param>
        /// <returns>ApiResponse of string</returns>
        public VRChat.API.Client.ApiResponse<string> UpdateProfileThemeWithHttpInfo(string themeId, UpdateProfileThemeRequest? updateProfileThemeRequest = default)
        {
            // verify the required parameter 'themeId' is set
            if (themeId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'themeId' when calling UsersApi->UpdateProfileTheme");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "text/plain",
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("themeId", VRChat.API.Client.ClientUtils.ParameterToString(themeId)); // path parameter
            localVarRequestOptions.Data = updateProfileThemeRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<string>("/profile/theme/{themeId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<string>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(string), ex.Message);
            }
        }

        /// <summary>
        /// Update Profile Theme Updates a profile theme owned by the current user. Properties left out keep their value.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="updateProfileThemeRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of string</returns>
        public async System.Threading.Tasks.Task<string> UpdateProfileThemeAsync(string themeId, UpdateProfileThemeRequest? updateProfileThemeRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<string> localVarResponse = await UpdateProfileThemeWithHttpInfoAsync(themeId, updateProfileThemeRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateProfileTheme", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Profile Theme Updates a profile theme owned by the current user. Properties left out keep their value.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="themeId">Must be a valid profile theme ID.</param>
        /// <param name="updateProfileThemeRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (string)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<string>> UpdateProfileThemeWithHttpInfoAsync(string themeId, UpdateProfileThemeRequest? updateProfileThemeRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'themeId' is set
            if (themeId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'themeId' when calling UsersApi->UpdateProfileTheme");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "text/plain",
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("themeId", VRChat.API.Client.ClientUtils.ParameterToString(themeId)); // path parameter
            localVarRequestOptions.Data = updateProfileThemeRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<string>("/profile/theme/{themeId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<string>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(string), ex.Message);
            }
        }

        /// <summary>
        /// Update User Info Update a users information such as the email and birthday.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserRequest"> (optional)</param>
        /// <returns>CurrentUser</returns>
        public CurrentUser UpdateUser(string userId, UpdateUserRequest? updateUserRequest = default)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = UpdateUserWithHttpInfo(userId, updateUserRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUser", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update User Info Update a users information such as the email and birthday.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserRequest"> (optional)</param>
        /// <returns>ApiResponse of CurrentUser</returns>
        public VRChat.API.Client.ApiResponse<CurrentUser> UpdateUserWithHttpInfo(string userId, UpdateUserRequest? updateUserRequest = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->UpdateUser");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateUserRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<CurrentUser>("/users/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Update User Info Update a users information such as the email and birthday.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        public async System.Threading.Tasks.Task<CurrentUser> UpdateUserAsync(string userId, UpdateUserRequest? updateUserRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = await UpdateUserWithHttpInfoAsync(userId, updateUserRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUser", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update User Info Update a users information such as the email and birthday.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CurrentUser>> UpdateUserWithHttpInfoAsync(string userId, UpdateUserRequest? updateUserRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->UpdateUser");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateUserRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<CurrentUser>("/users/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Update User Client Config Update the client settings VRChat stores against a user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserClientConfigRequest"> (optional)</param>
        /// <returns>UserClientConfig</returns>
        public UserClientConfig UpdateUserClientConfig(string userId, UpdateUserClientConfigRequest? updateUserClientConfigRequest = default)
        {
            VRChat.API.Client.ApiResponse<UserClientConfig> localVarResponse = UpdateUserClientConfigWithHttpInfo(userId, updateUserClientConfigRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUserClientConfig", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update User Client Config Update the client settings VRChat stores against a user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserClientConfigRequest"> (optional)</param>
        /// <returns>ApiResponse of UserClientConfig</returns>
        public VRChat.API.Client.ApiResponse<UserClientConfig> UpdateUserClientConfigWithHttpInfo(string userId, UpdateUserClientConfigRequest? updateUserClientConfigRequest = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->UpdateUserClientConfig");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateUserClientConfigRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<UserClientConfig>("/users/{userId}/clientConfig", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserClientConfig>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserClientConfig), ex.Message);
            }
        }

        /// <summary>
        /// Update User Client Config Update the client settings VRChat stores against a user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserClientConfigRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserClientConfig</returns>
        public async System.Threading.Tasks.Task<UserClientConfig> UpdateUserClientConfigAsync(string userId, UpdateUserClientConfigRequest? updateUserClientConfigRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<UserClientConfig> localVarResponse = await UpdateUserClientConfigWithHttpInfoAsync(userId, updateUserClientConfigRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUserClientConfig", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update User Client Config Update the client settings VRChat stores against a user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateUserClientConfigRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserClientConfig)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<UserClientConfig>> UpdateUserClientConfigWithHttpInfoAsync(string userId, UpdateUserClientConfigRequest? updateUserClientConfigRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling UsersApi->UpdateUserClientConfig");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateUserClientConfigRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<UserClientConfig>("/users/{userId}/clientConfig", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UserClientConfig>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UserClientConfig), ex.Message);
            }
        }

        /// <summary>
        /// Update User Note Updates the currently authenticated user&#39;s note on a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserNoteRequest"></param>
        /// <returns>UpdateUserNoteResponse</returns>
        public UpdateUserNoteResponse UpdateUserNote(UpdateUserNoteRequest updateUserNoteRequest)
        {
            VRChat.API.Client.ApiResponse<UpdateUserNoteResponse> localVarResponse = UpdateUserNoteWithHttpInfo(updateUserNoteRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUserNote", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update User Note Updates the currently authenticated user&#39;s note on a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserNoteRequest"></param>
        /// <returns>ApiResponse of UpdateUserNoteResponse</returns>
        public VRChat.API.Client.ApiResponse<UpdateUserNoteResponse> UpdateUserNoteWithHttpInfo(UpdateUserNoteRequest updateUserNoteRequest)
        {
            // verify the required parameter 'updateUserNoteRequest' is set
            if (updateUserNoteRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'updateUserNoteRequest' when calling UsersApi->UpdateUserNote");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = updateUserNoteRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<UpdateUserNoteResponse>("/userNotes", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UpdateUserNoteResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UpdateUserNoteResponse), ex.Message);
            }
        }

        /// <summary>
        /// Update User Note Updates the currently authenticated user&#39;s note on a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserNoteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UpdateUserNoteResponse</returns>
        public async System.Threading.Tasks.Task<UpdateUserNoteResponse> UpdateUserNoteAsync(UpdateUserNoteRequest updateUserNoteRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<UpdateUserNoteResponse> localVarResponse = await UpdateUserNoteWithHttpInfoAsync(updateUserNoteRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUserNote", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update User Note Updates the currently authenticated user&#39;s note on a user
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserNoteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UpdateUserNoteResponse)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<UpdateUserNoteResponse>> UpdateUserNoteWithHttpInfoAsync(UpdateUserNoteRequest updateUserNoteRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'updateUserNoteRequest' is set
            if (updateUserNoteRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'updateUserNoteRequest' when calling UsersApi->UpdateUserNote");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = updateUserNoteRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<UpdateUserNoteResponse>("/userNotes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<UpdateUserNoteResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(UpdateUserNoteResponse), ex.Message);
            }
        }

    }
}
