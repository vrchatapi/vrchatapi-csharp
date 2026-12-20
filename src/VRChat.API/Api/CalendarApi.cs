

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
    public interface ICalendarApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Create a calendar event
        /// </summary>
        /// <remarks>
        /// Creates an event for a group on the calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createCalendarEventRequest"></param>
        /// <returns>CalendarEvent</returns>
        CalendarEvent CreateGroupCalendarEvent(string groupId, CreateCalendarEventRequest createCalendarEventRequest);

        /// <summary>
        /// Create a calendar event
        /// </summary>
        /// <remarks>
        /// Creates an event for a group on the calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createCalendarEventRequest"></param>
        /// <returns>ApiResponse of CalendarEvent</returns>
        ApiResponse<CalendarEvent> CreateGroupCalendarEventWithHttpInfo(string groupId, CreateCalendarEventRequest createCalendarEventRequest);
        /// <summary>
        /// Delete a calendar event
        /// </summary>
        /// <remarks>
        /// Delete a group calendar event
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>Success</returns>
        Success DeleteGroupCalendarEvent(string groupId, string calendarId);

        /// <summary>
        /// Delete a calendar event
        /// </summary>
        /// <remarks>
        /// Delete a group calendar event
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteGroupCalendarEventWithHttpInfo(string groupId, string calendarId);
        /// <summary>
        /// Discover calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of calendar events Initially, call without a &#x60;nextCursor&#x60; parameter For every successive call, use the &#x60;nextCursor&#x60; property returned in the previous call &amp; the &#x60;number&#x60; of entries desired for this call The &#x60;nextCursor&#x60; internally keeps track of the &#x60;offset&#x60; of the results, the initial request parameters, and accounts for discrepancies that might arise from time elapsed between calls
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scope">Scope for calendar event discovery. (optional)</param>
        /// <param name="categories">Filter for calendar event discovery. (optional)</param>
        /// <param name="tags">Filter for calendar event discovery. (optional)</param>
        /// <param name="featuredResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="nonFeaturedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="personalizedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumInterestCount">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumRemainingMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="upcomingOffsetMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="requireLinkedInstance"> (optional)</param>
        /// <param name="upcomingSort"> (optional)</param>
        /// <returns>CalendarEventDiscovery</returns>
        CalendarEventDiscovery DiscoverCalendarEvents(CalendarEventDiscoveryScope? scope = default, string? categories = default, string? tags = default, CalendarEventDiscoveryInclusion? featuredResults = default, CalendarEventDiscoveryInclusion? nonFeaturedResults = default, CalendarEventDiscoveryInclusion? personalizedResults = default, int? minimumInterestCount = default, int? minimumRemainingMinutes = default, int? upcomingOffsetMinutes = default, int? n = default, string? nextCursor = default, bool? requireLinkedInstance = default, CalendarEventDiscoverySort? upcomingSort = default);

        /// <summary>
        /// Discover calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of calendar events Initially, call without a &#x60;nextCursor&#x60; parameter For every successive call, use the &#x60;nextCursor&#x60; property returned in the previous call &amp; the &#x60;number&#x60; of entries desired for this call The &#x60;nextCursor&#x60; internally keeps track of the &#x60;offset&#x60; of the results, the initial request parameters, and accounts for discrepancies that might arise from time elapsed between calls
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scope">Scope for calendar event discovery. (optional)</param>
        /// <param name="categories">Filter for calendar event discovery. (optional)</param>
        /// <param name="tags">Filter for calendar event discovery. (optional)</param>
        /// <param name="featuredResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="nonFeaturedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="personalizedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumInterestCount">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumRemainingMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="upcomingOffsetMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="requireLinkedInstance"> (optional)</param>
        /// <param name="upcomingSort"> (optional)</param>
        /// <returns>ApiResponse of CalendarEventDiscovery</returns>
        ApiResponse<CalendarEventDiscovery> DiscoverCalendarEventsWithHttpInfo(CalendarEventDiscoveryScope? scope = default, string? categories = default, string? tags = default, CalendarEventDiscoveryInclusion? featuredResults = default, CalendarEventDiscoveryInclusion? nonFeaturedResults = default, CalendarEventDiscoveryInclusion? personalizedResults = default, int? minimumInterestCount = default, int? minimumRemainingMinutes = default, int? upcomingOffsetMinutes = default, int? n = default, string? nextCursor = default, bool? requireLinkedInstance = default, CalendarEventDiscoverySort? upcomingSort = default);
        /// <summary>
        /// Follow a calendar event
        /// </summary>
        /// <remarks>
        /// Follow or unfollow an event on a group&#39;s calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="followCalendarEventRequest"></param>
        /// <returns>CalendarEvent</returns>
        CalendarEvent FollowGroupCalendarEvent(string groupId, string calendarId, FollowCalendarEventRequest followCalendarEventRequest);

        /// <summary>
        /// Follow a calendar event
        /// </summary>
        /// <remarks>
        /// Follow or unfollow an event on a group&#39;s calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="followCalendarEventRequest"></param>
        /// <returns>ApiResponse of CalendarEvent</returns>
        ApiResponse<CalendarEvent> FollowGroupCalendarEventWithHttpInfo(string groupId, string calendarId, FollowCalendarEventRequest followCalendarEventRequest);
        /// <summary>
        /// List calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a user&#39;s calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>PaginatedCalendarEventList</returns>
        PaginatedCalendarEventList GetCalendarEvents(DateTime? date = default, int? n = default, int? offset = default);

        /// <summary>
        /// List calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a user&#39;s calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of PaginatedCalendarEventList</returns>
        ApiResponse<PaginatedCalendarEventList> GetCalendarEventsWithHttpInfo(DateTime? date = default, int? n = default, int? offset = default);
        /// <summary>
        /// List featured calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a featured calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>PaginatedCalendarEventList</returns>
        PaginatedCalendarEventList GetFeaturedCalendarEvents(DateTime? date = default, int? n = default, int? offset = default);

        /// <summary>
        /// List featured calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a featured calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of PaginatedCalendarEventList</returns>
        ApiResponse<PaginatedCalendarEventList> GetFeaturedCalendarEventsWithHttpInfo(DateTime? date = default, int? n = default, int? offset = default);
        /// <summary>
        /// List followed calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a followed calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>PaginatedCalendarEventList</returns>
        PaginatedCalendarEventList GetFollowedCalendarEvents(DateTime? date = default, int? n = default, int? offset = default);

        /// <summary>
        /// List followed calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a followed calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of PaginatedCalendarEventList</returns>
        ApiResponse<PaginatedCalendarEventList> GetFollowedCalendarEventsWithHttpInfo(DateTime? date = default, int? n = default, int? offset = default);
        /// <summary>
        /// Get a calendar event
        /// </summary>
        /// <remarks>
        /// Get a group calendar event
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>CalendarEvent</returns>
        CalendarEvent GetGroupCalendarEvent(string groupId, string calendarId);

        /// <summary>
        /// Get a calendar event
        /// </summary>
        /// <remarks>
        /// Get a group calendar event
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>ApiResponse of CalendarEvent</returns>
        ApiResponse<CalendarEvent> GetGroupCalendarEventWithHttpInfo(string groupId, string calendarId);
        /// <summary>
        /// Download calendar event as ICS
        /// </summary>
        /// <remarks>
        /// Returns the specified calendar in iCalendar (ICS) format.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>FileParameter</returns>
        FileParameter GetGroupCalendarEventICS(string groupId, string calendarId);

        /// <summary>
        /// Download calendar event as ICS
        /// </summary>
        /// <remarks>
        /// Returns the specified calendar in iCalendar (ICS) format.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>ApiResponse of FileParameter</returns>
        ApiResponse<FileParameter> GetGroupCalendarEventICSWithHttpInfo(string groupId, string calendarId);
        /// <summary>
        /// List a group&#39;s calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a group&#39;s calendar events
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="limit">The maximum number of entries to get. (optional)</param>
        /// <param name="after">Only return events starting after this date. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="sort"> (optional)</param>
        /// <returns>PaginatedCalendarEventList</returns>
        PaginatedCalendarEventList GetGroupCalendarEvents(string groupId, DateTime? date = default, int? n = default, int? offset = default, int? limit = default, DateTime? after = default, string? nextCursor = default, string? sort = default);

        /// <summary>
        /// List a group&#39;s calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a group&#39;s calendar events
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="limit">The maximum number of entries to get. (optional)</param>
        /// <param name="after">Only return events starting after this date. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="sort"> (optional)</param>
        /// <returns>ApiResponse of PaginatedCalendarEventList</returns>
        ApiResponse<PaginatedCalendarEventList> GetGroupCalendarEventsWithHttpInfo(string groupId, DateTime? date = default, int? n = default, int? offset = default, int? limit = default, DateTime? after = default, string? nextCursor = default, string? sort = default);
        /// <summary>
        /// Get next calendar event
        /// </summary>
        /// <remarks>
        /// Return the closest future calendar event scheduled for a group. A group with no future scheduled events answers 404.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>CalendarEvent</returns>
        CalendarEvent GetGroupNextCalendarEvent(string groupId);

        /// <summary>
        /// Get next calendar event
        /// </summary>
        /// <remarks>
        /// Return the closest future calendar event scheduled for a group. A group with no future scheduled events answers 404.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of CalendarEvent</returns>
        ApiResponse<CalendarEvent> GetGroupNextCalendarEventWithHttpInfo(string groupId);
        /// <summary>
        /// Search for calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of calendar events by search terms
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTerm">Search term for calendar events.</param>
        /// <param name="utcOffset">The offset from UTC in hours of the client or authenticated user. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <returns>PaginatedCalendarEventList</returns>
        PaginatedCalendarEventList SearchCalendarEvents(string searchTerm, int? utcOffset = default, int? n = default, int? offset = default, bool? isInternalVariant = default);

        /// <summary>
        /// Search for calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of calendar events by search terms
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTerm">Search term for calendar events.</param>
        /// <param name="utcOffset">The offset from UTC in hours of the client or authenticated user. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <returns>ApiResponse of PaginatedCalendarEventList</returns>
        ApiResponse<PaginatedCalendarEventList> SearchCalendarEventsWithHttpInfo(string searchTerm, int? utcOffset = default, int? n = default, int? offset = default, bool? isInternalVariant = default);
        /// <summary>
        /// Update a calendar event
        /// </summary>
        /// <remarks>
        /// Updates an event for a group on the calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="updateCalendarEventRequest"></param>
        /// <returns>CalendarEvent</returns>
        CalendarEvent UpdateGroupCalendarEvent(string groupId, string calendarId, UpdateCalendarEventRequest updateCalendarEventRequest);

        /// <summary>
        /// Update a calendar event
        /// </summary>
        /// <remarks>
        /// Updates an event for a group on the calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="updateCalendarEventRequest"></param>
        /// <returns>ApiResponse of CalendarEvent</returns>
        ApiResponse<CalendarEvent> UpdateGroupCalendarEventWithHttpInfo(string groupId, string calendarId, UpdateCalendarEventRequest updateCalendarEventRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ICalendarApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Create a calendar event
        /// </summary>
        /// <remarks>
        /// Creates an event for a group on the calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEvent</returns>
        System.Threading.Tasks.Task<CalendarEvent> CreateGroupCalendarEventAsync(string groupId, CreateCalendarEventRequest createCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a calendar event
        /// </summary>
        /// <remarks>
        /// Creates an event for a group on the calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEvent)</returns>
        System.Threading.Tasks.Task<ApiResponse<CalendarEvent>> CreateGroupCalendarEventWithHttpInfoAsync(string groupId, CreateCalendarEventRequest createCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a calendar event
        /// </summary>
        /// <remarks>
        /// Delete a group calendar event
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteGroupCalendarEventAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a calendar event
        /// </summary>
        /// <remarks>
        /// Delete a group calendar event
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteGroupCalendarEventWithHttpInfoAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Discover calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of calendar events Initially, call without a &#x60;nextCursor&#x60; parameter For every successive call, use the &#x60;nextCursor&#x60; property returned in the previous call &amp; the &#x60;number&#x60; of entries desired for this call The &#x60;nextCursor&#x60; internally keeps track of the &#x60;offset&#x60; of the results, the initial request parameters, and accounts for discrepancies that might arise from time elapsed between calls
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scope">Scope for calendar event discovery. (optional)</param>
        /// <param name="categories">Filter for calendar event discovery. (optional)</param>
        /// <param name="tags">Filter for calendar event discovery. (optional)</param>
        /// <param name="featuredResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="nonFeaturedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="personalizedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumInterestCount">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumRemainingMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="upcomingOffsetMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="requireLinkedInstance"> (optional)</param>
        /// <param name="upcomingSort"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEventDiscovery</returns>
        System.Threading.Tasks.Task<CalendarEventDiscovery> DiscoverCalendarEventsAsync(CalendarEventDiscoveryScope? scope = default, string? categories = default, string? tags = default, CalendarEventDiscoveryInclusion? featuredResults = default, CalendarEventDiscoveryInclusion? nonFeaturedResults = default, CalendarEventDiscoveryInclusion? personalizedResults = default, int? minimumInterestCount = default, int? minimumRemainingMinutes = default, int? upcomingOffsetMinutes = default, int? n = default, string? nextCursor = default, bool? requireLinkedInstance = default, CalendarEventDiscoverySort? upcomingSort = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Discover calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of calendar events Initially, call without a &#x60;nextCursor&#x60; parameter For every successive call, use the &#x60;nextCursor&#x60; property returned in the previous call &amp; the &#x60;number&#x60; of entries desired for this call The &#x60;nextCursor&#x60; internally keeps track of the &#x60;offset&#x60; of the results, the initial request parameters, and accounts for discrepancies that might arise from time elapsed between calls
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scope">Scope for calendar event discovery. (optional)</param>
        /// <param name="categories">Filter for calendar event discovery. (optional)</param>
        /// <param name="tags">Filter for calendar event discovery. (optional)</param>
        /// <param name="featuredResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="nonFeaturedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="personalizedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumInterestCount">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumRemainingMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="upcomingOffsetMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="requireLinkedInstance"> (optional)</param>
        /// <param name="upcomingSort"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEventDiscovery)</returns>
        System.Threading.Tasks.Task<ApiResponse<CalendarEventDiscovery>> DiscoverCalendarEventsWithHttpInfoAsync(CalendarEventDiscoveryScope? scope = default, string? categories = default, string? tags = default, CalendarEventDiscoveryInclusion? featuredResults = default, CalendarEventDiscoveryInclusion? nonFeaturedResults = default, CalendarEventDiscoveryInclusion? personalizedResults = default, int? minimumInterestCount = default, int? minimumRemainingMinutes = default, int? upcomingOffsetMinutes = default, int? n = default, string? nextCursor = default, bool? requireLinkedInstance = default, CalendarEventDiscoverySort? upcomingSort = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Follow a calendar event
        /// </summary>
        /// <remarks>
        /// Follow or unfollow an event on a group&#39;s calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="followCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEvent</returns>
        System.Threading.Tasks.Task<CalendarEvent> FollowGroupCalendarEventAsync(string groupId, string calendarId, FollowCalendarEventRequest followCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Follow a calendar event
        /// </summary>
        /// <remarks>
        /// Follow or unfollow an event on a group&#39;s calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="followCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEvent)</returns>
        System.Threading.Tasks.Task<ApiResponse<CalendarEvent>> FollowGroupCalendarEventWithHttpInfoAsync(string groupId, string calendarId, FollowCalendarEventRequest followCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a user&#39;s calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedCalendarEventList</returns>
        System.Threading.Tasks.Task<PaginatedCalendarEventList> GetCalendarEventsAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a user&#39;s calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedCalendarEventList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PaginatedCalendarEventList>> GetCalendarEventsWithHttpInfoAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List featured calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a featured calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedCalendarEventList</returns>
        System.Threading.Tasks.Task<PaginatedCalendarEventList> GetFeaturedCalendarEventsAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List featured calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a featured calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedCalendarEventList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PaginatedCalendarEventList>> GetFeaturedCalendarEventsWithHttpInfoAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List followed calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a followed calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedCalendarEventList</returns>
        System.Threading.Tasks.Task<PaginatedCalendarEventList> GetFollowedCalendarEventsAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List followed calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a followed calendar events for the month in ?date
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedCalendarEventList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PaginatedCalendarEventList>> GetFollowedCalendarEventsWithHttpInfoAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a calendar event
        /// </summary>
        /// <remarks>
        /// Get a group calendar event
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEvent</returns>
        System.Threading.Tasks.Task<CalendarEvent> GetGroupCalendarEventAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a calendar event
        /// </summary>
        /// <remarks>
        /// Get a group calendar event
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEvent)</returns>
        System.Threading.Tasks.Task<ApiResponse<CalendarEvent>> GetGroupCalendarEventWithHttpInfoAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download calendar event as ICS
        /// </summary>
        /// <remarks>
        /// Returns the specified calendar in iCalendar (ICS) format.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileParameter</returns>
        System.Threading.Tasks.Task<FileParameter> GetGroupCalendarEventICSAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Download calendar event as ICS
        /// </summary>
        /// <remarks>
        /// Returns the specified calendar in iCalendar (ICS) format.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileParameter)</returns>
        System.Threading.Tasks.Task<ApiResponse<FileParameter>> GetGroupCalendarEventICSWithHttpInfoAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List a group&#39;s calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a group&#39;s calendar events
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="limit">The maximum number of entries to get. (optional)</param>
        /// <param name="after">Only return events starting after this date. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="sort"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedCalendarEventList</returns>
        System.Threading.Tasks.Task<PaginatedCalendarEventList> GetGroupCalendarEventsAsync(string groupId, DateTime? date = default, int? n = default, int? offset = default, int? limit = default, DateTime? after = default, string? nextCursor = default, string? sort = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List a group&#39;s calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of a group&#39;s calendar events
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="limit">The maximum number of entries to get. (optional)</param>
        /// <param name="after">Only return events starting after this date. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="sort"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedCalendarEventList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PaginatedCalendarEventList>> GetGroupCalendarEventsWithHttpInfoAsync(string groupId, DateTime? date = default, int? n = default, int? offset = default, int? limit = default, DateTime? after = default, string? nextCursor = default, string? sort = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get next calendar event
        /// </summary>
        /// <remarks>
        /// Return the closest future calendar event scheduled for a group. A group with no future scheduled events answers 404.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEvent</returns>
        System.Threading.Tasks.Task<CalendarEvent> GetGroupNextCalendarEventAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get next calendar event
        /// </summary>
        /// <remarks>
        /// Return the closest future calendar event scheduled for a group. A group with no future scheduled events answers 404.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEvent)</returns>
        System.Threading.Tasks.Task<ApiResponse<CalendarEvent>> GetGroupNextCalendarEventWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search for calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of calendar events by search terms
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTerm">Search term for calendar events.</param>
        /// <param name="utcOffset">The offset from UTC in hours of the client or authenticated user. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedCalendarEventList</returns>
        System.Threading.Tasks.Task<PaginatedCalendarEventList> SearchCalendarEventsAsync(string searchTerm, int? utcOffset = default, int? n = default, int? offset = default, bool? isInternalVariant = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search for calendar events
        /// </summary>
        /// <remarks>
        /// Get a list of calendar events by search terms
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTerm">Search term for calendar events.</param>
        /// <param name="utcOffset">The offset from UTC in hours of the client or authenticated user. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedCalendarEventList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PaginatedCalendarEventList>> SearchCalendarEventsWithHttpInfoAsync(string searchTerm, int? utcOffset = default, int? n = default, int? offset = default, bool? isInternalVariant = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a calendar event
        /// </summary>
        /// <remarks>
        /// Updates an event for a group on the calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="updateCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEvent</returns>
        System.Threading.Tasks.Task<CalendarEvent> UpdateGroupCalendarEventAsync(string groupId, string calendarId, UpdateCalendarEventRequest updateCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a calendar event
        /// </summary>
        /// <remarks>
        /// Updates an event for a group on the calendar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="updateCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEvent)</returns>
        System.Threading.Tasks.Task<ApiResponse<CalendarEvent>> UpdateGroupCalendarEventWithHttpInfoAsync(string groupId, string calendarId, UpdateCalendarEventRequest updateCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ICalendarApi : ICalendarApiSync, ICalendarApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class CalendarApi : IDisposable, ICalendarApi
    {
        private VRChat.API.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public CalendarApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public CalendarApi(string basePath)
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
        /// Initializes a new instance of the <see cref="CalendarApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public CalendarApi(VRChat.API.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="CalendarApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public CalendarApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarApi"/> class.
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
        public CalendarApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="CalendarApi"/> class using Configuration object.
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
        public CalendarApi(HttpClient client, VRChat.API.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="CalendarApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public CalendarApi(VRChat.API.Client.ISynchronousClient client, VRChat.API.Client.IAsynchronousClient asyncClient, VRChat.API.Client.IReadableConfiguration configuration)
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
        /// Create a calendar event Creates an event for a group on the calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createCalendarEventRequest"></param>
        /// <returns>CalendarEvent</returns>
        public CalendarEvent CreateGroupCalendarEvent(string groupId, CreateCalendarEventRequest createCalendarEventRequest)
        {
            VRChat.API.Client.ApiResponse<CalendarEvent> localVarResponse = CreateGroupCalendarEventWithHttpInfo(groupId, createCalendarEventRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a calendar event Creates an event for a group on the calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createCalendarEventRequest"></param>
        /// <returns>ApiResponse of CalendarEvent</returns>
        public VRChat.API.Client.ApiResponse<CalendarEvent> CreateGroupCalendarEventWithHttpInfo(string groupId, CreateCalendarEventRequest createCalendarEventRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->CreateGroupCalendarEvent");

            // verify the required parameter 'createCalendarEventRequest' is set
            if (createCalendarEventRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createCalendarEventRequest' when calling CalendarApi->CreateGroupCalendarEvent");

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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.Data = createCalendarEventRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<CalendarEvent>("/calendar/{groupId}/event", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEvent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEvent), ex.Message);
            }
        }

        /// <summary>
        /// Create a calendar event Creates an event for a group on the calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEvent</returns>
        public async System.Threading.Tasks.Task<CalendarEvent> CreateGroupCalendarEventAsync(string groupId, CreateCalendarEventRequest createCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CalendarEvent> localVarResponse = await CreateGroupCalendarEventWithHttpInfoAsync(groupId, createCalendarEventRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a calendar event Creates an event for a group on the calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEvent)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CalendarEvent>> CreateGroupCalendarEventWithHttpInfoAsync(string groupId, CreateCalendarEventRequest createCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->CreateGroupCalendarEvent");

            // verify the required parameter 'createCalendarEventRequest' is set
            if (createCalendarEventRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createCalendarEventRequest' when calling CalendarApi->CreateGroupCalendarEvent");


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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.Data = createCalendarEventRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<CalendarEvent>("/calendar/{groupId}/event", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEvent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEvent), ex.Message);
            }
        }

        /// <summary>
        /// Delete a calendar event Delete a group calendar event
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>Success</returns>
        public Success DeleteGroupCalendarEvent(string groupId, string calendarId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteGroupCalendarEventWithHttpInfo(groupId, calendarId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a calendar event Delete a group calendar event
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteGroupCalendarEventWithHttpInfo(string groupId, string calendarId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->DeleteGroupCalendarEvent");

            // verify the required parameter 'calendarId' is set
            if (calendarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'calendarId' when calling CalendarApi->DeleteGroupCalendarEvent");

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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("calendarId", VRChat.API.Client.ClientUtils.ParameterToString(calendarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<Success>("/calendar/{groupId}/{calendarId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete a calendar event Delete a group calendar event
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteGroupCalendarEventAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteGroupCalendarEventWithHttpInfoAsync(groupId, calendarId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a calendar event Delete a group calendar event
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteGroupCalendarEventWithHttpInfoAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->DeleteGroupCalendarEvent");

            // verify the required parameter 'calendarId' is set
            if (calendarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'calendarId' when calling CalendarApi->DeleteGroupCalendarEvent");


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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("calendarId", VRChat.API.Client.ClientUtils.ParameterToString(calendarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/calendar/{groupId}/{calendarId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Discover calendar events Get a list of calendar events Initially, call without a &#x60;nextCursor&#x60; parameter For every successive call, use the &#x60;nextCursor&#x60; property returned in the previous call &amp; the &#x60;number&#x60; of entries desired for this call The &#x60;nextCursor&#x60; internally keeps track of the &#x60;offset&#x60; of the results, the initial request parameters, and accounts for discrepancies that might arise from time elapsed between calls
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scope">Scope for calendar event discovery. (optional)</param>
        /// <param name="categories">Filter for calendar event discovery. (optional)</param>
        /// <param name="tags">Filter for calendar event discovery. (optional)</param>
        /// <param name="featuredResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="nonFeaturedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="personalizedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumInterestCount">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumRemainingMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="upcomingOffsetMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="requireLinkedInstance"> (optional)</param>
        /// <param name="upcomingSort"> (optional)</param>
        /// <returns>CalendarEventDiscovery</returns>
        public CalendarEventDiscovery DiscoverCalendarEvents(CalendarEventDiscoveryScope? scope = default, string? categories = default, string? tags = default, CalendarEventDiscoveryInclusion? featuredResults = default, CalendarEventDiscoveryInclusion? nonFeaturedResults = default, CalendarEventDiscoveryInclusion? personalizedResults = default, int? minimumInterestCount = default, int? minimumRemainingMinutes = default, int? upcomingOffsetMinutes = default, int? n = default, string? nextCursor = default, bool? requireLinkedInstance = default, CalendarEventDiscoverySort? upcomingSort = default)
        {
            VRChat.API.Client.ApiResponse<CalendarEventDiscovery> localVarResponse = DiscoverCalendarEventsWithHttpInfo(scope, categories, tags, featuredResults, nonFeaturedResults, personalizedResults, minimumInterestCount, minimumRemainingMinutes, upcomingOffsetMinutes, n, nextCursor, requireLinkedInstance, upcomingSort);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DiscoverCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Discover calendar events Get a list of calendar events Initially, call without a &#x60;nextCursor&#x60; parameter For every successive call, use the &#x60;nextCursor&#x60; property returned in the previous call &amp; the &#x60;number&#x60; of entries desired for this call The &#x60;nextCursor&#x60; internally keeps track of the &#x60;offset&#x60; of the results, the initial request parameters, and accounts for discrepancies that might arise from time elapsed between calls
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scope">Scope for calendar event discovery. (optional)</param>
        /// <param name="categories">Filter for calendar event discovery. (optional)</param>
        /// <param name="tags">Filter for calendar event discovery. (optional)</param>
        /// <param name="featuredResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="nonFeaturedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="personalizedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumInterestCount">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumRemainingMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="upcomingOffsetMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="requireLinkedInstance"> (optional)</param>
        /// <param name="upcomingSort"> (optional)</param>
        /// <returns>ApiResponse of CalendarEventDiscovery</returns>
        public VRChat.API.Client.ApiResponse<CalendarEventDiscovery> DiscoverCalendarEventsWithHttpInfo(CalendarEventDiscoveryScope? scope = default, string? categories = default, string? tags = default, CalendarEventDiscoveryInclusion? featuredResults = default, CalendarEventDiscoveryInclusion? nonFeaturedResults = default, CalendarEventDiscoveryInclusion? personalizedResults = default, int? minimumInterestCount = default, int? minimumRemainingMinutes = default, int? upcomingOffsetMinutes = default, int? n = default, string? nextCursor = default, bool? requireLinkedInstance = default, CalendarEventDiscoverySort? upcomingSort = default)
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

            if (scope != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "scope", scope));
            }
            if (categories != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "categories", categories));
            }
            if (tags != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "tags", tags));
            }
            if (featuredResults != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "featuredResults", featuredResults));
            }
            if (nonFeaturedResults != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "nonFeaturedResults", nonFeaturedResults));
            }
            if (personalizedResults != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "personalizedResults", personalizedResults));
            }
            if (minimumInterestCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minimumInterestCount", minimumInterestCount));
            }
            if (minimumRemainingMinutes != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minimumRemainingMinutes", minimumRemainingMinutes));
            }
            if (upcomingOffsetMinutes != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "upcomingOffsetMinutes", upcomingOffsetMinutes));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (nextCursor != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "nextCursor", nextCursor));
            }
            if (requireLinkedInstance != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "requireLinkedInstance", requireLinkedInstance));
            }
            if (upcomingSort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "upcomingSort", upcomingSort));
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
                var localVarResponse = this.Client.Get<CalendarEventDiscovery>("/calendar/discover", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEventDiscovery>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEventDiscovery), ex.Message);
            }
        }

        /// <summary>
        /// Discover calendar events Get a list of calendar events Initially, call without a &#x60;nextCursor&#x60; parameter For every successive call, use the &#x60;nextCursor&#x60; property returned in the previous call &amp; the &#x60;number&#x60; of entries desired for this call The &#x60;nextCursor&#x60; internally keeps track of the &#x60;offset&#x60; of the results, the initial request parameters, and accounts for discrepancies that might arise from time elapsed between calls
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scope">Scope for calendar event discovery. (optional)</param>
        /// <param name="categories">Filter for calendar event discovery. (optional)</param>
        /// <param name="tags">Filter for calendar event discovery. (optional)</param>
        /// <param name="featuredResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="nonFeaturedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="personalizedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumInterestCount">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumRemainingMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="upcomingOffsetMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="requireLinkedInstance"> (optional)</param>
        /// <param name="upcomingSort"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEventDiscovery</returns>
        public async System.Threading.Tasks.Task<CalendarEventDiscovery> DiscoverCalendarEventsAsync(CalendarEventDiscoveryScope? scope = default, string? categories = default, string? tags = default, CalendarEventDiscoveryInclusion? featuredResults = default, CalendarEventDiscoveryInclusion? nonFeaturedResults = default, CalendarEventDiscoveryInclusion? personalizedResults = default, int? minimumInterestCount = default, int? minimumRemainingMinutes = default, int? upcomingOffsetMinutes = default, int? n = default, string? nextCursor = default, bool? requireLinkedInstance = default, CalendarEventDiscoverySort? upcomingSort = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CalendarEventDiscovery> localVarResponse = await DiscoverCalendarEventsWithHttpInfoAsync(scope, categories, tags, featuredResults, nonFeaturedResults, personalizedResults, minimumInterestCount, minimumRemainingMinutes, upcomingOffsetMinutes, n, nextCursor, requireLinkedInstance, upcomingSort, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DiscoverCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Discover calendar events Get a list of calendar events Initially, call without a &#x60;nextCursor&#x60; parameter For every successive call, use the &#x60;nextCursor&#x60; property returned in the previous call &amp; the &#x60;number&#x60; of entries desired for this call The &#x60;nextCursor&#x60; internally keeps track of the &#x60;offset&#x60; of the results, the initial request parameters, and accounts for discrepancies that might arise from time elapsed between calls
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scope">Scope for calendar event discovery. (optional)</param>
        /// <param name="categories">Filter for calendar event discovery. (optional)</param>
        /// <param name="tags">Filter for calendar event discovery. (optional)</param>
        /// <param name="featuredResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="nonFeaturedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="personalizedResults">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumInterestCount">Filter for calendar event discovery. (optional)</param>
        /// <param name="minimumRemainingMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="upcomingOffsetMinutes">Filter for calendar event discovery. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="requireLinkedInstance"> (optional)</param>
        /// <param name="upcomingSort"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEventDiscovery)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CalendarEventDiscovery>> DiscoverCalendarEventsWithHttpInfoAsync(CalendarEventDiscoveryScope? scope = default, string? categories = default, string? tags = default, CalendarEventDiscoveryInclusion? featuredResults = default, CalendarEventDiscoveryInclusion? nonFeaturedResults = default, CalendarEventDiscoveryInclusion? personalizedResults = default, int? minimumInterestCount = default, int? minimumRemainingMinutes = default, int? upcomingOffsetMinutes = default, int? n = default, string? nextCursor = default, bool? requireLinkedInstance = default, CalendarEventDiscoverySort? upcomingSort = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (scope != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "scope", scope));
            }
            if (categories != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "categories", categories));
            }
            if (tags != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "tags", tags));
            }
            if (featuredResults != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "featuredResults", featuredResults));
            }
            if (nonFeaturedResults != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "nonFeaturedResults", nonFeaturedResults));
            }
            if (personalizedResults != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "personalizedResults", personalizedResults));
            }
            if (minimumInterestCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minimumInterestCount", minimumInterestCount));
            }
            if (minimumRemainingMinutes != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "minimumRemainingMinutes", minimumRemainingMinutes));
            }
            if (upcomingOffsetMinutes != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "upcomingOffsetMinutes", upcomingOffsetMinutes));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (nextCursor != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "nextCursor", nextCursor));
            }
            if (requireLinkedInstance != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "requireLinkedInstance", requireLinkedInstance));
            }
            if (upcomingSort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "upcomingSort", upcomingSort));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<CalendarEventDiscovery>("/calendar/discover", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEventDiscovery>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEventDiscovery), ex.Message);
            }
        }

        /// <summary>
        /// Follow a calendar event Follow or unfollow an event on a group&#39;s calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="followCalendarEventRequest"></param>
        /// <returns>CalendarEvent</returns>
        public CalendarEvent FollowGroupCalendarEvent(string groupId, string calendarId, FollowCalendarEventRequest followCalendarEventRequest)
        {
            VRChat.API.Client.ApiResponse<CalendarEvent> localVarResponse = FollowGroupCalendarEventWithHttpInfo(groupId, calendarId, followCalendarEventRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("FollowGroupCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Follow a calendar event Follow or unfollow an event on a group&#39;s calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="followCalendarEventRequest"></param>
        /// <returns>ApiResponse of CalendarEvent</returns>
        public VRChat.API.Client.ApiResponse<CalendarEvent> FollowGroupCalendarEventWithHttpInfo(string groupId, string calendarId, FollowCalendarEventRequest followCalendarEventRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->FollowGroupCalendarEvent");

            // verify the required parameter 'calendarId' is set
            if (calendarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'calendarId' when calling CalendarApi->FollowGroupCalendarEvent");

            // verify the required parameter 'followCalendarEventRequest' is set
            if (followCalendarEventRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'followCalendarEventRequest' when calling CalendarApi->FollowGroupCalendarEvent");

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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("calendarId", VRChat.API.Client.ClientUtils.ParameterToString(calendarId)); // path parameter
            localVarRequestOptions.Data = followCalendarEventRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<CalendarEvent>("/calendar/{groupId}/{calendarId}/follow", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEvent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEvent), ex.Message);
            }
        }

        /// <summary>
        /// Follow a calendar event Follow or unfollow an event on a group&#39;s calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="followCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEvent</returns>
        public async System.Threading.Tasks.Task<CalendarEvent> FollowGroupCalendarEventAsync(string groupId, string calendarId, FollowCalendarEventRequest followCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CalendarEvent> localVarResponse = await FollowGroupCalendarEventWithHttpInfoAsync(groupId, calendarId, followCalendarEventRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("FollowGroupCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Follow a calendar event Follow or unfollow an event on a group&#39;s calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="followCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEvent)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CalendarEvent>> FollowGroupCalendarEventWithHttpInfoAsync(string groupId, string calendarId, FollowCalendarEventRequest followCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->FollowGroupCalendarEvent");

            // verify the required parameter 'calendarId' is set
            if (calendarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'calendarId' when calling CalendarApi->FollowGroupCalendarEvent");

            // verify the required parameter 'followCalendarEventRequest' is set
            if (followCalendarEventRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'followCalendarEventRequest' when calling CalendarApi->FollowGroupCalendarEvent");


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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("calendarId", VRChat.API.Client.ClientUtils.ParameterToString(calendarId)); // path parameter
            localVarRequestOptions.Data = followCalendarEventRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<CalendarEvent>("/calendar/{groupId}/{calendarId}/follow", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEvent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEvent), ex.Message);
            }
        }

        /// <summary>
        /// List calendar events Get a list of a user&#39;s calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>PaginatedCalendarEventList</returns>
        public PaginatedCalendarEventList GetCalendarEvents(DateTime? date = default, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> localVarResponse = GetCalendarEventsWithHttpInfo(date, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List calendar events Get a list of a user&#39;s calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of PaginatedCalendarEventList</returns>
        public VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> GetCalendarEventsWithHttpInfo(DateTime? date = default, int? n = default, int? offset = default)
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

            if (date != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "date", date));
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
                var localVarResponse = this.Client.Get<PaginatedCalendarEventList>("/calendar", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedCalendarEventList), ex.Message);
            }
        }

        /// <summary>
        /// List calendar events Get a list of a user&#39;s calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedCalendarEventList</returns>
        public async System.Threading.Tasks.Task<PaginatedCalendarEventList> GetCalendarEventsAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> localVarResponse = await GetCalendarEventsWithHttpInfoAsync(date, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List calendar events Get a list of a user&#39;s calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedCalendarEventList)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>> GetCalendarEventsWithHttpInfoAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (date != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "date", date));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<PaginatedCalendarEventList>("/calendar", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedCalendarEventList), ex.Message);
            }
        }

        /// <summary>
        /// List featured calendar events Get a list of a featured calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>PaginatedCalendarEventList</returns>
        public PaginatedCalendarEventList GetFeaturedCalendarEvents(DateTime? date = default, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> localVarResponse = GetFeaturedCalendarEventsWithHttpInfo(date, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFeaturedCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List featured calendar events Get a list of a featured calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of PaginatedCalendarEventList</returns>
        public VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> GetFeaturedCalendarEventsWithHttpInfo(DateTime? date = default, int? n = default, int? offset = default)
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

            if (date != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "date", date));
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
                var localVarResponse = this.Client.Get<PaginatedCalendarEventList>("/calendar/featured", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedCalendarEventList), ex.Message);
            }
        }

        /// <summary>
        /// List featured calendar events Get a list of a featured calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedCalendarEventList</returns>
        public async System.Threading.Tasks.Task<PaginatedCalendarEventList> GetFeaturedCalendarEventsAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> localVarResponse = await GetFeaturedCalendarEventsWithHttpInfoAsync(date, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFeaturedCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List featured calendar events Get a list of a featured calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedCalendarEventList)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>> GetFeaturedCalendarEventsWithHttpInfoAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (date != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "date", date));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<PaginatedCalendarEventList>("/calendar/featured", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedCalendarEventList), ex.Message);
            }
        }

        /// <summary>
        /// List followed calendar events Get a list of a followed calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>PaginatedCalendarEventList</returns>
        public PaginatedCalendarEventList GetFollowedCalendarEvents(DateTime? date = default, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> localVarResponse = GetFollowedCalendarEventsWithHttpInfo(date, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFollowedCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List followed calendar events Get a list of a followed calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of PaginatedCalendarEventList</returns>
        public VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> GetFollowedCalendarEventsWithHttpInfo(DateTime? date = default, int? n = default, int? offset = default)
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

            if (date != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "date", date));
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
                var localVarResponse = this.Client.Get<PaginatedCalendarEventList>("/calendar/following", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedCalendarEventList), ex.Message);
            }
        }

        /// <summary>
        /// List followed calendar events Get a list of a followed calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedCalendarEventList</returns>
        public async System.Threading.Tasks.Task<PaginatedCalendarEventList> GetFollowedCalendarEventsAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> localVarResponse = await GetFollowedCalendarEventsWithHttpInfoAsync(date, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFollowedCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List followed calendar events Get a list of a followed calendar events for the month in ?date
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedCalendarEventList)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>> GetFollowedCalendarEventsWithHttpInfoAsync(DateTime? date = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (date != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "date", date));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<PaginatedCalendarEventList>("/calendar/following", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedCalendarEventList), ex.Message);
            }
        }

        /// <summary>
        /// Get a calendar event Get a group calendar event
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>CalendarEvent</returns>
        public CalendarEvent GetGroupCalendarEvent(string groupId, string calendarId)
        {
            VRChat.API.Client.ApiResponse<CalendarEvent> localVarResponse = GetGroupCalendarEventWithHttpInfo(groupId, calendarId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a calendar event Get a group calendar event
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>ApiResponse of CalendarEvent</returns>
        public VRChat.API.Client.ApiResponse<CalendarEvent> GetGroupCalendarEventWithHttpInfo(string groupId, string calendarId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->GetGroupCalendarEvent");

            // verify the required parameter 'calendarId' is set
            if (calendarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'calendarId' when calling CalendarApi->GetGroupCalendarEvent");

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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("calendarId", VRChat.API.Client.ClientUtils.ParameterToString(calendarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<CalendarEvent>("/calendar/{groupId}/{calendarId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEvent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEvent), ex.Message);
            }
        }

        /// <summary>
        /// Get a calendar event Get a group calendar event
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEvent</returns>
        public async System.Threading.Tasks.Task<CalendarEvent> GetGroupCalendarEventAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CalendarEvent> localVarResponse = await GetGroupCalendarEventWithHttpInfoAsync(groupId, calendarId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a calendar event Get a group calendar event
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEvent)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CalendarEvent>> GetGroupCalendarEventWithHttpInfoAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->GetGroupCalendarEvent");

            // verify the required parameter 'calendarId' is set
            if (calendarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'calendarId' when calling CalendarApi->GetGroupCalendarEvent");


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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("calendarId", VRChat.API.Client.ClientUtils.ParameterToString(calendarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<CalendarEvent>("/calendar/{groupId}/{calendarId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEvent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEvent), ex.Message);
            }
        }

        /// <summary>
        /// Download calendar event as ICS Returns the specified calendar in iCalendar (ICS) format.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>FileParameter</returns>
        public FileParameter GetGroupCalendarEventICS(string groupId, string calendarId)
        {
            VRChat.API.Client.ApiResponse<FileParameter> localVarResponse = GetGroupCalendarEventICSWithHttpInfo(groupId, calendarId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupCalendarEventICS", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Download calendar event as ICS Returns the specified calendar in iCalendar (ICS) format.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <returns>ApiResponse of FileParameter</returns>
        public VRChat.API.Client.ApiResponse<FileParameter> GetGroupCalendarEventICSWithHttpInfo(string groupId, string calendarId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->GetGroupCalendarEventICS");

            // verify the required parameter 'calendarId' is set
            if (calendarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'calendarId' when calling CalendarApi->GetGroupCalendarEventICS");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "text/calendar",
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("calendarId", VRChat.API.Client.ClientUtils.ParameterToString(calendarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<FileParameter>("/calendar/{groupId}/{calendarId}.ics", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileParameter>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileParameter), ex.Message);
            }
        }

        /// <summary>
        /// Download calendar event as ICS Returns the specified calendar in iCalendar (ICS) format.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileParameter</returns>
        public async System.Threading.Tasks.Task<FileParameter> GetGroupCalendarEventICSAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<FileParameter> localVarResponse = await GetGroupCalendarEventICSWithHttpInfoAsync(groupId, calendarId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupCalendarEventICS", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Download calendar event as ICS Returns the specified calendar in iCalendar (ICS) format.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileParameter)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<FileParameter>> GetGroupCalendarEventICSWithHttpInfoAsync(string groupId, string calendarId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->GetGroupCalendarEventICS");

            // verify the required parameter 'calendarId' is set
            if (calendarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'calendarId' when calling CalendarApi->GetGroupCalendarEventICS");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "text/calendar",
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("calendarId", VRChat.API.Client.ClientUtils.ParameterToString(calendarId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<FileParameter>("/calendar/{groupId}/{calendarId}.ics", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileParameter>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileParameter), ex.Message);
            }
        }

        /// <summary>
        /// List a group&#39;s calendar events Get a list of a group&#39;s calendar events
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="limit">The maximum number of entries to get. (optional)</param>
        /// <param name="after">Only return events starting after this date. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="sort"> (optional)</param>
        /// <returns>PaginatedCalendarEventList</returns>
        public PaginatedCalendarEventList GetGroupCalendarEvents(string groupId, DateTime? date = default, int? n = default, int? offset = default, int? limit = default, DateTime? after = default, string? nextCursor = default, string? sort = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> localVarResponse = GetGroupCalendarEventsWithHttpInfo(groupId, date, n, offset, limit, after, nextCursor, sort);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List a group&#39;s calendar events Get a list of a group&#39;s calendar events
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="limit">The maximum number of entries to get. (optional)</param>
        /// <param name="after">Only return events starting after this date. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="sort"> (optional)</param>
        /// <returns>ApiResponse of PaginatedCalendarEventList</returns>
        public VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> GetGroupCalendarEventsWithHttpInfo(string groupId, DateTime? date = default, int? n = default, int? offset = default, int? limit = default, DateTime? after = default, string? nextCursor = default, string? sort = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->GetGroupCalendarEvents");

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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            if (date != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "date", date));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (limit != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));
            }
            if (after != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "after", after));
            }
            if (nextCursor != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "nextCursor", nextCursor));
            }
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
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
                var localVarResponse = this.Client.Get<PaginatedCalendarEventList>("/calendar/{groupId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedCalendarEventList), ex.Message);
            }
        }

        /// <summary>
        /// List a group&#39;s calendar events Get a list of a group&#39;s calendar events
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="limit">The maximum number of entries to get. (optional)</param>
        /// <param name="after">Only return events starting after this date. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="sort"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedCalendarEventList</returns>
        public async System.Threading.Tasks.Task<PaginatedCalendarEventList> GetGroupCalendarEventsAsync(string groupId, DateTime? date = default, int? n = default, int? offset = default, int? limit = default, DateTime? after = default, string? nextCursor = default, string? sort = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> localVarResponse = await GetGroupCalendarEventsWithHttpInfoAsync(groupId, date, n, offset, limit, after, nextCursor, sort, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List a group&#39;s calendar events Get a list of a group&#39;s calendar events
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="date">The month to search in. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="limit">The maximum number of entries to get. (optional)</param>
        /// <param name="after">Only return events starting after this date. (optional)</param>
        /// <param name="nextCursor">The &#x60;nextCursor&#x60; from the previous page. (optional)</param>
        /// <param name="sort"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedCalendarEventList)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>> GetGroupCalendarEventsWithHttpInfoAsync(string groupId, DateTime? date = default, int? n = default, int? offset = default, int? limit = default, DateTime? after = default, string? nextCursor = default, string? sort = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->GetGroupCalendarEvents");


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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            if (date != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "date", date));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (limit != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));
            }
            if (after != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "after", after));
            }
            if (nextCursor != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "nextCursor", nextCursor));
            }
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<PaginatedCalendarEventList>("/calendar/{groupId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedCalendarEventList), ex.Message);
            }
        }

        /// <summary>
        /// Get next calendar event Return the closest future calendar event scheduled for a group. A group with no future scheduled events answers 404.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>CalendarEvent</returns>
        public CalendarEvent GetGroupNextCalendarEvent(string groupId)
        {
            VRChat.API.Client.ApiResponse<CalendarEvent> localVarResponse = GetGroupNextCalendarEventWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupNextCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get next calendar event Return the closest future calendar event scheduled for a group. A group with no future scheduled events answers 404.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of CalendarEvent</returns>
        public VRChat.API.Client.ApiResponse<CalendarEvent> GetGroupNextCalendarEventWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->GetGroupNextCalendarEvent");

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
                var localVarResponse = this.Client.Get<CalendarEvent>("/calendar/{groupId}/next", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEvent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEvent), ex.Message);
            }
        }

        /// <summary>
        /// Get next calendar event Return the closest future calendar event scheduled for a group. A group with no future scheduled events answers 404.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEvent</returns>
        public async System.Threading.Tasks.Task<CalendarEvent> GetGroupNextCalendarEventAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CalendarEvent> localVarResponse = await GetGroupNextCalendarEventWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupNextCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get next calendar event Return the closest future calendar event scheduled for a group. A group with no future scheduled events answers 404.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEvent)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CalendarEvent>> GetGroupNextCalendarEventWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->GetGroupNextCalendarEvent");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<CalendarEvent>("/calendar/{groupId}/next", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEvent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEvent), ex.Message);
            }
        }

        /// <summary>
        /// Search for calendar events Get a list of calendar events by search terms
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTerm">Search term for calendar events.</param>
        /// <param name="utcOffset">The offset from UTC in hours of the client or authenticated user. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <returns>PaginatedCalendarEventList</returns>
        public PaginatedCalendarEventList SearchCalendarEvents(string searchTerm, int? utcOffset = default, int? n = default, int? offset = default, bool? isInternalVariant = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> localVarResponse = SearchCalendarEventsWithHttpInfo(searchTerm, utcOffset, n, offset, isInternalVariant);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search for calendar events Get a list of calendar events by search terms
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTerm">Search term for calendar events.</param>
        /// <param name="utcOffset">The offset from UTC in hours of the client or authenticated user. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <returns>ApiResponse of PaginatedCalendarEventList</returns>
        public VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> SearchCalendarEventsWithHttpInfo(string searchTerm, int? utcOffset = default, int? n = default, int? offset = default, bool? isInternalVariant = default)
        {
            // verify the required parameter 'searchTerm' is set
            if (searchTerm == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'searchTerm' when calling CalendarApi->SearchCalendarEvents");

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

            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "searchTerm", searchTerm));
            if (utcOffset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "utcOffset", utcOffset));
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
                var localVarResponse = this.Client.Get<PaginatedCalendarEventList>("/calendar/search", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedCalendarEventList), ex.Message);
            }
        }

        /// <summary>
        /// Search for calendar events Get a list of calendar events by search terms
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTerm">Search term for calendar events.</param>
        /// <param name="utcOffset">The offset from UTC in hours of the client or authenticated user. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedCalendarEventList</returns>
        public async System.Threading.Tasks.Task<PaginatedCalendarEventList> SearchCalendarEventsAsync(string searchTerm, int? utcOffset = default, int? n = default, int? offset = default, bool? isInternalVariant = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedCalendarEventList> localVarResponse = await SearchCalendarEventsWithHttpInfoAsync(searchTerm, utcOffset, n, offset, isInternalVariant, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchCalendarEvents", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search for calendar events Get a list of calendar events by search terms
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTerm">Search term for calendar events.</param>
        /// <param name="utcOffset">The offset from UTC in hours of the client or authenticated user. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="isInternalVariant">Not quite sure what this actually does (exists on the website but doesn&#39;t seem to be used) (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedCalendarEventList)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>> SearchCalendarEventsWithHttpInfoAsync(string searchTerm, int? utcOffset = default, int? n = default, int? offset = default, bool? isInternalVariant = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchTerm' is set
            if (searchTerm == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'searchTerm' when calling CalendarApi->SearchCalendarEvents");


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

            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "searchTerm", searchTerm));
            if (utcOffset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "utcOffset", utcOffset));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<PaginatedCalendarEventList>("/calendar/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedCalendarEventList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedCalendarEventList), ex.Message);
            }
        }

        /// <summary>
        /// Update a calendar event Updates an event for a group on the calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="updateCalendarEventRequest"></param>
        /// <returns>CalendarEvent</returns>
        public CalendarEvent UpdateGroupCalendarEvent(string groupId, string calendarId, UpdateCalendarEventRequest updateCalendarEventRequest)
        {
            VRChat.API.Client.ApiResponse<CalendarEvent> localVarResponse = UpdateGroupCalendarEventWithHttpInfo(groupId, calendarId, updateCalendarEventRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a calendar event Updates an event for a group on the calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="updateCalendarEventRequest"></param>
        /// <returns>ApiResponse of CalendarEvent</returns>
        public VRChat.API.Client.ApiResponse<CalendarEvent> UpdateGroupCalendarEventWithHttpInfo(string groupId, string calendarId, UpdateCalendarEventRequest updateCalendarEventRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->UpdateGroupCalendarEvent");

            // verify the required parameter 'calendarId' is set
            if (calendarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'calendarId' when calling CalendarApi->UpdateGroupCalendarEvent");

            // verify the required parameter 'updateCalendarEventRequest' is set
            if (updateCalendarEventRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'updateCalendarEventRequest' when calling CalendarApi->UpdateGroupCalendarEvent");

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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("calendarId", VRChat.API.Client.ClientUtils.ParameterToString(calendarId)); // path parameter
            localVarRequestOptions.Data = updateCalendarEventRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<CalendarEvent>("/calendar/{groupId}/{calendarId}/event", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEvent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEvent), ex.Message);
            }
        }

        /// <summary>
        /// Update a calendar event Updates an event for a group on the calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="updateCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalendarEvent</returns>
        public async System.Threading.Tasks.Task<CalendarEvent> UpdateGroupCalendarEventAsync(string groupId, string calendarId, UpdateCalendarEventRequest updateCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<CalendarEvent> localVarResponse = await UpdateGroupCalendarEventWithHttpInfoAsync(groupId, calendarId, updateCalendarEventRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupCalendarEvent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a calendar event Updates an event for a group on the calendar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="calendarId">Must be a valid calendar ID.</param>
        /// <param name="updateCalendarEventRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalendarEvent)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<CalendarEvent>> UpdateGroupCalendarEventWithHttpInfoAsync(string groupId, string calendarId, UpdateCalendarEventRequest updateCalendarEventRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling CalendarApi->UpdateGroupCalendarEvent");

            // verify the required parameter 'calendarId' is set
            if (calendarId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'calendarId' when calling CalendarApi->UpdateGroupCalendarEvent");

            // verify the required parameter 'updateCalendarEventRequest' is set
            if (updateCalendarEventRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'updateCalendarEventRequest' when calling CalendarApi->UpdateGroupCalendarEvent");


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

            localVarRequestOptions.PathParameters.Add("groupId", VRChat.API.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("calendarId", VRChat.API.Client.ClientUtils.ParameterToString(calendarId)); // path parameter
            localVarRequestOptions.Data = updateCalendarEventRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<CalendarEvent>("/calendar/{groupId}/{calendarId}/event", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<CalendarEvent>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(CalendarEvent), ex.Message);
            }
        }

    }
}
