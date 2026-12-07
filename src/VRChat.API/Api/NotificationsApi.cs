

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
    public interface INotificationsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Accept Friend Request
        /// </summary>
        /// <remarks>
        /// Accept a friend request by notification &#x60;frq_&#x60; ID. Friend requests can be found using the NotificationsAPI &#x60;getNotifications&#x60; by filtering of type &#x60;friendRequest&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Success</returns>
        Success AcceptFriendRequest(string notificationId);

        /// <summary>
        /// Accept Friend Request
        /// </summary>
        /// <remarks>
        /// Accept a friend request by notification &#x60;frq_&#x60; ID. Friend requests can be found using the NotificationsAPI &#x60;getNotifications&#x60; by filtering of type &#x60;friendRequest&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> AcceptFriendRequestWithHttpInfo(string notificationId);
        /// <summary>
        /// Acknowledge NotificationV2
        /// </summary>
        /// <remarks>
        /// Acknowledge a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>NotificationV2</returns>
        NotificationV2 AcknowledgeNotificationV2(string notificationId);

        /// <summary>
        /// Acknowledge NotificationV2
        /// </summary>
        /// <remarks>
        /// Acknowledge a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of NotificationV2</returns>
        ApiResponse<NotificationV2> AcknowledgeNotificationV2WithHttpInfo(string notificationId);
        /// <summary>
        /// Clear All Notifications
        /// </summary>
        /// <remarks>
        /// Clear **all** notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Success</returns>
        Success ClearNotifications();

        /// <summary>
        /// Clear All Notifications
        /// </summary>
        /// <remarks>
        /// Clear **all** notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> ClearNotificationsWithHttpInfo();
        /// <summary>
        /// Delete All NotificationV2s
        /// </summary>
        /// <remarks>
        /// Delete all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Success</returns>
        Success DeleteAllNotificationV2s();

        /// <summary>
        /// Delete All NotificationV2s
        /// </summary>
        /// <remarks>
        /// Delete all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteAllNotificationV2sWithHttpInfo();
        /// <summary>
        /// Delete Notification
        /// </summary>
        /// <remarks>
        /// Delete a notification.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Success</returns>
        Success DeleteNotification(string notificationId);

        /// <summary>
        /// Delete Notification
        /// </summary>
        /// <remarks>
        /// Delete a notification.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteNotificationWithHttpInfo(string notificationId);
        /// <summary>
        /// Delete NotificationV2
        /// </summary>
        /// <remarks>
        /// Delete a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Success</returns>
        Success DeleteNotificationV2(string notificationId);

        /// <summary>
        /// Delete NotificationV2
        /// </summary>
        /// <remarks>
        /// Delete a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteNotificationV2WithHttpInfo(string notificationId);
        /// <summary>
        /// Show notification
        /// </summary>
        /// <remarks>
        /// Get a notification by notification &#x60;not_&#x60; ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Notification</returns>
        Notification GetNotification(string notificationId);

        /// <summary>
        /// Show notification
        /// </summary>
        /// <remarks>
        /// Get a notification by notification &#x60;not_&#x60; ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Notification</returns>
        ApiResponse<Notification> GetNotificationWithHttpInfo(string notificationId);
        /// <summary>
        /// Get NotificationV2
        /// </summary>
        /// <remarks>
        /// Get a specific notification. Appears to require admin credentials by default. Expect a 403 Forbidden error response for normal users.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>NotificationV2</returns>
        [Obsolete]
        NotificationV2 GetNotificationV2(string notificationId);

        /// <summary>
        /// Get NotificationV2
        /// </summary>
        /// <remarks>
        /// Get a specific notification. Appears to require admin credentials by default. Expect a 403 Forbidden error response for normal users.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of NotificationV2</returns>
        [Obsolete]
        ApiResponse<NotificationV2> GetNotificationV2WithHttpInfo(string notificationId);
        /// <summary>
        /// List NotificationV2s
        /// </summary>
        /// <remarks>
        /// Retrieve all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of notifications to get. The route returns no more than one page, and takes no offset. (optional)</param>
        /// <returns>List&lt;NotificationV2&gt;</returns>
        List<NotificationV2> GetNotificationV2s(int? limit = default);

        /// <summary>
        /// List NotificationV2s
        /// </summary>
        /// <remarks>
        /// Retrieve all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of notifications to get. The route returns no more than one page, and takes no offset. (optional)</param>
        /// <returns>ApiResponse of List&lt;NotificationV2&gt;</returns>
        ApiResponse<List<NotificationV2>> GetNotificationV2sWithHttpInfo(int? limit = default);
        /// <summary>
        /// List Notifications
        /// </summary>
        /// <remarks>
        /// Retrieve all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only send notifications of this type (can use &#x60;all&#x60; for all). This parameter no longer does anything, and is deprecated. (optional) (deprecated)</param>
        /// <param name="sent">Return notifications sent by the user. Must be false or omitted. (optional) (deprecated)</param>
        /// <param name="hidden">Whether to return hidden or non-hidden notifications. True only allowed on type &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="after">Only return notifications sent after this Date. Ignored if type is &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;Notification&gt;</returns>
        List<Notification> GetNotifications(string? type = default, bool? sent = default, bool? hidden = default, string? after = default, int? n = default, int? offset = default);

        /// <summary>
        /// List Notifications
        /// </summary>
        /// <remarks>
        /// Retrieve all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only send notifications of this type (can use &#x60;all&#x60; for all). This parameter no longer does anything, and is deprecated. (optional) (deprecated)</param>
        /// <param name="sent">Return notifications sent by the user. Must be false or omitted. (optional) (deprecated)</param>
        /// <param name="hidden">Whether to return hidden or non-hidden notifications. True only allowed on type &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="after">Only return notifications sent after this Date. Ignored if type is &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;Notification&gt;</returns>
        ApiResponse<List<Notification>> GetNotificationsWithHttpInfo(string? type = default, bool? sent = default, bool? hidden = default, string? after = default, int? n = default, int? offset = default);
        /// <summary>
        /// Mark Notification As Read
        /// </summary>
        /// <remarks>
        /// Mark a notification as seen.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Notification</returns>
        Notification MarkNotificationAsRead(string notificationId);

        /// <summary>
        /// Mark Notification As Read
        /// </summary>
        /// <remarks>
        /// Mark a notification as seen.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Notification</returns>
        ApiResponse<Notification> MarkNotificationAsReadWithHttpInfo(string notificationId);
        /// <summary>
        /// Reply NotificationV2
        /// </summary>
        /// <remarks>
        /// Reply to a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="body"></param>
        /// <returns>NotificationV2</returns>
        NotificationV2 ReplyNotificationV2(string notificationId, Object body);

        /// <summary>
        /// Reply NotificationV2
        /// </summary>
        /// <remarks>
        /// Reply to a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="body"></param>
        /// <returns>ApiResponse of NotificationV2</returns>
        ApiResponse<NotificationV2> ReplyNotificationV2WithHttpInfo(string notificationId, Object body);
        /// <summary>
        /// Respond NotificationV2
        /// </summary>
        /// <remarks>
        /// Respond to a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="respondNotificationV2Request"></param>
        /// <returns>NotificationV2</returns>
        NotificationV2 RespondNotificationV2(string notificationId, RespondNotificationV2Request respondNotificationV2Request);

        /// <summary>
        /// Respond NotificationV2
        /// </summary>
        /// <remarks>
        /// Respond to a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="respondNotificationV2Request"></param>
        /// <returns>ApiResponse of NotificationV2</returns>
        ApiResponse<NotificationV2> RespondNotificationV2WithHttpInfo(string notificationId, RespondNotificationV2Request respondNotificationV2Request);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface INotificationsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Accept Friend Request
        /// </summary>
        /// <remarks>
        /// Accept a friend request by notification &#x60;frq_&#x60; ID. Friend requests can be found using the NotificationsAPI &#x60;getNotifications&#x60; by filtering of type &#x60;friendRequest&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> AcceptFriendRequestAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Accept Friend Request
        /// </summary>
        /// <remarks>
        /// Accept a friend request by notification &#x60;frq_&#x60; ID. Friend requests can be found using the NotificationsAPI &#x60;getNotifications&#x60; by filtering of type &#x60;friendRequest&#x60;.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> AcceptFriendRequestWithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Acknowledge NotificationV2
        /// </summary>
        /// <remarks>
        /// Acknowledge a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of NotificationV2</returns>
        System.Threading.Tasks.Task<NotificationV2> AcknowledgeNotificationV2Async(string notificationId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Acknowledge NotificationV2
        /// </summary>
        /// <remarks>
        /// Acknowledge a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (NotificationV2)</returns>
        System.Threading.Tasks.Task<ApiResponse<NotificationV2>> AcknowledgeNotificationV2WithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clear All Notifications
        /// </summary>
        /// <remarks>
        /// Clear **all** notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> ClearNotificationsAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Clear All Notifications
        /// </summary>
        /// <remarks>
        /// Clear **all** notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> ClearNotificationsWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete All NotificationV2s
        /// </summary>
        /// <remarks>
        /// Delete all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteAllNotificationV2sAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete All NotificationV2s
        /// </summary>
        /// <remarks>
        /// Delete all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteAllNotificationV2sWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Notification
        /// </summary>
        /// <remarks>
        /// Delete a notification.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteNotificationAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Notification
        /// </summary>
        /// <remarks>
        /// Delete a notification.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteNotificationWithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete NotificationV2
        /// </summary>
        /// <remarks>
        /// Delete a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteNotificationV2Async(string notificationId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete NotificationV2
        /// </summary>
        /// <remarks>
        /// Delete a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteNotificationV2WithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Show notification
        /// </summary>
        /// <remarks>
        /// Get a notification by notification &#x60;not_&#x60; ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Notification</returns>
        System.Threading.Tasks.Task<Notification> GetNotificationAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Show notification
        /// </summary>
        /// <remarks>
        /// Get a notification by notification &#x60;not_&#x60; ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Notification)</returns>
        System.Threading.Tasks.Task<ApiResponse<Notification>> GetNotificationWithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get NotificationV2
        /// </summary>
        /// <remarks>
        /// Get a specific notification. Appears to require admin credentials by default. Expect a 403 Forbidden error response for normal users.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of NotificationV2</returns>
        [Obsolete]
        System.Threading.Tasks.Task<NotificationV2> GetNotificationV2Async(string notificationId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get NotificationV2
        /// </summary>
        /// <remarks>
        /// Get a specific notification. Appears to require admin credentials by default. Expect a 403 Forbidden error response for normal users.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (NotificationV2)</returns>
        [Obsolete]
        System.Threading.Tasks.Task<ApiResponse<NotificationV2>> GetNotificationV2WithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List NotificationV2s
        /// </summary>
        /// <remarks>
        /// Retrieve all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of notifications to get. The route returns no more than one page, and takes no offset. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;NotificationV2&gt;</returns>
        System.Threading.Tasks.Task<List<NotificationV2>> GetNotificationV2sAsync(int? limit = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List NotificationV2s
        /// </summary>
        /// <remarks>
        /// Retrieve all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of notifications to get. The route returns no more than one page, and takes no offset. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;NotificationV2&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<NotificationV2>>> GetNotificationV2sWithHttpInfoAsync(int? limit = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Notifications
        /// </summary>
        /// <remarks>
        /// Retrieve all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only send notifications of this type (can use &#x60;all&#x60; for all). This parameter no longer does anything, and is deprecated. (optional) (deprecated)</param>
        /// <param name="sent">Return notifications sent by the user. Must be false or omitted. (optional) (deprecated)</param>
        /// <param name="hidden">Whether to return hidden or non-hidden notifications. True only allowed on type &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="after">Only return notifications sent after this Date. Ignored if type is &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Notification&gt;</returns>
        System.Threading.Tasks.Task<List<Notification>> GetNotificationsAsync(string? type = default, bool? sent = default, bool? hidden = default, string? after = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Notifications
        /// </summary>
        /// <remarks>
        /// Retrieve all of the current user&#39;s notifications.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only send notifications of this type (can use &#x60;all&#x60; for all). This parameter no longer does anything, and is deprecated. (optional) (deprecated)</param>
        /// <param name="sent">Return notifications sent by the user. Must be false or omitted. (optional) (deprecated)</param>
        /// <param name="hidden">Whether to return hidden or non-hidden notifications. True only allowed on type &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="after">Only return notifications sent after this Date. Ignored if type is &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Notification&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Notification>>> GetNotificationsWithHttpInfoAsync(string? type = default, bool? sent = default, bool? hidden = default, string? after = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Mark Notification As Read
        /// </summary>
        /// <remarks>
        /// Mark a notification as seen.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Notification</returns>
        System.Threading.Tasks.Task<Notification> MarkNotificationAsReadAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Mark Notification As Read
        /// </summary>
        /// <remarks>
        /// Mark a notification as seen.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Notification)</returns>
        System.Threading.Tasks.Task<ApiResponse<Notification>> MarkNotificationAsReadWithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Reply NotificationV2
        /// </summary>
        /// <remarks>
        /// Reply to a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="body"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of NotificationV2</returns>
        System.Threading.Tasks.Task<NotificationV2> ReplyNotificationV2Async(string notificationId, Object body, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Reply NotificationV2
        /// </summary>
        /// <remarks>
        /// Reply to a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="body"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (NotificationV2)</returns>
        System.Threading.Tasks.Task<ApiResponse<NotificationV2>> ReplyNotificationV2WithHttpInfoAsync(string notificationId, Object body, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Respond NotificationV2
        /// </summary>
        /// <remarks>
        /// Respond to a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="respondNotificationV2Request"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of NotificationV2</returns>
        System.Threading.Tasks.Task<NotificationV2> RespondNotificationV2Async(string notificationId, RespondNotificationV2Request respondNotificationV2Request, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Respond NotificationV2
        /// </summary>
        /// <remarks>
        /// Respond to a specific notification
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="respondNotificationV2Request"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (NotificationV2)</returns>
        System.Threading.Tasks.Task<ApiResponse<NotificationV2>> RespondNotificationV2WithHttpInfoAsync(string notificationId, RespondNotificationV2Request respondNotificationV2Request, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface INotificationsApi : INotificationsApiSync, INotificationsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class NotificationsApi : IDisposable, INotificationsApi
    {
        private VRChat.API.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public NotificationsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public NotificationsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="NotificationsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public NotificationsApi(VRChat.API.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="NotificationsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public NotificationsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationsApi"/> class.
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
        public NotificationsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="NotificationsApi"/> class using Configuration object.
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
        public NotificationsApi(HttpClient client, VRChat.API.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="NotificationsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public NotificationsApi(VRChat.API.Client.ISynchronousClient client, VRChat.API.Client.IAsynchronousClient asyncClient, VRChat.API.Client.IReadableConfiguration configuration)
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
        /// Accept Friend Request Accept a friend request by notification &#x60;frq_&#x60; ID. Friend requests can be found using the NotificationsAPI &#x60;getNotifications&#x60; by filtering of type &#x60;friendRequest&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Success</returns>
        public Success AcceptFriendRequest(string notificationId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = AcceptFriendRequestWithHttpInfo(notificationId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AcceptFriendRequest", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Accept Friend Request Accept a friend request by notification &#x60;frq_&#x60; ID. Friend requests can be found using the NotificationsAPI &#x60;getNotifications&#x60; by filtering of type &#x60;friendRequest&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> AcceptFriendRequestWithHttpInfo(string notificationId)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->AcceptFriendRequest");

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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<Success>("/auth/user/notifications/{notificationId}/accept", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Accept Friend Request Accept a friend request by notification &#x60;frq_&#x60; ID. Friend requests can be found using the NotificationsAPI &#x60;getNotifications&#x60; by filtering of type &#x60;friendRequest&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> AcceptFriendRequestAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await AcceptFriendRequestWithHttpInfoAsync(notificationId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AcceptFriendRequest", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Accept Friend Request Accept a friend request by notification &#x60;frq_&#x60; ID. Friend requests can be found using the NotificationsAPI &#x60;getNotifications&#x60; by filtering of type &#x60;friendRequest&#x60;.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> AcceptFriendRequestWithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->AcceptFriendRequest");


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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<Success>("/auth/user/notifications/{notificationId}/accept", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Acknowledge NotificationV2 Acknowledge a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>NotificationV2</returns>
        public NotificationV2 AcknowledgeNotificationV2(string notificationId)
        {
            VRChat.API.Client.ApiResponse<NotificationV2> localVarResponse = AcknowledgeNotificationV2WithHttpInfo(notificationId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AcknowledgeNotificationV2", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Acknowledge NotificationV2 Acknowledge a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of NotificationV2</returns>
        public VRChat.API.Client.ApiResponse<NotificationV2> AcknowledgeNotificationV2WithHttpInfo(string notificationId)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->AcknowledgeNotificationV2");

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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<NotificationV2>("/notifications/{notificationId}/see", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<NotificationV2>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(NotificationV2), ex.Message);
            }
        }

        /// <summary>
        /// Acknowledge NotificationV2 Acknowledge a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of NotificationV2</returns>
        public async System.Threading.Tasks.Task<NotificationV2> AcknowledgeNotificationV2Async(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<NotificationV2> localVarResponse = await AcknowledgeNotificationV2WithHttpInfoAsync(notificationId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AcknowledgeNotificationV2", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Acknowledge NotificationV2 Acknowledge a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (NotificationV2)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<NotificationV2>> AcknowledgeNotificationV2WithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->AcknowledgeNotificationV2");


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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<NotificationV2>("/notifications/{notificationId}/see", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<NotificationV2>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(NotificationV2), ex.Message);
            }
        }

        /// <summary>
        /// Clear All Notifications Clear **all** notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Success</returns>
        public Success ClearNotifications()
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = ClearNotificationsWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ClearNotifications", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Clear All Notifications Clear **all** notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> ClearNotificationsWithHttpInfo()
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
                var localVarResponse = this.Client.Put<Success>("/auth/user/notifications/clear", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Clear All Notifications Clear **all** notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> ClearNotificationsAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await ClearNotificationsWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ClearNotifications", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Clear All Notifications Clear **all** notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> ClearNotificationsWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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
                var localVarResponse = await this.AsynchronousClient.PutAsync<Success>("/auth/user/notifications/clear", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete All NotificationV2s Delete all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Success</returns>
        public Success DeleteAllNotificationV2s()
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteAllNotificationV2sWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAllNotificationV2s", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete All NotificationV2s Delete all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteAllNotificationV2sWithHttpInfo()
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
                var localVarResponse = this.Client.Delete<Success>("/notifications", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete All NotificationV2s Delete all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteAllNotificationV2sAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteAllNotificationV2sWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAllNotificationV2s", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete All NotificationV2s Delete all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteAllNotificationV2sWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/notifications", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Notification Delete a notification.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Success</returns>
        public Success DeleteNotification(string notificationId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteNotificationWithHttpInfo(notificationId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteNotification", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Notification Delete a notification.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteNotificationWithHttpInfo(string notificationId)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->DeleteNotification");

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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<Success>("/auth/user/notifications/{notificationId}/hide", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Notification Delete a notification.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteNotificationAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteNotificationWithHttpInfoAsync(notificationId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteNotification", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Notification Delete a notification.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteNotificationWithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->DeleteNotification");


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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<Success>("/auth/user/notifications/{notificationId}/hide", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete NotificationV2 Delete a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Success</returns>
        public Success DeleteNotificationV2(string notificationId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteNotificationV2WithHttpInfo(notificationId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteNotificationV2", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete NotificationV2 Delete a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteNotificationV2WithHttpInfo(string notificationId)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->DeleteNotificationV2");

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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<Success>("/notifications/{notificationId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete NotificationV2 Delete a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteNotificationV2Async(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteNotificationV2WithHttpInfoAsync(notificationId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteNotificationV2", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete NotificationV2 Delete a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteNotificationV2WithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->DeleteNotificationV2");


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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/notifications/{notificationId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Show notification Get a notification by notification &#x60;not_&#x60; ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Notification</returns>
        public Notification GetNotification(string notificationId)
        {
            VRChat.API.Client.ApiResponse<Notification> localVarResponse = GetNotificationWithHttpInfo(notificationId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetNotification", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show notification Get a notification by notification &#x60;not_&#x60; ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Notification</returns>
        public VRChat.API.Client.ApiResponse<Notification> GetNotificationWithHttpInfo(string notificationId)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->GetNotification");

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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<Notification>("/auth/user/notifications/{notificationId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Notification>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Notification), ex.Message);
            }
        }

        /// <summary>
        /// Show notification Get a notification by notification &#x60;not_&#x60; ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Notification</returns>
        public async System.Threading.Tasks.Task<Notification> GetNotificationAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Notification> localVarResponse = await GetNotificationWithHttpInfoAsync(notificationId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetNotification", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show notification Get a notification by notification &#x60;not_&#x60; ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Notification)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Notification>> GetNotificationWithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->GetNotification");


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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<Notification>("/auth/user/notifications/{notificationId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Notification>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Notification), ex.Message);
            }
        }

        /// <summary>
        /// Get NotificationV2 Get a specific notification. Appears to require admin credentials by default. Expect a 403 Forbidden error response for normal users.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>NotificationV2</returns>
        [Obsolete]
        public NotificationV2 GetNotificationV2(string notificationId)
        {
            VRChat.API.Client.ApiResponse<NotificationV2> localVarResponse = GetNotificationV2WithHttpInfo(notificationId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetNotificationV2", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get NotificationV2 Get a specific notification. Appears to require admin credentials by default. Expect a 403 Forbidden error response for normal users.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of NotificationV2</returns>
        [Obsolete]
        public VRChat.API.Client.ApiResponse<NotificationV2> GetNotificationV2WithHttpInfo(string notificationId)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->GetNotificationV2");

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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<NotificationV2>("/notifications/{notificationId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<NotificationV2>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(NotificationV2), ex.Message);
            }
        }

        /// <summary>
        /// Get NotificationV2 Get a specific notification. Appears to require admin credentials by default. Expect a 403 Forbidden error response for normal users.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of NotificationV2</returns>
        [Obsolete]
        public async System.Threading.Tasks.Task<NotificationV2> GetNotificationV2Async(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<NotificationV2> localVarResponse = await GetNotificationV2WithHttpInfoAsync(notificationId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetNotificationV2", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get NotificationV2 Get a specific notification. Appears to require admin credentials by default. Expect a 403 Forbidden error response for normal users.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (NotificationV2)</returns>
        [Obsolete]
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<NotificationV2>> GetNotificationV2WithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->GetNotificationV2");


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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<NotificationV2>("/notifications/{notificationId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<NotificationV2>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(NotificationV2), ex.Message);
            }
        }

        /// <summary>
        /// List NotificationV2s Retrieve all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of notifications to get. The route returns no more than one page, and takes no offset. (optional)</param>
        /// <returns>List&lt;NotificationV2&gt;</returns>
        public List<NotificationV2> GetNotificationV2s(int? limit = default)
        {
            VRChat.API.Client.ApiResponse<List<NotificationV2>> localVarResponse = GetNotificationV2sWithHttpInfo(limit);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetNotificationV2s", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List NotificationV2s Retrieve all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of notifications to get. The route returns no more than one page, and takes no offset. (optional)</param>
        /// <returns>ApiResponse of List&lt;NotificationV2&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<NotificationV2>> GetNotificationV2sWithHttpInfo(int? limit = default)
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

            if (limit != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));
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
                var localVarResponse = this.Client.Get<List<NotificationV2>>("/notifications", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<NotificationV2>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<NotificationV2>), ex.Message);
            }
        }

        /// <summary>
        /// List NotificationV2s Retrieve all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of notifications to get. The route returns no more than one page, and takes no offset. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;NotificationV2&gt;</returns>
        public async System.Threading.Tasks.Task<List<NotificationV2>> GetNotificationV2sAsync(int? limit = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<NotificationV2>> localVarResponse = await GetNotificationV2sWithHttpInfoAsync(limit, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetNotificationV2s", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List NotificationV2s Retrieve all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of notifications to get. The route returns no more than one page, and takes no offset. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;NotificationV2&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<NotificationV2>>> GetNotificationV2sWithHttpInfoAsync(int? limit = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (limit != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<NotificationV2>>("/notifications", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<NotificationV2>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<NotificationV2>), ex.Message);
            }
        }

        /// <summary>
        /// List Notifications Retrieve all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only send notifications of this type (can use &#x60;all&#x60; for all). This parameter no longer does anything, and is deprecated. (optional) (deprecated)</param>
        /// <param name="sent">Return notifications sent by the user. Must be false or omitted. (optional) (deprecated)</param>
        /// <param name="hidden">Whether to return hidden or non-hidden notifications. True only allowed on type &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="after">Only return notifications sent after this Date. Ignored if type is &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;Notification&gt;</returns>
        public List<Notification> GetNotifications(string? type = default, bool? sent = default, bool? hidden = default, string? after = default, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<Notification>> localVarResponse = GetNotificationsWithHttpInfo(type, sent, hidden, after, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetNotifications", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Notifications Retrieve all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only send notifications of this type (can use &#x60;all&#x60; for all). This parameter no longer does anything, and is deprecated. (optional) (deprecated)</param>
        /// <param name="sent">Return notifications sent by the user. Must be false or omitted. (optional) (deprecated)</param>
        /// <param name="hidden">Whether to return hidden or non-hidden notifications. True only allowed on type &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="after">Only return notifications sent after this Date. Ignored if type is &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;Notification&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<Notification>> GetNotificationsWithHttpInfo(string? type = default, bool? sent = default, bool? hidden = default, string? after = default, int? n = default, int? offset = default)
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

            if (type != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "type", type));
            }
            if (sent != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sent", sent));
            }
            if (hidden != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "hidden", hidden));
            }
            if (after != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "after", after));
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
                var localVarResponse = this.Client.Get<List<Notification>>("/auth/user/notifications", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Notification>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Notification>), ex.Message);
            }
        }

        /// <summary>
        /// List Notifications Retrieve all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only send notifications of this type (can use &#x60;all&#x60; for all). This parameter no longer does anything, and is deprecated. (optional) (deprecated)</param>
        /// <param name="sent">Return notifications sent by the user. Must be false or omitted. (optional) (deprecated)</param>
        /// <param name="hidden">Whether to return hidden or non-hidden notifications. True only allowed on type &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="after">Only return notifications sent after this Date. Ignored if type is &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Notification&gt;</returns>
        public async System.Threading.Tasks.Task<List<Notification>> GetNotificationsAsync(string? type = default, bool? sent = default, bool? hidden = default, string? after = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<Notification>> localVarResponse = await GetNotificationsWithHttpInfoAsync(type, sent, hidden, after, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetNotifications", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Notifications Retrieve all of the current user&#39;s notifications.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only send notifications of this type (can use &#x60;all&#x60; for all). This parameter no longer does anything, and is deprecated. (optional) (deprecated)</param>
        /// <param name="sent">Return notifications sent by the user. Must be false or omitted. (optional) (deprecated)</param>
        /// <param name="hidden">Whether to return hidden or non-hidden notifications. True only allowed on type &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="after">Only return notifications sent after this Date. Ignored if type is &#x60;friendRequest&#x60;. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Notification&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<Notification>>> GetNotificationsWithHttpInfoAsync(string? type = default, bool? sent = default, bool? hidden = default, string? after = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (type != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "type", type));
            }
            if (sent != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sent", sent));
            }
            if (hidden != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "hidden", hidden));
            }
            if (after != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "after", after));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<Notification>>("/auth/user/notifications", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Notification>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Notification>), ex.Message);
            }
        }

        /// <summary>
        /// Mark Notification As Read Mark a notification as seen.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Notification</returns>
        public Notification MarkNotificationAsRead(string notificationId)
        {
            VRChat.API.Client.ApiResponse<Notification> localVarResponse = MarkNotificationAsReadWithHttpInfo(notificationId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("MarkNotificationAsRead", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Mark Notification As Read Mark a notification as seen.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Notification</returns>
        public VRChat.API.Client.ApiResponse<Notification> MarkNotificationAsReadWithHttpInfo(string notificationId)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->MarkNotificationAsRead");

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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<Notification>("/auth/user/notifications/{notificationId}/see", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Notification>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Notification), ex.Message);
            }
        }

        /// <summary>
        /// Mark Notification As Read Mark a notification as seen.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Notification</returns>
        public async System.Threading.Tasks.Task<Notification> MarkNotificationAsReadAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Notification> localVarResponse = await MarkNotificationAsReadWithHttpInfoAsync(notificationId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("MarkNotificationAsRead", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Mark Notification As Read Mark a notification as seen.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Notification)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Notification>> MarkNotificationAsReadWithHttpInfoAsync(string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->MarkNotificationAsRead");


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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<Notification>("/auth/user/notifications/{notificationId}/see", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Notification>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Notification), ex.Message);
            }
        }

        /// <summary>
        /// Reply NotificationV2 Reply to a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="body"></param>
        /// <returns>NotificationV2</returns>
        public NotificationV2 ReplyNotificationV2(string notificationId, Object body)
        {
            VRChat.API.Client.ApiResponse<NotificationV2> localVarResponse = ReplyNotificationV2WithHttpInfo(notificationId, body);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ReplyNotificationV2", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Reply NotificationV2 Reply to a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="body"></param>
        /// <returns>ApiResponse of NotificationV2</returns>
        public VRChat.API.Client.ApiResponse<NotificationV2> ReplyNotificationV2WithHttpInfo(string notificationId, Object body)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->ReplyNotificationV2");

            // verify the required parameter 'body' is set
            if (body == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'body' when calling NotificationsApi->ReplyNotificationV2");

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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter
            localVarRequestOptions.Data = body;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<NotificationV2>("/notifications/{notificationId}/reply", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<NotificationV2>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(NotificationV2), ex.Message);
            }
        }

        /// <summary>
        /// Reply NotificationV2 Reply to a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="body"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of NotificationV2</returns>
        public async System.Threading.Tasks.Task<NotificationV2> ReplyNotificationV2Async(string notificationId, Object body, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<NotificationV2> localVarResponse = await ReplyNotificationV2WithHttpInfoAsync(notificationId, body, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ReplyNotificationV2", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Reply NotificationV2 Reply to a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="body"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (NotificationV2)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<NotificationV2>> ReplyNotificationV2WithHttpInfoAsync(string notificationId, Object body, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->ReplyNotificationV2");

            // verify the required parameter 'body' is set
            if (body == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'body' when calling NotificationsApi->ReplyNotificationV2");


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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter
            localVarRequestOptions.Data = body;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<NotificationV2>("/notifications/{notificationId}/reply", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<NotificationV2>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(NotificationV2), ex.Message);
            }
        }

        /// <summary>
        /// Respond NotificationV2 Respond to a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="respondNotificationV2Request"></param>
        /// <returns>NotificationV2</returns>
        public NotificationV2 RespondNotificationV2(string notificationId, RespondNotificationV2Request respondNotificationV2Request)
        {
            VRChat.API.Client.ApiResponse<NotificationV2> localVarResponse = RespondNotificationV2WithHttpInfo(notificationId, respondNotificationV2Request);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RespondNotificationV2", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Respond NotificationV2 Respond to a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="respondNotificationV2Request"></param>
        /// <returns>ApiResponse of NotificationV2</returns>
        public VRChat.API.Client.ApiResponse<NotificationV2> RespondNotificationV2WithHttpInfo(string notificationId, RespondNotificationV2Request respondNotificationV2Request)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->RespondNotificationV2");

            // verify the required parameter 'respondNotificationV2Request' is set
            if (respondNotificationV2Request == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'respondNotificationV2Request' when calling NotificationsApi->RespondNotificationV2");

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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter
            localVarRequestOptions.Data = respondNotificationV2Request;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<NotificationV2>("/notifications/{notificationId}/respond", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<NotificationV2>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(NotificationV2), ex.Message);
            }
        }

        /// <summary>
        /// Respond NotificationV2 Respond to a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="respondNotificationV2Request"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of NotificationV2</returns>
        public async System.Threading.Tasks.Task<NotificationV2> RespondNotificationV2Async(string notificationId, RespondNotificationV2Request respondNotificationV2Request, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<NotificationV2> localVarResponse = await RespondNotificationV2WithHttpInfoAsync(notificationId, respondNotificationV2Request, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RespondNotificationV2", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Respond NotificationV2 Respond to a specific notification
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="respondNotificationV2Request"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (NotificationV2)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<NotificationV2>> RespondNotificationV2WithHttpInfoAsync(string notificationId, RespondNotificationV2Request respondNotificationV2Request, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling NotificationsApi->RespondNotificationV2");

            // verify the required parameter 'respondNotificationV2Request' is set
            if (respondNotificationV2Request == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'respondNotificationV2Request' when calling NotificationsApi->RespondNotificationV2");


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

            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter
            localVarRequestOptions.Data = respondNotificationV2Request;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<NotificationV2>("/notifications/{notificationId}/respond", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<NotificationV2>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(NotificationV2), ex.Message);
            }
        }

    }
}
