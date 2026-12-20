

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
    public interface IWorldsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Add World Tags
        /// </summary>
        /// <remarks>
        /// Adds tags to the world&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <returns>World</returns>
        World AddWorldTags(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest);

        /// <summary>
        /// Add World Tags
        /// </summary>
        /// <remarks>
        /// Adds tags to the world&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <returns>ApiResponse of World</returns>
        ApiResponse<World> AddWorldTagsWithHttpInfo(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest);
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
        /// Create World
        /// </summary>
        /// <remarks>
        /// Create a new world. This endpoint requires &#x60;assetUrl&#x60; to be a valid File object with &#x60;.vrcw&#x60; file extension, and &#x60;imageUrl&#x60; to be a valid File object with an image file extension.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createWorldRequest"> (optional)</param>
        /// <returns>World</returns>
        World CreateWorld(CreateWorldRequest? createWorldRequest = default);

        /// <summary>
        /// Create World
        /// </summary>
        /// <remarks>
        /// Create a new world. This endpoint requires &#x60;assetUrl&#x60; to be a valid File object with &#x60;.vrcw&#x60; file extension, and &#x60;imageUrl&#x60; to be a valid File object with an image file extension.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createWorldRequest"> (optional)</param>
        /// <returns>ApiResponse of World</returns>
        ApiResponse<World> CreateWorldWithHttpInfo(CreateWorldRequest? createWorldRequest = default);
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
        /// Delete World
        /// </summary>
        /// <remarks>
        /// Delete a world. Notice a world is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The WorldID is permanently reserved.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>Object</returns>
        Object DeleteWorld(string worldId);

        /// <summary>
        /// Delete World
        /// </summary>
        /// <remarks>
        /// Delete a world. Notice a world is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The WorldID is permanently reserved.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of Object</returns>
        ApiResponse<Object> DeleteWorldWithHttpInfo(string worldId);
        /// <summary>
        /// Delete World Platform
        /// </summary>
        /// <remarks>
        /// Deletes a world platform.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="publishedPlatform">A platform the world supports.</param>
        /// <returns></returns>
        void DeleteWorldPlatform(string worldId, string publishedPlatform);

        /// <summary>
        /// Delete World Platform
        /// </summary>
        /// <remarks>
        /// Deletes a world platform.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="publishedPlatform">A platform the world supports.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> DeleteWorldPlatformWithHttpInfo(string worldId, string publishedPlatform);
        /// <summary>
        /// Delete World Rating
        /// </summary>
        /// <remarks>
        /// Removes the rating the current user has given a world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>WorldRating</returns>
        WorldRating DeleteWorldRating(string worldId);

        /// <summary>
        /// Delete World Rating
        /// </summary>
        /// <remarks>
        /// Removes the rating the current user has given a world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of WorldRating</returns>
        ApiResponse<WorldRating> DeleteWorldRatingWithHttpInfo(string worldId);
        /// <summary>
        /// List Active Worlds
        /// </summary>
        /// <remarks>
        /// Search and list currently Active worlds by query filters.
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <returns>List&lt;LimitedWorld&gt;</returns>
        List<LimitedWorld> GetActiveWorlds(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default);

        /// <summary>
        /// List Active Worlds
        /// </summary>
        /// <remarks>
        /// Search and list currently Active worlds by query filters.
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <returns>ApiResponse of List&lt;LimitedWorld&gt;</returns>
        ApiResponse<List<LimitedWorld>> GetActiveWorldsWithHttpInfo(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default);
        /// <summary>
        /// List Favorited Worlds
        /// </summary>
        /// <remarks>
        /// Search and list favorited worlds by query filters.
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
        /// <returns>List&lt;FavoritedWorld&gt;</returns>
        List<FavoritedWorld> GetFavoritedWorlds(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default);

        /// <summary>
        /// List Favorited Worlds
        /// </summary>
        /// <remarks>
        /// Search and list favorited worlds by query filters.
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
        /// <returns>ApiResponse of List&lt;FavoritedWorld&gt;</returns>
        ApiResponse<List<FavoritedWorld>> GetFavoritedWorldsWithHttpInfo(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default);
        /// <summary>
        /// List Recent Worlds
        /// </summary>
        /// <remarks>
        /// Search and list recently visited worlds by query filters.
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
        /// <returns>List&lt;World&gt;</returns>
        List<World> GetRecentWorlds(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default);

        /// <summary>
        /// List Recent Worlds
        /// </summary>
        /// <remarks>
        /// Search and list recently visited worlds by query filters.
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
        /// <returns>ApiResponse of List&lt;World&gt;</returns>
        ApiResponse<List<World>> GetRecentWorldsWithHttpInfo(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default);
        /// <summary>
        /// Get World by ID
        /// </summary>
        /// <remarks>
        /// Get information about a specific World. Works unauthenticated but when so will always return &#x60;0&#x60; for certain fields.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>World</returns>
        World GetWorld(string worldId);

        /// <summary>
        /// Get World by ID
        /// </summary>
        /// <remarks>
        /// Get information about a specific World. Works unauthenticated but when so will always return &#x60;0&#x60; for certain fields.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of World</returns>
        ApiResponse<World> GetWorldWithHttpInfo(string worldId);
        /// <summary>
        /// Get World Feedback
        /// </summary>
        /// <remarks>
        /// Returns the report totals for a version of a world the caller owns.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>WorldFeedback</returns>
        WorldFeedback GetWorldFeedback(string worldId, int versionId);

        /// <summary>
        /// Get World Feedback
        /// </summary>
        /// <remarks>
        /// Returns the report totals for a version of a world the caller owns.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of WorldFeedback</returns>
        ApiResponse<WorldFeedback> GetWorldFeedbackWithHttpInfo(string worldId, int versionId);
        /// <summary>
        /// Get World Instance
        /// </summary>
        /// <remarks>
        /// Returns a worlds instance.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="instanceId">Must be a valid instance ID.</param>
        /// <returns>Instance</returns>
        Instance GetWorldInstance(string worldId, string instanceId);

        /// <summary>
        /// Get World Instance
        /// </summary>
        /// <remarks>
        /// Returns a worlds instance.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="instanceId">Must be a valid instance ID.</param>
        /// <returns>ApiResponse of Instance</returns>
        ApiResponse<Instance> GetWorldInstanceWithHttpInfo(string worldId, string instanceId);
        /// <summary>
        /// Get World Metadata
        /// </summary>
        /// <remarks>
        /// Return a worlds custom metadata. This is currently believed to be unused. Metadata can be set with &#x60;updateWorld&#x60; and can be any arbitrary object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>WorldMetadata</returns>
        WorldMetadata GetWorldMetadata(string worldId);

        /// <summary>
        /// Get World Metadata
        /// </summary>
        /// <remarks>
        /// Return a worlds custom metadata. This is currently believed to be unused. Metadata can be set with &#x60;updateWorld&#x60; and can be any arbitrary object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of WorldMetadata</returns>
        ApiResponse<WorldMetadata> GetWorldMetadataWithHttpInfo(string worldId);
        /// <summary>
        /// Get World Publish Status
        /// </summary>
        /// <remarks>
        /// Returns a worlds publish status.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>WorldPublishStatus</returns>
        WorldPublishStatus GetWorldPublishStatus(string worldId);

        /// <summary>
        /// Get World Publish Status
        /// </summary>
        /// <remarks>
        /// Returns a worlds publish status.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of WorldPublishStatus</returns>
        ApiResponse<WorldPublishStatus> GetWorldPublishStatusWithHttpInfo(string worldId);
        /// <summary>
        /// Get World Rating
        /// </summary>
        /// <remarks>
        /// Returns the rating the current user has given a world. &#x60;value&#x60; is &#x60;null&#x60; for a world they have not rated, and for a world ID no world carries.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>WorldRating</returns>
        WorldRating GetWorldRating(string worldId);

        /// <summary>
        /// Get World Rating
        /// </summary>
        /// <remarks>
        /// Returns the rating the current user has given a world. &#x60;value&#x60; is &#x60;null&#x60; for a world they have not rated, and for a world ID no world carries.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of WorldRating</returns>
        ApiResponse<WorldRating> GetWorldRatingWithHttpInfo(string worldId);
        /// <summary>
        /// Publish World
        /// </summary>
        /// <remarks>
        /// Publish a world. You can only publish one world per week.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns></returns>
        void PublishWorld(string worldId);

        /// <summary>
        /// Publish World
        /// </summary>
        /// <remarks>
        /// Publish a world. You can only publish one world per week.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> PublishWorldWithHttpInfo(string worldId);
        /// <summary>
        /// Remove World Tags
        /// </summary>
        /// <remarks>
        /// Remove tags from the world&#39;s profile.  The path is &#x60;deleteTags&#x60;, not &#x60;removeTags&#x60; as the user equivalent uses.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <returns>World</returns>
        World RemoveWorldTags(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest);

        /// <summary>
        /// Remove World Tags
        /// </summary>
        /// <remarks>
        /// Remove tags from the world&#39;s profile.  The path is &#x60;deleteTags&#x60;, not &#x60;removeTags&#x60; as the user equivalent uses.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <returns>ApiResponse of World</returns>
        ApiResponse<World> RemoveWorldTagsWithHttpInfo(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest);
        /// <summary>
        /// Search All Worlds
        /// </summary>
        /// <remarks>
        /// Search and list any worlds by query filters.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own worlds. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="avatarSpecific">Only search for avatar worlds. (optional)</param>
        /// <returns>List&lt;LimitedWorld&gt;</returns>
        List<LimitedWorld> SearchWorlds(bool? featured = default, SortOption? sort = default, SearchWorldsUser? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, bool? fuzzy = default, bool? avatarSpecific = default);

        /// <summary>
        /// Search All Worlds
        /// </summary>
        /// <remarks>
        /// Search and list any worlds by query filters.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own worlds. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="avatarSpecific">Only search for avatar worlds. (optional)</param>
        /// <returns>ApiResponse of List&lt;LimitedWorld&gt;</returns>
        ApiResponse<List<LimitedWorld>> SearchWorldsWithHttpInfo(bool? featured = default, SortOption? sort = default, SearchWorldsUser? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, bool? fuzzy = default, bool? avatarSpecific = default);
        /// <summary>
        /// Set World Rating
        /// </summary>
        /// <remarks>
        /// Rates a world as the current user, replacing any rating they gave it before.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="setWorldRatingRequest"></param>
        /// <returns>WorldRating</returns>
        WorldRating SetWorldRating(string worldId, SetWorldRatingRequest setWorldRatingRequest);

        /// <summary>
        /// Set World Rating
        /// </summary>
        /// <remarks>
        /// Rates a world as the current user, replacing any rating they gave it before.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="setWorldRatingRequest"></param>
        /// <returns>ApiResponse of WorldRating</returns>
        ApiResponse<WorldRating> SetWorldRatingWithHttpInfo(string worldId, SetWorldRatingRequest setWorldRatingRequest);
        /// <summary>
        /// Unpublish World
        /// </summary>
        /// <remarks>
        /// Unpublish a world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns></returns>
        void UnpublishWorld(string worldId);

        /// <summary>
        /// Unpublish World
        /// </summary>
        /// <remarks>
        /// Unpublish a world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> UnpublishWorldWithHttpInfo(string worldId);
        /// <summary>
        /// Update World
        /// </summary>
        /// <remarks>
        /// Update information about a specific World.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="updateWorldRequest"> (optional)</param>
        /// <returns>World</returns>
        World UpdateWorld(string worldId, UpdateWorldRequest? updateWorldRequest = default);

        /// <summary>
        /// Update World
        /// </summary>
        /// <remarks>
        /// Update information about a specific World.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="updateWorldRequest"> (optional)</param>
        /// <returns>ApiResponse of World</returns>
        ApiResponse<World> UpdateWorldWithHttpInfo(string worldId, UpdateWorldRequest? updateWorldRequest = default);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IWorldsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Add World Tags
        /// </summary>
        /// <remarks>
        /// Adds tags to the world&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of World</returns>
        System.Threading.Tasks.Task<World> AddWorldTagsAsync(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add World Tags
        /// </summary>
        /// <remarks>
        /// Adds tags to the world&#39;s profile
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (World)</returns>
        System.Threading.Tasks.Task<ApiResponse<World>> AddWorldTagsWithHttpInfoAsync(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest, System.Threading.CancellationToken cancellationToken = default);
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
        /// Create World
        /// </summary>
        /// <remarks>
        /// Create a new world. This endpoint requires &#x60;assetUrl&#x60; to be a valid File object with &#x60;.vrcw&#x60; file extension, and &#x60;imageUrl&#x60; to be a valid File object with an image file extension.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createWorldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of World</returns>
        System.Threading.Tasks.Task<World> CreateWorldAsync(CreateWorldRequest? createWorldRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create World
        /// </summary>
        /// <remarks>
        /// Create a new world. This endpoint requires &#x60;assetUrl&#x60; to be a valid File object with &#x60;.vrcw&#x60; file extension, and &#x60;imageUrl&#x60; to be a valid File object with an image file extension.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createWorldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (World)</returns>
        System.Threading.Tasks.Task<ApiResponse<World>> CreateWorldWithHttpInfoAsync(CreateWorldRequest? createWorldRequest = default, System.Threading.CancellationToken cancellationToken = default);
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
        /// Delete World
        /// </summary>
        /// <remarks>
        /// Delete a world. Notice a world is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The WorldID is permanently reserved.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Object</returns>
        System.Threading.Tasks.Task<Object> DeleteWorldAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete World
        /// </summary>
        /// <remarks>
        /// Delete a world. Notice a world is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The WorldID is permanently reserved.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteWorldWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete World Platform
        /// </summary>
        /// <remarks>
        /// Deletes a world platform.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="publishedPlatform">A platform the world supports.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task DeleteWorldPlatformAsync(string worldId, string publishedPlatform, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete World Platform
        /// </summary>
        /// <remarks>
        /// Deletes a world platform.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="publishedPlatform">A platform the world supports.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteWorldPlatformWithHttpInfoAsync(string worldId, string publishedPlatform, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete World Rating
        /// </summary>
        /// <remarks>
        /// Removes the rating the current user has given a world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldRating</returns>
        System.Threading.Tasks.Task<WorldRating> DeleteWorldRatingAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete World Rating
        /// </summary>
        /// <remarks>
        /// Removes the rating the current user has given a world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldRating)</returns>
        System.Threading.Tasks.Task<ApiResponse<WorldRating>> DeleteWorldRatingWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Active Worlds
        /// </summary>
        /// <remarks>
        /// Search and list currently Active worlds by query filters.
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedWorld&gt;</returns>
        System.Threading.Tasks.Task<List<LimitedWorld>> GetActiveWorldsAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Active Worlds
        /// </summary>
        /// <remarks>
        /// Search and list currently Active worlds by query filters.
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedWorld&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<LimitedWorld>>> GetActiveWorldsWithHttpInfoAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Favorited Worlds
        /// </summary>
        /// <remarks>
        /// Search and list favorited worlds by query filters.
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
        /// <returns>Task of List&lt;FavoritedWorld&gt;</returns>
        System.Threading.Tasks.Task<List<FavoritedWorld>> GetFavoritedWorldsAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Favorited Worlds
        /// </summary>
        /// <remarks>
        /// Search and list favorited worlds by query filters.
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
        /// <returns>Task of ApiResponse (List&lt;FavoritedWorld&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<FavoritedWorld>>> GetFavoritedWorldsWithHttpInfoAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Recent Worlds
        /// </summary>
        /// <remarks>
        /// Search and list recently visited worlds by query filters.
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
        /// <returns>Task of List&lt;World&gt;</returns>
        System.Threading.Tasks.Task<List<World>> GetRecentWorldsAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Recent Worlds
        /// </summary>
        /// <remarks>
        /// Search and list recently visited worlds by query filters.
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
        /// <returns>Task of ApiResponse (List&lt;World&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<World>>> GetRecentWorldsWithHttpInfoAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get World by ID
        /// </summary>
        /// <remarks>
        /// Get information about a specific World. Works unauthenticated but when so will always return &#x60;0&#x60; for certain fields.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of World</returns>
        System.Threading.Tasks.Task<World> GetWorldAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get World by ID
        /// </summary>
        /// <remarks>
        /// Get information about a specific World. Works unauthenticated but when so will always return &#x60;0&#x60; for certain fields.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (World)</returns>
        System.Threading.Tasks.Task<ApiResponse<World>> GetWorldWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get World Feedback
        /// </summary>
        /// <remarks>
        /// Returns the report totals for a version of a world the caller owns.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldFeedback</returns>
        System.Threading.Tasks.Task<WorldFeedback> GetWorldFeedbackAsync(string worldId, int versionId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get World Feedback
        /// </summary>
        /// <remarks>
        /// Returns the report totals for a version of a world the caller owns.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldFeedback)</returns>
        System.Threading.Tasks.Task<ApiResponse<WorldFeedback>> GetWorldFeedbackWithHttpInfoAsync(string worldId, int versionId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get World Instance
        /// </summary>
        /// <remarks>
        /// Returns a worlds instance.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="instanceId">Must be a valid instance ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Instance</returns>
        System.Threading.Tasks.Task<Instance> GetWorldInstanceAsync(string worldId, string instanceId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get World Instance
        /// </summary>
        /// <remarks>
        /// Returns a worlds instance.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="instanceId">Must be a valid instance ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Instance)</returns>
        System.Threading.Tasks.Task<ApiResponse<Instance>> GetWorldInstanceWithHttpInfoAsync(string worldId, string instanceId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get World Metadata
        /// </summary>
        /// <remarks>
        /// Return a worlds custom metadata. This is currently believed to be unused. Metadata can be set with &#x60;updateWorld&#x60; and can be any arbitrary object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldMetadata</returns>
        System.Threading.Tasks.Task<WorldMetadata> GetWorldMetadataAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get World Metadata
        /// </summary>
        /// <remarks>
        /// Return a worlds custom metadata. This is currently believed to be unused. Metadata can be set with &#x60;updateWorld&#x60; and can be any arbitrary object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldMetadata)</returns>
        System.Threading.Tasks.Task<ApiResponse<WorldMetadata>> GetWorldMetadataWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get World Publish Status
        /// </summary>
        /// <remarks>
        /// Returns a worlds publish status.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldPublishStatus</returns>
        System.Threading.Tasks.Task<WorldPublishStatus> GetWorldPublishStatusAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get World Publish Status
        /// </summary>
        /// <remarks>
        /// Returns a worlds publish status.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldPublishStatus)</returns>
        System.Threading.Tasks.Task<ApiResponse<WorldPublishStatus>> GetWorldPublishStatusWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get World Rating
        /// </summary>
        /// <remarks>
        /// Returns the rating the current user has given a world. &#x60;value&#x60; is &#x60;null&#x60; for a world they have not rated, and for a world ID no world carries.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldRating</returns>
        System.Threading.Tasks.Task<WorldRating> GetWorldRatingAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get World Rating
        /// </summary>
        /// <remarks>
        /// Returns the rating the current user has given a world. &#x60;value&#x60; is &#x60;null&#x60; for a world they have not rated, and for a world ID no world carries.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldRating)</returns>
        System.Threading.Tasks.Task<ApiResponse<WorldRating>> GetWorldRatingWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Publish World
        /// </summary>
        /// <remarks>
        /// Publish a world. You can only publish one world per week.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task PublishWorldAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Publish World
        /// </summary>
        /// <remarks>
        /// Publish a world. You can only publish one world per week.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> PublishWorldWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove World Tags
        /// </summary>
        /// <remarks>
        /// Remove tags from the world&#39;s profile.  The path is &#x60;deleteTags&#x60;, not &#x60;removeTags&#x60; as the user equivalent uses.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of World</returns>
        System.Threading.Tasks.Task<World> RemoveWorldTagsAsync(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove World Tags
        /// </summary>
        /// <remarks>
        /// Remove tags from the world&#39;s profile.  The path is &#x60;deleteTags&#x60;, not &#x60;removeTags&#x60; as the user equivalent uses.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (World)</returns>
        System.Threading.Tasks.Task<ApiResponse<World>> RemoveWorldTagsWithHttpInfoAsync(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search All Worlds
        /// </summary>
        /// <remarks>
        /// Search and list any worlds by query filters.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own worlds. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="avatarSpecific">Only search for avatar worlds. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedWorld&gt;</returns>
        System.Threading.Tasks.Task<List<LimitedWorld>> SearchWorldsAsync(bool? featured = default, SortOption? sort = default, SearchWorldsUser? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, bool? fuzzy = default, bool? avatarSpecific = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search All Worlds
        /// </summary>
        /// <remarks>
        /// Search and list any worlds by query filters.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own worlds. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="avatarSpecific">Only search for avatar worlds. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedWorld&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<LimitedWorld>>> SearchWorldsWithHttpInfoAsync(bool? featured = default, SortOption? sort = default, SearchWorldsUser? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, bool? fuzzy = default, bool? avatarSpecific = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set World Rating
        /// </summary>
        /// <remarks>
        /// Rates a world as the current user, replacing any rating they gave it before.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="setWorldRatingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldRating</returns>
        System.Threading.Tasks.Task<WorldRating> SetWorldRatingAsync(string worldId, SetWorldRatingRequest setWorldRatingRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Set World Rating
        /// </summary>
        /// <remarks>
        /// Rates a world as the current user, replacing any rating they gave it before.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="setWorldRatingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldRating)</returns>
        System.Threading.Tasks.Task<ApiResponse<WorldRating>> SetWorldRatingWithHttpInfoAsync(string worldId, SetWorldRatingRequest setWorldRatingRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Unpublish World
        /// </summary>
        /// <remarks>
        /// Unpublish a world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task UnpublishWorldAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Unpublish World
        /// </summary>
        /// <remarks>
        /// Unpublish a world.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> UnpublishWorldWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update World
        /// </summary>
        /// <remarks>
        /// Update information about a specific World.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="updateWorldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of World</returns>
        System.Threading.Tasks.Task<World> UpdateWorldAsync(string worldId, UpdateWorldRequest? updateWorldRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update World
        /// </summary>
        /// <remarks>
        /// Update information about a specific World.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="updateWorldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (World)</returns>
        System.Threading.Tasks.Task<ApiResponse<World>> UpdateWorldWithHttpInfoAsync(string worldId, UpdateWorldRequest? updateWorldRequest = default, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IWorldsApi : IWorldsApiSync, IWorldsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class WorldsApi : IDisposable, IWorldsApi
    {
        private VRChat.API.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorldsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public WorldsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorldsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public WorldsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="WorldsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public WorldsApi(VRChat.API.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="WorldsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public WorldsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorldsApi"/> class.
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
        public WorldsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="WorldsApi"/> class using Configuration object.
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
        public WorldsApi(HttpClient client, VRChat.API.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="WorldsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public WorldsApi(VRChat.API.Client.ISynchronousClient client, VRChat.API.Client.IAsynchronousClient asyncClient, VRChat.API.Client.IReadableConfiguration configuration)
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
        /// Add World Tags Adds tags to the world&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <returns>World</returns>
        public World AddWorldTags(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest)
        {
            VRChat.API.Client.ApiResponse<World> localVarResponse = AddWorldTagsWithHttpInfo(worldId, changeWorldTagsRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddWorldTags", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add World Tags Adds tags to the world&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <returns>ApiResponse of World</returns>
        public VRChat.API.Client.ApiResponse<World> AddWorldTagsWithHttpInfo(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->AddWorldTags");

            // verify the required parameter 'changeWorldTagsRequest' is set
            if (changeWorldTagsRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'changeWorldTagsRequest' when calling WorldsApi->AddWorldTags");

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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.Data = changeWorldTagsRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<World>("/worlds/{worldId}/addTags", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<World>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(World), ex.Message);
            }
        }

        /// <summary>
        /// Add World Tags Adds tags to the world&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of World</returns>
        public async System.Threading.Tasks.Task<World> AddWorldTagsAsync(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<World> localVarResponse = await AddWorldTagsWithHttpInfoAsync(worldId, changeWorldTagsRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddWorldTags", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add World Tags Adds tags to the world&#39;s profile
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (World)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<World>> AddWorldTagsWithHttpInfoAsync(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->AddWorldTags");

            // verify the required parameter 'changeWorldTagsRequest' is set
            if (changeWorldTagsRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'changeWorldTagsRequest' when calling WorldsApi->AddWorldTags");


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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.Data = changeWorldTagsRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<World>("/worlds/{worldId}/addTags", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<World>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(World), ex.Message);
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
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling WorldsApi->CheckUserPersistenceExists");

            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->CheckUserPersistenceExists");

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
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling WorldsApi->CheckUserPersistenceExists");

            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->CheckUserPersistenceExists");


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
        /// Create World Create a new world. This endpoint requires &#x60;assetUrl&#x60; to be a valid File object with &#x60;.vrcw&#x60; file extension, and &#x60;imageUrl&#x60; to be a valid File object with an image file extension.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createWorldRequest"> (optional)</param>
        /// <returns>World</returns>
        public World CreateWorld(CreateWorldRequest? createWorldRequest = default)
        {
            VRChat.API.Client.ApiResponse<World> localVarResponse = CreateWorldWithHttpInfo(createWorldRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create World Create a new world. This endpoint requires &#x60;assetUrl&#x60; to be a valid File object with &#x60;.vrcw&#x60; file extension, and &#x60;imageUrl&#x60; to be a valid File object with an image file extension.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createWorldRequest"> (optional)</param>
        /// <returns>ApiResponse of World</returns>
        public VRChat.API.Client.ApiResponse<World> CreateWorldWithHttpInfo(CreateWorldRequest? createWorldRequest = default)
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

            localVarRequestOptions.Data = createWorldRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<World>("/worlds", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<World>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(World), ex.Message);
            }
        }

        /// <summary>
        /// Create World Create a new world. This endpoint requires &#x60;assetUrl&#x60; to be a valid File object with &#x60;.vrcw&#x60; file extension, and &#x60;imageUrl&#x60; to be a valid File object with an image file extension.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createWorldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of World</returns>
        public async System.Threading.Tasks.Task<World> CreateWorldAsync(CreateWorldRequest? createWorldRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<World> localVarResponse = await CreateWorldWithHttpInfoAsync(createWorldRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create World Create a new world. This endpoint requires &#x60;assetUrl&#x60; to be a valid File object with &#x60;.vrcw&#x60; file extension, and &#x60;imageUrl&#x60; to be a valid File object with an image file extension.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createWorldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (World)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<World>> CreateWorldWithHttpInfoAsync(CreateWorldRequest? createWorldRequest = default, System.Threading.CancellationToken cancellationToken = default)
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

            localVarRequestOptions.Data = createWorldRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<World>("/worlds", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<World>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(World), ex.Message);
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
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling WorldsApi->DeleteAllUserPersistenceData");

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
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling WorldsApi->DeleteAllUserPersistenceData");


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
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling WorldsApi->DeleteUserPersistence");

            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->DeleteUserPersistence");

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
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling WorldsApi->DeleteUserPersistence");

            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->DeleteUserPersistence");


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
        /// Delete World Delete a world. Notice a world is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The WorldID is permanently reserved.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>Object</returns>
        public Object DeleteWorld(string worldId)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = DeleteWorldWithHttpInfo(worldId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete World Delete a world. Notice a world is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The WorldID is permanently reserved.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of Object</returns>
        public VRChat.API.Client.ApiResponse<Object> DeleteWorldWithHttpInfo(string worldId)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->DeleteWorld");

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
                var localVarResponse = this.Client.Delete<Object>("/worlds/{worldId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Delete World Delete a world. Notice a world is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The WorldID is permanently reserved.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Object</returns>
        public async System.Threading.Tasks.Task<Object> DeleteWorldAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await DeleteWorldWithHttpInfoAsync(worldId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete World Delete a world. Notice a world is never fully \&quot;deleted\&quot;, only its ReleaseStatus is set to \&quot;hidden\&quot; and the linked Files are deleted. The WorldID is permanently reserved.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> DeleteWorldWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->DeleteWorld");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/worlds/{worldId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Delete World Platform Deletes a world platform.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="publishedPlatform">A platform the world supports.</param>
        /// <returns></returns>
        public void DeleteWorldPlatform(string worldId, string publishedPlatform)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = DeleteWorldPlatformWithHttpInfo(worldId, publishedPlatform);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteWorldPlatform", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Delete World Platform Deletes a world platform.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="publishedPlatform">A platform the world supports.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> DeleteWorldPlatformWithHttpInfo(string worldId, string publishedPlatform)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->DeleteWorldPlatform");

            // verify the required parameter 'publishedPlatform' is set
            if (publishedPlatform == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'publishedPlatform' when calling WorldsApi->DeleteWorldPlatform");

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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.PathParameters.Add("publishedPlatform", VRChat.API.Client.ClientUtils.ParameterToString(publishedPlatform)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<Object>("/worlds/{worldId}/platform/{publishedPlatform}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Delete World Platform Deletes a world platform.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="publishedPlatform">A platform the world supports.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task DeleteWorldPlatformAsync(string worldId, string publishedPlatform, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await DeleteWorldPlatformWithHttpInfoAsync(worldId, publishedPlatform, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteWorldPlatform", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Delete World Platform Deletes a world platform.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="publishedPlatform">A platform the world supports.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> DeleteWorldPlatformWithHttpInfoAsync(string worldId, string publishedPlatform, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->DeleteWorldPlatform");

            // verify the required parameter 'publishedPlatform' is set
            if (publishedPlatform == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'publishedPlatform' when calling WorldsApi->DeleteWorldPlatform");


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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.PathParameters.Add("publishedPlatform", VRChat.API.Client.ClientUtils.ParameterToString(publishedPlatform)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/worlds/{worldId}/platform/{publishedPlatform}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Delete World Rating Removes the rating the current user has given a world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>WorldRating</returns>
        public WorldRating DeleteWorldRating(string worldId)
        {
            VRChat.API.Client.ApiResponse<WorldRating> localVarResponse = DeleteWorldRatingWithHttpInfo(worldId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteWorldRating", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete World Rating Removes the rating the current user has given a world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of WorldRating</returns>
        public VRChat.API.Client.ApiResponse<WorldRating> DeleteWorldRatingWithHttpInfo(string worldId)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->DeleteWorldRating");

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
                var localVarResponse = this.Client.Delete<WorldRating>("/worlds/{worldId}/rating", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldRating>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldRating), ex.Message);
            }
        }

        /// <summary>
        /// Delete World Rating Removes the rating the current user has given a world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldRating</returns>
        public async System.Threading.Tasks.Task<WorldRating> DeleteWorldRatingAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<WorldRating> localVarResponse = await DeleteWorldRatingWithHttpInfoAsync(worldId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteWorldRating", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete World Rating Removes the rating the current user has given a world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldRating)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<WorldRating>> DeleteWorldRatingWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->DeleteWorldRating");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<WorldRating>("/worlds/{worldId}/rating", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldRating>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldRating), ex.Message);
            }
        }

        /// <summary>
        /// List Active Worlds Search and list currently Active worlds by query filters.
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <returns>List&lt;LimitedWorld&gt;</returns>
        public List<LimitedWorld> GetActiveWorlds(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedWorld>> localVarResponse = GetActiveWorldsWithHttpInfo(featured, sort, n, order, offset, search, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, noplatform);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetActiveWorlds", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Active Worlds Search and list currently Active worlds by query filters.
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <returns>ApiResponse of List&lt;LimitedWorld&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<LimitedWorld>> GetActiveWorldsWithHttpInfo(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default)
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
            if (noplatform != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "noplatform", noplatform));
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
                var localVarResponse = this.Client.Get<List<LimitedWorld>>("/worlds/active", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedWorld>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedWorld>), ex.Message);
            }
        }

        /// <summary>
        /// List Active Worlds Search and list currently Active worlds by query filters.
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedWorld&gt;</returns>
        public async System.Threading.Tasks.Task<List<LimitedWorld>> GetActiveWorldsAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedWorld>> localVarResponse = await GetActiveWorldsWithHttpInfoAsync(featured, sort, n, order, offset, search, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, noplatform, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetActiveWorlds", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Active Worlds Search and list currently Active worlds by query filters.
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedWorld&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<LimitedWorld>>> GetActiveWorldsWithHttpInfoAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, System.Threading.CancellationToken cancellationToken = default)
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
            if (noplatform != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "noplatform", noplatform));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<LimitedWorld>>("/worlds/active", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedWorld>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedWorld>), ex.Message);
            }
        }

        /// <summary>
        /// List Favorited Worlds Search and list favorited worlds by query filters.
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
        /// <returns>List&lt;FavoritedWorld&gt;</returns>
        public List<FavoritedWorld> GetFavoritedWorlds(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default)
        {
            VRChat.API.Client.ApiResponse<List<FavoritedWorld>> localVarResponse = GetFavoritedWorldsWithHttpInfo(featured, sort, n, order, offset, search, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFavoritedWorlds", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Favorited Worlds Search and list favorited worlds by query filters.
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
        /// <returns>ApiResponse of List&lt;FavoritedWorld&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<FavoritedWorld>> GetFavoritedWorldsWithHttpInfo(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default)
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
                var localVarResponse = this.Client.Get<List<FavoritedWorld>>("/worlds/favorites", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<FavoritedWorld>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<FavoritedWorld>), ex.Message);
            }
        }

        /// <summary>
        /// List Favorited Worlds Search and list favorited worlds by query filters.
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
        /// <returns>Task of List&lt;FavoritedWorld&gt;</returns>
        public async System.Threading.Tasks.Task<List<FavoritedWorld>> GetFavoritedWorldsAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<FavoritedWorld>> localVarResponse = await GetFavoritedWorldsWithHttpInfoAsync(featured, sort, n, order, offset, search, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFavoritedWorlds", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Favorited Worlds Search and list favorited worlds by query filters.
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
        /// <returns>Task of ApiResponse (List&lt;FavoritedWorld&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<FavoritedWorld>>> GetFavoritedWorldsWithHttpInfoAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default)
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<FavoritedWorld>>("/worlds/favorites", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<FavoritedWorld>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<FavoritedWorld>), ex.Message);
            }
        }

        /// <summary>
        /// List Recent Worlds Search and list recently visited worlds by query filters.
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
        /// <returns>List&lt;World&gt;</returns>
        public List<World> GetRecentWorlds(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default)
        {
            VRChat.API.Client.ApiResponse<List<World>> localVarResponse = GetRecentWorldsWithHttpInfo(featured, sort, n, order, offset, search, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRecentWorlds", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Recent Worlds Search and list recently visited worlds by query filters.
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
        /// <returns>ApiResponse of List&lt;World&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<World>> GetRecentWorldsWithHttpInfo(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default)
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
                var localVarResponse = this.Client.Get<List<World>>("/worlds/recent", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<World>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<World>), ex.Message);
            }
        }

        /// <summary>
        /// List Recent Worlds Search and list recently visited worlds by query filters.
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
        /// <returns>Task of List&lt;World&gt;</returns>
        public async System.Threading.Tasks.Task<List<World>> GetRecentWorldsAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<World>> localVarResponse = await GetRecentWorldsWithHttpInfoAsync(featured, sort, n, order, offset, search, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRecentWorlds", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Recent Worlds Search and list recently visited worlds by query filters.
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
        /// <returns>Task of ApiResponse (List&lt;World&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<World>>> GetRecentWorldsWithHttpInfoAsync(bool? featured = default, SortOption? sort = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? userId = default, System.Threading.CancellationToken cancellationToken = default)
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<World>>("/worlds/recent", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<World>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<World>), ex.Message);
            }
        }

        /// <summary>
        /// Get World by ID Get information about a specific World. Works unauthenticated but when so will always return &#x60;0&#x60; for certain fields.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>World</returns>
        public World GetWorld(string worldId)
        {
            VRChat.API.Client.ApiResponse<World> localVarResponse = GetWorldWithHttpInfo(worldId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World by ID Get information about a specific World. Works unauthenticated but when so will always return &#x60;0&#x60; for certain fields.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of World</returns>
        public VRChat.API.Client.ApiResponse<World> GetWorldWithHttpInfo(string worldId)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorld");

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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter


            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<World>("/worlds/{worldId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<World>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(World), ex.Message);
            }
        }

        /// <summary>
        /// Get World by ID Get information about a specific World. Works unauthenticated but when so will always return &#x60;0&#x60; for certain fields.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of World</returns>
        public async System.Threading.Tasks.Task<World> GetWorldAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<World> localVarResponse = await GetWorldWithHttpInfoAsync(worldId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World by ID Get information about a specific World. Works unauthenticated but when so will always return &#x60;0&#x60; for certain fields.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (World)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<World>> GetWorldWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorld");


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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter


            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<World>("/worlds/{worldId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<World>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(World), ex.Message);
            }
        }

        /// <summary>
        /// Get World Feedback Returns the report totals for a version of a world the caller owns.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>WorldFeedback</returns>
        public WorldFeedback GetWorldFeedback(string worldId, int versionId)
        {
            VRChat.API.Client.ApiResponse<WorldFeedback> localVarResponse = GetWorldFeedbackWithHttpInfo(worldId, versionId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorldFeedback", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World Feedback Returns the report totals for a version of a world the caller owns.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of WorldFeedback</returns>
        public VRChat.API.Client.ApiResponse<WorldFeedback> GetWorldFeedbackWithHttpInfo(string worldId, int versionId)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorldFeedback");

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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.PathParameters.Add("versionId", VRChat.API.Client.ClientUtils.ParameterToString(versionId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<WorldFeedback>("/worlds/{worldId}/{versionId}/feedback", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldFeedback>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldFeedback), ex.Message);
            }
        }

        /// <summary>
        /// Get World Feedback Returns the report totals for a version of a world the caller owns.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldFeedback</returns>
        public async System.Threading.Tasks.Task<WorldFeedback> GetWorldFeedbackAsync(string worldId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<WorldFeedback> localVarResponse = await GetWorldFeedbackWithHttpInfoAsync(worldId, versionId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorldFeedback", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World Feedback Returns the report totals for a version of a world the caller owns.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldFeedback)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<WorldFeedback>> GetWorldFeedbackWithHttpInfoAsync(string worldId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorldFeedback");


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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.PathParameters.Add("versionId", VRChat.API.Client.ClientUtils.ParameterToString(versionId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<WorldFeedback>("/worlds/{worldId}/{versionId}/feedback", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldFeedback>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldFeedback), ex.Message);
            }
        }

        /// <summary>
        /// Get World Instance Returns a worlds instance.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="instanceId">Must be a valid instance ID.</param>
        /// <returns>Instance</returns>
        public Instance GetWorldInstance(string worldId, string instanceId)
        {
            VRChat.API.Client.ApiResponse<Instance> localVarResponse = GetWorldInstanceWithHttpInfo(worldId, instanceId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorldInstance", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World Instance Returns a worlds instance.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="instanceId">Must be a valid instance ID.</param>
        /// <returns>ApiResponse of Instance</returns>
        public VRChat.API.Client.ApiResponse<Instance> GetWorldInstanceWithHttpInfo(string worldId, string instanceId)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorldInstance");

            // verify the required parameter 'instanceId' is set
            if (instanceId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'instanceId' when calling WorldsApi->GetWorldInstance");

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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.PathParameters.Add("instanceId", VRChat.API.Client.ClientUtils.ParameterToString(instanceId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<Instance>("/worlds/{worldId}/{instanceId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Instance>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Instance), ex.Message);
            }
        }

        /// <summary>
        /// Get World Instance Returns a worlds instance.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="instanceId">Must be a valid instance ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Instance</returns>
        public async System.Threading.Tasks.Task<Instance> GetWorldInstanceAsync(string worldId, string instanceId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Instance> localVarResponse = await GetWorldInstanceWithHttpInfoAsync(worldId, instanceId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorldInstance", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World Instance Returns a worlds instance.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="instanceId">Must be a valid instance ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Instance)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Instance>> GetWorldInstanceWithHttpInfoAsync(string worldId, string instanceId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorldInstance");

            // verify the required parameter 'instanceId' is set
            if (instanceId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'instanceId' when calling WorldsApi->GetWorldInstance");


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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.PathParameters.Add("instanceId", VRChat.API.Client.ClientUtils.ParameterToString(instanceId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<Instance>("/worlds/{worldId}/{instanceId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Instance>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Instance), ex.Message);
            }
        }

        /// <summary>
        /// Get World Metadata Return a worlds custom metadata. This is currently believed to be unused. Metadata can be set with &#x60;updateWorld&#x60; and can be any arbitrary object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>WorldMetadata</returns>
        public WorldMetadata GetWorldMetadata(string worldId)
        {
            VRChat.API.Client.ApiResponse<WorldMetadata> localVarResponse = GetWorldMetadataWithHttpInfo(worldId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorldMetadata", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World Metadata Return a worlds custom metadata. This is currently believed to be unused. Metadata can be set with &#x60;updateWorld&#x60; and can be any arbitrary object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of WorldMetadata</returns>
        public VRChat.API.Client.ApiResponse<WorldMetadata> GetWorldMetadataWithHttpInfo(string worldId)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorldMetadata");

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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter


            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<WorldMetadata>("/worlds/{worldId}/metadata", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldMetadata>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldMetadata), ex.Message);
            }
        }

        /// <summary>
        /// Get World Metadata Return a worlds custom metadata. This is currently believed to be unused. Metadata can be set with &#x60;updateWorld&#x60; and can be any arbitrary object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldMetadata</returns>
        public async System.Threading.Tasks.Task<WorldMetadata> GetWorldMetadataAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<WorldMetadata> localVarResponse = await GetWorldMetadataWithHttpInfoAsync(worldId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorldMetadata", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World Metadata Return a worlds custom metadata. This is currently believed to be unused. Metadata can be set with &#x60;updateWorld&#x60; and can be any arbitrary object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldMetadata)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<WorldMetadata>> GetWorldMetadataWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorldMetadata");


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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter


            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<WorldMetadata>("/worlds/{worldId}/metadata", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldMetadata>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldMetadata), ex.Message);
            }
        }

        /// <summary>
        /// Get World Publish Status Returns a worlds publish status.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>WorldPublishStatus</returns>
        public WorldPublishStatus GetWorldPublishStatus(string worldId)
        {
            VRChat.API.Client.ApiResponse<WorldPublishStatus> localVarResponse = GetWorldPublishStatusWithHttpInfo(worldId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorldPublishStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World Publish Status Returns a worlds publish status.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of WorldPublishStatus</returns>
        public VRChat.API.Client.ApiResponse<WorldPublishStatus> GetWorldPublishStatusWithHttpInfo(string worldId)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorldPublishStatus");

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
                var localVarResponse = this.Client.Get<WorldPublishStatus>("/worlds/{worldId}/publish", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldPublishStatus>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldPublishStatus), ex.Message);
            }
        }

        /// <summary>
        /// Get World Publish Status Returns a worlds publish status.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldPublishStatus</returns>
        public async System.Threading.Tasks.Task<WorldPublishStatus> GetWorldPublishStatusAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<WorldPublishStatus> localVarResponse = await GetWorldPublishStatusWithHttpInfoAsync(worldId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorldPublishStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World Publish Status Returns a worlds publish status.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldPublishStatus)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<WorldPublishStatus>> GetWorldPublishStatusWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorldPublishStatus");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<WorldPublishStatus>("/worlds/{worldId}/publish", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldPublishStatus>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldPublishStatus), ex.Message);
            }
        }

        /// <summary>
        /// Get World Rating Returns the rating the current user has given a world. &#x60;value&#x60; is &#x60;null&#x60; for a world they have not rated, and for a world ID no world carries.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>WorldRating</returns>
        public WorldRating GetWorldRating(string worldId)
        {
            VRChat.API.Client.ApiResponse<WorldRating> localVarResponse = GetWorldRatingWithHttpInfo(worldId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorldRating", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World Rating Returns the rating the current user has given a world. &#x60;value&#x60; is &#x60;null&#x60; for a world they have not rated, and for a world ID no world carries.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of WorldRating</returns>
        public VRChat.API.Client.ApiResponse<WorldRating> GetWorldRatingWithHttpInfo(string worldId)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorldRating");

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
                var localVarResponse = this.Client.Get<WorldRating>("/worlds/{worldId}/rating", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldRating>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldRating), ex.Message);
            }
        }

        /// <summary>
        /// Get World Rating Returns the rating the current user has given a world. &#x60;value&#x60; is &#x60;null&#x60; for a world they have not rated, and for a world ID no world carries.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldRating</returns>
        public async System.Threading.Tasks.Task<WorldRating> GetWorldRatingAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<WorldRating> localVarResponse = await GetWorldRatingWithHttpInfoAsync(worldId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetWorldRating", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get World Rating Returns the rating the current user has given a world. &#x60;value&#x60; is &#x60;null&#x60; for a world they have not rated, and for a world ID no world carries.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldRating)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<WorldRating>> GetWorldRatingWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->GetWorldRating");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<WorldRating>("/worlds/{worldId}/rating", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldRating>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldRating), ex.Message);
            }
        }

        /// <summary>
        /// Publish World Publish a world. You can only publish one world per week.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns></returns>
        public void PublishWorld(string worldId)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = PublishWorldWithHttpInfo(worldId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PublishWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Publish World Publish a world. You can only publish one world per week.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> PublishWorldWithHttpInfo(string worldId)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->PublishWorld");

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
                var localVarResponse = this.Client.Put<Object>("/worlds/{worldId}/publish", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Publish World Publish a world. You can only publish one world per week.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task PublishWorldAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await PublishWorldWithHttpInfoAsync(worldId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PublishWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Publish World Publish a world. You can only publish one world per week.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> PublishWorldWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->PublishWorld");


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
                var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/worlds/{worldId}/publish", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Remove World Tags Remove tags from the world&#39;s profile.  The path is &#x60;deleteTags&#x60;, not &#x60;removeTags&#x60; as the user equivalent uses.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <returns>World</returns>
        public World RemoveWorldTags(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest)
        {
            VRChat.API.Client.ApiResponse<World> localVarResponse = RemoveWorldTagsWithHttpInfo(worldId, changeWorldTagsRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveWorldTags", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove World Tags Remove tags from the world&#39;s profile.  The path is &#x60;deleteTags&#x60;, not &#x60;removeTags&#x60; as the user equivalent uses.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <returns>ApiResponse of World</returns>
        public VRChat.API.Client.ApiResponse<World> RemoveWorldTagsWithHttpInfo(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->RemoveWorldTags");

            // verify the required parameter 'changeWorldTagsRequest' is set
            if (changeWorldTagsRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'changeWorldTagsRequest' when calling WorldsApi->RemoveWorldTags");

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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.Data = changeWorldTagsRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<World>("/worlds/{worldId}/deleteTags", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<World>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(World), ex.Message);
            }
        }

        /// <summary>
        /// Remove World Tags Remove tags from the world&#39;s profile.  The path is &#x60;deleteTags&#x60;, not &#x60;removeTags&#x60; as the user equivalent uses.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of World</returns>
        public async System.Threading.Tasks.Task<World> RemoveWorldTagsAsync(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<World> localVarResponse = await RemoveWorldTagsWithHttpInfoAsync(worldId, changeWorldTagsRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveWorldTags", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove World Tags Remove tags from the world&#39;s profile.  The path is &#x60;deleteTags&#x60;, not &#x60;removeTags&#x60; as the user equivalent uses.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="changeWorldTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (World)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<World>> RemoveWorldTagsWithHttpInfoAsync(string worldId, ChangeWorldTagsRequest changeWorldTagsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->RemoveWorldTags");

            // verify the required parameter 'changeWorldTagsRequest' is set
            if (changeWorldTagsRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'changeWorldTagsRequest' when calling WorldsApi->RemoveWorldTags");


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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.Data = changeWorldTagsRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<World>("/worlds/{worldId}/deleteTags", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<World>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(World), ex.Message);
            }
        }

        /// <summary>
        /// Search All Worlds Search and list any worlds by query filters.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own worlds. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="avatarSpecific">Only search for avatar worlds. (optional)</param>
        /// <returns>List&lt;LimitedWorld&gt;</returns>
        public List<LimitedWorld> SearchWorlds(bool? featured = default, SortOption? sort = default, SearchWorldsUser? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, bool? fuzzy = default, bool? avatarSpecific = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedWorld>> localVarResponse = SearchWorldsWithHttpInfo(featured, sort, user, userId, n, order, offset, search, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, noplatform, fuzzy, avatarSpecific);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchWorlds", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search All Worlds Search and list any worlds by query filters.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own worlds. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="avatarSpecific">Only search for avatar worlds. (optional)</param>
        /// <returns>ApiResponse of List&lt;LimitedWorld&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<LimitedWorld>> SearchWorldsWithHttpInfo(bool? featured = default, SortOption? sort = default, SearchWorldsUser? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, bool? fuzzy = default, bool? avatarSpecific = default)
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
            if (noplatform != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "noplatform", noplatform));
            }
            if (fuzzy != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "fuzzy", fuzzy));
            }
            if (avatarSpecific != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "avatarSpecific", avatarSpecific));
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
                var localVarResponse = this.Client.Get<List<LimitedWorld>>("/worlds", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedWorld>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedWorld>), ex.Message);
            }
        }

        /// <summary>
        /// Search All Worlds Search and list any worlds by query filters.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own worlds. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="avatarSpecific">Only search for avatar worlds. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedWorld&gt;</returns>
        public async System.Threading.Tasks.Task<List<LimitedWorld>> SearchWorldsAsync(bool? featured = default, SortOption? sort = default, SearchWorldsUser? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, bool? fuzzy = default, bool? avatarSpecific = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedWorld>> localVarResponse = await SearchWorldsWithHttpInfoAsync(featured, sort, user, userId, n, order, offset, search, tag, notag, releaseStatus, maxUnityVersion, minUnityVersion, platform, noplatform, fuzzy, avatarSpecific, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchWorlds", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search All Worlds Search and list any worlds by query filters.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="featured">Filters on featured results. (optional)</param>
        /// <param name="sort">The sort order of the results. (optional)</param>
        /// <param name="user">Set to &#x60;me&#x60; for searching own worlds. (optional)</param>
        /// <param name="userId">Filter by UserID. (optional)</param>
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
        /// <param name="noplatform">The platform the asset does not support. (optional)</param>
        /// <param name="fuzzy"> (optional)</param>
        /// <param name="avatarSpecific">Only search for avatar worlds. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedWorld&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<LimitedWorld>>> SearchWorldsWithHttpInfoAsync(bool? featured = default, SortOption? sort = default, SearchWorldsUser? user = default, string? userId = default, int? n = default, OrderOption? order = default, int? offset = default, string? search = default, string? tag = default, string? notag = default, ReleaseStatus? releaseStatus = default, string? maxUnityVersion = default, string? minUnityVersion = default, string? platform = default, string? noplatform = default, bool? fuzzy = default, bool? avatarSpecific = default, System.Threading.CancellationToken cancellationToken = default)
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
            if (noplatform != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "noplatform", noplatform));
            }
            if (fuzzy != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "fuzzy", fuzzy));
            }
            if (avatarSpecific != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "avatarSpecific", avatarSpecific));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<LimitedWorld>>("/worlds", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedWorld>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedWorld>), ex.Message);
            }
        }

        /// <summary>
        /// Set World Rating Rates a world as the current user, replacing any rating they gave it before.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="setWorldRatingRequest"></param>
        /// <returns>WorldRating</returns>
        public WorldRating SetWorldRating(string worldId, SetWorldRatingRequest setWorldRatingRequest)
        {
            VRChat.API.Client.ApiResponse<WorldRating> localVarResponse = SetWorldRatingWithHttpInfo(worldId, setWorldRatingRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetWorldRating", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set World Rating Rates a world as the current user, replacing any rating they gave it before.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="setWorldRatingRequest"></param>
        /// <returns>ApiResponse of WorldRating</returns>
        public VRChat.API.Client.ApiResponse<WorldRating> SetWorldRatingWithHttpInfo(string worldId, SetWorldRatingRequest setWorldRatingRequest)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->SetWorldRating");

            // verify the required parameter 'setWorldRatingRequest' is set
            if (setWorldRatingRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'setWorldRatingRequest' when calling WorldsApi->SetWorldRating");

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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.Data = setWorldRatingRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<WorldRating>("/worlds/{worldId}/rating", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldRating>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldRating), ex.Message);
            }
        }

        /// <summary>
        /// Set World Rating Rates a world as the current user, replacing any rating they gave it before.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="setWorldRatingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WorldRating</returns>
        public async System.Threading.Tasks.Task<WorldRating> SetWorldRatingAsync(string worldId, SetWorldRatingRequest setWorldRatingRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<WorldRating> localVarResponse = await SetWorldRatingWithHttpInfoAsync(worldId, setWorldRatingRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetWorldRating", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set World Rating Rates a world as the current user, replacing any rating they gave it before.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="setWorldRatingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WorldRating)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<WorldRating>> SetWorldRatingWithHttpInfoAsync(string worldId, SetWorldRatingRequest setWorldRatingRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->SetWorldRating");

            // verify the required parameter 'setWorldRatingRequest' is set
            if (setWorldRatingRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'setWorldRatingRequest' when calling WorldsApi->SetWorldRating");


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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.Data = setWorldRatingRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<WorldRating>("/worlds/{worldId}/rating", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<WorldRating>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(WorldRating), ex.Message);
            }
        }

        /// <summary>
        /// Unpublish World Unpublish a world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns></returns>
        public void UnpublishWorld(string worldId)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = UnpublishWorldWithHttpInfo(worldId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnpublishWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Unpublish World Unpublish a world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> UnpublishWorldWithHttpInfo(string worldId)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->UnpublishWorld");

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
                var localVarResponse = this.Client.Delete<Object>("/worlds/{worldId}/publish", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Unpublish World Unpublish a world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task UnpublishWorldAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await UnpublishWorldWithHttpInfoAsync(worldId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnpublishWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Unpublish World Unpublish a world.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> UnpublishWorldWithHttpInfoAsync(string worldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->UnpublishWorld");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/worlds/{worldId}/publish", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Update World Update information about a specific World.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="updateWorldRequest"> (optional)</param>
        /// <returns>World</returns>
        public World UpdateWorld(string worldId, UpdateWorldRequest? updateWorldRequest = default)
        {
            VRChat.API.Client.ApiResponse<World> localVarResponse = UpdateWorldWithHttpInfo(worldId, updateWorldRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update World Update information about a specific World.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="updateWorldRequest"> (optional)</param>
        /// <returns>ApiResponse of World</returns>
        public VRChat.API.Client.ApiResponse<World> UpdateWorldWithHttpInfo(string worldId, UpdateWorldRequest? updateWorldRequest = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->UpdateWorld");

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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.Data = updateWorldRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<World>("/worlds/{worldId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<World>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(World), ex.Message);
            }
        }

        /// <summary>
        /// Update World Update information about a specific World.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="updateWorldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of World</returns>
        public async System.Threading.Tasks.Task<World> UpdateWorldAsync(string worldId, UpdateWorldRequest? updateWorldRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<World> localVarResponse = await UpdateWorldWithHttpInfoAsync(worldId, updateWorldRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateWorld", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update World Update information about a specific World.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="worldId">Must be a valid world ID.</param>
        /// <param name="updateWorldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (World)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<World>> UpdateWorldWithHttpInfoAsync(string worldId, UpdateWorldRequest? updateWorldRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'worldId' is set
            if (worldId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'worldId' when calling WorldsApi->UpdateWorld");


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

            localVarRequestOptions.PathParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // path parameter
            localVarRequestOptions.Data = updateWorldRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<World>("/worlds/{worldId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<World>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(World), ex.Message);
            }
        }

    }
}
