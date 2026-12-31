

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
    public interface IMiscellaneousApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Get Assigned Permissions
        /// </summary>
        /// <remarks>
        /// Returns the permissions granted to the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="condensed">Return an object keyed by permission name instead of a list. (optional)</param>
        /// <returns>AssignedPermissions</returns>
        AssignedPermissions GetAssignedPermissions(bool? condensed = default);

        /// <summary>
        /// Get Assigned Permissions
        /// </summary>
        /// <remarks>
        /// Returns the permissions granted to the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="condensed">Return an object keyed by permission name instead of a list. (optional)</param>
        /// <returns>ApiResponse of AssignedPermissions</returns>
        ApiResponse<AssignedPermissions> GetAssignedPermissionsWithHttpInfo(bool? condensed = default);
        /// <summary>
        /// Get Beta Program
        /// </summary>
        /// <remarks>
        /// Get a beta program and the fields a registration must supply.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <returns>Beta</returns>
        Beta GetBeta(string betaName);

        /// <summary>
        /// Get Beta Program
        /// </summary>
        /// <remarks>
        /// Get a beta program and the fields a registration must supply.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <returns>ApiResponse of Beta</returns>
        ApiResponse<Beta> GetBetaWithHttpInfo(string betaName);
        /// <summary>
        /// Get Beta Registration
        /// </summary>
        /// <remarks>
        /// Get the currently authenticated user&#39;s registration for a beta program.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <returns></returns>
        void GetBetaRegistration(string betaName);

        /// <summary>
        /// Get Beta Registration
        /// </summary>
        /// <remarks>
        /// Get the currently authenticated user&#39;s registration for a beta program.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> GetBetaRegistrationWithHttpInfo(string betaName);
        /// <summary>
        /// Download CSS
        /// </summary>
        /// <remarks>
        /// Fetches the CSS code to the frontend React website.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <returns>string</returns>
        string GetCSS(FrontendVariant? variant = default, string? branch = default);

        /// <summary>
        /// Download CSS
        /// </summary>
        /// <remarks>
        /// Fetches the CSS code to the frontend React website.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <returns>ApiResponse of string</returns>
        ApiResponse<string> GetCSSWithHttpInfo(FrontendVariant? variant = default, string? branch = default);
        /// <summary>
        /// Fetch API Config
        /// </summary>
        /// <remarks>
        /// API config contains configuration that the clients needs to work properly.  Currently the most important value here is &#x60;clientApiKey&#x60; which is used for all other API endpoints.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>APIConfig</returns>
        APIConfig GetConfig();

        /// <summary>
        /// Fetch API Config
        /// </summary>
        /// <remarks>
        /// API config contains configuration that the clients needs to work properly.  Currently the most important value here is &#x60;clientApiKey&#x60; which is used for all other API endpoints.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of APIConfig</returns>
        ApiResponse<APIConfig> GetConfigWithHttpInfo();
        /// <summary>
        /// Current Online Users
        /// </summary>
        /// <remarks>
        /// Returns the current number of online users.  **NOTE:** The response type is not a JSON object, but a simple JSON integer.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>int</returns>
        int GetCurrentOnlineUsers();

        /// <summary>
        /// Current Online Users
        /// </summary>
        /// <remarks>
        /// Returns the current number of online users.  **NOTE:** The response type is not a JSON object, but a simple JSON integer.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of int</returns>
        ApiResponse<int> GetCurrentOnlineUsersWithHttpInfo();
        /// <summary>
        /// List Frontend Branches
        /// </summary>
        /// <remarks>
        /// List the frontend branches the currently authenticated user may switch to.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>List&lt;Object&gt;</returns>
        List<Object> GetFrontendBranches();

        /// <summary>
        /// List Frontend Branches
        /// </summary>
        /// <remarks>
        /// List the frontend branches the currently authenticated user may switch to.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of List&lt;Object&gt;</returns>
        ApiResponse<List<Object>> GetFrontendBranchesWithHttpInfo();
        /// <summary>
        /// Check API Health
        /// </summary>
        /// <remarks>
        /// Gets the overall health status, the server name, and the current build version tag of the API.  VRChat has restricted this endpoint, which now always returns 401 Unauthorized.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>APIHealth</returns>
        [Obsolete]
        APIHealth GetHealth();

        /// <summary>
        /// Check API Health
        /// </summary>
        /// <remarks>
        /// Gets the overall health status, the server name, and the current build version tag of the API.  VRChat has restricted this endpoint, which now always returns 401 Unauthorized.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of APIHealth</returns>
        [Obsolete]
        ApiResponse<APIHealth> GetHealthWithHttpInfo();
        /// <summary>
        /// Show Information Notices
        /// </summary>
        /// <remarks>
        /// IPS (Info Push System) is a system for VRChat to push out dynamic information to the client. This is primarily used by the Quick-Menu info banners, but can also be used to e.g. alert you to update your game to the latest version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="require">Filter by tags. An entry needs all of them.</param>
        /// <param name="include">Filter by tags. An entry needs at least one of them.</param>
        /// <param name="discover"> (optional)</param>
        /// <returns>List&lt;InfoPush&gt;</returns>
        List<InfoPush> GetInfoPush(List<string> require, List<string> include, bool? discover = default);

        /// <summary>
        /// Show Information Notices
        /// </summary>
        /// <remarks>
        /// IPS (Info Push System) is a system for VRChat to push out dynamic information to the client. This is primarily used by the Quick-Menu info banners, but can also be used to e.g. alert you to update your game to the latest version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="require">Filter by tags. An entry needs all of them.</param>
        /// <param name="include">Filter by tags. An entry needs at least one of them.</param>
        /// <param name="discover"> (optional)</param>
        /// <returns>ApiResponse of List&lt;InfoPush&gt;</returns>
        ApiResponse<List<InfoPush>> GetInfoPushWithHttpInfo(List<string> require, List<string> include, bool? discover = default);
        /// <summary>
        /// Get Content Shelf Results
        /// </summary>
        /// <remarks>
        /// Runs the &#x60;contentSource&#x60; of a &#x60;ContentShelf&#x60; entry and returns its results. It runs the source&#39;s own &#x60;params&#x60;, including filters the account may not pass to the source&#39;s endpoint directly.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="entryId">The ID of a &#x60;ContentShelf&#x60; entry.</param>
        /// <param name="n">The number of results to return. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; of the previous page. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="languageCode"> (optional)</param>
        /// <returns>InfoPushContent</returns>
        InfoPushContent GetInfoPushContent(string entryId, int? n = default, string? nextCursor = default, string? languageCode = default);

        /// <summary>
        /// Get Content Shelf Results
        /// </summary>
        /// <remarks>
        /// Runs the &#x60;contentSource&#x60; of a &#x60;ContentShelf&#x60; entry and returns its results. It runs the source&#39;s own &#x60;params&#x60;, including filters the account may not pass to the source&#39;s endpoint directly.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="entryId">The ID of a &#x60;ContentShelf&#x60; entry.</param>
        /// <param name="n">The number of results to return. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; of the previous page. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="languageCode"> (optional)</param>
        /// <returns>ApiResponse of InfoPushContent</returns>
        ApiResponse<InfoPushContent> GetInfoPushContentWithHttpInfo(string entryId, int? n = default, string? nextCursor = default, string? languageCode = default);
        /// <summary>
        /// Download JavaScript
        /// </summary>
        /// <remarks>
        /// Fetches the JavaScript code to the frontend React website.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <returns>string</returns>
        string GetJavaScript(FrontendVariant? variant = default, string? branch = default);

        /// <summary>
        /// Download JavaScript
        /// </summary>
        /// <remarks>
        /// Fetches the JavaScript code to the frontend React website.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <returns>ApiResponse of string</returns>
        ApiResponse<string> GetJavaScriptWithHttpInfo(FrontendVariant? variant = default, string? branch = default);
        /// <summary>
        /// Get Permission
        /// </summary>
        /// <remarks>
        /// Returns a single permission. This endpoint is pretty useless, as it returns the exact same information as &#x60;/auth/permissions&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="permissionId">Must be a valid permission ID.</param>
        /// <returns>Permission</returns>
        Permission GetPermission(string permissionId);

        /// <summary>
        /// Get Permission
        /// </summary>
        /// <remarks>
        /// Returns a single permission. This endpoint is pretty useless, as it returns the exact same information as &#x60;/auth/permissions&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="permissionId">Must be a valid permission ID.</param>
        /// <returns>ApiResponse of Permission</returns>
        ApiResponse<Permission> GetPermissionWithHttpInfo(string permissionId);
        /// <summary>
        /// Current System Time
        /// </summary>
        /// <remarks>
        /// Returns the current time of the API server.  **NOTE:** The response type is not a JSON object, but a simple JSON string.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>DateTime</returns>
        DateTime GetSystemTime();

        /// <summary>
        /// Current System Time
        /// </summary>
        /// <remarks>
        /// Returns the current time of the API server.  **NOTE:** The response type is not a JSON object, but a simple JSON string.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of DateTime</returns>
        ApiResponse<DateTime> GetSystemTimeWithHttpInfo();
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IMiscellaneousApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Get Assigned Permissions
        /// </summary>
        /// <remarks>
        /// Returns the permissions granted to the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="condensed">Return an object keyed by permission name instead of a list. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AssignedPermissions</returns>
        System.Threading.Tasks.Task<AssignedPermissions> GetAssignedPermissionsAsync(bool? condensed = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Assigned Permissions
        /// </summary>
        /// <remarks>
        /// Returns the permissions granted to the current user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="condensed">Return an object keyed by permission name instead of a list. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AssignedPermissions)</returns>
        System.Threading.Tasks.Task<ApiResponse<AssignedPermissions>> GetAssignedPermissionsWithHttpInfoAsync(bool? condensed = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Beta Program
        /// </summary>
        /// <remarks>
        /// Get a beta program and the fields a registration must supply.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Beta</returns>
        System.Threading.Tasks.Task<Beta> GetBetaAsync(string betaName, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Beta Program
        /// </summary>
        /// <remarks>
        /// Get a beta program and the fields a registration must supply.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Beta)</returns>
        System.Threading.Tasks.Task<ApiResponse<Beta>> GetBetaWithHttpInfoAsync(string betaName, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Beta Registration
        /// </summary>
        /// <remarks>
        /// Get the currently authenticated user&#39;s registration for a beta program.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task GetBetaRegistrationAsync(string betaName, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Beta Registration
        /// </summary>
        /// <remarks>
        /// Get the currently authenticated user&#39;s registration for a beta program.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> GetBetaRegistrationWithHttpInfoAsync(string betaName, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download CSS
        /// </summary>
        /// <remarks>
        /// Fetches the CSS code to the frontend React website.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of string</returns>
        System.Threading.Tasks.Task<string> GetCSSAsync(FrontendVariant? variant = default, string? branch = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Download CSS
        /// </summary>
        /// <remarks>
        /// Fetches the CSS code to the frontend React website.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (string)</returns>
        System.Threading.Tasks.Task<ApiResponse<string>> GetCSSWithHttpInfoAsync(FrontendVariant? variant = default, string? branch = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Fetch API Config
        /// </summary>
        /// <remarks>
        /// API config contains configuration that the clients needs to work properly.  Currently the most important value here is &#x60;clientApiKey&#x60; which is used for all other API endpoints.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of APIConfig</returns>
        System.Threading.Tasks.Task<APIConfig> GetConfigAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch API Config
        /// </summary>
        /// <remarks>
        /// API config contains configuration that the clients needs to work properly.  Currently the most important value here is &#x60;clientApiKey&#x60; which is used for all other API endpoints.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (APIConfig)</returns>
        System.Threading.Tasks.Task<ApiResponse<APIConfig>> GetConfigWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Current Online Users
        /// </summary>
        /// <remarks>
        /// Returns the current number of online users.  **NOTE:** The response type is not a JSON object, but a simple JSON integer.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of int</returns>
        System.Threading.Tasks.Task<int> GetCurrentOnlineUsersAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Current Online Users
        /// </summary>
        /// <remarks>
        /// Returns the current number of online users.  **NOTE:** The response type is not a JSON object, but a simple JSON integer.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (int)</returns>
        System.Threading.Tasks.Task<ApiResponse<int>> GetCurrentOnlineUsersWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Frontend Branches
        /// </summary>
        /// <remarks>
        /// List the frontend branches the currently authenticated user may switch to.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Object&gt;</returns>
        System.Threading.Tasks.Task<List<Object>> GetFrontendBranchesAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Frontend Branches
        /// </summary>
        /// <remarks>
        /// List the frontend branches the currently authenticated user may switch to.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Object&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Object>>> GetFrontendBranchesWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check API Health
        /// </summary>
        /// <remarks>
        /// Gets the overall health status, the server name, and the current build version tag of the API.  VRChat has restricted this endpoint, which now always returns 401 Unauthorized.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of APIHealth</returns>
        [Obsolete]
        System.Threading.Tasks.Task<APIHealth> GetHealthAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Check API Health
        /// </summary>
        /// <remarks>
        /// Gets the overall health status, the server name, and the current build version tag of the API.  VRChat has restricted this endpoint, which now always returns 401 Unauthorized.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (APIHealth)</returns>
        [Obsolete]
        System.Threading.Tasks.Task<ApiResponse<APIHealth>> GetHealthWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Show Information Notices
        /// </summary>
        /// <remarks>
        /// IPS (Info Push System) is a system for VRChat to push out dynamic information to the client. This is primarily used by the Quick-Menu info banners, but can also be used to e.g. alert you to update your game to the latest version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="require">Filter by tags. An entry needs all of them.</param>
        /// <param name="include">Filter by tags. An entry needs at least one of them.</param>
        /// <param name="discover"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;InfoPush&gt;</returns>
        System.Threading.Tasks.Task<List<InfoPush>> GetInfoPushAsync(List<string> require, List<string> include, bool? discover = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Show Information Notices
        /// </summary>
        /// <remarks>
        /// IPS (Info Push System) is a system for VRChat to push out dynamic information to the client. This is primarily used by the Quick-Menu info banners, but can also be used to e.g. alert you to update your game to the latest version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="require">Filter by tags. An entry needs all of them.</param>
        /// <param name="include">Filter by tags. An entry needs at least one of them.</param>
        /// <param name="discover"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;InfoPush&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<InfoPush>>> GetInfoPushWithHttpInfoAsync(List<string> require, List<string> include, bool? discover = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Content Shelf Results
        /// </summary>
        /// <remarks>
        /// Runs the &#x60;contentSource&#x60; of a &#x60;ContentShelf&#x60; entry and returns its results. It runs the source&#39;s own &#x60;params&#x60;, including filters the account may not pass to the source&#39;s endpoint directly.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="entryId">The ID of a &#x60;ContentShelf&#x60; entry.</param>
        /// <param name="n">The number of results to return. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; of the previous page. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="languageCode"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of InfoPushContent</returns>
        System.Threading.Tasks.Task<InfoPushContent> GetInfoPushContentAsync(string entryId, int? n = default, string? nextCursor = default, string? languageCode = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Content Shelf Results
        /// </summary>
        /// <remarks>
        /// Runs the &#x60;contentSource&#x60; of a &#x60;ContentShelf&#x60; entry and returns its results. It runs the source&#39;s own &#x60;params&#x60;, including filters the account may not pass to the source&#39;s endpoint directly.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="entryId">The ID of a &#x60;ContentShelf&#x60; entry.</param>
        /// <param name="n">The number of results to return. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; of the previous page. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="languageCode"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (InfoPushContent)</returns>
        System.Threading.Tasks.Task<ApiResponse<InfoPushContent>> GetInfoPushContentWithHttpInfoAsync(string entryId, int? n = default, string? nextCursor = default, string? languageCode = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download JavaScript
        /// </summary>
        /// <remarks>
        /// Fetches the JavaScript code to the frontend React website.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of string</returns>
        System.Threading.Tasks.Task<string> GetJavaScriptAsync(FrontendVariant? variant = default, string? branch = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Download JavaScript
        /// </summary>
        /// <remarks>
        /// Fetches the JavaScript code to the frontend React website.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (string)</returns>
        System.Threading.Tasks.Task<ApiResponse<string>> GetJavaScriptWithHttpInfoAsync(FrontendVariant? variant = default, string? branch = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Permission
        /// </summary>
        /// <remarks>
        /// Returns a single permission. This endpoint is pretty useless, as it returns the exact same information as &#x60;/auth/permissions&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="permissionId">Must be a valid permission ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Permission</returns>
        System.Threading.Tasks.Task<Permission> GetPermissionAsync(string permissionId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Permission
        /// </summary>
        /// <remarks>
        /// Returns a single permission. This endpoint is pretty useless, as it returns the exact same information as &#x60;/auth/permissions&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="permissionId">Must be a valid permission ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Permission)</returns>
        System.Threading.Tasks.Task<ApiResponse<Permission>> GetPermissionWithHttpInfoAsync(string permissionId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Current System Time
        /// </summary>
        /// <remarks>
        /// Returns the current time of the API server.  **NOTE:** The response type is not a JSON object, but a simple JSON string.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DateTime</returns>
        System.Threading.Tasks.Task<DateTime> GetSystemTimeAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Current System Time
        /// </summary>
        /// <remarks>
        /// Returns the current time of the API server.  **NOTE:** The response type is not a JSON object, but a simple JSON string.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DateTime)</returns>
        System.Threading.Tasks.Task<ApiResponse<DateTime>> GetSystemTimeWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IMiscellaneousApi : IMiscellaneousApiSync, IMiscellaneousApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class MiscellaneousApi : IDisposable, IMiscellaneousApi
    {
        private VRChat.API.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="MiscellaneousApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public MiscellaneousApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MiscellaneousApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public MiscellaneousApi(string basePath)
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
        /// Initializes a new instance of the <see cref="MiscellaneousApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public MiscellaneousApi(VRChat.API.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="MiscellaneousApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public MiscellaneousApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MiscellaneousApi"/> class.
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
        public MiscellaneousApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="MiscellaneousApi"/> class using Configuration object.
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
        public MiscellaneousApi(HttpClient client, VRChat.API.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="MiscellaneousApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public MiscellaneousApi(VRChat.API.Client.ISynchronousClient client, VRChat.API.Client.IAsynchronousClient asyncClient, VRChat.API.Client.IReadableConfiguration configuration)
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
        /// Get Assigned Permissions Returns the permissions granted to the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="condensed">Return an object keyed by permission name instead of a list. (optional)</param>
        /// <returns>AssignedPermissions</returns>
        public AssignedPermissions GetAssignedPermissions(bool? condensed = default)
        {
            VRChat.API.Client.ApiResponse<AssignedPermissions> localVarResponse = GetAssignedPermissionsWithHttpInfo(condensed);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAssignedPermissions", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Assigned Permissions Returns the permissions granted to the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="condensed">Return an object keyed by permission name instead of a list. (optional)</param>
        /// <returns>ApiResponse of AssignedPermissions</returns>
        public VRChat.API.Client.ApiResponse<AssignedPermissions> GetAssignedPermissionsWithHttpInfo(bool? condensed = default)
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

            if (condensed != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "condensed", condensed));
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
                var localVarResponse = this.Client.Get<AssignedPermissions>("/auth/permissions", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<AssignedPermissions>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(AssignedPermissions), ex.Message);
            }
        }

        /// <summary>
        /// Get Assigned Permissions Returns the permissions granted to the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="condensed">Return an object keyed by permission name instead of a list. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AssignedPermissions</returns>
        public async System.Threading.Tasks.Task<AssignedPermissions> GetAssignedPermissionsAsync(bool? condensed = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<AssignedPermissions> localVarResponse = await GetAssignedPermissionsWithHttpInfoAsync(condensed, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAssignedPermissions", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Assigned Permissions Returns the permissions granted to the current user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="condensed">Return an object keyed by permission name instead of a list. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AssignedPermissions)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<AssignedPermissions>> GetAssignedPermissionsWithHttpInfoAsync(bool? condensed = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (condensed != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "condensed", condensed));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<AssignedPermissions>("/auth/permissions", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<AssignedPermissions>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(AssignedPermissions), ex.Message);
            }
        }

        /// <summary>
        /// Get Beta Program Get a beta program and the fields a registration must supply.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <returns>Beta</returns>
        public Beta GetBeta(string betaName)
        {
            VRChat.API.Client.ApiResponse<Beta> localVarResponse = GetBetaWithHttpInfo(betaName);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBeta", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Beta Program Get a beta program and the fields a registration must supply.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <returns>ApiResponse of Beta</returns>
        public VRChat.API.Client.ApiResponse<Beta> GetBetaWithHttpInfo(string betaName)
        {
            // verify the required parameter 'betaName' is set
            if (betaName == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'betaName' when calling MiscellaneousApi->GetBeta");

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

            localVarRequestOptions.PathParameters.Add("betaName", VRChat.API.Client.ClientUtils.ParameterToString(betaName)); // path parameter


            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<Beta>("/beta/{betaName}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Beta>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Beta), ex.Message);
            }
        }

        /// <summary>
        /// Get Beta Program Get a beta program and the fields a registration must supply.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Beta</returns>
        public async System.Threading.Tasks.Task<Beta> GetBetaAsync(string betaName, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Beta> localVarResponse = await GetBetaWithHttpInfoAsync(betaName, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBeta", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Beta Program Get a beta program and the fields a registration must supply.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Beta)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Beta>> GetBetaWithHttpInfoAsync(string betaName, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'betaName' is set
            if (betaName == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'betaName' when calling MiscellaneousApi->GetBeta");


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

            localVarRequestOptions.PathParameters.Add("betaName", VRChat.API.Client.ClientUtils.ParameterToString(betaName)); // path parameter


            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<Beta>("/beta/{betaName}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Beta>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Beta), ex.Message);
            }
        }

        /// <summary>
        /// Get Beta Registration Get the currently authenticated user&#39;s registration for a beta program.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <returns></returns>
        public void GetBetaRegistration(string betaName)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = GetBetaRegistrationWithHttpInfo(betaName);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBetaRegistration", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Get Beta Registration Get the currently authenticated user&#39;s registration for a beta program.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> GetBetaRegistrationWithHttpInfo(string betaName)
        {
            // verify the required parameter 'betaName' is set
            if (betaName == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'betaName' when calling MiscellaneousApi->GetBetaRegistration");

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

            localVarRequestOptions.PathParameters.Add("betaName", VRChat.API.Client.ClientUtils.ParameterToString(betaName)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<Object>("/beta/{betaName}/register", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Get Beta Registration Get the currently authenticated user&#39;s registration for a beta program.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task GetBetaRegistrationAsync(string betaName, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await GetBetaRegistrationWithHttpInfoAsync(betaName, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBetaRegistration", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Get Beta Registration Get the currently authenticated user&#39;s registration for a beta program.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="betaName">The name of a beta program.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> GetBetaRegistrationWithHttpInfoAsync(string betaName, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'betaName' is set
            if (betaName == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'betaName' when calling MiscellaneousApi->GetBetaRegistration");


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

            localVarRequestOptions.PathParameters.Add("betaName", VRChat.API.Client.ClientUtils.ParameterToString(betaName)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/beta/{betaName}/register", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Download CSS Fetches the CSS code to the frontend React website.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <returns>string</returns>
        public string GetCSS(FrontendVariant? variant = default, string? branch = default)
        {
            VRChat.API.Client.ApiResponse<string> localVarResponse = GetCSSWithHttpInfo(variant, branch);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetCSS", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Download CSS Fetches the CSS code to the frontend React website.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <returns>ApiResponse of string</returns>
        public VRChat.API.Client.ApiResponse<string> GetCSSWithHttpInfo(FrontendVariant? variant = default, string? branch = default)
        {
            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "text/css",
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (variant != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "variant", variant));
            }
            if (branch != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "branch", branch));
            }


            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<string>("/css/app.css", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<string>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(string), ex.Message);
            }
        }

        /// <summary>
        /// Download CSS Fetches the CSS code to the frontend React website.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of string</returns>
        public async System.Threading.Tasks.Task<string> GetCSSAsync(FrontendVariant? variant = default, string? branch = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<string> localVarResponse = await GetCSSWithHttpInfoAsync(variant, branch, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetCSS", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Download CSS Fetches the CSS code to the frontend React website.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (string)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<string>> GetCSSWithHttpInfoAsync(FrontendVariant? variant = default, string? branch = default, System.Threading.CancellationToken cancellationToken = default)
        {

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "text/css",
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (variant != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "variant", variant));
            }
            if (branch != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "branch", branch));
            }


            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<string>("/css/app.css", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<string>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(string), ex.Message);
            }
        }

        /// <summary>
        /// Fetch API Config API config contains configuration that the clients needs to work properly.  Currently the most important value here is &#x60;clientApiKey&#x60; which is used for all other API endpoints.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>APIConfig</returns>
        public APIConfig GetConfig()
        {
            VRChat.API.Client.ApiResponse<APIConfig> localVarResponse = GetConfigWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetConfig", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Fetch API Config API config contains configuration that the clients needs to work properly.  Currently the most important value here is &#x60;clientApiKey&#x60; which is used for all other API endpoints.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of APIConfig</returns>
        public VRChat.API.Client.ApiResponse<APIConfig> GetConfigWithHttpInfo()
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



            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<APIConfig>("/config", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<APIConfig>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(APIConfig), ex.Message);
            }
        }

        /// <summary>
        /// Fetch API Config API config contains configuration that the clients needs to work properly.  Currently the most important value here is &#x60;clientApiKey&#x60; which is used for all other API endpoints.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of APIConfig</returns>
        public async System.Threading.Tasks.Task<APIConfig> GetConfigAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<APIConfig> localVarResponse = await GetConfigWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetConfig", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Fetch API Config API config contains configuration that the clients needs to work properly.  Currently the most important value here is &#x60;clientApiKey&#x60; which is used for all other API endpoints.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (APIConfig)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<APIConfig>> GetConfigWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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



            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<APIConfig>("/config", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<APIConfig>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(APIConfig), ex.Message);
            }
        }

        /// <summary>
        /// Current Online Users Returns the current number of online users.  **NOTE:** The response type is not a JSON object, but a simple JSON integer.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>int</returns>
        public int GetCurrentOnlineUsers()
        {
            VRChat.API.Client.ApiResponse<int> localVarResponse = GetCurrentOnlineUsersWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetCurrentOnlineUsers", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Current Online Users Returns the current number of online users.  **NOTE:** The response type is not a JSON object, but a simple JSON integer.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of int</returns>
        public VRChat.API.Client.ApiResponse<int> GetCurrentOnlineUsersWithHttpInfo()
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



            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<int>("/visits", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<int>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(int), ex.Message);
            }
        }

        /// <summary>
        /// Current Online Users Returns the current number of online users.  **NOTE:** The response type is not a JSON object, but a simple JSON integer.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of int</returns>
        public async System.Threading.Tasks.Task<int> GetCurrentOnlineUsersAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<int> localVarResponse = await GetCurrentOnlineUsersWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetCurrentOnlineUsers", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Current Online Users Returns the current number of online users.  **NOTE:** The response type is not a JSON object, but a simple JSON integer.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (int)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<int>> GetCurrentOnlineUsersWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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



            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<int>("/visits", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<int>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(int), ex.Message);
            }
        }

        /// <summary>
        /// List Frontend Branches List the frontend branches the currently authenticated user may switch to.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>List&lt;Object&gt;</returns>
        public List<Object> GetFrontendBranches()
        {
            VRChat.API.Client.ApiResponse<List<Object>> localVarResponse = GetFrontendBranchesWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFrontendBranches", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Frontend Branches List the frontend branches the currently authenticated user may switch to.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of List&lt;Object&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<Object>> GetFrontendBranchesWithHttpInfo()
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
                var localVarResponse = this.Client.Get<List<Object>>("/frontend/branches", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Object>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Object>), ex.Message);
            }
        }

        /// <summary>
        /// List Frontend Branches List the frontend branches the currently authenticated user may switch to.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Object&gt;</returns>
        public async System.Threading.Tasks.Task<List<Object>> GetFrontendBranchesAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<Object>> localVarResponse = await GetFrontendBranchesWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFrontendBranches", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Frontend Branches List the frontend branches the currently authenticated user may switch to.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Object&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<Object>>> GetFrontendBranchesWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<Object>>("/frontend/branches", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Object>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Object>), ex.Message);
            }
        }

        /// <summary>
        /// Check API Health Gets the overall health status, the server name, and the current build version tag of the API.  VRChat has restricted this endpoint, which now always returns 401 Unauthorized.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>APIHealth</returns>
        [Obsolete]
        public APIHealth GetHealth()
        {
            VRChat.API.Client.ApiResponse<APIHealth> localVarResponse = GetHealthWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetHealth", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Check API Health Gets the overall health status, the server name, and the current build version tag of the API.  VRChat has restricted this endpoint, which now always returns 401 Unauthorized.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of APIHealth</returns>
        [Obsolete]
        public VRChat.API.Client.ApiResponse<APIHealth> GetHealthWithHttpInfo()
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



            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<APIHealth>("/health", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<APIHealth>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(APIHealth), ex.Message);
            }
        }

        /// <summary>
        /// Check API Health Gets the overall health status, the server name, and the current build version tag of the API.  VRChat has restricted this endpoint, which now always returns 401 Unauthorized.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of APIHealth</returns>
        [Obsolete]
        public async System.Threading.Tasks.Task<APIHealth> GetHealthAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<APIHealth> localVarResponse = await GetHealthWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetHealth", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Check API Health Gets the overall health status, the server name, and the current build version tag of the API.  VRChat has restricted this endpoint, which now always returns 401 Unauthorized.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (APIHealth)</returns>
        [Obsolete]
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<APIHealth>> GetHealthWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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



            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<APIHealth>("/health", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<APIHealth>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(APIHealth), ex.Message);
            }
        }

        /// <summary>
        /// Show Information Notices IPS (Info Push System) is a system for VRChat to push out dynamic information to the client. This is primarily used by the Quick-Menu info banners, but can also be used to e.g. alert you to update your game to the latest version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="require">Filter by tags. An entry needs all of them.</param>
        /// <param name="include">Filter by tags. An entry needs at least one of them.</param>
        /// <param name="discover"> (optional)</param>
        /// <returns>List&lt;InfoPush&gt;</returns>
        public List<InfoPush> GetInfoPush(List<string> require, List<string> include, bool? discover = default)
        {
            VRChat.API.Client.ApiResponse<List<InfoPush>> localVarResponse = GetInfoPushWithHttpInfo(require, include, discover);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetInfoPush", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show Information Notices IPS (Info Push System) is a system for VRChat to push out dynamic information to the client. This is primarily used by the Quick-Menu info banners, but can also be used to e.g. alert you to update your game to the latest version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="require">Filter by tags. An entry needs all of them.</param>
        /// <param name="include">Filter by tags. An entry needs at least one of them.</param>
        /// <param name="discover"> (optional)</param>
        /// <returns>ApiResponse of List&lt;InfoPush&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<InfoPush>> GetInfoPushWithHttpInfo(List<string> require, List<string> include, bool? discover = default)
        {
            // verify the required parameter 'require' is set
            if (require == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'require' when calling MiscellaneousApi->GetInfoPush");

            // verify the required parameter 'include' is set
            if (include == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'include' when calling MiscellaneousApi->GetInfoPush");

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

            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "require", require));
            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "include", include));
            if (discover != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "discover", discover));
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
                var localVarResponse = this.Client.Get<List<InfoPush>>("/infoPush", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<InfoPush>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<InfoPush>), ex.Message);
            }
        }

        /// <summary>
        /// Show Information Notices IPS (Info Push System) is a system for VRChat to push out dynamic information to the client. This is primarily used by the Quick-Menu info banners, but can also be used to e.g. alert you to update your game to the latest version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="require">Filter by tags. An entry needs all of them.</param>
        /// <param name="include">Filter by tags. An entry needs at least one of them.</param>
        /// <param name="discover"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;InfoPush&gt;</returns>
        public async System.Threading.Tasks.Task<List<InfoPush>> GetInfoPushAsync(List<string> require, List<string> include, bool? discover = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<InfoPush>> localVarResponse = await GetInfoPushWithHttpInfoAsync(require, include, discover, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetInfoPush", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show Information Notices IPS (Info Push System) is a system for VRChat to push out dynamic information to the client. This is primarily used by the Quick-Menu info banners, but can also be used to e.g. alert you to update your game to the latest version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="require">Filter by tags. An entry needs all of them.</param>
        /// <param name="include">Filter by tags. An entry needs at least one of them.</param>
        /// <param name="discover"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;InfoPush&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<InfoPush>>> GetInfoPushWithHttpInfoAsync(List<string> require, List<string> include, bool? discover = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'require' is set
            if (require == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'require' when calling MiscellaneousApi->GetInfoPush");

            // verify the required parameter 'include' is set
            if (include == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'include' when calling MiscellaneousApi->GetInfoPush");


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

            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "require", require));
            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "include", include));
            if (discover != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "discover", discover));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<InfoPush>>("/infoPush", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<InfoPush>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<InfoPush>), ex.Message);
            }
        }

        /// <summary>
        /// Get Content Shelf Results Runs the &#x60;contentSource&#x60; of a &#x60;ContentShelf&#x60; entry and returns its results. It runs the source&#39;s own &#x60;params&#x60;, including filters the account may not pass to the source&#39;s endpoint directly.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="entryId">The ID of a &#x60;ContentShelf&#x60; entry.</param>
        /// <param name="n">The number of results to return. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; of the previous page. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="languageCode"> (optional)</param>
        /// <returns>InfoPushContent</returns>
        public InfoPushContent GetInfoPushContent(string entryId, int? n = default, string? nextCursor = default, string? languageCode = default)
        {
            VRChat.API.Client.ApiResponse<InfoPushContent> localVarResponse = GetInfoPushContentWithHttpInfo(entryId, n, nextCursor, languageCode);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetInfoPushContent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Content Shelf Results Runs the &#x60;contentSource&#x60; of a &#x60;ContentShelf&#x60; entry and returns its results. It runs the source&#39;s own &#x60;params&#x60;, including filters the account may not pass to the source&#39;s endpoint directly.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="entryId">The ID of a &#x60;ContentShelf&#x60; entry.</param>
        /// <param name="n">The number of results to return. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; of the previous page. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="languageCode"> (optional)</param>
        /// <returns>ApiResponse of InfoPushContent</returns>
        public VRChat.API.Client.ApiResponse<InfoPushContent> GetInfoPushContentWithHttpInfo(string entryId, int? n = default, string? nextCursor = default, string? languageCode = default)
        {
            // verify the required parameter 'entryId' is set
            if (entryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'entryId' when calling MiscellaneousApi->GetInfoPushContent");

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

            localVarRequestOptions.PathParameters.Add("entryId", VRChat.API.Client.ClientUtils.ParameterToString(entryId)); // path parameter
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (nextCursor != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "nextCursor", nextCursor));
            }
            if (languageCode != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "languageCode", languageCode));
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
                var localVarResponse = this.Client.Get<InfoPushContent>("/infoPush/{entryId}/content", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<InfoPushContent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(InfoPushContent), ex.Message);
            }
        }

        /// <summary>
        /// Get Content Shelf Results Runs the &#x60;contentSource&#x60; of a &#x60;ContentShelf&#x60; entry and returns its results. It runs the source&#39;s own &#x60;params&#x60;, including filters the account may not pass to the source&#39;s endpoint directly.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="entryId">The ID of a &#x60;ContentShelf&#x60; entry.</param>
        /// <param name="n">The number of results to return. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; of the previous page. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="languageCode"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of InfoPushContent</returns>
        public async System.Threading.Tasks.Task<InfoPushContent> GetInfoPushContentAsync(string entryId, int? n = default, string? nextCursor = default, string? languageCode = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<InfoPushContent> localVarResponse = await GetInfoPushContentWithHttpInfoAsync(entryId, n, nextCursor, languageCode, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetInfoPushContent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Content Shelf Results Runs the &#x60;contentSource&#x60; of a &#x60;ContentShelf&#x60; entry and returns its results. It runs the source&#39;s own &#x60;params&#x60;, including filters the account may not pass to the source&#39;s endpoint directly.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="entryId">The ID of a &#x60;ContentShelf&#x60; entry.</param>
        /// <param name="n">The number of results to return. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; of the previous page. Only a content source with &#x60;pagination&#x60; pages. (optional)</param>
        /// <param name="languageCode"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (InfoPushContent)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<InfoPushContent>> GetInfoPushContentWithHttpInfoAsync(string entryId, int? n = default, string? nextCursor = default, string? languageCode = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'entryId' is set
            if (entryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'entryId' when calling MiscellaneousApi->GetInfoPushContent");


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

            localVarRequestOptions.PathParameters.Add("entryId", VRChat.API.Client.ClientUtils.ParameterToString(entryId)); // path parameter
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (nextCursor != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "nextCursor", nextCursor));
            }
            if (languageCode != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "languageCode", languageCode));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<InfoPushContent>("/infoPush/{entryId}/content", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<InfoPushContent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(InfoPushContent), ex.Message);
            }
        }

        /// <summary>
        /// Download JavaScript Fetches the JavaScript code to the frontend React website.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <returns>string</returns>
        public string GetJavaScript(FrontendVariant? variant = default, string? branch = default)
        {
            VRChat.API.Client.ApiResponse<string> localVarResponse = GetJavaScriptWithHttpInfo(variant, branch);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetJavaScript", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Download JavaScript Fetches the JavaScript code to the frontend React website.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <returns>ApiResponse of string</returns>
        public VRChat.API.Client.ApiResponse<string> GetJavaScriptWithHttpInfo(FrontendVariant? variant = default, string? branch = default)
        {
            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/javascript",
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (variant != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "variant", variant));
            }
            if (branch != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "branch", branch));
            }


            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<string>("/js/app.js", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<string>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(string), ex.Message);
            }
        }

        /// <summary>
        /// Download JavaScript Fetches the JavaScript code to the frontend React website.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of string</returns>
        public async System.Threading.Tasks.Task<string> GetJavaScriptAsync(FrontendVariant? variant = default, string? branch = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<string> localVarResponse = await GetJavaScriptWithHttpInfoAsync(variant, branch, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetJavaScript", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Download JavaScript Fetches the JavaScript code to the frontend React website.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="variant">Specifies which &#x60;variant&#x60; of the site. Public is the end-user site, while &#x60;internal&#x60; is the staff-only site with special pages for moderation and management. (optional)</param>
        /// <param name="branch">Specifies which git branch the site should load frontend source code from. (optional, default to &quot;main&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (string)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<string>> GetJavaScriptWithHttpInfoAsync(FrontendVariant? variant = default, string? branch = default, System.Threading.CancellationToken cancellationToken = default)
        {

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/javascript",
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (variant != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "variant", variant));
            }
            if (branch != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "branch", branch));
            }


            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<string>("/js/app.js", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<string>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(string), ex.Message);
            }
        }

        /// <summary>
        /// Get Permission Returns a single permission. This endpoint is pretty useless, as it returns the exact same information as &#x60;/auth/permissions&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="permissionId">Must be a valid permission ID.</param>
        /// <returns>Permission</returns>
        public Permission GetPermission(string permissionId)
        {
            VRChat.API.Client.ApiResponse<Permission> localVarResponse = GetPermissionWithHttpInfo(permissionId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPermission", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Permission Returns a single permission. This endpoint is pretty useless, as it returns the exact same information as &#x60;/auth/permissions&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="permissionId">Must be a valid permission ID.</param>
        /// <returns>ApiResponse of Permission</returns>
        public VRChat.API.Client.ApiResponse<Permission> GetPermissionWithHttpInfo(string permissionId)
        {
            // verify the required parameter 'permissionId' is set
            if (permissionId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'permissionId' when calling MiscellaneousApi->GetPermission");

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

            localVarRequestOptions.PathParameters.Add("permissionId", VRChat.API.Client.ClientUtils.ParameterToString(permissionId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<Permission>("/permissions/{permissionId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Permission>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Permission), ex.Message);
            }
        }

        /// <summary>
        /// Get Permission Returns a single permission. This endpoint is pretty useless, as it returns the exact same information as &#x60;/auth/permissions&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="permissionId">Must be a valid permission ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Permission</returns>
        public async System.Threading.Tasks.Task<Permission> GetPermissionAsync(string permissionId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Permission> localVarResponse = await GetPermissionWithHttpInfoAsync(permissionId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPermission", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Permission Returns a single permission. This endpoint is pretty useless, as it returns the exact same information as &#x60;/auth/permissions&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="permissionId">Must be a valid permission ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Permission)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Permission>> GetPermissionWithHttpInfoAsync(string permissionId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'permissionId' is set
            if (permissionId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'permissionId' when calling MiscellaneousApi->GetPermission");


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

            localVarRequestOptions.PathParameters.Add("permissionId", VRChat.API.Client.ClientUtils.ParameterToString(permissionId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<Permission>("/permissions/{permissionId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Permission>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Permission), ex.Message);
            }
        }

        /// <summary>
        /// Current System Time Returns the current time of the API server.  **NOTE:** The response type is not a JSON object, but a simple JSON string.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>DateTime</returns>
        public DateTime GetSystemTime()
        {
            VRChat.API.Client.ApiResponse<DateTime> localVarResponse = GetSystemTimeWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSystemTime", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Current System Time Returns the current time of the API server.  **NOTE:** The response type is not a JSON object, but a simple JSON string.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of DateTime</returns>
        public VRChat.API.Client.ApiResponse<DateTime> GetSystemTimeWithHttpInfo()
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



            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<DateTime>("/time", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<DateTime>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(DateTime), ex.Message);
            }
        }

        /// <summary>
        /// Current System Time Returns the current time of the API server.  **NOTE:** The response type is not a JSON object, but a simple JSON string.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DateTime</returns>
        public async System.Threading.Tasks.Task<DateTime> GetSystemTimeAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<DateTime> localVarResponse = await GetSystemTimeWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSystemTime", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Current System Time Returns the current time of the API server.  **NOTE:** The response type is not a JSON object, but a simple JSON string.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DateTime)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<DateTime>> GetSystemTimeWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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



            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<DateTime>("/time", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<DateTime>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(DateTime), ex.Message);
            }
        }

    }
}
