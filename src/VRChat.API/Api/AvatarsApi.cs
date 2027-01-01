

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
    public interface IAvatarsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Create Avatar
        /// </summary>
        /// <remarks>
        /// Create an avatar. It&#39;s possible to optionally specify a ID if you want a custom one. Attempting to create an Avatar with an already claimed ID will result in a DB error.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createAvatarRequest"> (optional)</param>
        /// <returns>Avatar</returns>
        Avatar CreateAvatar(CreateAvatarRequest? createAvatarRequest = default);

        /// <summary>
        /// Create Avatar
        /// </summary>
        /// <remarks>
        /// Create an avatar. It&#39;s possible to optionally specify a ID if you want a custom one. Attempting to create an Avatar with an already claimed ID will result in a DB error.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createAvatarRequest"> (optional)</param>
        /// <returns>ApiResponse of Avatar</returns>
        ApiResponse<Avatar> CreateAvatarWithHttpInfo(CreateAvatarRequest? createAvatarRequest = default);
        /// <summary>
        /// Delete Avatar
        /// </summary>
        /// <remarks>
        /// Delete an avatar. Notice an avatar is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The AvatarID is permanently reserved.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>Avatar</returns>
        Avatar DeleteAvatar(string avatarId);

        /// <summary>
        /// Delete Avatar
        /// </summary>
        /// <remarks>
        /// Delete an avatar. Notice an avatar is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The AvatarID is permanently reserved.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ApiResponse of Avatar</returns>
        ApiResponse<Avatar> DeleteAvatarWithHttpInfo(string avatarId);
        /// <summary>
        /// Delete generated Impostor
        /// </summary>
        /// <remarks>
        /// Delete generated Impostor for that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>DeleteImpostorResult</returns>
        DeleteImpostorResult DeleteImpostor(string avatarId);

        /// <summary>
        /// Delete generated Impostor
        /// </summary>
        /// <remarks>
        /// Delete generated Impostor for that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ApiResponse of DeleteImpostorResult</returns>
        ApiResponse<DeleteImpostorResult> DeleteImpostorWithHttpInfo(string avatarId);
        /// <summary>
        /// Enqueue Impostor generation
        /// </summary>
        /// <remarks>
        /// Enqueue Impostor generation for that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ServiceStatus</returns>
        ServiceStatus EnqueueImpostor(string avatarId);

        /// <summary>
        /// Enqueue Impostor generation
        /// </summary>
        /// <remarks>
        /// Enqueue Impostor generation for that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ApiResponse of ServiceStatus</returns>
        ApiResponse<ServiceStatus> EnqueueImpostorWithHttpInfo(string avatarId);
        /// <summary>
        /// Get Avatar
        /// </summary>
        /// <remarks>
        /// Get information about a specific Avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="getListingData"> (optional)</param>
        /// <returns>Avatar</returns>
        Avatar GetAvatar(string avatarId, bool? getListingData = default);

        /// <summary>
        /// Get Avatar
        /// </summary>
        /// <remarks>
        /// Get information about a specific Avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="getListingData"> (optional)</param>
        /// <returns>ApiResponse of Avatar</returns>
        ApiResponse<Avatar> GetAvatarWithHttpInfo(string avatarId, bool? getListingData = default);
        /// <summary>
        /// Get Avatar Styles
        /// </summary>
        /// <remarks>
        /// List avatar styles.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>List&lt;AvatarStyle&gt;</returns>
        List<AvatarStyle> GetAvatarStyles();

        /// <summary>
        /// Get Avatar Styles
        /// </summary>
        /// <remarks>
        /// List avatar styles.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of List&lt;AvatarStyle&gt;</returns>
        ApiResponse<List<AvatarStyle>> GetAvatarStylesWithHttpInfo();
        /// <summary>
        /// List Favorited Avatars
        /// </summary>
        /// <remarks>
        /// Search and list favorited avatars by query filters.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="search">Filters by world name. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="userId">Target user to see information on, admin-only. (optional)</param>
        /// <returns>List&lt;Avatar&gt;</returns>
        List<Avatar> GetFavoritedAvatars(bool? featured = default, SortOptionAvatar? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default);

        /// <summary>
        /// List Favorited Avatars
        /// </summary>
        /// <remarks>
        /// Search and list favorited avatars by query filters.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="search">Filters by world name. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="userId">Target user to see information on, admin-only. (optional)</param>
        /// <returns>ApiResponse of List&lt;Avatar&gt;</returns>
        ApiResponse<List<Avatar>> GetFavoritedAvatarsWithHttpInfo(bool? featured = default, SortOptionAvatar? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default);
        /// <summary>
        /// Get Impostor Queue Stats
        /// </summary>
        /// <remarks>
        /// Gets service stats for queued impostor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ServiceQueueStats</returns>
        ServiceQueueStats GetImpostorQueueStats();

        /// <summary>
        /// Get Impostor Queue Stats
        /// </summary>
        /// <remarks>
        /// Gets service stats for queued impostor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of ServiceQueueStats</returns>
        ApiResponse<ServiceQueueStats> GetImpostorQueueStatsWithHttpInfo();
        /// <summary>
        /// List Licensed Avatars
        /// </summary>
        /// <remarks>
        /// List licensed avatars.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;Avatar&gt;</returns>
        List<Avatar> GetLicensedAvatars(int? n = default, int? offset = default);

        /// <summary>
        /// List Licensed Avatars
        /// </summary>
        /// <remarks>
        /// List licensed avatars.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;Avatar&gt;</returns>
        ApiResponse<List<Avatar>> GetLicensedAvatarsWithHttpInfo(int? n = default, int? offset = default);
        /// <summary>
        /// Get Own Avatar
        /// </summary>
        /// <remarks>
        /// Get the current avatar for the user. This will return an error for any other user than the one logged in.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>Avatar</returns>
        Avatar GetOwnAvatar(string userId);

        /// <summary>
        /// Get Own Avatar
        /// </summary>
        /// <remarks>
        /// Get the current avatar for the user. This will return an error for any other user than the one logged in.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of Avatar</returns>
        ApiResponse<Avatar> GetOwnAvatarWithHttpInfo(string userId);
        /// <summary>
        /// Search Avatars
        /// </summary>
        /// <remarks>
        /// Search and list avatars by query filters. Without &#x60;marketplace&#x60;, you can only search your own or featured avatars.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own avatars. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="marketplace">Search avatars listed in the marketplace. (optional)</param>
        /// <param name="search">Text to search for. Requires &#x60;marketplace&#x60;. (optional)</param>
        /// <param name="metadata">Wrap the results in an AvatarList. (optional)</param>
        /// <param name="minPrice"> (optional)</param>
        /// <param name="maxPrice"> (optional)</param>
        /// <param name="performanceAtLeast"> (optional)</param>
        /// <param name="minAssetVersion"> (optional)</param>
        /// <param name="maxAssetVersion"> (optional)</param>
        /// <returns>SearchAvatarsResult</returns>
        SearchAvatarsResult SearchAvatars(bool? featured = default, SortOptionAvatar? sort = default, string? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, bool? isInternalVariant = default, SearchAvatarsMarketplace? marketplace = default, string? search = default, bool? metadata = default, int? minPrice = default, int? maxPrice = default, int? performanceAtLeast = default, int? minAssetVersion = default, int? maxAssetVersion = default);

        /// <summary>
        /// Search Avatars
        /// </summary>
        /// <remarks>
        /// Search and list avatars by query filters. Without &#x60;marketplace&#x60;, you can only search your own or featured avatars.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own avatars. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="marketplace">Search avatars listed in the marketplace. (optional)</param>
        /// <param name="search">Text to search for. Requires &#x60;marketplace&#x60;. (optional)</param>
        /// <param name="metadata">Wrap the results in an AvatarList. (optional)</param>
        /// <param name="minPrice"> (optional)</param>
        /// <param name="maxPrice"> (optional)</param>
        /// <param name="performanceAtLeast"> (optional)</param>
        /// <param name="minAssetVersion"> (optional)</param>
        /// <param name="maxAssetVersion"> (optional)</param>
        /// <returns>ApiResponse of SearchAvatarsResult</returns>
        ApiResponse<SearchAvatarsResult> SearchAvatarsWithHttpInfo(bool? featured = default, SortOptionAvatar? sort = default, string? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, bool? isInternalVariant = default, SearchAvatarsMarketplace? marketplace = default, string? search = default, bool? metadata = default, int? minPrice = default, int? maxPrice = default, int? performanceAtLeast = default, int? minAssetVersion = default, int? maxAssetVersion = default);
        /// <summary>
        /// Select Avatar
        /// </summary>
        /// <remarks>
        /// Switches into that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>CurrentUser</returns>
        CurrentUser SelectAvatar(string avatarId);

        /// <summary>
        /// Select Avatar
        /// </summary>
        /// <remarks>
        /// Switches into that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ApiResponse of CurrentUser</returns>
        ApiResponse<CurrentUser> SelectAvatarWithHttpInfo(string avatarId);
        /// <summary>
        /// Select Fallback Avatar
        /// </summary>
        /// <remarks>
        /// Switches into that avatar as your fallback avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>CurrentUser</returns>
        CurrentUser SelectFallbackAvatar(string avatarId);

        /// <summary>
        /// Select Fallback Avatar
        /// </summary>
        /// <remarks>
        /// Switches into that avatar as your fallback avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ApiResponse of CurrentUser</returns>
        ApiResponse<CurrentUser> SelectFallbackAvatarWithHttpInfo(string avatarId);
        /// <summary>
        /// Update Avatar
        /// </summary>
        /// <remarks>
        /// Update information about a specific avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="updateAvatarRequest"> (optional)</param>
        /// <returns>Avatar</returns>
        Avatar UpdateAvatar(string avatarId, UpdateAvatarRequest? updateAvatarRequest = default);

        /// <summary>
        /// Update Avatar
        /// </summary>
        /// <remarks>
        /// Update information about a specific avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="updateAvatarRequest"> (optional)</param>
        /// <returns>ApiResponse of Avatar</returns>
        ApiResponse<Avatar> UpdateAvatarWithHttpInfo(string avatarId, UpdateAvatarRequest? updateAvatarRequest = default);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IAvatarsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Create Avatar
        /// </summary>
        /// <remarks>
        /// Create an avatar. It&#39;s possible to optionally specify a ID if you want a custom one. Attempting to create an Avatar with an already claimed ID will result in a DB error.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createAvatarRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Avatar</returns>
        System.Threading.Tasks.Task<Avatar> CreateAvatarAsync(CreateAvatarRequest? createAvatarRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Avatar
        /// </summary>
        /// <remarks>
        /// Create an avatar. It&#39;s possible to optionally specify a ID if you want a custom one. Attempting to create an Avatar with an already claimed ID will result in a DB error.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createAvatarRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Avatar)</returns>
        System.Threading.Tasks.Task<ApiResponse<Avatar>> CreateAvatarWithHttpInfoAsync(CreateAvatarRequest? createAvatarRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Avatar
        /// </summary>
        /// <remarks>
        /// Delete an avatar. Notice an avatar is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The AvatarID is permanently reserved.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Avatar</returns>
        System.Threading.Tasks.Task<Avatar> DeleteAvatarAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Avatar
        /// </summary>
        /// <remarks>
        /// Delete an avatar. Notice an avatar is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The AvatarID is permanently reserved.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Avatar)</returns>
        System.Threading.Tasks.Task<ApiResponse<Avatar>> DeleteAvatarWithHttpInfoAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete generated Impostor
        /// </summary>
        /// <remarks>
        /// Delete generated Impostor for that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DeleteImpostorResult</returns>
        System.Threading.Tasks.Task<DeleteImpostorResult> DeleteImpostorAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete generated Impostor
        /// </summary>
        /// <remarks>
        /// Delete generated Impostor for that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DeleteImpostorResult)</returns>
        System.Threading.Tasks.Task<ApiResponse<DeleteImpostorResult>> DeleteImpostorWithHttpInfoAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Enqueue Impostor generation
        /// </summary>
        /// <remarks>
        /// Enqueue Impostor generation for that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ServiceStatus</returns>
        System.Threading.Tasks.Task<ServiceStatus> EnqueueImpostorAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Enqueue Impostor generation
        /// </summary>
        /// <remarks>
        /// Enqueue Impostor generation for that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ServiceStatus)</returns>
        System.Threading.Tasks.Task<ApiResponse<ServiceStatus>> EnqueueImpostorWithHttpInfoAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Avatar
        /// </summary>
        /// <remarks>
        /// Get information about a specific Avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="getListingData"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Avatar</returns>
        System.Threading.Tasks.Task<Avatar> GetAvatarAsync(string avatarId, bool? getListingData = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Avatar
        /// </summary>
        /// <remarks>
        /// Get information about a specific Avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="getListingData"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Avatar)</returns>
        System.Threading.Tasks.Task<ApiResponse<Avatar>> GetAvatarWithHttpInfoAsync(string avatarId, bool? getListingData = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Avatar Styles
        /// </summary>
        /// <remarks>
        /// List avatar styles.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;AvatarStyle&gt;</returns>
        System.Threading.Tasks.Task<List<AvatarStyle>> GetAvatarStylesAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Avatar Styles
        /// </summary>
        /// <remarks>
        /// List avatar styles.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;AvatarStyle&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<AvatarStyle>>> GetAvatarStylesWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Favorited Avatars
        /// </summary>
        /// <remarks>
        /// Search and list favorited avatars by query filters.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="search">Filters by world name. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="userId">Target user to see information on, admin-only. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Avatar&gt;</returns>
        System.Threading.Tasks.Task<List<Avatar>> GetFavoritedAvatarsAsync(bool? featured = default, SortOptionAvatar? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Favorited Avatars
        /// </summary>
        /// <remarks>
        /// Search and list favorited avatars by query filters.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="search">Filters by world name. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="userId">Target user to see information on, admin-only. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Avatar&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Avatar>>> GetFavoritedAvatarsWithHttpInfoAsync(bool? featured = default, SortOptionAvatar? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Impostor Queue Stats
        /// </summary>
        /// <remarks>
        /// Gets service stats for queued impostor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ServiceQueueStats</returns>
        System.Threading.Tasks.Task<ServiceQueueStats> GetImpostorQueueStatsAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Impostor Queue Stats
        /// </summary>
        /// <remarks>
        /// Gets service stats for queued impostor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ServiceQueueStats)</returns>
        System.Threading.Tasks.Task<ApiResponse<ServiceQueueStats>> GetImpostorQueueStatsWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Licensed Avatars
        /// </summary>
        /// <remarks>
        /// List licensed avatars.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Avatar&gt;</returns>
        System.Threading.Tasks.Task<List<Avatar>> GetLicensedAvatarsAsync(int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Licensed Avatars
        /// </summary>
        /// <remarks>
        /// List licensed avatars.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Avatar&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Avatar>>> GetLicensedAvatarsWithHttpInfoAsync(int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Own Avatar
        /// </summary>
        /// <remarks>
        /// Get the current avatar for the user. This will return an error for any other user than the one logged in.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Avatar</returns>
        System.Threading.Tasks.Task<Avatar> GetOwnAvatarAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Own Avatar
        /// </summary>
        /// <remarks>
        /// Get the current avatar for the user. This will return an error for any other user than the one logged in.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Avatar)</returns>
        System.Threading.Tasks.Task<ApiResponse<Avatar>> GetOwnAvatarWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search Avatars
        /// </summary>
        /// <remarks>
        /// Search and list avatars by query filters. Without &#x60;marketplace&#x60;, you can only search your own or featured avatars.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own avatars. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="marketplace">Search avatars listed in the marketplace. (optional)</param>
        /// <param name="search">Text to search for. Requires &#x60;marketplace&#x60;. (optional)</param>
        /// <param name="metadata">Wrap the results in an AvatarList. (optional)</param>
        /// <param name="minPrice"> (optional)</param>
        /// <param name="maxPrice"> (optional)</param>
        /// <param name="performanceAtLeast"> (optional)</param>
        /// <param name="minAssetVersion"> (optional)</param>
        /// <param name="maxAssetVersion"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchAvatarsResult</returns>
        System.Threading.Tasks.Task<SearchAvatarsResult> SearchAvatarsAsync(bool? featured = default, SortOptionAvatar? sort = default, string? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, bool? isInternalVariant = default, SearchAvatarsMarketplace? marketplace = default, string? search = default, bool? metadata = default, int? minPrice = default, int? maxPrice = default, int? performanceAtLeast = default, int? minAssetVersion = default, int? maxAssetVersion = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search Avatars
        /// </summary>
        /// <remarks>
        /// Search and list avatars by query filters. Without &#x60;marketplace&#x60;, you can only search your own or featured avatars.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own avatars. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="marketplace">Search avatars listed in the marketplace. (optional)</param>
        /// <param name="search">Text to search for. Requires &#x60;marketplace&#x60;. (optional)</param>
        /// <param name="metadata">Wrap the results in an AvatarList. (optional)</param>
        /// <param name="minPrice"> (optional)</param>
        /// <param name="maxPrice"> (optional)</param>
        /// <param name="performanceAtLeast"> (optional)</param>
        /// <param name="minAssetVersion"> (optional)</param>
        /// <param name="maxAssetVersion"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchAvatarsResult)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchAvatarsResult>> SearchAvatarsWithHttpInfoAsync(bool? featured = default, SortOptionAvatar? sort = default, string? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, bool? isInternalVariant = default, SearchAvatarsMarketplace? marketplace = default, string? search = default, bool? metadata = default, int? minPrice = default, int? maxPrice = default, int? performanceAtLeast = default, int? minAssetVersion = default, int? maxAssetVersion = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Select Avatar
        /// </summary>
        /// <remarks>
        /// Switches into that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        System.Threading.Tasks.Task<CurrentUser> SelectAvatarAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Select Avatar
        /// </summary>
        /// <remarks>
        /// Switches into that avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        System.Threading.Tasks.Task<ApiResponse<CurrentUser>> SelectAvatarWithHttpInfoAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Select Fallback Avatar
        /// </summary>
        /// <remarks>
        /// Switches into that avatar as your fallback avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        System.Threading.Tasks.Task<CurrentUser> SelectFallbackAvatarAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Select Fallback Avatar
        /// </summary>
        /// <remarks>
        /// Switches into that avatar as your fallback avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        System.Threading.Tasks.Task<ApiResponse<CurrentUser>> SelectFallbackAvatarWithHttpInfoAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Avatar
        /// </summary>
        /// <remarks>
        /// Update information about a specific avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="updateAvatarRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Avatar</returns>
        System.Threading.Tasks.Task<Avatar> UpdateAvatarAsync(string avatarId, UpdateAvatarRequest? updateAvatarRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Avatar
        /// </summary>
        /// <remarks>
        /// Update information about a specific avatar.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="updateAvatarRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Avatar)</returns>
        System.Threading.Tasks.Task<ApiResponse<Avatar>> UpdateAvatarWithHttpInfoAsync(string avatarId, UpdateAvatarRequest? updateAvatarRequest = default, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IAvatarsApi : IAvatarsApiSync, IAvatarsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class AvatarsApi : IDisposable, IAvatarsApi
    {
        private VRChat.API.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="AvatarsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public AvatarsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AvatarsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public AvatarsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="AvatarsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public AvatarsApi(VRChat.API.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="AvatarsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public AvatarsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AvatarsApi"/> class.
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
        public AvatarsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="AvatarsApi"/> class using Configuration object.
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
        public AvatarsApi(HttpClient client, VRChat.API.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="AvatarsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public AvatarsApi(VRChat.API.Client.ISynchronousClient client, VRChat.API.Client.IAsynchronousClient asyncClient, VRChat.API.Client.IReadableConfiguration configuration)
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
        /// Create Avatar Create an avatar. It&#39;s possible to optionally specify a ID if you want a custom one. Attempting to create an Avatar with an already claimed ID will result in a DB error.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createAvatarRequest"> (optional)</param>
        /// <returns>Avatar</returns>
        public Avatar CreateAvatar(CreateAvatarRequest? createAvatarRequest = default)
        {
            VRChat.API.Client.ApiResponse<Avatar> localVarResponse = CreateAvatarWithHttpInfo(createAvatarRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create Avatar Create an avatar. It&#39;s possible to optionally specify a ID if you want a custom one. Attempting to create an Avatar with an already claimed ID will result in a DB error.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createAvatarRequest"> (optional)</param>
        /// <returns>ApiResponse of Avatar</returns>
        public VRChat.API.Client.ApiResponse<Avatar> CreateAvatarWithHttpInfo(CreateAvatarRequest? createAvatarRequest = default)
        {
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

            localVarRequestOptions.Data = createAvatarRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<Avatar>("/avatars", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Avatar>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Avatar), ex.Message);
            }
        }

        /// <summary>
        /// Create Avatar Create an avatar. It&#39;s possible to optionally specify a ID if you want a custom one. Attempting to create an Avatar with an already claimed ID will result in a DB error.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createAvatarRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Avatar</returns>
        public async System.Threading.Tasks.Task<Avatar> CreateAvatarAsync(CreateAvatarRequest? createAvatarRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Avatar> localVarResponse = await CreateAvatarWithHttpInfoAsync(createAvatarRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create Avatar Create an avatar. It&#39;s possible to optionally specify a ID if you want a custom one. Attempting to create an Avatar with an already claimed ID will result in a DB error.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createAvatarRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Avatar)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Avatar>> CreateAvatarWithHttpInfoAsync(CreateAvatarRequest? createAvatarRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {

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

            localVarRequestOptions.Data = createAvatarRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<Avatar>("/avatars", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Avatar>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Avatar), ex.Message);
            }
        }

        /// <summary>
        /// Delete Avatar Delete an avatar. Notice an avatar is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The AvatarID is permanently reserved.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>Avatar</returns>
        public Avatar DeleteAvatar(string avatarId)
        {
            VRChat.API.Client.ApiResponse<Avatar> localVarResponse = DeleteAvatarWithHttpInfo(avatarId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Avatar Delete an avatar. Notice an avatar is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The AvatarID is permanently reserved.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ApiResponse of Avatar</returns>
        public VRChat.API.Client.ApiResponse<Avatar> DeleteAvatarWithHttpInfo(string avatarId)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->DeleteAvatar");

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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<Avatar>("/avatars/{avatarId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Avatar>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Avatar), ex.Message);
            }
        }

        /// <summary>
        /// Delete Avatar Delete an avatar. Notice an avatar is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The AvatarID is permanently reserved.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Avatar</returns>
        public async System.Threading.Tasks.Task<Avatar> DeleteAvatarAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Avatar> localVarResponse = await DeleteAvatarWithHttpInfoAsync(avatarId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Avatar Delete an avatar. Notice an avatar is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The AvatarID is permanently reserved.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Avatar)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Avatar>> DeleteAvatarWithHttpInfoAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->DeleteAvatar");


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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Avatar>("/avatars/{avatarId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Avatar>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Avatar), ex.Message);
            }
        }

        /// <summary>
        /// Delete generated Impostor Delete generated Impostor for that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>DeleteImpostorResult</returns>
        public DeleteImpostorResult DeleteImpostor(string avatarId)
        {
            VRChat.API.Client.ApiResponse<DeleteImpostorResult> localVarResponse = DeleteImpostorWithHttpInfo(avatarId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteImpostor", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete generated Impostor Delete generated Impostor for that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ApiResponse of DeleteImpostorResult</returns>
        public VRChat.API.Client.ApiResponse<DeleteImpostorResult> DeleteImpostorWithHttpInfo(string avatarId)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->DeleteImpostor");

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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<DeleteImpostorResult>("/avatars/{avatarId}/impostor", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<DeleteImpostorResult>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(DeleteImpostorResult), ex.Message);
            }
        }

        /// <summary>
        /// Delete generated Impostor Delete generated Impostor for that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DeleteImpostorResult</returns>
        public async System.Threading.Tasks.Task<DeleteImpostorResult> DeleteImpostorAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<DeleteImpostorResult> localVarResponse = await DeleteImpostorWithHttpInfoAsync(avatarId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteImpostor", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete generated Impostor Delete generated Impostor for that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DeleteImpostorResult)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<DeleteImpostorResult>> DeleteImpostorWithHttpInfoAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->DeleteImpostor");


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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<DeleteImpostorResult>("/avatars/{avatarId}/impostor", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<DeleteImpostorResult>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(DeleteImpostorResult), ex.Message);
            }
        }

        /// <summary>
        /// Enqueue Impostor generation Enqueue Impostor generation for that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ServiceStatus</returns>
        public ServiceStatus EnqueueImpostor(string avatarId)
        {
            VRChat.API.Client.ApiResponse<ServiceStatus> localVarResponse = EnqueueImpostorWithHttpInfo(avatarId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("EnqueueImpostor", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Enqueue Impostor generation Enqueue Impostor generation for that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ApiResponse of ServiceStatus</returns>
        public VRChat.API.Client.ApiResponse<ServiceStatus> EnqueueImpostorWithHttpInfo(string avatarId)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->EnqueueImpostor");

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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<ServiceStatus>("/avatars/{avatarId}/impostor/enqueue", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<ServiceStatus>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(ServiceStatus), ex.Message);
            }
        }

        /// <summary>
        /// Enqueue Impostor generation Enqueue Impostor generation for that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ServiceStatus</returns>
        public async System.Threading.Tasks.Task<ServiceStatus> EnqueueImpostorAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<ServiceStatus> localVarResponse = await EnqueueImpostorWithHttpInfoAsync(avatarId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("EnqueueImpostor", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Enqueue Impostor generation Enqueue Impostor generation for that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ServiceStatus)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<ServiceStatus>> EnqueueImpostorWithHttpInfoAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->EnqueueImpostor");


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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<ServiceStatus>("/avatars/{avatarId}/impostor/enqueue", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<ServiceStatus>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(ServiceStatus), ex.Message);
            }
        }

        /// <summary>
        /// Get Avatar Get information about a specific Avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="getListingData"> (optional)</param>
        /// <returns>Avatar</returns>
        public Avatar GetAvatar(string avatarId, bool? getListingData = default)
        {
            VRChat.API.Client.ApiResponse<Avatar> localVarResponse = GetAvatarWithHttpInfo(avatarId, getListingData);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Avatar Get information about a specific Avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="getListingData"> (optional)</param>
        /// <returns>ApiResponse of Avatar</returns>
        public VRChat.API.Client.ApiResponse<Avatar> GetAvatarWithHttpInfo(string avatarId, bool? getListingData = default)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->GetAvatar");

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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter
            if (getListingData != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "getListingData", getListingData));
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
                var localVarResponse = this.Client.Get<Avatar>("/avatars/{avatarId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Avatar>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Avatar), ex.Message);
            }
        }

        /// <summary>
        /// Get Avatar Get information about a specific Avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="getListingData"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Avatar</returns>
        public async System.Threading.Tasks.Task<Avatar> GetAvatarAsync(string avatarId, bool? getListingData = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Avatar> localVarResponse = await GetAvatarWithHttpInfoAsync(avatarId, getListingData, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Avatar Get information about a specific Avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="getListingData"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Avatar)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Avatar>> GetAvatarWithHttpInfoAsync(string avatarId, bool? getListingData = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->GetAvatar");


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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter
            if (getListingData != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "getListingData", getListingData));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<Avatar>("/avatars/{avatarId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Avatar>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Avatar), ex.Message);
            }
        }

        /// <summary>
        /// Get Avatar Styles List avatar styles.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>List&lt;AvatarStyle&gt;</returns>
        public List<AvatarStyle> GetAvatarStyles()
        {
            VRChat.API.Client.ApiResponse<List<AvatarStyle>> localVarResponse = GetAvatarStylesWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAvatarStyles", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Avatar Styles List avatar styles.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of List&lt;AvatarStyle&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<AvatarStyle>> GetAvatarStylesWithHttpInfo()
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
                var localVarResponse = this.Client.Get<List<AvatarStyle>>("/avatarStyles", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<AvatarStyle>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<AvatarStyle>), ex.Message);
            }
        }

        /// <summary>
        /// Get Avatar Styles List avatar styles.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;AvatarStyle&gt;</returns>
        public async System.Threading.Tasks.Task<List<AvatarStyle>> GetAvatarStylesAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<AvatarStyle>> localVarResponse = await GetAvatarStylesWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAvatarStyles", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Avatar Styles List avatar styles.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;AvatarStyle&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<AvatarStyle>>> GetAvatarStylesWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<AvatarStyle>>("/avatarStyles", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<AvatarStyle>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<AvatarStyle>), ex.Message);
            }
        }

        /// <summary>
        /// List Favorited Avatars Search and list favorited avatars by query filters.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="search">Filters by world name. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="userId">Target user to see information on, admin-only. (optional)</param>
        /// <returns>List&lt;Avatar&gt;</returns>
        public List<Avatar> GetFavoritedAvatars(bool? featured = default, SortOptionAvatar? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default)
        {
            VRChat.API.Client.ApiResponse<List<Avatar>> localVarResponse = GetFavoritedAvatarsWithHttpInfo(featured, sort, n, order, offset, search, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFavoritedAvatars", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Favorited Avatars Search and list favorited avatars by query filters.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="search">Filters by world name. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="userId">Target user to see information on, admin-only. (optional)</param>
        /// <returns>ApiResponse of List&lt;Avatar&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<Avatar>> GetFavoritedAvatarsWithHttpInfo(bool? featured = default, SortOptionAvatar? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default)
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

            if (featured != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "featured", featured));
            }
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (order != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "order", order));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (search != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "search", search));
            }
            if (tag != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "tag", tag));
            }
            if (notag != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "notag", notag));
            }
            if (releaseStatus != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "releaseStatus", releaseStatus));
            }
            if (maxUnityVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "maxUnityVersion", maxUnityVersion));
            }
            if (minUnityVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minUnityVersion", minUnityVersion));
            }
            if (platform != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "platform", platform));
            }
            if (userId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "userId", userId));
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
                var localVarResponse = this.Client.Get<List<Avatar>>("/avatars/favorites", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Avatar>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Avatar>), ex.Message);
            }
        }

        /// <summary>
        /// List Favorited Avatars Search and list favorited avatars by query filters.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="search">Filters by world name. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="userId">Target user to see information on, admin-only. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Avatar&gt;</returns>
        public async System.Threading.Tasks.Task<List<Avatar>> GetFavoritedAvatarsAsync(bool? featured = default, SortOptionAvatar? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<Avatar>> localVarResponse = await GetFavoritedAvatarsWithHttpInfoAsync(featured, sort, n, order, offset, search, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFavoritedAvatars", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Favorited Avatars Search and list favorited avatars by query filters.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="search">Filters by world name. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="userId">Target user to see information on, admin-only. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Avatar&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<Avatar>>> GetFavoritedAvatarsWithHttpInfoAsync(bool? featured = default, SortOptionAvatar? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (featured != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "featured", featured));
            }
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (order != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "order", order));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (search != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "search", search));
            }
            if (tag != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "tag", tag));
            }
            if (notag != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "notag", notag));
            }
            if (releaseStatus != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "releaseStatus", releaseStatus));
            }
            if (maxUnityVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "maxUnityVersion", maxUnityVersion));
            }
            if (minUnityVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minUnityVersion", minUnityVersion));
            }
            if (platform != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "platform", platform));
            }
            if (userId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "userId", userId));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<Avatar>>("/avatars/favorites", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Avatar>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Avatar>), ex.Message);
            }
        }

        /// <summary>
        /// Get Impostor Queue Stats Gets service stats for queued impostor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ServiceQueueStats</returns>
        public ServiceQueueStats GetImpostorQueueStats()
        {
            VRChat.API.Client.ApiResponse<ServiceQueueStats> localVarResponse = GetImpostorQueueStatsWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetImpostorQueueStats", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Impostor Queue Stats Gets service stats for queued impostor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of ServiceQueueStats</returns>
        public VRChat.API.Client.ApiResponse<ServiceQueueStats> GetImpostorQueueStatsWithHttpInfo()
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
                var localVarResponse = this.Client.Get<ServiceQueueStats>("/avatars/impostor/queue/stats", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<ServiceQueueStats>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(ServiceQueueStats), ex.Message);
            }
        }

        /// <summary>
        /// Get Impostor Queue Stats Gets service stats for queued impostor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ServiceQueueStats</returns>
        public async System.Threading.Tasks.Task<ServiceQueueStats> GetImpostorQueueStatsAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<ServiceQueueStats> localVarResponse = await GetImpostorQueueStatsWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetImpostorQueueStats", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Impostor Queue Stats Gets service stats for queued impostor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ServiceQueueStats)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<ServiceQueueStats>> GetImpostorQueueStatsWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<ServiceQueueStats>("/avatars/impostor/queue/stats", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<ServiceQueueStats>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(ServiceQueueStats), ex.Message);
            }
        }

        /// <summary>
        /// List Licensed Avatars List licensed avatars.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;Avatar&gt;</returns>
        public List<Avatar> GetLicensedAvatars(int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<Avatar>> localVarResponse = GetLicensedAvatarsWithHttpInfo(n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetLicensedAvatars", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Licensed Avatars List licensed avatars.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;Avatar&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<Avatar>> GetLicensedAvatarsWithHttpInfo(int? n = default, int? offset = default)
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
                var localVarResponse = this.Client.Get<List<Avatar>>("/avatars/licensed", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Avatar>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Avatar>), ex.Message);
            }
        }

        /// <summary>
        /// List Licensed Avatars List licensed avatars.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Avatar&gt;</returns>
        public async System.Threading.Tasks.Task<List<Avatar>> GetLicensedAvatarsAsync(int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<Avatar>> localVarResponse = await GetLicensedAvatarsWithHttpInfoAsync(n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetLicensedAvatars", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Licensed Avatars List licensed avatars.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Avatar&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<Avatar>>> GetLicensedAvatarsWithHttpInfoAsync(int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<Avatar>>("/avatars/licensed", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Avatar>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Avatar>), ex.Message);
            }
        }

        /// <summary>
        /// Get Own Avatar Get the current avatar for the user. This will return an error for any other user than the one logged in.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>Avatar</returns>
        public Avatar GetOwnAvatar(string userId)
        {
            VRChat.API.Client.ApiResponse<Avatar> localVarResponse = GetOwnAvatarWithHttpInfo(userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetOwnAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Own Avatar Get the current avatar for the user. This will return an error for any other user than the one logged in.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of Avatar</returns>
        public VRChat.API.Client.ApiResponse<Avatar> GetOwnAvatarWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling AvatarsApi->GetOwnAvatar");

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
                var localVarResponse = this.Client.Get<Avatar>("/users/{userId}/avatar", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Avatar>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Avatar), ex.Message);
            }
        }

        /// <summary>
        /// Get Own Avatar Get the current avatar for the user. This will return an error for any other user than the one logged in.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Avatar</returns>
        public async System.Threading.Tasks.Task<Avatar> GetOwnAvatarAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Avatar> localVarResponse = await GetOwnAvatarWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetOwnAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Own Avatar Get the current avatar for the user. This will return an error for any other user than the one logged in.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Avatar)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Avatar>> GetOwnAvatarWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling AvatarsApi->GetOwnAvatar");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<Avatar>("/users/{userId}/avatar", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Avatar>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Avatar), ex.Message);
            }
        }

        /// <summary>
        /// Search Avatars Search and list avatars by query filters. Without &#x60;marketplace&#x60;, you can only search your own or featured avatars.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own avatars. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="marketplace">Search avatars listed in the marketplace. (optional)</param>
        /// <param name="search">Text to search for. Requires &#x60;marketplace&#x60;. (optional)</param>
        /// <param name="metadata">Wrap the results in an AvatarList. (optional)</param>
        /// <param name="minPrice"> (optional)</param>
        /// <param name="maxPrice"> (optional)</param>
        /// <param name="performanceAtLeast"> (optional)</param>
        /// <param name="minAssetVersion"> (optional)</param>
        /// <param name="maxAssetVersion"> (optional)</param>
        /// <returns>SearchAvatarsResult</returns>
        public SearchAvatarsResult SearchAvatars(bool? featured = default, SortOptionAvatar? sort = default, string? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, bool? isInternalVariant = default, SearchAvatarsMarketplace? marketplace = default, string? search = default, bool? metadata = default, int? minPrice = default, int? maxPrice = default, int? performanceAtLeast = default, int? minAssetVersion = default, int? maxAssetVersion = default)
        {
            VRChat.API.Client.ApiResponse<SearchAvatarsResult> localVarResponse = SearchAvatarsWithHttpInfo(featured, sort, user, userId, n, order, offset, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, isInternalVariant, marketplace, search, metadata, minPrice, maxPrice, performanceAtLeast, minAssetVersion, maxAssetVersion);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchAvatars", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Avatars Search and list avatars by query filters. Without &#x60;marketplace&#x60;, you can only search your own or featured avatars.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own avatars. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="marketplace">Search avatars listed in the marketplace. (optional)</param>
        /// <param name="search">Text to search for. Requires &#x60;marketplace&#x60;. (optional)</param>
        /// <param name="metadata">Wrap the results in an AvatarList. (optional)</param>
        /// <param name="minPrice"> (optional)</param>
        /// <param name="maxPrice"> (optional)</param>
        /// <param name="performanceAtLeast"> (optional)</param>
        /// <param name="minAssetVersion"> (optional)</param>
        /// <param name="maxAssetVersion"> (optional)</param>
        /// <returns>ApiResponse of SearchAvatarsResult</returns>
        public VRChat.API.Client.ApiResponse<SearchAvatarsResult> SearchAvatarsWithHttpInfo(bool? featured = default, SortOptionAvatar? sort = default, string? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, bool? isInternalVariant = default, SearchAvatarsMarketplace? marketplace = default, string? search = default, bool? metadata = default, int? minPrice = default, int? maxPrice = default, int? performanceAtLeast = default, int? minAssetVersion = default, int? maxAssetVersion = default)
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

            if (featured != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "featured", featured));
            }
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (user != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "user", user));
            }
            if (userId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "userId", userId));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (order != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "order", order));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (tag != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "tag", tag));
            }
            if (notag != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "notag", notag));
            }
            if (releaseStatus != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "releaseStatus", releaseStatus));
            }
            if (maxUnityVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "maxUnityVersion", maxUnityVersion));
            }
            if (minUnityVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minUnityVersion", minUnityVersion));
            }
            if (platform != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "platform", platform));
            }
            if (isInternalVariant != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "isInternalVariant", isInternalVariant));
            }
            if (marketplace != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "marketplace", marketplace));
            }
            if (search != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "search", search));
            }
            if (metadata != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "metadata", metadata));
            }
            if (minPrice != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minPrice", minPrice));
            }
            if (maxPrice != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "maxPrice", maxPrice));
            }
            if (performanceAtLeast != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "performanceAtLeast", performanceAtLeast));
            }
            if (minAssetVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minAssetVersion", minAssetVersion));
            }
            if (maxAssetVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "maxAssetVersion", maxAssetVersion));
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
                var localVarResponse = this.Client.Get<SearchAvatarsResult>("/avatars", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<SearchAvatarsResult>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(SearchAvatarsResult), ex.Message);
            }
        }

        /// <summary>
        /// Search Avatars Search and list avatars by query filters. Without &#x60;marketplace&#x60;, you can only search your own or featured avatars.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own avatars. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="marketplace">Search avatars listed in the marketplace. (optional)</param>
        /// <param name="search">Text to search for. Requires &#x60;marketplace&#x60;. (optional)</param>
        /// <param name="metadata">Wrap the results in an AvatarList. (optional)</param>
        /// <param name="minPrice"> (optional)</param>
        /// <param name="maxPrice"> (optional)</param>
        /// <param name="performanceAtLeast"> (optional)</param>
        /// <param name="minAssetVersion"> (optional)</param>
        /// <param name="maxAssetVersion"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchAvatarsResult</returns>
        public async System.Threading.Tasks.Task<SearchAvatarsResult> SearchAvatarsAsync(bool? featured = default, SortOptionAvatar? sort = default, string? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, bool? isInternalVariant = default, SearchAvatarsMarketplace? marketplace = default, string? search = default, bool? metadata = default, int? minPrice = default, int? maxPrice = default, int? performanceAtLeast = default, int? minAssetVersion = default, int? maxAssetVersion = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<SearchAvatarsResult> localVarResponse = await SearchAvatarsWithHttpInfoAsync(featured, sort, user, userId, n, order, offset, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, isInternalVariant, marketplace, search, metadata, minPrice, maxPrice, performanceAtLeast, minAssetVersion, maxAssetVersion, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchAvatars", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Avatars Search and list avatars by query filters. Without &#x60;marketplace&#x60;, you can only search your own or featured avatars.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own avatars. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="order">Result ordering (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="tag">Tags to include (comma-separated). Any of the tags needs to be present. (optional)</param>
        /// <param name="notag">Tags to exclude (comma-separated). (optional)</param>
        /// <param name="releaseStatus">Filter by ReleaseStatus. (optional)</param>
        /// <param name="maxUnityVersion">The maximum Unity version supported by the asset. (optional)</param>
        /// <param name="minUnityVersion">The minimum Unity version supported by the asset. (optional)</param>
        /// <param name="platform">The platform the asset supports. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="marketplace">Search avatars listed in the marketplace. (optional)</param>
        /// <param name="search">Text to search for. Requires &#x60;marketplace&#x60;. (optional)</param>
        /// <param name="metadata">Wrap the results in an AvatarList. (optional)</param>
        /// <param name="minPrice"> (optional)</param>
        /// <param name="maxPrice"> (optional)</param>
        /// <param name="performanceAtLeast"> (optional)</param>
        /// <param name="minAssetVersion"> (optional)</param>
        /// <param name="maxAssetVersion"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchAvatarsResult)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<SearchAvatarsResult>> SearchAvatarsWithHttpInfoAsync(bool? featured = default, SortOptionAvatar? sort = default, string? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, bool? isInternalVariant = default, SearchAvatarsMarketplace? marketplace = default, string? search = default, bool? metadata = default, int? minPrice = default, int? maxPrice = default, int? performanceAtLeast = default, int? minAssetVersion = default, int? maxAssetVersion = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (featured != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "featured", featured));
            }
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (user != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "user", user));
            }
            if (userId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "userId", userId));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (order != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "order", order));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (tag != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "tag", tag));
            }
            if (notag != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "notag", notag));
            }
            if (releaseStatus != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "releaseStatus", releaseStatus));
            }
            if (maxUnityVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "maxUnityVersion", maxUnityVersion));
            }
            if (minUnityVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minUnityVersion", minUnityVersion));
            }
            if (platform != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "platform", platform));
            }
            if (isInternalVariant != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "isInternalVariant", isInternalVariant));
            }
            if (marketplace != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "marketplace", marketplace));
            }
            if (search != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "search", search));
            }
            if (metadata != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "metadata", metadata));
            }
            if (minPrice != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minPrice", minPrice));
            }
            if (maxPrice != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "maxPrice", maxPrice));
            }
            if (performanceAtLeast != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "performanceAtLeast", performanceAtLeast));
            }
            if (minAssetVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minAssetVersion", minAssetVersion));
            }
            if (maxAssetVersion != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "maxAssetVersion", maxAssetVersion));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<SearchAvatarsResult>("/avatars", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<SearchAvatarsResult>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(SearchAvatarsResult), ex.Message);
            }
        }

        /// <summary>
        /// Select Avatar Switches into that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>CurrentUser</returns>
        public CurrentUser SelectAvatar(string avatarId)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = SelectAvatarWithHttpInfo(avatarId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SelectAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Select Avatar Switches into that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ApiResponse of CurrentUser</returns>
        public VRChat.API.Client.ApiResponse<CurrentUser> SelectAvatarWithHttpInfo(string avatarId)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->SelectAvatar");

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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<CurrentUser>("/avatars/{avatarId}/select", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Select Avatar Switches into that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        public async System.Threading.Tasks.Task<CurrentUser> SelectAvatarAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = await SelectAvatarWithHttpInfoAsync(avatarId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SelectAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Select Avatar Switches into that avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CurrentUser>> SelectAvatarWithHttpInfoAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->SelectAvatar");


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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<CurrentUser>("/avatars/{avatarId}/select", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Select Fallback Avatar Switches into that avatar as your fallback avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>CurrentUser</returns>
        public CurrentUser SelectFallbackAvatar(string avatarId)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = SelectFallbackAvatarWithHttpInfo(avatarId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SelectFallbackAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Select Fallback Avatar Switches into that avatar as your fallback avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <returns>ApiResponse of CurrentUser</returns>
        public VRChat.API.Client.ApiResponse<CurrentUser> SelectFallbackAvatarWithHttpInfo(string avatarId)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->SelectFallbackAvatar");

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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<CurrentUser>("/avatars/{avatarId}/selectFallback", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Select Fallback Avatar Switches into that avatar as your fallback avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CurrentUser</returns>
        public async System.Threading.Tasks.Task<CurrentUser> SelectFallbackAvatarAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CurrentUser> localVarResponse = await SelectFallbackAvatarWithHttpInfoAsync(avatarId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SelectFallbackAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Select Fallback Avatar Switches into that avatar as your fallback avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CurrentUser)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CurrentUser>> SelectFallbackAvatarWithHttpInfoAsync(string avatarId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->SelectFallbackAvatar");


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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<CurrentUser>("/avatars/{avatarId}/selectFallback", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CurrentUser>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CurrentUser), ex.Message);
            }
        }

        /// <summary>
        /// Update Avatar Update information about a specific avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="updateAvatarRequest"> (optional)</param>
        /// <returns>Avatar</returns>
        public Avatar UpdateAvatar(string avatarId, UpdateAvatarRequest? updateAvatarRequest = default)
        {
            VRChat.API.Client.ApiResponse<Avatar> localVarResponse = UpdateAvatarWithHttpInfo(avatarId, updateAvatarRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Avatar Update information about a specific avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="updateAvatarRequest"> (optional)</param>
        /// <returns>ApiResponse of Avatar</returns>
        public VRChat.API.Client.ApiResponse<Avatar> UpdateAvatarWithHttpInfo(string avatarId, UpdateAvatarRequest? updateAvatarRequest = default)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->UpdateAvatar");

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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter
            localVarRequestOptions.Data = updateAvatarRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<Avatar>("/avatars/{avatarId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Avatar>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Avatar), ex.Message);
            }
        }

        /// <summary>
        /// Update Avatar Update information about a specific avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="updateAvatarRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Avatar</returns>
        public async System.Threading.Tasks.Task<Avatar> UpdateAvatarAsync(string avatarId, UpdateAvatarRequest? updateAvatarRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Avatar> localVarResponse = await UpdateAvatarWithHttpInfoAsync(avatarId, updateAvatarRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateAvatar", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Avatar Update information about a specific avatar.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="avatarId">Must be a valid avatar ID.</param>
        /// <param name="updateAvatarRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Avatar)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Avatar>> UpdateAvatarWithHttpInfoAsync(string avatarId, UpdateAvatarRequest? updateAvatarRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'avatarId' is set
            if (avatarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'avatarId' when calling AvatarsApi->UpdateAvatar");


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

            localVarRequestOptions.PathParameters.Add("avatarId", VRChat.API.Client.ClientUtils.ParameterToString(avatarId)); // path parameter
            localVarRequestOptions.Data = updateAvatarRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<Avatar>("/avatars/{avatarId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Avatar>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Avatar), ex.Message);
            }
        }

    }
}
