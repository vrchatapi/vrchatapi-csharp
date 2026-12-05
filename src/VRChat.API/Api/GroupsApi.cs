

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
    public interface IGroupsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Add Group Gallery Image
        /// </summary>
        /// <remarks>
        /// Adds an image to a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="addGroupGalleryImageRequest"></param>
        /// <returns>GroupGalleryImage</returns>
        GroupGalleryImage AddGroupGalleryImage(string groupId, string groupGalleryId, AddGroupGalleryImageRequest addGroupGalleryImageRequest);

        /// <summary>
        /// Add Group Gallery Image
        /// </summary>
        /// <remarks>
        /// Adds an image to a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="addGroupGalleryImageRequest"></param>
        /// <returns>ApiResponse of GroupGalleryImage</returns>
        ApiResponse<GroupGalleryImage> AddGroupGalleryImageWithHttpInfo(string groupId, string groupGalleryId, AddGroupGalleryImageRequest addGroupGalleryImageRequest);
        /// <summary>
        /// Add Role to GroupMember
        /// </summary>
        /// <remarks>
        /// Adds a Role to a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>List&lt;string&gt;</returns>
        List<string> AddGroupMemberRole(string groupId, string userId, string groupRoleId);

        /// <summary>
        /// Add Role to GroupMember
        /// </summary>
        /// <remarks>
        /// Adds a Role to a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        ApiResponse<List<string>> AddGroupMemberRoleWithHttpInfo(string groupId, string userId, string groupRoleId);
        /// <summary>
        /// Create a post in a Group
        /// </summary>
        /// <remarks>
        /// Create a post in a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <returns>GroupPost</returns>
        GroupPost AddGroupPost(string groupId, CreateGroupPostRequest createGroupPostRequest);

        /// <summary>
        /// Create a post in a Group
        /// </summary>
        /// <remarks>
        /// Create a post in a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <returns>ApiResponse of GroupPost</returns>
        ApiResponse<GroupPost> AddGroupPostWithHttpInfo(string groupId, CreateGroupPostRequest createGroupPostRequest);
        /// <summary>
        /// Ban Group Member
        /// </summary>
        /// <remarks>
        /// Bans a user from a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="banGroupMemberRequest"></param>
        /// <returns>GroupMember</returns>
        GroupMember BanGroupMember(string groupId, BanGroupMemberRequest banGroupMemberRequest);

        /// <summary>
        /// Ban Group Member
        /// </summary>
        /// <remarks>
        /// Bans a user from a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="banGroupMemberRequest"></param>
        /// <returns>ApiResponse of GroupMember</returns>
        ApiResponse<GroupMember> BanGroupMemberWithHttpInfo(string groupId, BanGroupMemberRequest banGroupMemberRequest);
        /// <summary>
        /// Block Group
        /// </summary>
        /// <remarks>
        /// Blocks a Group for the current user. To unblock a group, call kickGroupMember (DELETE /groups/{groupId}/members/{userId}).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>Success</returns>
        Success BlockGroup(string groupId);

        /// <summary>
        /// Block Group
        /// </summary>
        /// <remarks>
        /// Blocks a Group for the current user. To unblock a group, call kickGroupMember (DELETE /groups/{groupId}/members/{userId}).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> BlockGroupWithHttpInfo(string groupId);
        /// <summary>
        /// Cancel Group Join Request
        /// </summary>
        /// <remarks>
        /// Cancels a request sent to join the group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns></returns>
        void CancelGroupRequest(string groupId);

        /// <summary>
        /// Cancel Group Join Request
        /// </summary>
        /// <remarks>
        /// Cancels a request sent to join the group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> CancelGroupRequestWithHttpInfo(string groupId);
        /// <summary>
        /// Cancel Group Transfer
        /// </summary>
        /// <remarks>
        /// Cancel a Group Transfer.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>Success</returns>
        Success CancelGroupTransfer(string groupId);

        /// <summary>
        /// Cancel Group Transfer
        /// </summary>
        /// <remarks>
        /// Cancel a Group Transfer.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> CancelGroupTransferWithHttpInfo(string groupId);
        /// <summary>
        /// Create Group
        /// </summary>
        /// <remarks>
        /// Creates a Group and returns a Group object. **Requires VRC+ Subscription.**
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest"></param>
        /// <returns>Group</returns>
        Group CreateGroup(CreateGroupRequest createGroupRequest);

        /// <summary>
        /// Create Group
        /// </summary>
        /// <remarks>
        /// Creates a Group and returns a Group object. **Requires VRC+ Subscription.**
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest"></param>
        /// <returns>ApiResponse of Group</returns>
        ApiResponse<Group> CreateGroupWithHttpInfo(CreateGroupRequest createGroupRequest);
        /// <summary>
        /// Create Group Announcement
        /// </summary>
        /// <remarks>
        /// Creates an Announcement for a Group. Warning: This will also remove all announcements. To make proper announcements, use the posts endpoint instead
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupAnnouncementRequest"></param>
        /// <returns>GroupAnnouncement</returns>
        GroupAnnouncement CreateGroupAnnouncement(string groupId, CreateGroupAnnouncementRequest createGroupAnnouncementRequest);

        /// <summary>
        /// Create Group Announcement
        /// </summary>
        /// <remarks>
        /// Creates an Announcement for a Group. Warning: This will also remove all announcements. To make proper announcements, use the posts endpoint instead
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupAnnouncementRequest"></param>
        /// <returns>ApiResponse of GroupAnnouncement</returns>
        ApiResponse<GroupAnnouncement> CreateGroupAnnouncementWithHttpInfo(string groupId, CreateGroupAnnouncementRequest createGroupAnnouncementRequest);
        /// <summary>
        /// Create Group Gallery
        /// </summary>
        /// <remarks>
        /// Creates a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupGalleryRequest"></param>
        /// <returns>GroupGallery</returns>
        GroupGallery CreateGroupGallery(string groupId, CreateGroupGalleryRequest createGroupGalleryRequest);

        /// <summary>
        /// Create Group Gallery
        /// </summary>
        /// <remarks>
        /// Creates a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupGalleryRequest"></param>
        /// <returns>ApiResponse of GroupGallery</returns>
        ApiResponse<GroupGallery> CreateGroupGalleryWithHttpInfo(string groupId, CreateGroupGalleryRequest createGroupGalleryRequest);
        /// <summary>
        /// Invite User to Group
        /// </summary>
        /// <remarks>
        /// Sends an invite to a user to join the group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupInviteRequest"></param>
        /// <returns>Success</returns>
        Success CreateGroupInvite(string groupId, CreateGroupInviteRequest createGroupInviteRequest);

        /// <summary>
        /// Invite User to Group
        /// </summary>
        /// <remarks>
        /// Sends an invite to a user to join the group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupInviteRequest"></param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> CreateGroupInviteWithHttpInfo(string groupId, CreateGroupInviteRequest createGroupInviteRequest);
        /// <summary>
        /// Create GroupRole
        /// </summary>
        /// <remarks>
        /// Create a Group role.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupRoleRequest"></param>
        /// <returns>GroupRole</returns>
        GroupRole CreateGroupRole(string groupId, CreateGroupRoleRequest createGroupRoleRequest);

        /// <summary>
        /// Create GroupRole
        /// </summary>
        /// <remarks>
        /// Create a Group role.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupRoleRequest"></param>
        /// <returns>ApiResponse of GroupRole</returns>
        ApiResponse<GroupRole> CreateGroupRoleWithHttpInfo(string groupId, CreateGroupRoleRequest createGroupRoleRequest);
        /// <summary>
        /// Decline Invite from Group
        /// </summary>
        /// <remarks>
        /// Declines an invite to the user from a group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="declineGroupInviteRequest"> (optional)</param>
        /// <returns>Success</returns>
        Success DeclineGroupInvite(string groupId, DeclineGroupInviteRequest? declineGroupInviteRequest = default);

        /// <summary>
        /// Decline Invite from Group
        /// </summary>
        /// <remarks>
        /// Declines an invite to the user from a group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="declineGroupInviteRequest"> (optional)</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeclineGroupInviteWithHttpInfo(string groupId, DeclineGroupInviteRequest? declineGroupInviteRequest = default);
        /// <summary>
        /// Delete Group
        /// </summary>
        /// <remarks>
        /// Deletes a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="hardDelete"> (optional)</param>
        /// <returns>Success</returns>
        Success DeleteGroup(string groupId, bool? hardDelete = default);

        /// <summary>
        /// Delete Group
        /// </summary>
        /// <remarks>
        /// Deletes a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="hardDelete"> (optional)</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteGroupWithHttpInfo(string groupId, bool? hardDelete = default);
        /// <summary>
        /// Delete Group Announcement
        /// </summary>
        /// <remarks>
        /// Deletes the announcement for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>Success</returns>
        Success DeleteGroupAnnouncement(string groupId);

        /// <summary>
        /// Delete Group Announcement
        /// </summary>
        /// <remarks>
        /// Deletes the announcement for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteGroupAnnouncementWithHttpInfo(string groupId);
        /// <summary>
        /// Delete Group Gallery
        /// </summary>
        /// <remarks>
        /// Deletes a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <returns>Success</returns>
        Success DeleteGroupGallery(string groupId, string groupGalleryId);

        /// <summary>
        /// Delete Group Gallery
        /// </summary>
        /// <remarks>
        /// Deletes a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteGroupGalleryWithHttpInfo(string groupId, string groupGalleryId);
        /// <summary>
        /// Delete Group Gallery Image
        /// </summary>
        /// <remarks>
        /// Deletes an image from a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="groupGalleryImageId">Must be a valid group gallery image ID.</param>
        /// <returns>Success</returns>
        Success DeleteGroupGalleryImage(string groupId, string groupGalleryId, string groupGalleryImageId);

        /// <summary>
        /// Delete Group Gallery Image
        /// </summary>
        /// <remarks>
        /// Deletes an image from a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="groupGalleryImageId">Must be a valid group gallery image ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteGroupGalleryImageWithHttpInfo(string groupId, string groupGalleryId, string groupGalleryImageId);
        /// <summary>
        /// Delete User Invite
        /// </summary>
        /// <remarks>
        /// Deletes an Group invite sent to a User
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>Success</returns>
        Success DeleteGroupInvite(string groupId, string userId);

        /// <summary>
        /// Delete User Invite
        /// </summary>
        /// <remarks>
        /// Deletes an Group invite sent to a User
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteGroupInviteWithHttpInfo(string groupId, string userId);
        /// <summary>
        /// Delete Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Removes the group&#39;s nameplate image and resets its anchor to &#x60;centered&#x60;. A group without one answers the same.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>GroupNameplate</returns>
        GroupNameplate DeleteGroupNameplateImage(string groupId);

        /// <summary>
        /// Delete Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Removes the group&#39;s nameplate image and resets its anchor to &#x60;centered&#x60;. A group without one answers the same.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of GroupNameplate</returns>
        ApiResponse<GroupNameplate> DeleteGroupNameplateImageWithHttpInfo(string groupId);
        /// <summary>
        /// Delete a Group post
        /// </summary>
        /// <remarks>
        /// Delete a Group post
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Success</returns>
        Success DeleteGroupPost(string groupId, string notificationId);

        /// <summary>
        /// Delete a Group post
        /// </summary>
        /// <remarks>
        /// Delete a Group post
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteGroupPostWithHttpInfo(string groupId, string notificationId);
        /// <summary>
        /// Delete Group Role
        /// </summary>
        /// <remarks>
        /// Deletes a Group Role by ID and returns the remaining roles.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>List&lt;GroupRole&gt;</returns>
        List<GroupRole> DeleteGroupRole(string groupId, string groupRoleId);

        /// <summary>
        /// Delete Group Role
        /// </summary>
        /// <remarks>
        /// Deletes a Group Role by ID and returns the remaining roles.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>ApiResponse of List&lt;GroupRole&gt;</returns>
        ApiResponse<List<GroupRole>> DeleteGroupRoleWithHttpInfo(string groupId, string groupRoleId);
        /// <summary>
        /// Get Group by ID
        /// </summary>
        /// <remarks>
        /// Returns a single Group by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="includeRoles">Include roles for the Group object. Defaults to false. (optional)</param>
        /// <param name="purpose"> (optional)</param>
        /// <returns>Group</returns>
        Group GetGroup(string groupId, bool? includeRoles = default, string? purpose = default);

        /// <summary>
        /// Get Group by ID
        /// </summary>
        /// <remarks>
        /// Returns a single Group by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="includeRoles">Include roles for the Group object. Defaults to false. (optional)</param>
        /// <param name="purpose"> (optional)</param>
        /// <returns>ApiResponse of Group</returns>
        ApiResponse<Group> GetGroupWithHttpInfo(string groupId, bool? includeRoles = default, string? purpose = default);
        /// <summary>
        /// Get Group Announcement
        /// </summary>
        /// <remarks>
        /// Returns the announcement for a Group. If no announcement has been made, then it returns **empty object**. If an announcement exists, then it will always return all fields except &#x60;imageId&#x60; and &#x60;imageUrl&#x60; which may be null.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>GroupAnnouncement</returns>
        GroupAnnouncement GetGroupAnnouncements(string groupId);

        /// <summary>
        /// Get Group Announcement
        /// </summary>
        /// <remarks>
        /// Returns the announcement for a Group. If no announcement has been made, then it returns **empty object**. If an announcement exists, then it will always return all fields except &#x60;imageId&#x60; and &#x60;imageUrl&#x60; which may be null.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of GroupAnnouncement</returns>
        ApiResponse<GroupAnnouncement> GetGroupAnnouncementsWithHttpInfo(string groupId);
        /// <summary>
        /// Get Group Audit Log Entry Types
        /// </summary>
        /// <remarks>
        /// Returns a list of audit log entry types for which the group has entries.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>List&lt;string&gt;</returns>
        List<string> GetGroupAuditLogEntryTypes(string groupId);

        /// <summary>
        /// Get Group Audit Log Entry Types
        /// </summary>
        /// <remarks>
        /// Returns a list of audit log entry types for which the group has entries.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        ApiResponse<List<string>> GetGroupAuditLogEntryTypesWithHttpInfo(string groupId);
        /// <summary>
        /// Get Group Audit Logs
        /// </summary>
        /// <remarks>
        /// Returns a list of audit logs for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="startDate">The start date of the search range. (optional)</param>
        /// <param name="endDate">The end date of the search range. (optional)</param>
        /// <param name="actorIds">Filter by the users who performed the action. (optional)</param>
        /// <param name="eventTypes">Filter by event type. (optional)</param>
        /// <param name="targetIds">Filter by the IDs the actions were taken on. (optional)</param>
        /// <returns>PaginatedGroupAuditLogList</returns>
        PaginatedGroupAuditLogList GetGroupAuditLogs(string groupId, int? n = default, int? offset = default, DateTime? startDate = default, DateTime? endDate = default, List<string>? actorIds = default, List<string>? eventTypes = default, List<string>? targetIds = default);

        /// <summary>
        /// Get Group Audit Logs
        /// </summary>
        /// <remarks>
        /// Returns a list of audit logs for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="startDate">The start date of the search range. (optional)</param>
        /// <param name="endDate">The end date of the search range. (optional)</param>
        /// <param name="actorIds">Filter by the users who performed the action. (optional)</param>
        /// <param name="eventTypes">Filter by event type. (optional)</param>
        /// <param name="targetIds">Filter by the IDs the actions were taken on. (optional)</param>
        /// <returns>ApiResponse of PaginatedGroupAuditLogList</returns>
        ApiResponse<PaginatedGroupAuditLogList> GetGroupAuditLogsWithHttpInfo(string groupId, int? n = default, int? offset = default, DateTime? startDate = default, DateTime? endDate = default, List<string>? actorIds = default, List<string>? eventTypes = default, List<string>? targetIds = default);
        /// <summary>
        /// Get Group Bans
        /// </summary>
        /// <remarks>
        /// Returns a list of banned users for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        List<GroupMember> GetGroupBans(string groupId, int? n = default, int? offset = default);

        /// <summary>
        /// Get Group Bans
        /// </summary>
        /// <remarks>
        /// Returns a list of banned users for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        ApiResponse<List<GroupMember>> GetGroupBansWithHttpInfo(string groupId, int? n = default, int? offset = default);
        /// <summary>
        /// Get Group Gallery Images
        /// </summary>
        /// <remarks>
        /// Returns a list of images for a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="v">Response version. &#x60;2&#x60; wraps the images in a paginated object. (optional)</param>
        /// <param name="approved">If specified, only returns images that have been approved or not approved. (optional)</param>
        /// <returns>GroupGalleryImageListResponse</returns>
        GroupGalleryImageListResponse GetGroupGalleryImages(string groupId, string groupGalleryId, int? n = default, int? offset = default, int? v = default, bool? approved = default);

        /// <summary>
        /// Get Group Gallery Images
        /// </summary>
        /// <remarks>
        /// Returns a list of images for a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="v">Response version. &#x60;2&#x60; wraps the images in a paginated object. (optional)</param>
        /// <param name="approved">If specified, only returns images that have been approved or not approved. (optional)</param>
        /// <returns>ApiResponse of GroupGalleryImageListResponse</returns>
        ApiResponse<GroupGalleryImageListResponse> GetGroupGalleryImagesWithHttpInfo(string groupId, string groupGalleryId, int? n = default, int? offset = default, int? v = default, bool? approved = default);
        /// <summary>
        /// Get Group Instances
        /// </summary>
        /// <remarks>
        /// Returns a list of group instances
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>List&lt;GroupInstance&gt;</returns>
        List<GroupInstance> GetGroupInstances(string groupId);

        /// <summary>
        /// Get Group Instances
        /// </summary>
        /// <remarks>
        /// Returns a list of group instances
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of List&lt;GroupInstance&gt;</returns>
        ApiResponse<List<GroupInstance>> GetGroupInstancesWithHttpInfo(string groupId);
        /// <summary>
        /// Get Group Invites Sent
        /// </summary>
        /// <remarks>
        /// Returns a list of members that have been invited to the Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        List<GroupMember> GetGroupInvites(string groupId, int? n = default, int? offset = default);

        /// <summary>
        /// Get Group Invites Sent
        /// </summary>
        /// <remarks>
        /// Returns a list of members that have been invited to the Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        ApiResponse<List<GroupMember>> GetGroupInvitesWithHttpInfo(string groupId, int? n = default, int? offset = default);
        /// <summary>
        /// Get Group Member
        /// </summary>
        /// <remarks>
        /// Returns a GroupMember.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>GroupMember</returns>
        GroupMember GetGroupMember(string groupId, string userId);

        /// <summary>
        /// Get Group Member
        /// </summary>
        /// <remarks>
        /// Returns a GroupMember.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of GroupMember</returns>
        ApiResponse<GroupMember> GetGroupMemberWithHttpInfo(string groupId, string userId);
        /// <summary>
        /// List Group Members
        /// </summary>
        /// <remarks>
        /// Returns a List of all **other** Group Members. This endpoint will never return the user calling the endpoint. Information about the user calling the endpoint must be found in the &#x60;myMember&#x60; field of the Group object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="sort">The sort order of Group Member results (optional)</param>
        /// <param name="roleId">Only returns members with a specific groupRoleId (optional)</param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        List<GroupMember> GetGroupMembers(string groupId, int? n = default, int? offset = default, GroupSearchSort? sort = default, string? roleId = default);

        /// <summary>
        /// List Group Members
        /// </summary>
        /// <remarks>
        /// Returns a List of all **other** Group Members. This endpoint will never return the user calling the endpoint. Information about the user calling the endpoint must be found in the &#x60;myMember&#x60; field of the Group object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="sort">The sort order of Group Member results (optional)</param>
        /// <param name="roleId">Only returns members with a specific groupRoleId (optional)</param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        ApiResponse<List<GroupMember>> GetGroupMembersWithHttpInfo(string groupId, int? n = default, int? offset = default, GroupSearchSort? sort = default, string? roleId = default);
        /// <summary>
        /// Get Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Returns the group&#39;s nameplate image and its anchor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>GroupNameplate</returns>
        GroupNameplate GetGroupNameplateImage(string groupId);

        /// <summary>
        /// Get Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Returns the group&#39;s nameplate image and its anchor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of GroupNameplate</returns>
        ApiResponse<GroupNameplate> GetGroupNameplateImageWithHttpInfo(string groupId);
        /// <summary>
        /// List Group Permissions
        /// </summary>
        /// <remarks>
        /// Returns a List of all possible/available permissions for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>List&lt;GroupPermission&gt;</returns>
        List<GroupPermission> GetGroupPermissions(string groupId);

        /// <summary>
        /// List Group Permissions
        /// </summary>
        /// <remarks>
        /// Returns a List of all possible/available permissions for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of List&lt;GroupPermission&gt;</returns>
        ApiResponse<List<GroupPermission>> GetGroupPermissionsWithHttpInfo(string groupId);
        /// <summary>
        /// Get posts from a Group
        /// </summary>
        /// <remarks>
        /// Get posts from a Group
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="publicOnly">See public posts only. (optional)</param>
        /// <returns>GroupPostsResponse</returns>
        GroupPostsResponse GetGroupPosts(string groupId, int? n = default, int? offset = default, bool? publicOnly = default);

        /// <summary>
        /// Get posts from a Group
        /// </summary>
        /// <remarks>
        /// Get posts from a Group
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="publicOnly">See public posts only. (optional)</param>
        /// <returns>ApiResponse of GroupPostsResponse</returns>
        ApiResponse<GroupPostsResponse> GetGroupPostsWithHttpInfo(string groupId, int? n = default, int? offset = default, bool? publicOnly = default);
        /// <summary>
        /// Get Group Join Requests
        /// </summary>
        /// <remarks>
        /// Returns a list of members that have requested to join the Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="blocked">See blocked join requests (optional)</param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        List<GroupMember> GetGroupRequests(string groupId, int? n = default, int? offset = default, bool? blocked = default);

        /// <summary>
        /// Get Group Join Requests
        /// </summary>
        /// <remarks>
        /// Returns a list of members that have requested to join the Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="blocked">See blocked join requests (optional)</param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        ApiResponse<List<GroupMember>> GetGroupRequestsWithHttpInfo(string groupId, int? n = default, int? offset = default, bool? blocked = default);
        /// <summary>
        /// Get Group Role Templates
        /// </summary>
        /// <remarks>
        /// Obtain predefined templates for group roles
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Dictionary&lt;string, GroupRoleTemplateValues&gt;</returns>
        Dictionary<string, GroupRoleTemplateValues> GetGroupRoleTemplates();

        /// <summary>
        /// Get Group Role Templates
        /// </summary>
        /// <remarks>
        /// Obtain predefined templates for group roles
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of Dictionary&lt;string, GroupRoleTemplateValues&gt;</returns>
        ApiResponse<Dictionary<string, GroupRoleTemplateValues>> GetGroupRoleTemplatesWithHttpInfo();
        /// <summary>
        /// Get Group Roles
        /// </summary>
        /// <remarks>
        /// Returns a Group Role by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>List&lt;GroupRole&gt;</returns>
        List<GroupRole> GetGroupRoles(string groupId);

        /// <summary>
        /// Get Group Roles
        /// </summary>
        /// <remarks>
        /// Returns a Group Role by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of List&lt;GroupRole&gt;</returns>
        ApiResponse<List<GroupRole>> GetGroupRolesWithHttpInfo(string groupId);
        /// <summary>
        /// Get Group Transferability
        /// </summary>
        /// <remarks>
        /// Returns the transferability of the group to a given user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferTargetId">The UserID of the prospective transferee. (optional)</param>
        /// <returns>GroupTransferable</returns>
        GroupTransferable GetGroupTransferability(string groupId, string? transferTargetId = default);

        /// <summary>
        /// Get Group Transferability
        /// </summary>
        /// <remarks>
        /// Returns the transferability of the group to a given user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferTargetId">The UserID of the prospective transferee. (optional)</param>
        /// <returns>ApiResponse of GroupTransferable</returns>
        ApiResponse<GroupTransferable> GetGroupTransferabilityWithHttpInfo(string groupId, string? transferTargetId = default);
        /// <summary>
        /// Initiate or Accept Group Transfer
        /// </summary>
        /// <remarks>
        /// To initiate, must be logged in as the current owner and specify the transferTargetId in the body. To accept, must be logged in as the user targeted by a pending transfer, no body is required.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferGroupRequest"> (optional)</param>
        /// <returns>Success</returns>
        Success InitiateOrAcceptGroupTransfer(string groupId, TransferGroupRequest? transferGroupRequest = default);

        /// <summary>
        /// Initiate or Accept Group Transfer
        /// </summary>
        /// <remarks>
        /// To initiate, must be logged in as the current owner and specify the transferTargetId in the body. To accept, must be logged in as the user targeted by a pending transfer, no body is required.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferGroupRequest"> (optional)</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> InitiateOrAcceptGroupTransferWithHttpInfo(string groupId, TransferGroupRequest? transferGroupRequest = default);
        /// <summary>
        /// Join Group
        /// </summary>
        /// <remarks>
        /// Join a Group by ID and returns the member object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="confirmOverrideBlock">Manually override the failure that would occur if the user has blocked the group. (optional)</param>
        /// <param name="joinGroupRequest"> (optional)</param>
        /// <returns>GroupMember</returns>
        GroupMember JoinGroup(string groupId, bool? confirmOverrideBlock = default, JoinGroupRequest? joinGroupRequest = default);

        /// <summary>
        /// Join Group
        /// </summary>
        /// <remarks>
        /// Join a Group by ID and returns the member object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="confirmOverrideBlock">Manually override the failure that would occur if the user has blocked the group. (optional)</param>
        /// <param name="joinGroupRequest"> (optional)</param>
        /// <returns>ApiResponse of GroupMember</returns>
        ApiResponse<GroupMember> JoinGroupWithHttpInfo(string groupId, bool? confirmOverrideBlock = default, JoinGroupRequest? joinGroupRequest = default);
        /// <summary>
        /// Kick Group Member
        /// </summary>
        /// <remarks>
        /// Kicks a Group Member from the Group. The current user must have the \&quot;Remove Group Members\&quot; permission. Also used for unblocking groups.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>Success</returns>
        Success KickGroupMember(string groupId, string userId);

        /// <summary>
        /// Kick Group Member
        /// </summary>
        /// <remarks>
        /// Kicks a Group Member from the Group. The current user must have the \&quot;Remove Group Members\&quot; permission. Also used for unblocking groups.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> KickGroupMemberWithHttpInfo(string groupId, string userId);
        /// <summary>
        /// Leave Group
        /// </summary>
        /// <remarks>
        /// Leave a group by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns></returns>
        void LeaveGroup(string groupId);

        /// <summary>
        /// Leave Group
        /// </summary>
        /// <remarks>
        /// Leave a group by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> LeaveGroupWithHttpInfo(string groupId);
        /// <summary>
        /// Remove Role from GroupMember
        /// </summary>
        /// <remarks>
        /// Removes a Role from a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>List&lt;string&gt;</returns>
        List<string> RemoveGroupMemberRole(string groupId, string userId, string groupRoleId);

        /// <summary>
        /// Remove Role from GroupMember
        /// </summary>
        /// <remarks>
        /// Removes a Role from a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        ApiResponse<List<string>> RemoveGroupMemberRoleWithHttpInfo(string groupId, string userId, string groupRoleId);
        /// <summary>
        /// Respond Group Join request
        /// </summary>
        /// <remarks>
        /// Responds to a Group Join Request with Accept/Deny
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="respondGroupJoinRequest"></param>
        /// <returns></returns>
        void RespondGroupJoinRequest(string groupId, string userId, RespondGroupJoinRequest respondGroupJoinRequest);

        /// <summary>
        /// Respond Group Join request
        /// </summary>
        /// <remarks>
        /// Responds to a Group Join Request with Accept/Deny
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="respondGroupJoinRequest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> RespondGroupJoinRequestWithHttpInfo(string groupId, string userId, RespondGroupJoinRequest respondGroupJoinRequest);
        /// <summary>
        /// Search Group Members
        /// </summary>
        /// <remarks>
        /// Search for members in the group by displayName.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Filter for member displayName.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>GroupMemberSearchResponse</returns>
        GroupMemberSearchResponse SearchGroupMembers(string query, string groupId, int? n = default, int? offset = default);

        /// <summary>
        /// Search Group Members
        /// </summary>
        /// <remarks>
        /// Search for members in the group by displayName.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Filter for member displayName.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of GroupMemberSearchResponse</returns>
        ApiResponse<GroupMemberSearchResponse> SearchGroupMembersWithHttpInfo(string query, string groupId, int? n = default, int? offset = default);
        /// <summary>
        /// Search Group
        /// </summary>
        /// <remarks>
        /// Searches Groups by name or shortCode
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Query to search for, can be either Group Name or Group shortCode (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <returns>List&lt;LimitedGroup&gt;</returns>
        List<LimitedGroup> SearchGroups(string? query = default, int? offset = default, int? n = default);

        /// <summary>
        /// Search Group
        /// </summary>
        /// <remarks>
        /// Searches Groups by name or shortCode
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Query to search for, can be either Group Name or Group shortCode (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;LimitedGroup&gt;</returns>
        ApiResponse<List<LimitedGroup>> SearchGroupsWithHttpInfo(string? query = default, int? offset = default, int? n = default);
        /// <summary>
        /// Search Groups Strictly
        /// </summary>
        /// <remarks>
        /// Returns the groups whose short code matches the query. A query of the form &#x60;shortCode.discriminator&#x60; matches the one group carrying both.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">A group short code, optionally followed by a full stop and a discriminator.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;LimitedGroup&gt;</returns>
        List<LimitedGroup> SearchGroupsStrict(string query, int? n = default, int? offset = default);

        /// <summary>
        /// Search Groups Strictly
        /// </summary>
        /// <remarks>
        /// Returns the groups whose short code matches the query. A query of the form &#x60;shortCode.discriminator&#x60; matches the one group carrying both.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">A group short code, optionally followed by a full stop and a discriminator.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;LimitedGroup&gt;</returns>
        ApiResponse<List<LimitedGroup>> SearchGroupsStrictWithHttpInfo(string query, int? n = default, int? offset = default);
        /// <summary>
        /// Unban Group Member
        /// </summary>
        /// <remarks>
        /// Unbans a user from a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>GroupMember</returns>
        GroupMember UnbanGroupMember(string groupId, string userId);

        /// <summary>
        /// Unban Group Member
        /// </summary>
        /// <remarks>
        /// Unbans a user from a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of GroupMember</returns>
        ApiResponse<GroupMember> UnbanGroupMemberWithHttpInfo(string groupId, string userId);
        /// <summary>
        /// Update Group
        /// </summary>
        /// <remarks>
        /// Updates a Group and returns it.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRequest"> (optional)</param>
        /// <returns>Group</returns>
        Group UpdateGroup(string groupId, UpdateGroupRequest? updateGroupRequest = default);

        /// <summary>
        /// Update Group
        /// </summary>
        /// <remarks>
        /// Updates a Group and returns it.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRequest"> (optional)</param>
        /// <returns>ApiResponse of Group</returns>
        ApiResponse<Group> UpdateGroupWithHttpInfo(string groupId, UpdateGroupRequest? updateGroupRequest = default);
        /// <summary>
        /// Update Group Gallery
        /// </summary>
        /// <remarks>
        /// Updates a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="updateGroupGalleryRequest"> (optional)</param>
        /// <returns>GroupGallery</returns>
        GroupGallery UpdateGroupGallery(string groupId, string groupGalleryId, UpdateGroupGalleryRequest? updateGroupGalleryRequest = default);

        /// <summary>
        /// Update Group Gallery
        /// </summary>
        /// <remarks>
        /// Updates a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="updateGroupGalleryRequest"> (optional)</param>
        /// <returns>ApiResponse of GroupGallery</returns>
        ApiResponse<GroupGallery> UpdateGroupGalleryWithHttpInfo(string groupId, string groupGalleryId, UpdateGroupGalleryRequest? updateGroupGalleryRequest = default);
        /// <summary>
        /// Update Group Member
        /// </summary>
        /// <remarks>
        /// Updates a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateGroupMemberRequest"> (optional)</param>
        /// <returns>GroupMember</returns>
        GroupMember UpdateGroupMember(string groupId, string userId, UpdateGroupMemberRequest? updateGroupMemberRequest = default);

        /// <summary>
        /// Update Group Member
        /// </summary>
        /// <remarks>
        /// Updates a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateGroupMemberRequest"> (optional)</param>
        /// <returns>ApiResponse of GroupMember</returns>
        ApiResponse<GroupMember> UpdateGroupMemberWithHttpInfo(string groupId, string userId, UpdateGroupMemberRequest? updateGroupMemberRequest = default);
        /// <summary>
        /// Edits a Group post
        /// </summary>
        /// <remarks>
        /// Edits a Group post
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <returns>GroupPost</returns>
        GroupPost UpdateGroupPost(string groupId, string notificationId, CreateGroupPostRequest createGroupPostRequest);

        /// <summary>
        /// Edits a Group post
        /// </summary>
        /// <remarks>
        /// Edits a Group post
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <returns>ApiResponse of GroupPost</returns>
        ApiResponse<GroupPost> UpdateGroupPostWithHttpInfo(string groupId, string notificationId, CreateGroupPostRequest createGroupPostRequest);
        /// <summary>
        /// Update Group Representation
        /// </summary>
        /// <remarks>
        /// Updates whether the user is representing the group.  When &#x60;isRepresenting&#x60; is set to &#x60;true&#x60;, this flag will be set to &#x60;false&#x60; for all other groups
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRepresentationRequest"></param>
        /// <returns>Success</returns>
        Success UpdateGroupRepresentation(string groupId, UpdateGroupRepresentationRequest updateGroupRepresentationRequest);

        /// <summary>
        /// Update Group Representation
        /// </summary>
        /// <remarks>
        /// Updates whether the user is representing the group.  When &#x60;isRepresenting&#x60; is set to &#x60;true&#x60;, this flag will be set to &#x60;false&#x60; for all other groups
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRepresentationRequest"></param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> UpdateGroupRepresentationWithHttpInfo(string groupId, UpdateGroupRepresentationRequest updateGroupRepresentationRequest);
        /// <summary>
        /// Update Group Role
        /// </summary>
        /// <remarks>
        /// Updates a group role by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="updateGroupRoleRequest"> (optional)</param>
        /// <returns>List&lt;GroupRole&gt;</returns>
        List<GroupRole> UpdateGroupRole(string groupId, string groupRoleId, UpdateGroupRoleRequest? updateGroupRoleRequest = default);

        /// <summary>
        /// Update Group Role
        /// </summary>
        /// <remarks>
        /// Updates a group role by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="updateGroupRoleRequest"> (optional)</param>
        /// <returns>ApiResponse of List&lt;GroupRole&gt;</returns>
        ApiResponse<List<GroupRole>> UpdateGroupRoleWithHttpInfo(string groupId, string groupRoleId, UpdateGroupRoleRequest? updateGroupRoleRequest = default);
        /// <summary>
        /// Upload Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Sets the group&#39;s nameplate image and its anchor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="nameplateAnchor"> (optional)</param>
        /// <returns>GroupNameplate</returns>
        GroupNameplate UploadGroupNameplateImage(string groupId, FileParameter file, GroupNameplateAnchor? nameplateAnchor = default);

        /// <summary>
        /// Upload Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Sets the group&#39;s nameplate image and its anchor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="nameplateAnchor"> (optional)</param>
        /// <returns>ApiResponse of GroupNameplate</returns>
        ApiResponse<GroupNameplate> UploadGroupNameplateImageWithHttpInfo(string groupId, FileParameter file, GroupNameplateAnchor? nameplateAnchor = default);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IGroupsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Add Group Gallery Image
        /// </summary>
        /// <remarks>
        /// Adds an image to a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="addGroupGalleryImageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupGalleryImage</returns>
        System.Threading.Tasks.Task<GroupGalleryImage> AddGroupGalleryImageAsync(string groupId, string groupGalleryId, AddGroupGalleryImageRequest addGroupGalleryImageRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add Group Gallery Image
        /// </summary>
        /// <remarks>
        /// Adds an image to a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="addGroupGalleryImageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupGalleryImage)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupGalleryImage>> AddGroupGalleryImageWithHttpInfoAsync(string groupId, string groupGalleryId, AddGroupGalleryImageRequest addGroupGalleryImageRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Role to GroupMember
        /// </summary>
        /// <remarks>
        /// Adds a Role to a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        System.Threading.Tasks.Task<List<string>> AddGroupMemberRoleAsync(string groupId, string userId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add Role to GroupMember
        /// </summary>
        /// <remarks>
        /// Adds a Role to a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<string>>> AddGroupMemberRoleWithHttpInfoAsync(string groupId, string userId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a post in a Group
        /// </summary>
        /// <remarks>
        /// Create a post in a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupPost</returns>
        System.Threading.Tasks.Task<GroupPost> AddGroupPostAsync(string groupId, CreateGroupPostRequest createGroupPostRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a post in a Group
        /// </summary>
        /// <remarks>
        /// Create a post in a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupPost)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupPost>> AddGroupPostWithHttpInfoAsync(string groupId, CreateGroupPostRequest createGroupPostRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ban Group Member
        /// </summary>
        /// <remarks>
        /// Bans a user from a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="banGroupMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMember</returns>
        System.Threading.Tasks.Task<GroupMember> BanGroupMemberAsync(string groupId, BanGroupMemberRequest banGroupMemberRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Ban Group Member
        /// </summary>
        /// <remarks>
        /// Bans a user from a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="banGroupMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMember)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupMember>> BanGroupMemberWithHttpInfoAsync(string groupId, BanGroupMemberRequest banGroupMemberRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Block Group
        /// </summary>
        /// <remarks>
        /// Blocks a Group for the current user. To unblock a group, call kickGroupMember (DELETE /groups/{groupId}/members/{userId}).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> BlockGroupAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Block Group
        /// </summary>
        /// <remarks>
        /// Blocks a Group for the current user. To unblock a group, call kickGroupMember (DELETE /groups/{groupId}/members/{userId}).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> BlockGroupWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Cancel Group Join Request
        /// </summary>
        /// <remarks>
        /// Cancels a request sent to join the group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task CancelGroupRequestAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Cancel Group Join Request
        /// </summary>
        /// <remarks>
        /// Cancels a request sent to join the group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> CancelGroupRequestWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Cancel Group Transfer
        /// </summary>
        /// <remarks>
        /// Cancel a Group Transfer.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> CancelGroupTransferAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Cancel Group Transfer
        /// </summary>
        /// <remarks>
        /// Cancel a Group Transfer.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> CancelGroupTransferWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Group
        /// </summary>
        /// <remarks>
        /// Creates a Group and returns a Group object. **Requires VRC+ Subscription.**
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Group</returns>
        System.Threading.Tasks.Task<Group> CreateGroupAsync(CreateGroupRequest createGroupRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Group
        /// </summary>
        /// <remarks>
        /// Creates a Group and returns a Group object. **Requires VRC+ Subscription.**
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Group)</returns>
        System.Threading.Tasks.Task<ApiResponse<Group>> CreateGroupWithHttpInfoAsync(CreateGroupRequest createGroupRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Group Announcement
        /// </summary>
        /// <remarks>
        /// Creates an Announcement for a Group. Warning: This will also remove all announcements. To make proper announcements, use the posts endpoint instead
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupAnnouncementRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupAnnouncement</returns>
        System.Threading.Tasks.Task<GroupAnnouncement> CreateGroupAnnouncementAsync(string groupId, CreateGroupAnnouncementRequest createGroupAnnouncementRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Group Announcement
        /// </summary>
        /// <remarks>
        /// Creates an Announcement for a Group. Warning: This will also remove all announcements. To make proper announcements, use the posts endpoint instead
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupAnnouncementRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupAnnouncement)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupAnnouncement>> CreateGroupAnnouncementWithHttpInfoAsync(string groupId, CreateGroupAnnouncementRequest createGroupAnnouncementRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Group Gallery
        /// </summary>
        /// <remarks>
        /// Creates a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupGalleryRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupGallery</returns>
        System.Threading.Tasks.Task<GroupGallery> CreateGroupGalleryAsync(string groupId, CreateGroupGalleryRequest createGroupGalleryRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Group Gallery
        /// </summary>
        /// <remarks>
        /// Creates a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupGalleryRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupGallery)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupGallery>> CreateGroupGalleryWithHttpInfoAsync(string groupId, CreateGroupGalleryRequest createGroupGalleryRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Invite User to Group
        /// </summary>
        /// <remarks>
        /// Sends an invite to a user to join the group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupInviteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> CreateGroupInviteAsync(string groupId, CreateGroupInviteRequest createGroupInviteRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Invite User to Group
        /// </summary>
        /// <remarks>
        /// Sends an invite to a user to join the group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupInviteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> CreateGroupInviteWithHttpInfoAsync(string groupId, CreateGroupInviteRequest createGroupInviteRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create GroupRole
        /// </summary>
        /// <remarks>
        /// Create a Group role.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupRoleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupRole</returns>
        System.Threading.Tasks.Task<GroupRole> CreateGroupRoleAsync(string groupId, CreateGroupRoleRequest createGroupRoleRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create GroupRole
        /// </summary>
        /// <remarks>
        /// Create a Group role.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupRoleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupRole)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupRole>> CreateGroupRoleWithHttpInfoAsync(string groupId, CreateGroupRoleRequest createGroupRoleRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Decline Invite from Group
        /// </summary>
        /// <remarks>
        /// Declines an invite to the user from a group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="declineGroupInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeclineGroupInviteAsync(string groupId, DeclineGroupInviteRequest? declineGroupInviteRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Decline Invite from Group
        /// </summary>
        /// <remarks>
        /// Declines an invite to the user from a group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="declineGroupInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeclineGroupInviteWithHttpInfoAsync(string groupId, DeclineGroupInviteRequest? declineGroupInviteRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Group
        /// </summary>
        /// <remarks>
        /// Deletes a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="hardDelete"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteGroupAsync(string groupId, bool? hardDelete = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Group
        /// </summary>
        /// <remarks>
        /// Deletes a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="hardDelete"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteGroupWithHttpInfoAsync(string groupId, bool? hardDelete = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Group Announcement
        /// </summary>
        /// <remarks>
        /// Deletes the announcement for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteGroupAnnouncementAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Group Announcement
        /// </summary>
        /// <remarks>
        /// Deletes the announcement for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteGroupAnnouncementWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Group Gallery
        /// </summary>
        /// <remarks>
        /// Deletes a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteGroupGalleryAsync(string groupId, string groupGalleryId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Group Gallery
        /// </summary>
        /// <remarks>
        /// Deletes a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteGroupGalleryWithHttpInfoAsync(string groupId, string groupGalleryId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Group Gallery Image
        /// </summary>
        /// <remarks>
        /// Deletes an image from a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="groupGalleryImageId">Must be a valid group gallery image ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteGroupGalleryImageAsync(string groupId, string groupGalleryId, string groupGalleryImageId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Group Gallery Image
        /// </summary>
        /// <remarks>
        /// Deletes an image from a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="groupGalleryImageId">Must be a valid group gallery image ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteGroupGalleryImageWithHttpInfoAsync(string groupId, string groupGalleryId, string groupGalleryImageId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete User Invite
        /// </summary>
        /// <remarks>
        /// Deletes an Group invite sent to a User
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteGroupInviteAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete User Invite
        /// </summary>
        /// <remarks>
        /// Deletes an Group invite sent to a User
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteGroupInviteWithHttpInfoAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Removes the group&#39;s nameplate image and resets its anchor to &#x60;centered&#x60;. A group without one answers the same.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupNameplate</returns>
        System.Threading.Tasks.Task<GroupNameplate> DeleteGroupNameplateImageAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Removes the group&#39;s nameplate image and resets its anchor to &#x60;centered&#x60;. A group without one answers the same.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupNameplate)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupNameplate>> DeleteGroupNameplateImageWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a Group post
        /// </summary>
        /// <remarks>
        /// Delete a Group post
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteGroupPostAsync(string groupId, string notificationId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a Group post
        /// </summary>
        /// <remarks>
        /// Delete a Group post
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteGroupPostWithHttpInfoAsync(string groupId, string notificationId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Group Role
        /// </summary>
        /// <remarks>
        /// Deletes a Group Role by ID and returns the remaining roles.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupRole&gt;</returns>
        System.Threading.Tasks.Task<List<GroupRole>> DeleteGroupRoleAsync(string groupId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Group Role
        /// </summary>
        /// <remarks>
        /// Deletes a Group Role by ID and returns the remaining roles.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupRole&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupRole>>> DeleteGroupRoleWithHttpInfoAsync(string groupId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group by ID
        /// </summary>
        /// <remarks>
        /// Returns a single Group by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="includeRoles">Include roles for the Group object. Defaults to false. (optional)</param>
        /// <param name="purpose"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Group</returns>
        System.Threading.Tasks.Task<Group> GetGroupAsync(string groupId, bool? includeRoles = default, string? purpose = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group by ID
        /// </summary>
        /// <remarks>
        /// Returns a single Group by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="includeRoles">Include roles for the Group object. Defaults to false. (optional)</param>
        /// <param name="purpose"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Group)</returns>
        System.Threading.Tasks.Task<ApiResponse<Group>> GetGroupWithHttpInfoAsync(string groupId, bool? includeRoles = default, string? purpose = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Announcement
        /// </summary>
        /// <remarks>
        /// Returns the announcement for a Group. If no announcement has been made, then it returns **empty object**. If an announcement exists, then it will always return all fields except &#x60;imageId&#x60; and &#x60;imageUrl&#x60; which may be null.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupAnnouncement</returns>
        System.Threading.Tasks.Task<GroupAnnouncement> GetGroupAnnouncementsAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Announcement
        /// </summary>
        /// <remarks>
        /// Returns the announcement for a Group. If no announcement has been made, then it returns **empty object**. If an announcement exists, then it will always return all fields except &#x60;imageId&#x60; and &#x60;imageUrl&#x60; which may be null.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupAnnouncement)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupAnnouncement>> GetGroupAnnouncementsWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Audit Log Entry Types
        /// </summary>
        /// <remarks>
        /// Returns a list of audit log entry types for which the group has entries.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        System.Threading.Tasks.Task<List<string>> GetGroupAuditLogEntryTypesAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Audit Log Entry Types
        /// </summary>
        /// <remarks>
        /// Returns a list of audit log entry types for which the group has entries.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<string>>> GetGroupAuditLogEntryTypesWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Audit Logs
        /// </summary>
        /// <remarks>
        /// Returns a list of audit logs for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="startDate">The start date of the search range. (optional)</param>
        /// <param name="endDate">The end date of the search range. (optional)</param>
        /// <param name="actorIds">Filter by the users who performed the action. (optional)</param>
        /// <param name="eventTypes">Filter by event type. (optional)</param>
        /// <param name="targetIds">Filter by the IDs the actions were taken on. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedGroupAuditLogList</returns>
        System.Threading.Tasks.Task<PaginatedGroupAuditLogList> GetGroupAuditLogsAsync(string groupId, int? n = default, int? offset = default, DateTime? startDate = default, DateTime? endDate = default, List<string>? actorIds = default, List<string>? eventTypes = default, List<string>? targetIds = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Audit Logs
        /// </summary>
        /// <remarks>
        /// Returns a list of audit logs for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="startDate">The start date of the search range. (optional)</param>
        /// <param name="endDate">The end date of the search range. (optional)</param>
        /// <param name="actorIds">Filter by the users who performed the action. (optional)</param>
        /// <param name="eventTypes">Filter by event type. (optional)</param>
        /// <param name="targetIds">Filter by the IDs the actions were taken on. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedGroupAuditLogList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PaginatedGroupAuditLogList>> GetGroupAuditLogsWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, DateTime? startDate = default, DateTime? endDate = default, List<string>? actorIds = default, List<string>? eventTypes = default, List<string>? targetIds = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Bans
        /// </summary>
        /// <remarks>
        /// Returns a list of banned users for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        System.Threading.Tasks.Task<List<GroupMember>> GetGroupBansAsync(string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Bans
        /// </summary>
        /// <remarks>
        /// Returns a list of banned users for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupMember>>> GetGroupBansWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Gallery Images
        /// </summary>
        /// <remarks>
        /// Returns a list of images for a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="v">Response version. &#x60;2&#x60; wraps the images in a paginated object. (optional)</param>
        /// <param name="approved">If specified, only returns images that have been approved or not approved. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupGalleryImageListResponse</returns>
        System.Threading.Tasks.Task<GroupGalleryImageListResponse> GetGroupGalleryImagesAsync(string groupId, string groupGalleryId, int? n = default, int? offset = default, int? v = default, bool? approved = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Gallery Images
        /// </summary>
        /// <remarks>
        /// Returns a list of images for a Group gallery.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="v">Response version. &#x60;2&#x60; wraps the images in a paginated object. (optional)</param>
        /// <param name="approved">If specified, only returns images that have been approved or not approved. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupGalleryImageListResponse)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupGalleryImageListResponse>> GetGroupGalleryImagesWithHttpInfoAsync(string groupId, string groupGalleryId, int? n = default, int? offset = default, int? v = default, bool? approved = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Instances
        /// </summary>
        /// <remarks>
        /// Returns a list of group instances
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupInstance&gt;</returns>
        System.Threading.Tasks.Task<List<GroupInstance>> GetGroupInstancesAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Instances
        /// </summary>
        /// <remarks>
        /// Returns a list of group instances
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupInstance&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupInstance>>> GetGroupInstancesWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Invites Sent
        /// </summary>
        /// <remarks>
        /// Returns a list of members that have been invited to the Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        System.Threading.Tasks.Task<List<GroupMember>> GetGroupInvitesAsync(string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Invites Sent
        /// </summary>
        /// <remarks>
        /// Returns a list of members that have been invited to the Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupMember>>> GetGroupInvitesWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Member
        /// </summary>
        /// <remarks>
        /// Returns a GroupMember.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMember</returns>
        System.Threading.Tasks.Task<GroupMember> GetGroupMemberAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Member
        /// </summary>
        /// <remarks>
        /// Returns a GroupMember.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMember)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupMember>> GetGroupMemberWithHttpInfoAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Group Members
        /// </summary>
        /// <remarks>
        /// Returns a List of all **other** Group Members. This endpoint will never return the user calling the endpoint. Information about the user calling the endpoint must be found in the &#x60;myMember&#x60; field of the Group object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="sort">The sort order of Group Member results (optional)</param>
        /// <param name="roleId">Only returns members with a specific groupRoleId (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        System.Threading.Tasks.Task<List<GroupMember>> GetGroupMembersAsync(string groupId, int? n = default, int? offset = default, GroupSearchSort? sort = default, string? roleId = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Group Members
        /// </summary>
        /// <remarks>
        /// Returns a List of all **other** Group Members. This endpoint will never return the user calling the endpoint. Information about the user calling the endpoint must be found in the &#x60;myMember&#x60; field of the Group object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="sort">The sort order of Group Member results (optional)</param>
        /// <param name="roleId">Only returns members with a specific groupRoleId (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupMember>>> GetGroupMembersWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, GroupSearchSort? sort = default, string? roleId = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Returns the group&#39;s nameplate image and its anchor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupNameplate</returns>
        System.Threading.Tasks.Task<GroupNameplate> GetGroupNameplateImageAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Returns the group&#39;s nameplate image and its anchor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupNameplate)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupNameplate>> GetGroupNameplateImageWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Group Permissions
        /// </summary>
        /// <remarks>
        /// Returns a List of all possible/available permissions for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupPermission&gt;</returns>
        System.Threading.Tasks.Task<List<GroupPermission>> GetGroupPermissionsAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Group Permissions
        /// </summary>
        /// <remarks>
        /// Returns a List of all possible/available permissions for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupPermission&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupPermission>>> GetGroupPermissionsWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get posts from a Group
        /// </summary>
        /// <remarks>
        /// Get posts from a Group
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="publicOnly">See public posts only. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupPostsResponse</returns>
        System.Threading.Tasks.Task<GroupPostsResponse> GetGroupPostsAsync(string groupId, int? n = default, int? offset = default, bool? publicOnly = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get posts from a Group
        /// </summary>
        /// <remarks>
        /// Get posts from a Group
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="publicOnly">See public posts only. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupPostsResponse)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupPostsResponse>> GetGroupPostsWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, bool? publicOnly = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Join Requests
        /// </summary>
        /// <remarks>
        /// Returns a list of members that have requested to join the Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="blocked">See blocked join requests (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        System.Threading.Tasks.Task<List<GroupMember>> GetGroupRequestsAsync(string groupId, int? n = default, int? offset = default, bool? blocked = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Join Requests
        /// </summary>
        /// <remarks>
        /// Returns a list of members that have requested to join the Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="blocked">See blocked join requests (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupMember>>> GetGroupRequestsWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, bool? blocked = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Role Templates
        /// </summary>
        /// <remarks>
        /// Obtain predefined templates for group roles
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dictionary&lt;string, GroupRoleTemplateValues&gt;</returns>
        System.Threading.Tasks.Task<Dictionary<string, GroupRoleTemplateValues>> GetGroupRoleTemplatesAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Role Templates
        /// </summary>
        /// <remarks>
        /// Obtain predefined templates for group roles
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dictionary&lt;string, GroupRoleTemplateValues&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<Dictionary<string, GroupRoleTemplateValues>>> GetGroupRoleTemplatesWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Roles
        /// </summary>
        /// <remarks>
        /// Returns a Group Role by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupRole&gt;</returns>
        System.Threading.Tasks.Task<List<GroupRole>> GetGroupRolesAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Roles
        /// </summary>
        /// <remarks>
        /// Returns a Group Role by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupRole&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupRole>>> GetGroupRolesWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Group Transferability
        /// </summary>
        /// <remarks>
        /// Returns the transferability of the group to a given user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferTargetId">The UserID of the prospective transferee. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupTransferable</returns>
        System.Threading.Tasks.Task<GroupTransferable> GetGroupTransferabilityAsync(string groupId, string? transferTargetId = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Group Transferability
        /// </summary>
        /// <remarks>
        /// Returns the transferability of the group to a given user.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferTargetId">The UserID of the prospective transferee. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupTransferable)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupTransferable>> GetGroupTransferabilityWithHttpInfoAsync(string groupId, string? transferTargetId = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Initiate or Accept Group Transfer
        /// </summary>
        /// <remarks>
        /// To initiate, must be logged in as the current owner and specify the transferTargetId in the body. To accept, must be logged in as the user targeted by a pending transfer, no body is required.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> InitiateOrAcceptGroupTransferAsync(string groupId, TransferGroupRequest? transferGroupRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Initiate or Accept Group Transfer
        /// </summary>
        /// <remarks>
        /// To initiate, must be logged in as the current owner and specify the transferTargetId in the body. To accept, must be logged in as the user targeted by a pending transfer, no body is required.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> InitiateOrAcceptGroupTransferWithHttpInfoAsync(string groupId, TransferGroupRequest? transferGroupRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Join Group
        /// </summary>
        /// <remarks>
        /// Join a Group by ID and returns the member object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="confirmOverrideBlock">Manually override the failure that would occur if the user has blocked the group. (optional)</param>
        /// <param name="joinGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMember</returns>
        System.Threading.Tasks.Task<GroupMember> JoinGroupAsync(string groupId, bool? confirmOverrideBlock = default, JoinGroupRequest? joinGroupRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Join Group
        /// </summary>
        /// <remarks>
        /// Join a Group by ID and returns the member object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="confirmOverrideBlock">Manually override the failure that would occur if the user has blocked the group. (optional)</param>
        /// <param name="joinGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMember)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupMember>> JoinGroupWithHttpInfoAsync(string groupId, bool? confirmOverrideBlock = default, JoinGroupRequest? joinGroupRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Kick Group Member
        /// </summary>
        /// <remarks>
        /// Kicks a Group Member from the Group. The current user must have the \&quot;Remove Group Members\&quot; permission. Also used for unblocking groups.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> KickGroupMemberAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Kick Group Member
        /// </summary>
        /// <remarks>
        /// Kicks a Group Member from the Group. The current user must have the \&quot;Remove Group Members\&quot; permission. Also used for unblocking groups.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> KickGroupMemberWithHttpInfoAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Leave Group
        /// </summary>
        /// <remarks>
        /// Leave a group by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task LeaveGroupAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Leave Group
        /// </summary>
        /// <remarks>
        /// Leave a group by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> LeaveGroupWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove Role from GroupMember
        /// </summary>
        /// <remarks>
        /// Removes a Role from a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        System.Threading.Tasks.Task<List<string>> RemoveGroupMemberRoleAsync(string groupId, string userId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove Role from GroupMember
        /// </summary>
        /// <remarks>
        /// Removes a Role from a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<string>>> RemoveGroupMemberRoleWithHttpInfoAsync(string groupId, string userId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Respond Group Join request
        /// </summary>
        /// <remarks>
        /// Responds to a Group Join Request with Accept/Deny
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="respondGroupJoinRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task RespondGroupJoinRequestAsync(string groupId, string userId, RespondGroupJoinRequest respondGroupJoinRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Respond Group Join request
        /// </summary>
        /// <remarks>
        /// Responds to a Group Join Request with Accept/Deny
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="respondGroupJoinRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> RespondGroupJoinRequestWithHttpInfoAsync(string groupId, string userId, RespondGroupJoinRequest respondGroupJoinRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search Group Members
        /// </summary>
        /// <remarks>
        /// Search for members in the group by displayName.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Filter for member displayName.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMemberSearchResponse</returns>
        System.Threading.Tasks.Task<GroupMemberSearchResponse> SearchGroupMembersAsync(string query, string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search Group Members
        /// </summary>
        /// <remarks>
        /// Search for members in the group by displayName.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Filter for member displayName.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMemberSearchResponse)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupMemberSearchResponse>> SearchGroupMembersWithHttpInfoAsync(string query, string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search Group
        /// </summary>
        /// <remarks>
        /// Searches Groups by name or shortCode
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Query to search for, can be either Group Name or Group shortCode (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedGroup&gt;</returns>
        System.Threading.Tasks.Task<List<LimitedGroup>> SearchGroupsAsync(string? query = default, int? offset = default, int? n = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search Group
        /// </summary>
        /// <remarks>
        /// Searches Groups by name or shortCode
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Query to search for, can be either Group Name or Group shortCode (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedGroup&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<LimitedGroup>>> SearchGroupsWithHttpInfoAsync(string? query = default, int? offset = default, int? n = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search Groups Strictly
        /// </summary>
        /// <remarks>
        /// Returns the groups whose short code matches the query. A query of the form &#x60;shortCode.discriminator&#x60; matches the one group carrying both.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">A group short code, optionally followed by a full stop and a discriminator.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedGroup&gt;</returns>
        System.Threading.Tasks.Task<List<LimitedGroup>> SearchGroupsStrictAsync(string query, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search Groups Strictly
        /// </summary>
        /// <remarks>
        /// Returns the groups whose short code matches the query. A query of the form &#x60;shortCode.discriminator&#x60; matches the one group carrying both.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">A group short code, optionally followed by a full stop and a discriminator.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedGroup&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<LimitedGroup>>> SearchGroupsStrictWithHttpInfoAsync(string query, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Unban Group Member
        /// </summary>
        /// <remarks>
        /// Unbans a user from a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMember</returns>
        System.Threading.Tasks.Task<GroupMember> UnbanGroupMemberAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Unban Group Member
        /// </summary>
        /// <remarks>
        /// Unbans a user from a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMember)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupMember>> UnbanGroupMemberWithHttpInfoAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Group
        /// </summary>
        /// <remarks>
        /// Updates a Group and returns it.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Group</returns>
        System.Threading.Tasks.Task<Group> UpdateGroupAsync(string groupId, UpdateGroupRequest? updateGroupRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Group
        /// </summary>
        /// <remarks>
        /// Updates a Group and returns it.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Group)</returns>
        System.Threading.Tasks.Task<ApiResponse<Group>> UpdateGroupWithHttpInfoAsync(string groupId, UpdateGroupRequest? updateGroupRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Group Gallery
        /// </summary>
        /// <remarks>
        /// Updates a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="updateGroupGalleryRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupGallery</returns>
        System.Threading.Tasks.Task<GroupGallery> UpdateGroupGalleryAsync(string groupId, string groupGalleryId, UpdateGroupGalleryRequest? updateGroupGalleryRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Group Gallery
        /// </summary>
        /// <remarks>
        /// Updates a gallery for a Group.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="updateGroupGalleryRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupGallery)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupGallery>> UpdateGroupGalleryWithHttpInfoAsync(string groupId, string groupGalleryId, UpdateGroupGalleryRequest? updateGroupGalleryRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Group Member
        /// </summary>
        /// <remarks>
        /// Updates a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateGroupMemberRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMember</returns>
        System.Threading.Tasks.Task<GroupMember> UpdateGroupMemberAsync(string groupId, string userId, UpdateGroupMemberRequest? updateGroupMemberRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Group Member
        /// </summary>
        /// <remarks>
        /// Updates a Group Member
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateGroupMemberRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMember)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupMember>> UpdateGroupMemberWithHttpInfoAsync(string groupId, string userId, UpdateGroupMemberRequest? updateGroupMemberRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Edits a Group post
        /// </summary>
        /// <remarks>
        /// Edits a Group post
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupPost</returns>
        System.Threading.Tasks.Task<GroupPost> UpdateGroupPostAsync(string groupId, string notificationId, CreateGroupPostRequest createGroupPostRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Edits a Group post
        /// </summary>
        /// <remarks>
        /// Edits a Group post
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupPost)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupPost>> UpdateGroupPostWithHttpInfoAsync(string groupId, string notificationId, CreateGroupPostRequest createGroupPostRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Group Representation
        /// </summary>
        /// <remarks>
        /// Updates whether the user is representing the group.  When &#x60;isRepresenting&#x60; is set to &#x60;true&#x60;, this flag will be set to &#x60;false&#x60; for all other groups
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRepresentationRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> UpdateGroupRepresentationAsync(string groupId, UpdateGroupRepresentationRequest updateGroupRepresentationRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Group Representation
        /// </summary>
        /// <remarks>
        /// Updates whether the user is representing the group.  When &#x60;isRepresenting&#x60; is set to &#x60;true&#x60;, this flag will be set to &#x60;false&#x60; for all other groups
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRepresentationRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> UpdateGroupRepresentationWithHttpInfoAsync(string groupId, UpdateGroupRepresentationRequest updateGroupRepresentationRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Group Role
        /// </summary>
        /// <remarks>
        /// Updates a group role by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="updateGroupRoleRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupRole&gt;</returns>
        System.Threading.Tasks.Task<List<GroupRole>> UpdateGroupRoleAsync(string groupId, string groupRoleId, UpdateGroupRoleRequest? updateGroupRoleRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Group Role
        /// </summary>
        /// <remarks>
        /// Updates a group role by ID.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="updateGroupRoleRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupRole&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupRole>>> UpdateGroupRoleWithHttpInfoAsync(string groupId, string groupRoleId, UpdateGroupRoleRequest? updateGroupRoleRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Sets the group&#39;s nameplate image and its anchor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="nameplateAnchor"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupNameplate</returns>
        System.Threading.Tasks.Task<GroupNameplate> UploadGroupNameplateImageAsync(string groupId, FileParameter file, GroupNameplateAnchor? nameplateAnchor = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload Group Nameplate Image
        /// </summary>
        /// <remarks>
        /// Sets the group&#39;s nameplate image and its anchor.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="nameplateAnchor"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupNameplate)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupNameplate>> UploadGroupNameplateImageWithHttpInfoAsync(string groupId, FileParameter file, GroupNameplateAnchor? nameplateAnchor = default, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IGroupsApi : IGroupsApiSync, IGroupsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class GroupsApi : IDisposable, IGroupsApi
    {
        private VRChat.API.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public GroupsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public GroupsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="GroupsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public GroupsApi(VRChat.API.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="GroupsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public GroupsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupsApi"/> class.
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
        public GroupsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="GroupsApi"/> class using Configuration object.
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
        public GroupsApi(HttpClient client, VRChat.API.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="GroupsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public GroupsApi(VRChat.API.Client.ISynchronousClient client, VRChat.API.Client.IAsynchronousClient asyncClient, VRChat.API.Client.IReadableConfiguration configuration)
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
        /// Add Group Gallery Image Adds an image to a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="addGroupGalleryImageRequest"></param>
        /// <returns>GroupGalleryImage</returns>
        public GroupGalleryImage AddGroupGalleryImage(string groupId, string groupGalleryId, AddGroupGalleryImageRequest addGroupGalleryImageRequest)
        {
            VRChat.API.Client.ApiResponse<GroupGalleryImage> localVarResponse = AddGroupGalleryImageWithHttpInfo(groupId, groupGalleryId, addGroupGalleryImageRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddGroupGalleryImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add Group Gallery Image Adds an image to a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="addGroupGalleryImageRequest"></param>
        /// <returns>ApiResponse of GroupGalleryImage</returns>
        public VRChat.API.Client.ApiResponse<GroupGalleryImage> AddGroupGalleryImageWithHttpInfo(string groupId, string groupGalleryId, AddGroupGalleryImageRequest addGroupGalleryImageRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->AddGroupGalleryImage");

            // verify the required parameter 'groupGalleryId' is set
            if (groupGalleryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryId' when calling GroupsApi->AddGroupGalleryImage");

            // verify the required parameter 'addGroupGalleryImageRequest' is set
            if (addGroupGalleryImageRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'addGroupGalleryImageRequest' when calling GroupsApi->AddGroupGalleryImage");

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
            localVarRequestOptions.PathParameters.Add("groupGalleryId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryId)); // path parameter
            localVarRequestOptions.Data = addGroupGalleryImageRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<GroupGalleryImage>("/groups/{groupId}/galleries/{groupGalleryId}/images", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupGalleryImage>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupGalleryImage), ex.Message);
            }
        }

        /// <summary>
        /// Add Group Gallery Image Adds an image to a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="addGroupGalleryImageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupGalleryImage</returns>
        public async System.Threading.Tasks.Task<GroupGalleryImage> AddGroupGalleryImageAsync(string groupId, string groupGalleryId, AddGroupGalleryImageRequest addGroupGalleryImageRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupGalleryImage> localVarResponse = await AddGroupGalleryImageWithHttpInfoAsync(groupId, groupGalleryId, addGroupGalleryImageRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddGroupGalleryImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add Group Gallery Image Adds an image to a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="addGroupGalleryImageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupGalleryImage)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupGalleryImage>> AddGroupGalleryImageWithHttpInfoAsync(string groupId, string groupGalleryId, AddGroupGalleryImageRequest addGroupGalleryImageRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->AddGroupGalleryImage");

            // verify the required parameter 'groupGalleryId' is set
            if (groupGalleryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryId' when calling GroupsApi->AddGroupGalleryImage");

            // verify the required parameter 'addGroupGalleryImageRequest' is set
            if (addGroupGalleryImageRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'addGroupGalleryImageRequest' when calling GroupsApi->AddGroupGalleryImage");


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
            localVarRequestOptions.PathParameters.Add("groupGalleryId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryId)); // path parameter
            localVarRequestOptions.Data = addGroupGalleryImageRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<GroupGalleryImage>("/groups/{groupId}/galleries/{groupGalleryId}/images", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupGalleryImage>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupGalleryImage), ex.Message);
            }
        }

        /// <summary>
        /// Add Role to GroupMember Adds a Role to a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>List&lt;string&gt;</returns>
        public List<string> AddGroupMemberRole(string groupId, string userId, string groupRoleId)
        {
            VRChat.API.Client.ApiResponse<List<string>> localVarResponse = AddGroupMemberRoleWithHttpInfo(groupId, userId, groupRoleId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddGroupMemberRole", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add Role to GroupMember Adds a Role to a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<string>> AddGroupMemberRoleWithHttpInfo(string groupId, string userId, string groupRoleId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->AddGroupMemberRole");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->AddGroupMemberRole");

            // verify the required parameter 'groupRoleId' is set
            if (groupRoleId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupRoleId' when calling GroupsApi->AddGroupMemberRole");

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
            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("groupRoleId", VRChat.API.Client.ClientUtils.ParameterToString(groupRoleId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<List<string>>("/groups/{groupId}/members/{userId}/roles/{groupRoleId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<string>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<string>), ex.Message);
            }
        }

        /// <summary>
        /// Add Role to GroupMember Adds a Role to a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        public async System.Threading.Tasks.Task<List<string>> AddGroupMemberRoleAsync(string groupId, string userId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<string>> localVarResponse = await AddGroupMemberRoleWithHttpInfoAsync(groupId, userId, groupRoleId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddGroupMemberRole", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add Role to GroupMember Adds a Role to a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<string>>> AddGroupMemberRoleWithHttpInfoAsync(string groupId, string userId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->AddGroupMemberRole");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->AddGroupMemberRole");

            // verify the required parameter 'groupRoleId' is set
            if (groupRoleId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupRoleId' when calling GroupsApi->AddGroupMemberRole");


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
            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("groupRoleId", VRChat.API.Client.ClientUtils.ParameterToString(groupRoleId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<List<string>>("/groups/{groupId}/members/{userId}/roles/{groupRoleId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<string>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<string>), ex.Message);
            }
        }

        /// <summary>
        /// Create a post in a Group Create a post in a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <returns>GroupPost</returns>
        public GroupPost AddGroupPost(string groupId, CreateGroupPostRequest createGroupPostRequest)
        {
            VRChat.API.Client.ApiResponse<GroupPost> localVarResponse = AddGroupPostWithHttpInfo(groupId, createGroupPostRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddGroupPost", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a post in a Group Create a post in a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <returns>ApiResponse of GroupPost</returns>
        public VRChat.API.Client.ApiResponse<GroupPost> AddGroupPostWithHttpInfo(string groupId, CreateGroupPostRequest createGroupPostRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->AddGroupPost");

            // verify the required parameter 'createGroupPostRequest' is set
            if (createGroupPostRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupPostRequest' when calling GroupsApi->AddGroupPost");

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
            localVarRequestOptions.Data = createGroupPostRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<GroupPost>("/groups/{groupId}/posts", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupPost>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupPost), ex.Message);
            }
        }

        /// <summary>
        /// Create a post in a Group Create a post in a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupPost</returns>
        public async System.Threading.Tasks.Task<GroupPost> AddGroupPostAsync(string groupId, CreateGroupPostRequest createGroupPostRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupPost> localVarResponse = await AddGroupPostWithHttpInfoAsync(groupId, createGroupPostRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddGroupPost", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a post in a Group Create a post in a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupPost)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupPost>> AddGroupPostWithHttpInfoAsync(string groupId, CreateGroupPostRequest createGroupPostRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->AddGroupPost");

            // verify the required parameter 'createGroupPostRequest' is set
            if (createGroupPostRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupPostRequest' when calling GroupsApi->AddGroupPost");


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
            localVarRequestOptions.Data = createGroupPostRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<GroupPost>("/groups/{groupId}/posts", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupPost>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupPost), ex.Message);
            }
        }

        /// <summary>
        /// Ban Group Member Bans a user from a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="banGroupMemberRequest"></param>
        /// <returns>GroupMember</returns>
        public GroupMember BanGroupMember(string groupId, BanGroupMemberRequest banGroupMemberRequest)
        {
            VRChat.API.Client.ApiResponse<GroupMember> localVarResponse = BanGroupMemberWithHttpInfo(groupId, banGroupMemberRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BanGroupMember", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Ban Group Member Bans a user from a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="banGroupMemberRequest"></param>
        /// <returns>ApiResponse of GroupMember</returns>
        public VRChat.API.Client.ApiResponse<GroupMember> BanGroupMemberWithHttpInfo(string groupId, BanGroupMemberRequest banGroupMemberRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->BanGroupMember");

            // verify the required parameter 'banGroupMemberRequest' is set
            if (banGroupMemberRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'banGroupMemberRequest' when calling GroupsApi->BanGroupMember");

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
            localVarRequestOptions.Data = banGroupMemberRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<GroupMember>("/groups/{groupId}/bans", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMember>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMember), ex.Message);
            }
        }

        /// <summary>
        /// Ban Group Member Bans a user from a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="banGroupMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMember</returns>
        public async System.Threading.Tasks.Task<GroupMember> BanGroupMemberAsync(string groupId, BanGroupMemberRequest banGroupMemberRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupMember> localVarResponse = await BanGroupMemberWithHttpInfoAsync(groupId, banGroupMemberRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BanGroupMember", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Ban Group Member Bans a user from a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="banGroupMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMember)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupMember>> BanGroupMemberWithHttpInfoAsync(string groupId, BanGroupMemberRequest banGroupMemberRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->BanGroupMember");

            // verify the required parameter 'banGroupMemberRequest' is set
            if (banGroupMemberRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'banGroupMemberRequest' when calling GroupsApi->BanGroupMember");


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
            localVarRequestOptions.Data = banGroupMemberRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<GroupMember>("/groups/{groupId}/bans", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMember>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMember), ex.Message);
            }
        }

        /// <summary>
        /// Block Group Blocks a Group for the current user. To unblock a group, call kickGroupMember (DELETE /groups/{groupId}/members/{userId}).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>Success</returns>
        public Success BlockGroup(string groupId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = BlockGroupWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BlockGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Block Group Blocks a Group for the current user. To unblock a group, call kickGroupMember (DELETE /groups/{groupId}/members/{userId}).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> BlockGroupWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->BlockGroup");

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
                var localVarResponse = this.Client.Post<Success>("/groups/{groupId}/block", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Block Group Blocks a Group for the current user. To unblock a group, call kickGroupMember (DELETE /groups/{groupId}/members/{userId}).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> BlockGroupAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await BlockGroupWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BlockGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Block Group Blocks a Group for the current user. To unblock a group, call kickGroupMember (DELETE /groups/{groupId}/members/{userId}).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> BlockGroupWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->BlockGroup");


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
                var localVarResponse = await this.AsynchronousClient.PostAsync<Success>("/groups/{groupId}/block", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Cancel Group Join Request Cancels a request sent to join the group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns></returns>
        public void CancelGroupRequest(string groupId)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = CancelGroupRequestWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CancelGroupRequest", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Cancel Group Join Request Cancels a request sent to join the group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> CancelGroupRequestWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CancelGroupRequest");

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
                var localVarResponse = this.Client.Delete<Object>("/groups/{groupId}/requests", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Cancel Group Join Request Cancels a request sent to join the group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task CancelGroupRequestAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await CancelGroupRequestWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CancelGroupRequest", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Cancel Group Join Request Cancels a request sent to join the group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> CancelGroupRequestWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CancelGroupRequest");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/groups/{groupId}/requests", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Cancel Group Transfer Cancel a Group Transfer.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>Success</returns>
        public Success CancelGroupTransfer(string groupId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = CancelGroupTransferWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CancelGroupTransfer", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Cancel Group Transfer Cancel a Group Transfer.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> CancelGroupTransferWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CancelGroupTransfer");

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
                var localVarResponse = this.Client.Delete<Success>("/groups/{groupId}/transfer", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Cancel Group Transfer Cancel a Group Transfer.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> CancelGroupTransferAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await CancelGroupTransferWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CancelGroupTransfer", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Cancel Group Transfer Cancel a Group Transfer.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> CancelGroupTransferWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CancelGroupTransfer");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/groups/{groupId}/transfer", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Create Group Creates a Group and returns a Group object. **Requires VRC+ Subscription.**
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest"></param>
        /// <returns>Group</returns>
        public Group CreateGroup(CreateGroupRequest createGroupRequest)
        {
            VRChat.API.Client.ApiResponse<Group> localVarResponse = CreateGroupWithHttpInfo(createGroupRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create Group Creates a Group and returns a Group object. **Requires VRC+ Subscription.**
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest"></param>
        /// <returns>ApiResponse of Group</returns>
        public VRChat.API.Client.ApiResponse<Group> CreateGroupWithHttpInfo(CreateGroupRequest createGroupRequest)
        {
            // verify the required parameter 'createGroupRequest' is set
            if (createGroupRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupRequest' when calling GroupsApi->CreateGroup");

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

            localVarRequestOptions.Data = createGroupRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<Group>("/groups", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Group>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Group), ex.Message);
            }
        }

        /// <summary>
        /// Create Group Creates a Group and returns a Group object. **Requires VRC+ Subscription.**
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Group</returns>
        public async System.Threading.Tasks.Task<Group> CreateGroupAsync(CreateGroupRequest createGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Group> localVarResponse = await CreateGroupWithHttpInfoAsync(createGroupRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create Group Creates a Group and returns a Group object. **Requires VRC+ Subscription.**
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Group)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Group>> CreateGroupWithHttpInfoAsync(CreateGroupRequest createGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createGroupRequest' is set
            if (createGroupRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupRequest' when calling GroupsApi->CreateGroup");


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

            localVarRequestOptions.Data = createGroupRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<Group>("/groups", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Group>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Group), ex.Message);
            }
        }

        /// <summary>
        /// Create Group Announcement Creates an Announcement for a Group. Warning: This will also remove all announcements. To make proper announcements, use the posts endpoint instead
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupAnnouncementRequest"></param>
        /// <returns>GroupAnnouncement</returns>
        public GroupAnnouncement CreateGroupAnnouncement(string groupId, CreateGroupAnnouncementRequest createGroupAnnouncementRequest)
        {
            VRChat.API.Client.ApiResponse<GroupAnnouncement> localVarResponse = CreateGroupAnnouncementWithHttpInfo(groupId, createGroupAnnouncementRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupAnnouncement", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create Group Announcement Creates an Announcement for a Group. Warning: This will also remove all announcements. To make proper announcements, use the posts endpoint instead
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupAnnouncementRequest"></param>
        /// <returns>ApiResponse of GroupAnnouncement</returns>
        public VRChat.API.Client.ApiResponse<GroupAnnouncement> CreateGroupAnnouncementWithHttpInfo(string groupId, CreateGroupAnnouncementRequest createGroupAnnouncementRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CreateGroupAnnouncement");

            // verify the required parameter 'createGroupAnnouncementRequest' is set
            if (createGroupAnnouncementRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupAnnouncementRequest' when calling GroupsApi->CreateGroupAnnouncement");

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
            localVarRequestOptions.Data = createGroupAnnouncementRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<GroupAnnouncement>("/groups/{groupId}/announcement", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupAnnouncement>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupAnnouncement), ex.Message);
            }
        }

        /// <summary>
        /// Create Group Announcement Creates an Announcement for a Group. Warning: This will also remove all announcements. To make proper announcements, use the posts endpoint instead
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupAnnouncementRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupAnnouncement</returns>
        public async System.Threading.Tasks.Task<GroupAnnouncement> CreateGroupAnnouncementAsync(string groupId, CreateGroupAnnouncementRequest createGroupAnnouncementRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupAnnouncement> localVarResponse = await CreateGroupAnnouncementWithHttpInfoAsync(groupId, createGroupAnnouncementRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupAnnouncement", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create Group Announcement Creates an Announcement for a Group. Warning: This will also remove all announcements. To make proper announcements, use the posts endpoint instead
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupAnnouncementRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupAnnouncement)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupAnnouncement>> CreateGroupAnnouncementWithHttpInfoAsync(string groupId, CreateGroupAnnouncementRequest createGroupAnnouncementRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CreateGroupAnnouncement");

            // verify the required parameter 'createGroupAnnouncementRequest' is set
            if (createGroupAnnouncementRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupAnnouncementRequest' when calling GroupsApi->CreateGroupAnnouncement");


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
            localVarRequestOptions.Data = createGroupAnnouncementRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<GroupAnnouncement>("/groups/{groupId}/announcement", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupAnnouncement>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupAnnouncement), ex.Message);
            }
        }

        /// <summary>
        /// Create Group Gallery Creates a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupGalleryRequest"></param>
        /// <returns>GroupGallery</returns>
        public GroupGallery CreateGroupGallery(string groupId, CreateGroupGalleryRequest createGroupGalleryRequest)
        {
            VRChat.API.Client.ApiResponse<GroupGallery> localVarResponse = CreateGroupGalleryWithHttpInfo(groupId, createGroupGalleryRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupGallery", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create Group Gallery Creates a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupGalleryRequest"></param>
        /// <returns>ApiResponse of GroupGallery</returns>
        public VRChat.API.Client.ApiResponse<GroupGallery> CreateGroupGalleryWithHttpInfo(string groupId, CreateGroupGalleryRequest createGroupGalleryRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CreateGroupGallery");

            // verify the required parameter 'createGroupGalleryRequest' is set
            if (createGroupGalleryRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupGalleryRequest' when calling GroupsApi->CreateGroupGallery");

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
            localVarRequestOptions.Data = createGroupGalleryRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<GroupGallery>("/groups/{groupId}/galleries", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupGallery>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupGallery), ex.Message);
            }
        }

        /// <summary>
        /// Create Group Gallery Creates a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupGalleryRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupGallery</returns>
        public async System.Threading.Tasks.Task<GroupGallery> CreateGroupGalleryAsync(string groupId, CreateGroupGalleryRequest createGroupGalleryRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupGallery> localVarResponse = await CreateGroupGalleryWithHttpInfoAsync(groupId, createGroupGalleryRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupGallery", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create Group Gallery Creates a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupGalleryRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupGallery)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupGallery>> CreateGroupGalleryWithHttpInfoAsync(string groupId, CreateGroupGalleryRequest createGroupGalleryRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CreateGroupGallery");

            // verify the required parameter 'createGroupGalleryRequest' is set
            if (createGroupGalleryRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupGalleryRequest' when calling GroupsApi->CreateGroupGallery");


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
            localVarRequestOptions.Data = createGroupGalleryRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<GroupGallery>("/groups/{groupId}/galleries", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupGallery>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupGallery), ex.Message);
            }
        }

        /// <summary>
        /// Invite User to Group Sends an invite to a user to join the group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupInviteRequest"></param>
        /// <returns>Success</returns>
        public Success CreateGroupInvite(string groupId, CreateGroupInviteRequest createGroupInviteRequest)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = CreateGroupInviteWithHttpInfo(groupId, createGroupInviteRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupInvite", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Invite User to Group Sends an invite to a user to join the group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupInviteRequest"></param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> CreateGroupInviteWithHttpInfo(string groupId, CreateGroupInviteRequest createGroupInviteRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CreateGroupInvite");

            // verify the required parameter 'createGroupInviteRequest' is set
            if (createGroupInviteRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupInviteRequest' when calling GroupsApi->CreateGroupInvite");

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
            localVarRequestOptions.Data = createGroupInviteRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<Success>("/groups/{groupId}/invites", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Invite User to Group Sends an invite to a user to join the group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupInviteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> CreateGroupInviteAsync(string groupId, CreateGroupInviteRequest createGroupInviteRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await CreateGroupInviteWithHttpInfoAsync(groupId, createGroupInviteRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupInvite", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Invite User to Group Sends an invite to a user to join the group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupInviteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> CreateGroupInviteWithHttpInfoAsync(string groupId, CreateGroupInviteRequest createGroupInviteRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CreateGroupInvite");

            // verify the required parameter 'createGroupInviteRequest' is set
            if (createGroupInviteRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupInviteRequest' when calling GroupsApi->CreateGroupInvite");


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
            localVarRequestOptions.Data = createGroupInviteRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<Success>("/groups/{groupId}/invites", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Create GroupRole Create a Group role.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupRoleRequest"></param>
        /// <returns>GroupRole</returns>
        public GroupRole CreateGroupRole(string groupId, CreateGroupRoleRequest createGroupRoleRequest)
        {
            VRChat.API.Client.ApiResponse<GroupRole> localVarResponse = CreateGroupRoleWithHttpInfo(groupId, createGroupRoleRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupRole", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create GroupRole Create a Group role.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupRoleRequest"></param>
        /// <returns>ApiResponse of GroupRole</returns>
        public VRChat.API.Client.ApiResponse<GroupRole> CreateGroupRoleWithHttpInfo(string groupId, CreateGroupRoleRequest createGroupRoleRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CreateGroupRole");

            // verify the required parameter 'createGroupRoleRequest' is set
            if (createGroupRoleRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupRoleRequest' when calling GroupsApi->CreateGroupRole");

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
            localVarRequestOptions.Data = createGroupRoleRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<GroupRole>("/groups/{groupId}/roles", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupRole>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupRole), ex.Message);
            }
        }

        /// <summary>
        /// Create GroupRole Create a Group role.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupRoleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupRole</returns>
        public async System.Threading.Tasks.Task<GroupRole> CreateGroupRoleAsync(string groupId, CreateGroupRoleRequest createGroupRoleRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupRole> localVarResponse = await CreateGroupRoleWithHttpInfoAsync(groupId, createGroupRoleRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupRole", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create GroupRole Create a Group role.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="createGroupRoleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupRole)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupRole>> CreateGroupRoleWithHttpInfoAsync(string groupId, CreateGroupRoleRequest createGroupRoleRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->CreateGroupRole");

            // verify the required parameter 'createGroupRoleRequest' is set
            if (createGroupRoleRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupRoleRequest' when calling GroupsApi->CreateGroupRole");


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
            localVarRequestOptions.Data = createGroupRoleRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<GroupRole>("/groups/{groupId}/roles", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupRole>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupRole), ex.Message);
            }
        }

        /// <summary>
        /// Decline Invite from Group Declines an invite to the user from a group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="declineGroupInviteRequest"> (optional)</param>
        /// <returns>Success</returns>
        public Success DeclineGroupInvite(string groupId, DeclineGroupInviteRequest? declineGroupInviteRequest = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeclineGroupInviteWithHttpInfo(groupId, declineGroupInviteRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeclineGroupInvite", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Decline Invite from Group Declines an invite to the user from a group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="declineGroupInviteRequest"> (optional)</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeclineGroupInviteWithHttpInfo(string groupId, DeclineGroupInviteRequest? declineGroupInviteRequest = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeclineGroupInvite");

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
            localVarRequestOptions.Data = declineGroupInviteRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<Success>("/groups/{groupId}/invites", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Decline Invite from Group Declines an invite to the user from a group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="declineGroupInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeclineGroupInviteAsync(string groupId, DeclineGroupInviteRequest? declineGroupInviteRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeclineGroupInviteWithHttpInfoAsync(groupId, declineGroupInviteRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeclineGroupInvite", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Decline Invite from Group Declines an invite to the user from a group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="declineGroupInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeclineGroupInviteWithHttpInfoAsync(string groupId, DeclineGroupInviteRequest? declineGroupInviteRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeclineGroupInvite");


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
            localVarRequestOptions.Data = declineGroupInviteRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<Success>("/groups/{groupId}/invites", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Deletes a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="hardDelete"> (optional)</param>
        /// <returns>Success</returns>
        public Success DeleteGroup(string groupId, bool? hardDelete = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteGroupWithHttpInfo(groupId, hardDelete);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Deletes a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="hardDelete"> (optional)</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteGroupWithHttpInfo(string groupId, bool? hardDelete = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroup");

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
            if (hardDelete != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "hardDelete", hardDelete));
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
                var localVarResponse = this.Client.Delete<Success>("/groups/{groupId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Deletes a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="hardDelete"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteGroupAsync(string groupId, bool? hardDelete = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteGroupWithHttpInfoAsync(groupId, hardDelete, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Deletes a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="hardDelete"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteGroupWithHttpInfoAsync(string groupId, bool? hardDelete = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroup");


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
            if (hardDelete != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "hardDelete", hardDelete));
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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/groups/{groupId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Announcement Deletes the announcement for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>Success</returns>
        public Success DeleteGroupAnnouncement(string groupId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteGroupAnnouncementWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupAnnouncement", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Announcement Deletes the announcement for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteGroupAnnouncementWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupAnnouncement");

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
                var localVarResponse = this.Client.Delete<Success>("/groups/{groupId}/announcement", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Announcement Deletes the announcement for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteGroupAnnouncementAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteGroupAnnouncementWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupAnnouncement", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Announcement Deletes the announcement for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteGroupAnnouncementWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupAnnouncement");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/groups/{groupId}/announcement", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Gallery Deletes a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <returns>Success</returns>
        public Success DeleteGroupGallery(string groupId, string groupGalleryId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteGroupGalleryWithHttpInfo(groupId, groupGalleryId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupGallery", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Gallery Deletes a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteGroupGalleryWithHttpInfo(string groupId, string groupGalleryId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupGallery");

            // verify the required parameter 'groupGalleryId' is set
            if (groupGalleryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryId' when calling GroupsApi->DeleteGroupGallery");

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
            localVarRequestOptions.PathParameters.Add("groupGalleryId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<Success>("/groups/{groupId}/galleries/{groupGalleryId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Gallery Deletes a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteGroupGalleryAsync(string groupId, string groupGalleryId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteGroupGalleryWithHttpInfoAsync(groupId, groupGalleryId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupGallery", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Gallery Deletes a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteGroupGalleryWithHttpInfoAsync(string groupId, string groupGalleryId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupGallery");

            // verify the required parameter 'groupGalleryId' is set
            if (groupGalleryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryId' when calling GroupsApi->DeleteGroupGallery");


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
            localVarRequestOptions.PathParameters.Add("groupGalleryId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/groups/{groupId}/galleries/{groupGalleryId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Gallery Image Deletes an image from a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="groupGalleryImageId">Must be a valid group gallery image ID.</param>
        /// <returns>Success</returns>
        public Success DeleteGroupGalleryImage(string groupId, string groupGalleryId, string groupGalleryImageId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteGroupGalleryImageWithHttpInfo(groupId, groupGalleryId, groupGalleryImageId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupGalleryImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Gallery Image Deletes an image from a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="groupGalleryImageId">Must be a valid group gallery image ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteGroupGalleryImageWithHttpInfo(string groupId, string groupGalleryId, string groupGalleryImageId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupGalleryImage");

            // verify the required parameter 'groupGalleryId' is set
            if (groupGalleryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryId' when calling GroupsApi->DeleteGroupGalleryImage");

            // verify the required parameter 'groupGalleryImageId' is set
            if (groupGalleryImageId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryImageId' when calling GroupsApi->DeleteGroupGalleryImage");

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
            localVarRequestOptions.PathParameters.Add("groupGalleryId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryId)); // path parameter
            localVarRequestOptions.PathParameters.Add("groupGalleryImageId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryImageId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<Success>("/groups/{groupId}/galleries/{groupGalleryId}/images/{groupGalleryImageId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Gallery Image Deletes an image from a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="groupGalleryImageId">Must be a valid group gallery image ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteGroupGalleryImageAsync(string groupId, string groupGalleryId, string groupGalleryImageId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteGroupGalleryImageWithHttpInfoAsync(groupId, groupGalleryId, groupGalleryImageId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupGalleryImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Gallery Image Deletes an image from a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="groupGalleryImageId">Must be a valid group gallery image ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteGroupGalleryImageWithHttpInfoAsync(string groupId, string groupGalleryId, string groupGalleryImageId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupGalleryImage");

            // verify the required parameter 'groupGalleryId' is set
            if (groupGalleryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryId' when calling GroupsApi->DeleteGroupGalleryImage");

            // verify the required parameter 'groupGalleryImageId' is set
            if (groupGalleryImageId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryImageId' when calling GroupsApi->DeleteGroupGalleryImage");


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
            localVarRequestOptions.PathParameters.Add("groupGalleryId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryId)); // path parameter
            localVarRequestOptions.PathParameters.Add("groupGalleryImageId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryImageId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/groups/{groupId}/galleries/{groupGalleryId}/images/{groupGalleryImageId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete User Invite Deletes an Group invite sent to a User
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>Success</returns>
        public Success DeleteGroupInvite(string groupId, string userId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteGroupInviteWithHttpInfo(groupId, userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupInvite", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete User Invite Deletes an Group invite sent to a User
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteGroupInviteWithHttpInfo(string groupId, string userId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupInvite");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->DeleteGroupInvite");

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
                var localVarResponse = this.Client.Delete<Success>("/groups/{groupId}/invites/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete User Invite Deletes an Group invite sent to a User
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteGroupInviteAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteGroupInviteWithHttpInfoAsync(groupId, userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupInvite", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete User Invite Deletes an Group invite sent to a User
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteGroupInviteWithHttpInfoAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupInvite");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->DeleteGroupInvite");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/groups/{groupId}/invites/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Nameplate Image Removes the group&#39;s nameplate image and resets its anchor to &#x60;centered&#x60;. A group without one answers the same.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>GroupNameplate</returns>
        public GroupNameplate DeleteGroupNameplateImage(string groupId)
        {
            VRChat.API.Client.ApiResponse<GroupNameplate> localVarResponse = DeleteGroupNameplateImageWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupNameplateImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Nameplate Image Removes the group&#39;s nameplate image and resets its anchor to &#x60;centered&#x60;. A group without one answers the same.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of GroupNameplate</returns>
        public VRChat.API.Client.ApiResponse<GroupNameplate> DeleteGroupNameplateImageWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupNameplateImage");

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
                var localVarResponse = this.Client.Delete<GroupNameplate>("/groups/{groupId}/nameplate/image", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupNameplate>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupNameplate), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Nameplate Image Removes the group&#39;s nameplate image and resets its anchor to &#x60;centered&#x60;. A group without one answers the same.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupNameplate</returns>
        public async System.Threading.Tasks.Task<GroupNameplate> DeleteGroupNameplateImageAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupNameplate> localVarResponse = await DeleteGroupNameplateImageWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupNameplateImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Nameplate Image Removes the group&#39;s nameplate image and resets its anchor to &#x60;centered&#x60;. A group without one answers the same.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupNameplate)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupNameplate>> DeleteGroupNameplateImageWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupNameplateImage");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<GroupNameplate>("/groups/{groupId}/nameplate/image", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupNameplate>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupNameplate), ex.Message);
            }
        }

        /// <summary>
        /// Delete a Group post Delete a Group post
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>Success</returns>
        public Success DeleteGroupPost(string groupId, string notificationId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteGroupPostWithHttpInfo(groupId, notificationId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupPost", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a Group post Delete a Group post
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteGroupPostWithHttpInfo(string groupId, string notificationId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupPost");

            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling GroupsApi->DeleteGroupPost");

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
                var localVarResponse = this.Client.Delete<Success>("/groups/{groupId}/posts/{notificationId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete a Group post Delete a Group post
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteGroupPostAsync(string groupId, string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteGroupPostWithHttpInfoAsync(groupId, notificationId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupPost", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a Group post Delete a Group post
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteGroupPostWithHttpInfoAsync(string groupId, string notificationId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupPost");

            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling GroupsApi->DeleteGroupPost");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/groups/{groupId}/posts/{notificationId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Role Deletes a Group Role by ID and returns the remaining roles.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>List&lt;GroupRole&gt;</returns>
        public List<GroupRole> DeleteGroupRole(string groupId, string groupRoleId)
        {
            VRChat.API.Client.ApiResponse<List<GroupRole>> localVarResponse = DeleteGroupRoleWithHttpInfo(groupId, groupRoleId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupRole", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Role Deletes a Group Role by ID and returns the remaining roles.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>ApiResponse of List&lt;GroupRole&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<GroupRole>> DeleteGroupRoleWithHttpInfo(string groupId, string groupRoleId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupRole");

            // verify the required parameter 'groupRoleId' is set
            if (groupRoleId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupRoleId' when calling GroupsApi->DeleteGroupRole");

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
            localVarRequestOptions.PathParameters.Add("groupRoleId", VRChat.API.Client.ClientUtils.ParameterToString(groupRoleId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<List<GroupRole>>("/groups/{groupId}/roles/{groupRoleId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupRole>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupRole>), ex.Message);
            }
        }

        /// <summary>
        /// Delete Group Role Deletes a Group Role by ID and returns the remaining roles.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupRole&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupRole>> DeleteGroupRoleAsync(string groupId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupRole>> localVarResponse = await DeleteGroupRoleWithHttpInfoAsync(groupId, groupRoleId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupRole", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Group Role Deletes a Group Role by ID and returns the remaining roles.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupRole&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<GroupRole>>> DeleteGroupRoleWithHttpInfoAsync(string groupId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupRole");

            // verify the required parameter 'groupRoleId' is set
            if (groupRoleId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupRoleId' when calling GroupsApi->DeleteGroupRole");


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
            localVarRequestOptions.PathParameters.Add("groupRoleId", VRChat.API.Client.ClientUtils.ParameterToString(groupRoleId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<List<GroupRole>>("/groups/{groupId}/roles/{groupRoleId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupRole>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupRole>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group by ID Returns a single Group by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="includeRoles">Include roles for the Group object. Defaults to false. (optional)</param>
        /// <param name="purpose"> (optional)</param>
        /// <returns>Group</returns>
        public Group GetGroup(string groupId, bool? includeRoles = default, string? purpose = default)
        {
            VRChat.API.Client.ApiResponse<Group> localVarResponse = GetGroupWithHttpInfo(groupId, includeRoles, purpose);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group by ID Returns a single Group by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="includeRoles">Include roles for the Group object. Defaults to false. (optional)</param>
        /// <param name="purpose"> (optional)</param>
        /// <returns>ApiResponse of Group</returns>
        public VRChat.API.Client.ApiResponse<Group> GetGroupWithHttpInfo(string groupId, bool? includeRoles = default, string? purpose = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroup");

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
            if (includeRoles != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "includeRoles", includeRoles));
            }
            if (purpose != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "purpose", purpose));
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
                var localVarResponse = this.Client.Get<Group>("/groups/{groupId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Group>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Group), ex.Message);
            }
        }

        /// <summary>
        /// Get Group by ID Returns a single Group by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="includeRoles">Include roles for the Group object. Defaults to false. (optional)</param>
        /// <param name="purpose"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Group</returns>
        public async System.Threading.Tasks.Task<Group> GetGroupAsync(string groupId, bool? includeRoles = default, string? purpose = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Group> localVarResponse = await GetGroupWithHttpInfoAsync(groupId, includeRoles, purpose, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group by ID Returns a single Group by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="includeRoles">Include roles for the Group object. Defaults to false. (optional)</param>
        /// <param name="purpose"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Group)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Group>> GetGroupWithHttpInfoAsync(string groupId, bool? includeRoles = default, string? purpose = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroup");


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
            if (includeRoles != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "includeRoles", includeRoles));
            }
            if (purpose != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "purpose", purpose));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<Group>("/groups/{groupId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Group>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Group), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Announcement Returns the announcement for a Group. If no announcement has been made, then it returns **empty object**. If an announcement exists, then it will always return all fields except &#x60;imageId&#x60; and &#x60;imageUrl&#x60; which may be null.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>GroupAnnouncement</returns>
        public GroupAnnouncement GetGroupAnnouncements(string groupId)
        {
            VRChat.API.Client.ApiResponse<GroupAnnouncement> localVarResponse = GetGroupAnnouncementsWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupAnnouncements", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Announcement Returns the announcement for a Group. If no announcement has been made, then it returns **empty object**. If an announcement exists, then it will always return all fields except &#x60;imageId&#x60; and &#x60;imageUrl&#x60; which may be null.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of GroupAnnouncement</returns>
        public VRChat.API.Client.ApiResponse<GroupAnnouncement> GetGroupAnnouncementsWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupAnnouncements");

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
                var localVarResponse = this.Client.Get<GroupAnnouncement>("/groups/{groupId}/announcement", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupAnnouncement>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupAnnouncement), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Announcement Returns the announcement for a Group. If no announcement has been made, then it returns **empty object**. If an announcement exists, then it will always return all fields except &#x60;imageId&#x60; and &#x60;imageUrl&#x60; which may be null.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupAnnouncement</returns>
        public async System.Threading.Tasks.Task<GroupAnnouncement> GetGroupAnnouncementsAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupAnnouncement> localVarResponse = await GetGroupAnnouncementsWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupAnnouncements", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Announcement Returns the announcement for a Group. If no announcement has been made, then it returns **empty object**. If an announcement exists, then it will always return all fields except &#x60;imageId&#x60; and &#x60;imageUrl&#x60; which may be null.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupAnnouncement)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupAnnouncement>> GetGroupAnnouncementsWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupAnnouncements");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<GroupAnnouncement>("/groups/{groupId}/announcement", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupAnnouncement>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupAnnouncement), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Audit Log Entry Types Returns a list of audit log entry types for which the group has entries.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>List&lt;string&gt;</returns>
        public List<string> GetGroupAuditLogEntryTypes(string groupId)
        {
            VRChat.API.Client.ApiResponse<List<string>> localVarResponse = GetGroupAuditLogEntryTypesWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupAuditLogEntryTypes", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Audit Log Entry Types Returns a list of audit log entry types for which the group has entries.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<string>> GetGroupAuditLogEntryTypesWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupAuditLogEntryTypes");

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
                var localVarResponse = this.Client.Get<List<string>>("/groups/{groupId}/auditLogTypes", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<string>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<string>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Audit Log Entry Types Returns a list of audit log entry types for which the group has entries.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        public async System.Threading.Tasks.Task<List<string>> GetGroupAuditLogEntryTypesAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<string>> localVarResponse = await GetGroupAuditLogEntryTypesWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupAuditLogEntryTypes", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Audit Log Entry Types Returns a list of audit log entry types for which the group has entries.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<string>>> GetGroupAuditLogEntryTypesWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupAuditLogEntryTypes");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<string>>("/groups/{groupId}/auditLogTypes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<string>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<string>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Audit Logs Returns a list of audit logs for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="startDate">The start date of the search range. (optional)</param>
        /// <param name="endDate">The end date of the search range. (optional)</param>
        /// <param name="actorIds">Filter by the users who performed the action. (optional)</param>
        /// <param name="eventTypes">Filter by event type. (optional)</param>
        /// <param name="targetIds">Filter by the IDs the actions were taken on. (optional)</param>
        /// <returns>PaginatedGroupAuditLogList</returns>
        public PaginatedGroupAuditLogList GetGroupAuditLogs(string groupId, int? n = default, int? offset = default, DateTime? startDate = default, DateTime? endDate = default, List<string>? actorIds = default, List<string>? eventTypes = default, List<string>? targetIds = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedGroupAuditLogList> localVarResponse = GetGroupAuditLogsWithHttpInfo(groupId, n, offset, startDate, endDate, actorIds, eventTypes, targetIds);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupAuditLogs", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Audit Logs Returns a list of audit logs for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="startDate">The start date of the search range. (optional)</param>
        /// <param name="endDate">The end date of the search range. (optional)</param>
        /// <param name="actorIds">Filter by the users who performed the action. (optional)</param>
        /// <param name="eventTypes">Filter by event type. (optional)</param>
        /// <param name="targetIds">Filter by the IDs the actions were taken on. (optional)</param>
        /// <returns>ApiResponse of PaginatedGroupAuditLogList</returns>
        public VRChat.API.Client.ApiResponse<PaginatedGroupAuditLogList> GetGroupAuditLogsWithHttpInfo(string groupId, int? n = default, int? offset = default, DateTime? startDate = default, DateTime? endDate = default, List<string>? actorIds = default, List<string>? eventTypes = default, List<string>? targetIds = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupAuditLogs");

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
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (startDate != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "startDate", startDate));
            }
            if (endDate != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "endDate", endDate));
            }
            if (actorIds != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "actorIds", actorIds));
            }
            if (eventTypes != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "eventTypes", eventTypes));
            }
            if (targetIds != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "targetIds", targetIds));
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
                var localVarResponse = this.Client.Get<PaginatedGroupAuditLogList>("/groups/{groupId}/auditLogs", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedGroupAuditLogList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedGroupAuditLogList), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Audit Logs Returns a list of audit logs for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="startDate">The start date of the search range. (optional)</param>
        /// <param name="endDate">The end date of the search range. (optional)</param>
        /// <param name="actorIds">Filter by the users who performed the action. (optional)</param>
        /// <param name="eventTypes">Filter by event type. (optional)</param>
        /// <param name="targetIds">Filter by the IDs the actions were taken on. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PaginatedGroupAuditLogList</returns>
        public async System.Threading.Tasks.Task<PaginatedGroupAuditLogList> GetGroupAuditLogsAsync(string groupId, int? n = default, int? offset = default, DateTime? startDate = default, DateTime? endDate = default, List<string>? actorIds = default, List<string>? eventTypes = default, List<string>? targetIds = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<PaginatedGroupAuditLogList> localVarResponse = await GetGroupAuditLogsWithHttpInfoAsync(groupId, n, offset, startDate, endDate, actorIds, eventTypes, targetIds, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupAuditLogs", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Audit Logs Returns a list of audit logs for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="startDate">The start date of the search range. (optional)</param>
        /// <param name="endDate">The end date of the search range. (optional)</param>
        /// <param name="actorIds">Filter by the users who performed the action. (optional)</param>
        /// <param name="eventTypes">Filter by event type. (optional)</param>
        /// <param name="targetIds">Filter by the IDs the actions were taken on. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PaginatedGroupAuditLogList)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<PaginatedGroupAuditLogList>> GetGroupAuditLogsWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, DateTime? startDate = default, DateTime? endDate = default, List<string>? actorIds = default, List<string>? eventTypes = default, List<string>? targetIds = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupAuditLogs");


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
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (startDate != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "startDate", startDate));
            }
            if (endDate != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "endDate", endDate));
            }
            if (actorIds != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "actorIds", actorIds));
            }
            if (eventTypes != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "eventTypes", eventTypes));
            }
            if (targetIds != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "targetIds", targetIds));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<PaginatedGroupAuditLogList>("/groups/{groupId}/auditLogs", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<PaginatedGroupAuditLogList>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(PaginatedGroupAuditLogList), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Bans Returns a list of banned users for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        public List<GroupMember> GetGroupBans(string groupId, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupMember>> localVarResponse = GetGroupBansWithHttpInfo(groupId, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupBans", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Bans Returns a list of banned users for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<GroupMember>> GetGroupBansWithHttpInfo(string groupId, int? n = default, int? offset = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupBans");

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
                var localVarResponse = this.Client.Get<List<GroupMember>>("/groups/{groupId}/bans", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupMember>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupMember>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Bans Returns a list of banned users for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupMember>> GetGroupBansAsync(string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupMember>> localVarResponse = await GetGroupBansWithHttpInfoAsync(groupId, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupBans", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Bans Returns a list of banned users for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<GroupMember>>> GetGroupBansWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupBans");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<GroupMember>>("/groups/{groupId}/bans", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupMember>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupMember>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Gallery Images Returns a list of images for a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="v">Response version. &#x60;2&#x60; wraps the images in a paginated object. (optional)</param>
        /// <param name="approved">If specified, only returns images that have been approved or not approved. (optional)</param>
        /// <returns>GroupGalleryImageListResponse</returns>
        public GroupGalleryImageListResponse GetGroupGalleryImages(string groupId, string groupGalleryId, int? n = default, int? offset = default, int? v = default, bool? approved = default)
        {
            VRChat.API.Client.ApiResponse<GroupGalleryImageListResponse> localVarResponse = GetGroupGalleryImagesWithHttpInfo(groupId, groupGalleryId, n, offset, v, approved);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupGalleryImages", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Gallery Images Returns a list of images for a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="v">Response version. &#x60;2&#x60; wraps the images in a paginated object. (optional)</param>
        /// <param name="approved">If specified, only returns images that have been approved or not approved. (optional)</param>
        /// <returns>ApiResponse of GroupGalleryImageListResponse</returns>
        public VRChat.API.Client.ApiResponse<GroupGalleryImageListResponse> GetGroupGalleryImagesWithHttpInfo(string groupId, string groupGalleryId, int? n = default, int? offset = default, int? v = default, bool? approved = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupGalleryImages");

            // verify the required parameter 'groupGalleryId' is set
            if (groupGalleryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryId' when calling GroupsApi->GetGroupGalleryImages");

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
            localVarRequestOptions.PathParameters.Add("groupGalleryId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryId)); // path parameter
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (v != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "v", v));
            }
            if (approved != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "approved", approved));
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
                var localVarResponse = this.Client.Get<GroupGalleryImageListResponse>("/groups/{groupId}/galleries/{groupGalleryId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupGalleryImageListResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupGalleryImageListResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Gallery Images Returns a list of images for a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="v">Response version. &#x60;2&#x60; wraps the images in a paginated object. (optional)</param>
        /// <param name="approved">If specified, only returns images that have been approved or not approved. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupGalleryImageListResponse</returns>
        public async System.Threading.Tasks.Task<GroupGalleryImageListResponse> GetGroupGalleryImagesAsync(string groupId, string groupGalleryId, int? n = default, int? offset = default, int? v = default, bool? approved = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupGalleryImageListResponse> localVarResponse = await GetGroupGalleryImagesWithHttpInfoAsync(groupId, groupGalleryId, n, offset, v, approved, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupGalleryImages", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Gallery Images Returns a list of images for a Group gallery.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="v">Response version. &#x60;2&#x60; wraps the images in a paginated object. (optional)</param>
        /// <param name="approved">If specified, only returns images that have been approved or not approved. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupGalleryImageListResponse)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupGalleryImageListResponse>> GetGroupGalleryImagesWithHttpInfoAsync(string groupId, string groupGalleryId, int? n = default, int? offset = default, int? v = default, bool? approved = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupGalleryImages");

            // verify the required parameter 'groupGalleryId' is set
            if (groupGalleryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryId' when calling GroupsApi->GetGroupGalleryImages");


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
            localVarRequestOptions.PathParameters.Add("groupGalleryId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryId)); // path parameter
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (v != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "v", v));
            }
            if (approved != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "approved", approved));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<GroupGalleryImageListResponse>("/groups/{groupId}/galleries/{groupGalleryId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupGalleryImageListResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupGalleryImageListResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Instances Returns a list of group instances
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>List&lt;GroupInstance&gt;</returns>
        public List<GroupInstance> GetGroupInstances(string groupId)
        {
            VRChat.API.Client.ApiResponse<List<GroupInstance>> localVarResponse = GetGroupInstancesWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupInstances", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Instances Returns a list of group instances
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of List&lt;GroupInstance&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<GroupInstance>> GetGroupInstancesWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupInstances");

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
                var localVarResponse = this.Client.Get<List<GroupInstance>>("/groups/{groupId}/instances", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupInstance>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupInstance>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Instances Returns a list of group instances
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupInstance&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupInstance>> GetGroupInstancesAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupInstance>> localVarResponse = await GetGroupInstancesWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupInstances", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Instances Returns a list of group instances
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupInstance&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<GroupInstance>>> GetGroupInstancesWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupInstances");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<GroupInstance>>("/groups/{groupId}/instances", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupInstance>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupInstance>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Invites Sent Returns a list of members that have been invited to the Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        public List<GroupMember> GetGroupInvites(string groupId, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupMember>> localVarResponse = GetGroupInvitesWithHttpInfo(groupId, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupInvites", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Invites Sent Returns a list of members that have been invited to the Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<GroupMember>> GetGroupInvitesWithHttpInfo(string groupId, int? n = default, int? offset = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupInvites");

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
                var localVarResponse = this.Client.Get<List<GroupMember>>("/groups/{groupId}/invites", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupMember>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupMember>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Invites Sent Returns a list of members that have been invited to the Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupMember>> GetGroupInvitesAsync(string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupMember>> localVarResponse = await GetGroupInvitesWithHttpInfoAsync(groupId, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupInvites", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Invites Sent Returns a list of members that have been invited to the Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<GroupMember>>> GetGroupInvitesWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupInvites");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<GroupMember>>("/groups/{groupId}/invites", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupMember>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupMember>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Member Returns a GroupMember.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>GroupMember</returns>
        public GroupMember GetGroupMember(string groupId, string userId)
        {
            VRChat.API.Client.ApiResponse<GroupMember> localVarResponse = GetGroupMemberWithHttpInfo(groupId, userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupMember", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Member Returns a GroupMember.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of GroupMember</returns>
        public VRChat.API.Client.ApiResponse<GroupMember> GetGroupMemberWithHttpInfo(string groupId, string userId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->GetGroupMember");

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
                var localVarResponse = this.Client.Get<GroupMember>("/groups/{groupId}/members/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMember>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMember), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Member Returns a GroupMember.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMember</returns>
        public async System.Threading.Tasks.Task<GroupMember> GetGroupMemberAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupMember> localVarResponse = await GetGroupMemberWithHttpInfoAsync(groupId, userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupMember", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Member Returns a GroupMember.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMember)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupMember>> GetGroupMemberWithHttpInfoAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->GetGroupMember");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<GroupMember>("/groups/{groupId}/members/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMember>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMember), ex.Message);
            }
        }

        /// <summary>
        /// List Group Members Returns a List of all **other** Group Members. This endpoint will never return the user calling the endpoint. Information about the user calling the endpoint must be found in the &#x60;myMember&#x60; field of the Group object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="sort">The sort order of Group Member results (optional)</param>
        /// <param name="roleId">Only returns members with a specific groupRoleId (optional)</param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        public List<GroupMember> GetGroupMembers(string groupId, int? n = default, int? offset = default, GroupSearchSort? sort = default, string? roleId = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupMember>> localVarResponse = GetGroupMembersWithHttpInfo(groupId, n, offset, sort, roleId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupMembers", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Group Members Returns a List of all **other** Group Members. This endpoint will never return the user calling the endpoint. Information about the user calling the endpoint must be found in the &#x60;myMember&#x60; field of the Group object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="sort">The sort order of Group Member results (optional)</param>
        /// <param name="roleId">Only returns members with a specific groupRoleId (optional)</param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<GroupMember>> GetGroupMembersWithHttpInfo(string groupId, int? n = default, int? offset = default, GroupSearchSort? sort = default, string? roleId = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupMembers");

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
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (roleId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "roleId", roleId));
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
                var localVarResponse = this.Client.Get<List<GroupMember>>("/groups/{groupId}/members", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupMember>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupMember>), ex.Message);
            }
        }

        /// <summary>
        /// List Group Members Returns a List of all **other** Group Members. This endpoint will never return the user calling the endpoint. Information about the user calling the endpoint must be found in the &#x60;myMember&#x60; field of the Group object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="sort">The sort order of Group Member results (optional)</param>
        /// <param name="roleId">Only returns members with a specific groupRoleId (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupMember>> GetGroupMembersAsync(string groupId, int? n = default, int? offset = default, GroupSearchSort? sort = default, string? roleId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupMember>> localVarResponse = await GetGroupMembersWithHttpInfoAsync(groupId, n, offset, sort, roleId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupMembers", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Group Members Returns a List of all **other** Group Members. This endpoint will never return the user calling the endpoint. Information about the user calling the endpoint must be found in the &#x60;myMember&#x60; field of the Group object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="sort">The sort order of Group Member results (optional)</param>
        /// <param name="roleId">Only returns members with a specific groupRoleId (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<GroupMember>>> GetGroupMembersWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, GroupSearchSort? sort = default, string? roleId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupMembers");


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
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (roleId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "roleId", roleId));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<GroupMember>>("/groups/{groupId}/members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupMember>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupMember>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Nameplate Image Returns the group&#39;s nameplate image and its anchor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>GroupNameplate</returns>
        public GroupNameplate GetGroupNameplateImage(string groupId)
        {
            VRChat.API.Client.ApiResponse<GroupNameplate> localVarResponse = GetGroupNameplateImageWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupNameplateImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Nameplate Image Returns the group&#39;s nameplate image and its anchor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of GroupNameplate</returns>
        public VRChat.API.Client.ApiResponse<GroupNameplate> GetGroupNameplateImageWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupNameplateImage");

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
                var localVarResponse = this.Client.Get<GroupNameplate>("/groups/{groupId}/nameplate/image", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupNameplate>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupNameplate), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Nameplate Image Returns the group&#39;s nameplate image and its anchor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupNameplate</returns>
        public async System.Threading.Tasks.Task<GroupNameplate> GetGroupNameplateImageAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupNameplate> localVarResponse = await GetGroupNameplateImageWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupNameplateImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Nameplate Image Returns the group&#39;s nameplate image and its anchor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupNameplate)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupNameplate>> GetGroupNameplateImageWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupNameplateImage");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<GroupNameplate>("/groups/{groupId}/nameplate/image", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupNameplate>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupNameplate), ex.Message);
            }
        }

        /// <summary>
        /// List Group Permissions Returns a List of all possible/available permissions for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>List&lt;GroupPermission&gt;</returns>
        public List<GroupPermission> GetGroupPermissions(string groupId)
        {
            VRChat.API.Client.ApiResponse<List<GroupPermission>> localVarResponse = GetGroupPermissionsWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupPermissions", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Group Permissions Returns a List of all possible/available permissions for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of List&lt;GroupPermission&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<GroupPermission>> GetGroupPermissionsWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupPermissions");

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
                var localVarResponse = this.Client.Get<List<GroupPermission>>("/groups/{groupId}/permissions", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupPermission>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupPermission>), ex.Message);
            }
        }

        /// <summary>
        /// List Group Permissions Returns a List of all possible/available permissions for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupPermission&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupPermission>> GetGroupPermissionsAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupPermission>> localVarResponse = await GetGroupPermissionsWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupPermissions", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Group Permissions Returns a List of all possible/available permissions for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupPermission&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<GroupPermission>>> GetGroupPermissionsWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupPermissions");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<GroupPermission>>("/groups/{groupId}/permissions", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupPermission>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupPermission>), ex.Message);
            }
        }

        /// <summary>
        /// Get posts from a Group Get posts from a Group
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="publicOnly">See public posts only. (optional)</param>
        /// <returns>GroupPostsResponse</returns>
        public GroupPostsResponse GetGroupPosts(string groupId, int? n = default, int? offset = default, bool? publicOnly = default)
        {
            VRChat.API.Client.ApiResponse<GroupPostsResponse> localVarResponse = GetGroupPostsWithHttpInfo(groupId, n, offset, publicOnly);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupPosts", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get posts from a Group Get posts from a Group
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="publicOnly">See public posts only. (optional)</param>
        /// <returns>ApiResponse of GroupPostsResponse</returns>
        public VRChat.API.Client.ApiResponse<GroupPostsResponse> GetGroupPostsWithHttpInfo(string groupId, int? n = default, int? offset = default, bool? publicOnly = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupPosts");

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
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (publicOnly != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "publicOnly", publicOnly));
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
                var localVarResponse = this.Client.Get<GroupPostsResponse>("/groups/{groupId}/posts", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupPostsResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupPostsResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get posts from a Group Get posts from a Group
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="publicOnly">See public posts only. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupPostsResponse</returns>
        public async System.Threading.Tasks.Task<GroupPostsResponse> GetGroupPostsAsync(string groupId, int? n = default, int? offset = default, bool? publicOnly = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupPostsResponse> localVarResponse = await GetGroupPostsWithHttpInfoAsync(groupId, n, offset, publicOnly, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupPosts", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get posts from a Group Get posts from a Group
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="publicOnly">See public posts only. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupPostsResponse)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupPostsResponse>> GetGroupPostsWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, bool? publicOnly = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupPosts");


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
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (publicOnly != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "publicOnly", publicOnly));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<GroupPostsResponse>("/groups/{groupId}/posts", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupPostsResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupPostsResponse), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Join Requests Returns a list of members that have requested to join the Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="blocked">See blocked join requests (optional)</param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        public List<GroupMember> GetGroupRequests(string groupId, int? n = default, int? offset = default, bool? blocked = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupMember>> localVarResponse = GetGroupRequestsWithHttpInfo(groupId, n, offset, blocked);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupRequests", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Join Requests Returns a list of members that have requested to join the Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="blocked">See blocked join requests (optional)</param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<GroupMember>> GetGroupRequestsWithHttpInfo(string groupId, int? n = default, int? offset = default, bool? blocked = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupRequests");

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
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (blocked != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "blocked", blocked));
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
                var localVarResponse = this.Client.Get<List<GroupMember>>("/groups/{groupId}/requests", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupMember>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupMember>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Join Requests Returns a list of members that have requested to join the Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="blocked">See blocked join requests (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupMember>> GetGroupRequestsAsync(string groupId, int? n = default, int? offset = default, bool? blocked = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupMember>> localVarResponse = await GetGroupRequestsWithHttpInfoAsync(groupId, n, offset, blocked, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupRequests", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Join Requests Returns a list of members that have requested to join the Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="blocked">See blocked join requests (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<GroupMember>>> GetGroupRequestsWithHttpInfoAsync(string groupId, int? n = default, int? offset = default, bool? blocked = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupRequests");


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
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (blocked != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "blocked", blocked));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<GroupMember>>("/groups/{groupId}/requests", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupMember>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupMember>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Role Templates Obtain predefined templates for group roles
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Dictionary&lt;string, GroupRoleTemplateValues&gt;</returns>
        public Dictionary<string, GroupRoleTemplateValues> GetGroupRoleTemplates()
        {
            VRChat.API.Client.ApiResponse<Dictionary<string, GroupRoleTemplateValues>> localVarResponse = GetGroupRoleTemplatesWithHttpInfo();
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupRoleTemplates", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Role Templates Obtain predefined templates for group roles
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of Dictionary&lt;string, GroupRoleTemplateValues&gt;</returns>
        public VRChat.API.Client.ApiResponse<Dictionary<string, GroupRoleTemplateValues>> GetGroupRoleTemplatesWithHttpInfo()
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
                var localVarResponse = this.Client.Get<Dictionary<string, GroupRoleTemplateValues>>("/groups/roleTemplates", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Dictionary<string, GroupRoleTemplateValues>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Dictionary<string, GroupRoleTemplateValues>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Role Templates Obtain predefined templates for group roles
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dictionary&lt;string, GroupRoleTemplateValues&gt;</returns>
        public async System.Threading.Tasks.Task<Dictionary<string, GroupRoleTemplateValues>> GetGroupRoleTemplatesAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Dictionary<string, GroupRoleTemplateValues>> localVarResponse = await GetGroupRoleTemplatesWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupRoleTemplates", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Role Templates Obtain predefined templates for group roles
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dictionary&lt;string, GroupRoleTemplateValues&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Dictionary<string, GroupRoleTemplateValues>>> GetGroupRoleTemplatesWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<Dictionary<string, GroupRoleTemplateValues>>("/groups/roleTemplates", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Dictionary<string, GroupRoleTemplateValues>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Dictionary<string, GroupRoleTemplateValues>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Roles Returns a Group Role by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>List&lt;GroupRole&gt;</returns>
        public List<GroupRole> GetGroupRoles(string groupId)
        {
            VRChat.API.Client.ApiResponse<List<GroupRole>> localVarResponse = GetGroupRolesWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupRoles", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Roles Returns a Group Role by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of List&lt;GroupRole&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<GroupRole>> GetGroupRolesWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupRoles");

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
                var localVarResponse = this.Client.Get<List<GroupRole>>("/groups/{groupId}/roles", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupRole>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupRole>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Roles Returns a Group Role by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupRole&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupRole>> GetGroupRolesAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupRole>> localVarResponse = await GetGroupRolesWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupRoles", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Roles Returns a Group Role by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupRole&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<GroupRole>>> GetGroupRolesWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupRoles");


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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<GroupRole>>("/groups/{groupId}/roles", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupRole>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupRole>), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Transferability Returns the transferability of the group to a given user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferTargetId">The UserID of the prospective transferee. (optional)</param>
        /// <returns>GroupTransferable</returns>
        public GroupTransferable GetGroupTransferability(string groupId, string? transferTargetId = default)
        {
            VRChat.API.Client.ApiResponse<GroupTransferable> localVarResponse = GetGroupTransferabilityWithHttpInfo(groupId, transferTargetId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupTransferability", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Transferability Returns the transferability of the group to a given user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferTargetId">The UserID of the prospective transferee. (optional)</param>
        /// <returns>ApiResponse of GroupTransferable</returns>
        public VRChat.API.Client.ApiResponse<GroupTransferable> GetGroupTransferabilityWithHttpInfo(string groupId, string? transferTargetId = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupTransferability");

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
            if (transferTargetId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "transferTargetId", transferTargetId));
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
                var localVarResponse = this.Client.Get<GroupTransferable>("/groups/{groupId}/transfer", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupTransferable>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupTransferable), ex.Message);
            }
        }

        /// <summary>
        /// Get Group Transferability Returns the transferability of the group to a given user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferTargetId">The UserID of the prospective transferee. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupTransferable</returns>
        public async System.Threading.Tasks.Task<GroupTransferable> GetGroupTransferabilityAsync(string groupId, string? transferTargetId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupTransferable> localVarResponse = await GetGroupTransferabilityWithHttpInfoAsync(groupId, transferTargetId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupTransferability", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Group Transferability Returns the transferability of the group to a given user.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferTargetId">The UserID of the prospective transferee. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupTransferable)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupTransferable>> GetGroupTransferabilityWithHttpInfoAsync(string groupId, string? transferTargetId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupTransferability");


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
            if (transferTargetId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "transferTargetId", transferTargetId));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<GroupTransferable>("/groups/{groupId}/transfer", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupTransferable>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupTransferable), ex.Message);
            }
        }

        /// <summary>
        /// Initiate or Accept Group Transfer To initiate, must be logged in as the current owner and specify the transferTargetId in the body. To accept, must be logged in as the user targeted by a pending transfer, no body is required.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferGroupRequest"> (optional)</param>
        /// <returns>Success</returns>
        public Success InitiateOrAcceptGroupTransfer(string groupId, TransferGroupRequest? transferGroupRequest = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = InitiateOrAcceptGroupTransferWithHttpInfo(groupId, transferGroupRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("InitiateOrAcceptGroupTransfer", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Initiate or Accept Group Transfer To initiate, must be logged in as the current owner and specify the transferTargetId in the body. To accept, must be logged in as the user targeted by a pending transfer, no body is required.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferGroupRequest"> (optional)</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> InitiateOrAcceptGroupTransferWithHttpInfo(string groupId, TransferGroupRequest? transferGroupRequest = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->InitiateOrAcceptGroupTransfer");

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
            localVarRequestOptions.Data = transferGroupRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<Success>("/groups/{groupId}/transfer", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Initiate or Accept Group Transfer To initiate, must be logged in as the current owner and specify the transferTargetId in the body. To accept, must be logged in as the user targeted by a pending transfer, no body is required.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> InitiateOrAcceptGroupTransferAsync(string groupId, TransferGroupRequest? transferGroupRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await InitiateOrAcceptGroupTransferWithHttpInfoAsync(groupId, transferGroupRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("InitiateOrAcceptGroupTransfer", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Initiate or Accept Group Transfer To initiate, must be logged in as the current owner and specify the transferTargetId in the body. To accept, must be logged in as the user targeted by a pending transfer, no body is required.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="transferGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> InitiateOrAcceptGroupTransferWithHttpInfoAsync(string groupId, TransferGroupRequest? transferGroupRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->InitiateOrAcceptGroupTransfer");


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
            localVarRequestOptions.Data = transferGroupRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<Success>("/groups/{groupId}/transfer", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Join Group Join a Group by ID and returns the member object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="confirmOverrideBlock">Manually override the failure that would occur if the user has blocked the group. (optional)</param>
        /// <param name="joinGroupRequest"> (optional)</param>
        /// <returns>GroupMember</returns>
        public GroupMember JoinGroup(string groupId, bool? confirmOverrideBlock = default, JoinGroupRequest? joinGroupRequest = default)
        {
            VRChat.API.Client.ApiResponse<GroupMember> localVarResponse = JoinGroupWithHttpInfo(groupId, confirmOverrideBlock, joinGroupRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("JoinGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Join Group Join a Group by ID and returns the member object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="confirmOverrideBlock">Manually override the failure that would occur if the user has blocked the group. (optional)</param>
        /// <param name="joinGroupRequest"> (optional)</param>
        /// <returns>ApiResponse of GroupMember</returns>
        public VRChat.API.Client.ApiResponse<GroupMember> JoinGroupWithHttpInfo(string groupId, bool? confirmOverrideBlock = default, JoinGroupRequest? joinGroupRequest = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->JoinGroup");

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
            if (confirmOverrideBlock != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "confirmOverrideBlock", confirmOverrideBlock));
            }
            localVarRequestOptions.Data = joinGroupRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<GroupMember>("/groups/{groupId}/join", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMember>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMember), ex.Message);
            }
        }

        /// <summary>
        /// Join Group Join a Group by ID and returns the member object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="confirmOverrideBlock">Manually override the failure that would occur if the user has blocked the group. (optional)</param>
        /// <param name="joinGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMember</returns>
        public async System.Threading.Tasks.Task<GroupMember> JoinGroupAsync(string groupId, bool? confirmOverrideBlock = default, JoinGroupRequest? joinGroupRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupMember> localVarResponse = await JoinGroupWithHttpInfoAsync(groupId, confirmOverrideBlock, joinGroupRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("JoinGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Join Group Join a Group by ID and returns the member object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="confirmOverrideBlock">Manually override the failure that would occur if the user has blocked the group. (optional)</param>
        /// <param name="joinGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMember)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupMember>> JoinGroupWithHttpInfoAsync(string groupId, bool? confirmOverrideBlock = default, JoinGroupRequest? joinGroupRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->JoinGroup");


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
            if (confirmOverrideBlock != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "confirmOverrideBlock", confirmOverrideBlock));
            }
            localVarRequestOptions.Data = joinGroupRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<GroupMember>("/groups/{groupId}/join", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMember>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMember), ex.Message);
            }
        }

        /// <summary>
        /// Kick Group Member Kicks a Group Member from the Group. The current user must have the \&quot;Remove Group Members\&quot; permission. Also used for unblocking groups.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>Success</returns>
        public Success KickGroupMember(string groupId, string userId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = KickGroupMemberWithHttpInfo(groupId, userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("KickGroupMember", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Kick Group Member Kicks a Group Member from the Group. The current user must have the \&quot;Remove Group Members\&quot; permission. Also used for unblocking groups.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> KickGroupMemberWithHttpInfo(string groupId, string userId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->KickGroupMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->KickGroupMember");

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
                var localVarResponse = this.Client.Delete<Success>("/groups/{groupId}/members/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Kick Group Member Kicks a Group Member from the Group. The current user must have the \&quot;Remove Group Members\&quot; permission. Also used for unblocking groups.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> KickGroupMemberAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await KickGroupMemberWithHttpInfoAsync(groupId, userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("KickGroupMember", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Kick Group Member Kicks a Group Member from the Group. The current user must have the \&quot;Remove Group Members\&quot; permission. Also used for unblocking groups.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> KickGroupMemberWithHttpInfoAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->KickGroupMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->KickGroupMember");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/groups/{groupId}/members/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Leave Group Leave a group by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns></returns>
        public void LeaveGroup(string groupId)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = LeaveGroupWithHttpInfo(groupId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("LeaveGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Leave Group Leave a group by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> LeaveGroupWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->LeaveGroup");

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
                var localVarResponse = this.Client.Post<Object>("/groups/{groupId}/leave", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Leave Group Leave a group by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task LeaveGroupAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await LeaveGroupWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("LeaveGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Leave Group Leave a group by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> LeaveGroupWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->LeaveGroup");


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
                var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/groups/{groupId}/leave", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Remove Role from GroupMember Removes a Role from a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>List&lt;string&gt;</returns>
        public List<string> RemoveGroupMemberRole(string groupId, string userId, string groupRoleId)
        {
            VRChat.API.Client.ApiResponse<List<string>> localVarResponse = RemoveGroupMemberRoleWithHttpInfo(groupId, userId, groupRoleId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveGroupMemberRole", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove Role from GroupMember Removes a Role from a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<string>> RemoveGroupMemberRoleWithHttpInfo(string groupId, string userId, string groupRoleId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->RemoveGroupMemberRole");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->RemoveGroupMemberRole");

            // verify the required parameter 'groupRoleId' is set
            if (groupRoleId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupRoleId' when calling GroupsApi->RemoveGroupMemberRole");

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
            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("groupRoleId", VRChat.API.Client.ClientUtils.ParameterToString(groupRoleId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<List<string>>("/groups/{groupId}/members/{userId}/roles/{groupRoleId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<string>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<string>), ex.Message);
            }
        }

        /// <summary>
        /// Remove Role from GroupMember Removes a Role from a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        public async System.Threading.Tasks.Task<List<string>> RemoveGroupMemberRoleAsync(string groupId, string userId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<string>> localVarResponse = await RemoveGroupMemberRoleWithHttpInfoAsync(groupId, userId, groupRoleId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveGroupMemberRole", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove Role from GroupMember Removes a Role from a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<string>>> RemoveGroupMemberRoleWithHttpInfoAsync(string groupId, string userId, string groupRoleId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->RemoveGroupMemberRole");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->RemoveGroupMemberRole");

            // verify the required parameter 'groupRoleId' is set
            if (groupRoleId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupRoleId' when calling GroupsApi->RemoveGroupMemberRole");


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
            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("groupRoleId", VRChat.API.Client.ClientUtils.ParameterToString(groupRoleId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<List<string>>("/groups/{groupId}/members/{userId}/roles/{groupRoleId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<string>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<string>), ex.Message);
            }
        }

        /// <summary>
        /// Respond Group Join request Responds to a Group Join Request with Accept/Deny
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="respondGroupJoinRequest"></param>
        /// <returns></returns>
        public void RespondGroupJoinRequest(string groupId, string userId, RespondGroupJoinRequest respondGroupJoinRequest)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = RespondGroupJoinRequestWithHttpInfo(groupId, userId, respondGroupJoinRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RespondGroupJoinRequest", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Respond Group Join request Responds to a Group Join Request with Accept/Deny
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="respondGroupJoinRequest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> RespondGroupJoinRequestWithHttpInfo(string groupId, string userId, RespondGroupJoinRequest respondGroupJoinRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->RespondGroupJoinRequest");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->RespondGroupJoinRequest");

            // verify the required parameter 'respondGroupJoinRequest' is set
            if (respondGroupJoinRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'respondGroupJoinRequest' when calling GroupsApi->RespondGroupJoinRequest");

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
            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = respondGroupJoinRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<Object>("/groups/{groupId}/requests/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Respond Group Join request Responds to a Group Join Request with Accept/Deny
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="respondGroupJoinRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task RespondGroupJoinRequestAsync(string groupId, string userId, RespondGroupJoinRequest respondGroupJoinRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await RespondGroupJoinRequestWithHttpInfoAsync(groupId, userId, respondGroupJoinRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RespondGroupJoinRequest", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Respond Group Join request Responds to a Group Join Request with Accept/Deny
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="respondGroupJoinRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> RespondGroupJoinRequestWithHttpInfoAsync(string groupId, string userId, RespondGroupJoinRequest respondGroupJoinRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->RespondGroupJoinRequest");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->RespondGroupJoinRequest");

            // verify the required parameter 'respondGroupJoinRequest' is set
            if (respondGroupJoinRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'respondGroupJoinRequest' when calling GroupsApi->RespondGroupJoinRequest");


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
            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = respondGroupJoinRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/groups/{groupId}/requests/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Search Group Members Search for members in the group by displayName.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Filter for member displayName.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>GroupMemberSearchResponse</returns>
        public GroupMemberSearchResponse SearchGroupMembers(string query, string groupId, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<GroupMemberSearchResponse> localVarResponse = SearchGroupMembersWithHttpInfo(query, groupId, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchGroupMembers", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Group Members Search for members in the group by displayName.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Filter for member displayName.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of GroupMemberSearchResponse</returns>
        public VRChat.API.Client.ApiResponse<GroupMemberSearchResponse> SearchGroupMembersWithHttpInfo(string query, string groupId, int? n = default, int? offset = default)
        {
            // verify the required parameter 'query' is set
            if (query == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'query' when calling GroupsApi->SearchGroupMembers");

            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->SearchGroupMembers");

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
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "query", query));

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<GroupMemberSearchResponse>("/groups/{groupId}/members/search", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMemberSearchResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMemberSearchResponse), ex.Message);
            }
        }

        /// <summary>
        /// Search Group Members Search for members in the group by displayName.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Filter for member displayName.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMemberSearchResponse</returns>
        public async System.Threading.Tasks.Task<GroupMemberSearchResponse> SearchGroupMembersAsync(string query, string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupMemberSearchResponse> localVarResponse = await SearchGroupMembersWithHttpInfoAsync(query, groupId, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchGroupMembers", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Group Members Search for members in the group by displayName.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Filter for member displayName.</param>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMemberSearchResponse)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupMemberSearchResponse>> SearchGroupMembersWithHttpInfoAsync(string query, string groupId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'query' is set
            if (query == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'query' when calling GroupsApi->SearchGroupMembers");

            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->SearchGroupMembers");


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
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "query", query));

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<GroupMemberSearchResponse>("/groups/{groupId}/members/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMemberSearchResponse>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMemberSearchResponse), ex.Message);
            }
        }

        /// <summary>
        /// Search Group Searches Groups by name or shortCode
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Query to search for, can be either Group Name or Group shortCode (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <returns>List&lt;LimitedGroup&gt;</returns>
        public List<LimitedGroup> SearchGroups(string? query = default, int? offset = default, int? n = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedGroup>> localVarResponse = SearchGroupsWithHttpInfo(query, offset, n);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchGroups", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Group Searches Groups by name or shortCode
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Query to search for, can be either Group Name or Group shortCode (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;LimitedGroup&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<LimitedGroup>> SearchGroupsWithHttpInfo(string? query = default, int? offset = default, int? n = default)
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

            if (query != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "query", query));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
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
                var localVarResponse = this.Client.Get<List<LimitedGroup>>("/groups", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedGroup>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedGroup>), ex.Message);
            }
        }

        /// <summary>
        /// Search Group Searches Groups by name or shortCode
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Query to search for, can be either Group Name or Group shortCode (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedGroup&gt;</returns>
        public async System.Threading.Tasks.Task<List<LimitedGroup>> SearchGroupsAsync(string? query = default, int? offset = default, int? n = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedGroup>> localVarResponse = await SearchGroupsWithHttpInfoAsync(query, offset, n, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchGroups", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Group Searches Groups by name or shortCode
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">Query to search for, can be either Group Name or Group shortCode (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedGroup&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<LimitedGroup>>> SearchGroupsWithHttpInfoAsync(string? query = default, int? offset = default, int? n = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (query != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "query", query));
            }
            if (offset != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "offset", offset));
            }
            if (n != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "n", n));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<LimitedGroup>>("/groups", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedGroup>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedGroup>), ex.Message);
            }
        }

        /// <summary>
        /// Search Groups Strictly Returns the groups whose short code matches the query. A query of the form &#x60;shortCode.discriminator&#x60; matches the one group carrying both.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">A group short code, optionally followed by a full stop and a discriminator.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;LimitedGroup&gt;</returns>
        public List<LimitedGroup> SearchGroupsStrict(string query, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedGroup>> localVarResponse = SearchGroupsStrictWithHttpInfo(query, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchGroupsStrict", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Groups Strictly Returns the groups whose short code matches the query. A query of the form &#x60;shortCode.discriminator&#x60; matches the one group carrying both.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">A group short code, optionally followed by a full stop and a discriminator.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;LimitedGroup&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<LimitedGroup>> SearchGroupsStrictWithHttpInfo(string query, int? n = default, int? offset = default)
        {
            // verify the required parameter 'query' is set
            if (query == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'query' when calling GroupsApi->SearchGroupsStrict");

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

            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "query", query));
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
                var localVarResponse = this.Client.Get<List<LimitedGroup>>("/groups/strictsearch", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedGroup>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedGroup>), ex.Message);
            }
        }

        /// <summary>
        /// Search Groups Strictly Returns the groups whose short code matches the query. A query of the form &#x60;shortCode.discriminator&#x60; matches the one group carrying both.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">A group short code, optionally followed by a full stop and a discriminator.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;LimitedGroup&gt;</returns>
        public async System.Threading.Tasks.Task<List<LimitedGroup>> SearchGroupsStrictAsync(string query, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<LimitedGroup>> localVarResponse = await SearchGroupsStrictWithHttpInfoAsync(query, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchGroupsStrict", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Groups Strictly Returns the groups whose short code matches the query. A query of the form &#x60;shortCode.discriminator&#x60; matches the one group carrying both.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="query">A group short code, optionally followed by a full stop and a discriminator.</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;LimitedGroup&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<LimitedGroup>>> SearchGroupsStrictWithHttpInfoAsync(string query, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'query' is set
            if (query == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'query' when calling GroupsApi->SearchGroupsStrict");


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

            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "query", query));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<LimitedGroup>>("/groups/strictsearch", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<LimitedGroup>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<LimitedGroup>), ex.Message);
            }
        }

        /// <summary>
        /// Unban Group Member Unbans a user from a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>GroupMember</returns>
        public GroupMember UnbanGroupMember(string groupId, string userId)
        {
            VRChat.API.Client.ApiResponse<GroupMember> localVarResponse = UnbanGroupMemberWithHttpInfo(groupId, userId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnbanGroupMember", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Unban Group Member Unbans a user from a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <returns>ApiResponse of GroupMember</returns>
        public VRChat.API.Client.ApiResponse<GroupMember> UnbanGroupMemberWithHttpInfo(string groupId, string userId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UnbanGroupMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->UnbanGroupMember");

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
                var localVarResponse = this.Client.Delete<GroupMember>("/groups/{groupId}/bans/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMember>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMember), ex.Message);
            }
        }

        /// <summary>
        /// Unban Group Member Unbans a user from a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMember</returns>
        public async System.Threading.Tasks.Task<GroupMember> UnbanGroupMemberAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupMember> localVarResponse = await UnbanGroupMemberWithHttpInfoAsync(groupId, userId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnbanGroupMember", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Unban Group Member Unbans a user from a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMember)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupMember>> UnbanGroupMemberWithHttpInfoAsync(string groupId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UnbanGroupMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->UnbanGroupMember");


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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<GroupMember>("/groups/{groupId}/bans/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMember>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMember), ex.Message);
            }
        }

        /// <summary>
        /// Update Group Updates a Group and returns it.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRequest"> (optional)</param>
        /// <returns>Group</returns>
        public Group UpdateGroup(string groupId, UpdateGroupRequest? updateGroupRequest = default)
        {
            VRChat.API.Client.ApiResponse<Group> localVarResponse = UpdateGroupWithHttpInfo(groupId, updateGroupRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Group Updates a Group and returns it.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRequest"> (optional)</param>
        /// <returns>ApiResponse of Group</returns>
        public VRChat.API.Client.ApiResponse<Group> UpdateGroupWithHttpInfo(string groupId, UpdateGroupRequest? updateGroupRequest = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroup");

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
            localVarRequestOptions.Data = updateGroupRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<Group>("/groups/{groupId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Group>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Group), ex.Message);
            }
        }

        /// <summary>
        /// Update Group Updates a Group and returns it.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Group</returns>
        public async System.Threading.Tasks.Task<Group> UpdateGroupAsync(string groupId, UpdateGroupRequest? updateGroupRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Group> localVarResponse = await UpdateGroupWithHttpInfoAsync(groupId, updateGroupRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroup", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Group Updates a Group and returns it.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Group)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Group>> UpdateGroupWithHttpInfoAsync(string groupId, UpdateGroupRequest? updateGroupRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroup");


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
            localVarRequestOptions.Data = updateGroupRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<Group>("/groups/{groupId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Group>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Group), ex.Message);
            }
        }

        /// <summary>
        /// Update Group Gallery Updates a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="updateGroupGalleryRequest"> (optional)</param>
        /// <returns>GroupGallery</returns>
        public GroupGallery UpdateGroupGallery(string groupId, string groupGalleryId, UpdateGroupGalleryRequest? updateGroupGalleryRequest = default)
        {
            VRChat.API.Client.ApiResponse<GroupGallery> localVarResponse = UpdateGroupGalleryWithHttpInfo(groupId, groupGalleryId, updateGroupGalleryRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupGallery", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Group Gallery Updates a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="updateGroupGalleryRequest"> (optional)</param>
        /// <returns>ApiResponse of GroupGallery</returns>
        public VRChat.API.Client.ApiResponse<GroupGallery> UpdateGroupGalleryWithHttpInfo(string groupId, string groupGalleryId, UpdateGroupGalleryRequest? updateGroupGalleryRequest = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroupGallery");

            // verify the required parameter 'groupGalleryId' is set
            if (groupGalleryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryId' when calling GroupsApi->UpdateGroupGallery");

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
            localVarRequestOptions.PathParameters.Add("groupGalleryId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryId)); // path parameter
            localVarRequestOptions.Data = updateGroupGalleryRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<GroupGallery>("/groups/{groupId}/galleries/{groupGalleryId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupGallery>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupGallery), ex.Message);
            }
        }

        /// <summary>
        /// Update Group Gallery Updates a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="updateGroupGalleryRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupGallery</returns>
        public async System.Threading.Tasks.Task<GroupGallery> UpdateGroupGalleryAsync(string groupId, string groupGalleryId, UpdateGroupGalleryRequest? updateGroupGalleryRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupGallery> localVarResponse = await UpdateGroupGalleryWithHttpInfoAsync(groupId, groupGalleryId, updateGroupGalleryRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupGallery", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Group Gallery Updates a gallery for a Group.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupGalleryId">Must be a valid group gallery ID.</param>
        /// <param name="updateGroupGalleryRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupGallery)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupGallery>> UpdateGroupGalleryWithHttpInfoAsync(string groupId, string groupGalleryId, UpdateGroupGalleryRequest? updateGroupGalleryRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroupGallery");

            // verify the required parameter 'groupGalleryId' is set
            if (groupGalleryId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupGalleryId' when calling GroupsApi->UpdateGroupGallery");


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
            localVarRequestOptions.PathParameters.Add("groupGalleryId", VRChat.API.Client.ClientUtils.ParameterToString(groupGalleryId)); // path parameter
            localVarRequestOptions.Data = updateGroupGalleryRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<GroupGallery>("/groups/{groupId}/galleries/{groupGalleryId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupGallery>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupGallery), ex.Message);
            }
        }

        /// <summary>
        /// Update Group Member Updates a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateGroupMemberRequest"> (optional)</param>
        /// <returns>GroupMember</returns>
        public GroupMember UpdateGroupMember(string groupId, string userId, UpdateGroupMemberRequest? updateGroupMemberRequest = default)
        {
            VRChat.API.Client.ApiResponse<GroupMember> localVarResponse = UpdateGroupMemberWithHttpInfo(groupId, userId, updateGroupMemberRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupMember", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Group Member Updates a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateGroupMemberRequest"> (optional)</param>
        /// <returns>ApiResponse of GroupMember</returns>
        public VRChat.API.Client.ApiResponse<GroupMember> UpdateGroupMemberWithHttpInfo(string groupId, string userId, UpdateGroupMemberRequest? updateGroupMemberRequest = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroupMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->UpdateGroupMember");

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
            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateGroupMemberRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<GroupMember>("/groups/{groupId}/members/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMember>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMember), ex.Message);
            }
        }

        /// <summary>
        /// Update Group Member Updates a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateGroupMemberRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupMember</returns>
        public async System.Threading.Tasks.Task<GroupMember> UpdateGroupMemberAsync(string groupId, string userId, UpdateGroupMemberRequest? updateGroupMemberRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupMember> localVarResponse = await UpdateGroupMemberWithHttpInfoAsync(groupId, userId, updateGroupMemberRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupMember", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Group Member Updates a Group Member
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="updateGroupMemberRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupMember)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupMember>> UpdateGroupMemberWithHttpInfoAsync(string groupId, string userId, UpdateGroupMemberRequest? updateGroupMemberRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroupMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->UpdateGroupMember");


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
            localVarRequestOptions.PathParameters.Add("userId", VRChat.API.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateGroupMemberRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<GroupMember>("/groups/{groupId}/members/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupMember>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupMember), ex.Message);
            }
        }

        /// <summary>
        /// Edits a Group post Edits a Group post
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <returns>GroupPost</returns>
        public GroupPost UpdateGroupPost(string groupId, string notificationId, CreateGroupPostRequest createGroupPostRequest)
        {
            VRChat.API.Client.ApiResponse<GroupPost> localVarResponse = UpdateGroupPostWithHttpInfo(groupId, notificationId, createGroupPostRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupPost", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Edits a Group post Edits a Group post
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <returns>ApiResponse of GroupPost</returns>
        public VRChat.API.Client.ApiResponse<GroupPost> UpdateGroupPostWithHttpInfo(string groupId, string notificationId, CreateGroupPostRequest createGroupPostRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroupPost");

            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling GroupsApi->UpdateGroupPost");

            // verify the required parameter 'createGroupPostRequest' is set
            if (createGroupPostRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupPostRequest' when calling GroupsApi->UpdateGroupPost");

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
            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter
            localVarRequestOptions.Data = createGroupPostRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<GroupPost>("/groups/{groupId}/posts/{notificationId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupPost>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupPost), ex.Message);
            }
        }

        /// <summary>
        /// Edits a Group post Edits a Group post
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupPost</returns>
        public async System.Threading.Tasks.Task<GroupPost> UpdateGroupPostAsync(string groupId, string notificationId, CreateGroupPostRequest createGroupPostRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupPost> localVarResponse = await UpdateGroupPostWithHttpInfoAsync(groupId, notificationId, createGroupPostRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupPost", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Edits a Group post Edits a Group post
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="notificationId">Must be a valid notification ID.</param>
        /// <param name="createGroupPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupPost)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupPost>> UpdateGroupPostWithHttpInfoAsync(string groupId, string notificationId, CreateGroupPostRequest createGroupPostRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroupPost");

            // verify the required parameter 'notificationId' is set
            if (notificationId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'notificationId' when calling GroupsApi->UpdateGroupPost");

            // verify the required parameter 'createGroupPostRequest' is set
            if (createGroupPostRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'createGroupPostRequest' when calling GroupsApi->UpdateGroupPost");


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
            localVarRequestOptions.PathParameters.Add("notificationId", VRChat.API.Client.ClientUtils.ParameterToString(notificationId)); // path parameter
            localVarRequestOptions.Data = createGroupPostRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<GroupPost>("/groups/{groupId}/posts/{notificationId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupPost>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupPost), ex.Message);
            }
        }

        /// <summary>
        /// Update Group Representation Updates whether the user is representing the group.  When &#x60;isRepresenting&#x60; is set to &#x60;true&#x60;, this flag will be set to &#x60;false&#x60; for all other groups
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRepresentationRequest"></param>
        /// <returns>Success</returns>
        public Success UpdateGroupRepresentation(string groupId, UpdateGroupRepresentationRequest updateGroupRepresentationRequest)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = UpdateGroupRepresentationWithHttpInfo(groupId, updateGroupRepresentationRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupRepresentation", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Group Representation Updates whether the user is representing the group.  When &#x60;isRepresenting&#x60; is set to &#x60;true&#x60;, this flag will be set to &#x60;false&#x60; for all other groups
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRepresentationRequest"></param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> UpdateGroupRepresentationWithHttpInfo(string groupId, UpdateGroupRepresentationRequest updateGroupRepresentationRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroupRepresentation");

            // verify the required parameter 'updateGroupRepresentationRequest' is set
            if (updateGroupRepresentationRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'updateGroupRepresentationRequest' when calling GroupsApi->UpdateGroupRepresentation");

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
            localVarRequestOptions.Data = updateGroupRepresentationRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<Success>("/groups/{groupId}/representation", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Update Group Representation Updates whether the user is representing the group.  When &#x60;isRepresenting&#x60; is set to &#x60;true&#x60;, this flag will be set to &#x60;false&#x60; for all other groups
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRepresentationRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> UpdateGroupRepresentationAsync(string groupId, UpdateGroupRepresentationRequest updateGroupRepresentationRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await UpdateGroupRepresentationWithHttpInfoAsync(groupId, updateGroupRepresentationRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupRepresentation", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Group Representation Updates whether the user is representing the group.  When &#x60;isRepresenting&#x60; is set to &#x60;true&#x60;, this flag will be set to &#x60;false&#x60; for all other groups
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="updateGroupRepresentationRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> UpdateGroupRepresentationWithHttpInfoAsync(string groupId, UpdateGroupRepresentationRequest updateGroupRepresentationRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroupRepresentation");

            // verify the required parameter 'updateGroupRepresentationRequest' is set
            if (updateGroupRepresentationRequest == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'updateGroupRepresentationRequest' when calling GroupsApi->UpdateGroupRepresentation");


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
            localVarRequestOptions.Data = updateGroupRepresentationRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<Success>("/groups/{groupId}/representation", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Update Group Role Updates a group role by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="updateGroupRoleRequest"> (optional)</param>
        /// <returns>List&lt;GroupRole&gt;</returns>
        public List<GroupRole> UpdateGroupRole(string groupId, string groupRoleId, UpdateGroupRoleRequest? updateGroupRoleRequest = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupRole>> localVarResponse = UpdateGroupRoleWithHttpInfo(groupId, groupRoleId, updateGroupRoleRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupRole", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Group Role Updates a group role by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="updateGroupRoleRequest"> (optional)</param>
        /// <returns>ApiResponse of List&lt;GroupRole&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<GroupRole>> UpdateGroupRoleWithHttpInfo(string groupId, string groupRoleId, UpdateGroupRoleRequest? updateGroupRoleRequest = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroupRole");

            // verify the required parameter 'groupRoleId' is set
            if (groupRoleId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupRoleId' when calling GroupsApi->UpdateGroupRole");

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
            localVarRequestOptions.PathParameters.Add("groupRoleId", VRChat.API.Client.ClientUtils.ParameterToString(groupRoleId)); // path parameter
            localVarRequestOptions.Data = updateGroupRoleRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<List<GroupRole>>("/groups/{groupId}/roles/{groupRoleId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupRole>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupRole>), ex.Message);
            }
        }

        /// <summary>
        /// Update Group Role Updates a group role by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="updateGroupRoleRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupRole&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupRole>> UpdateGroupRoleAsync(string groupId, string groupRoleId, UpdateGroupRoleRequest? updateGroupRoleRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<GroupRole>> localVarResponse = await UpdateGroupRoleWithHttpInfoAsync(groupId, groupRoleId, updateGroupRoleRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateGroupRole", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update Group Role Updates a group role by ID.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="groupRoleId">Must be a valid group role ID.</param>
        /// <param name="updateGroupRoleRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupRole&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<GroupRole>>> UpdateGroupRoleWithHttpInfoAsync(string groupId, string groupRoleId, UpdateGroupRoleRequest? updateGroupRoleRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UpdateGroupRole");

            // verify the required parameter 'groupRoleId' is set
            if (groupRoleId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupRoleId' when calling GroupsApi->UpdateGroupRole");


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
            localVarRequestOptions.PathParameters.Add("groupRoleId", VRChat.API.Client.ClientUtils.ParameterToString(groupRoleId)); // path parameter
            localVarRequestOptions.Data = updateGroupRoleRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<List<GroupRole>>("/groups/{groupId}/roles/{groupRoleId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<GroupRole>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<GroupRole>), ex.Message);
            }
        }

        /// <summary>
        /// Upload Group Nameplate Image Sets the group&#39;s nameplate image and its anchor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="nameplateAnchor"> (optional)</param>
        /// <returns>GroupNameplate</returns>
        public GroupNameplate UploadGroupNameplateImage(string groupId, FileParameter file, GroupNameplateAnchor? nameplateAnchor = default)
        {
            VRChat.API.Client.ApiResponse<GroupNameplate> localVarResponse = UploadGroupNameplateImageWithHttpInfo(groupId, file, nameplateAnchor);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadGroupNameplateImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload Group Nameplate Image Sets the group&#39;s nameplate image and its anchor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="nameplateAnchor"> (optional)</param>
        /// <returns>ApiResponse of GroupNameplate</returns>
        public VRChat.API.Client.ApiResponse<GroupNameplate> UploadGroupNameplateImageWithHttpInfo(string groupId, FileParameter file, GroupNameplateAnchor? nameplateAnchor = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UploadGroupNameplateImage");

            // verify the required parameter 'file' is set
            if (file == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'file' when calling GroupsApi->UploadGroupNameplateImage");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "multipart/form-data"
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
            localVarRequestOptions.FileParameters.Add("file", file);
            if (nameplateAnchor != null)
            {
                localVarRequestOptions.FormParameters.Add("nameplateAnchor", VRChat.API.Client.ClientUtils.ParameterToString(nameplateAnchor)); // form parameter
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
                var localVarResponse = this.Client.Post<GroupNameplate>("/groups/{groupId}/nameplate/image", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupNameplate>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupNameplate), ex.Message);
            }
        }

        /// <summary>
        /// Upload Group Nameplate Image Sets the group&#39;s nameplate image and its anchor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="nameplateAnchor"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupNameplate</returns>
        public async System.Threading.Tasks.Task<GroupNameplate> UploadGroupNameplateImageAsync(string groupId, FileParameter file, GroupNameplateAnchor? nameplateAnchor = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupNameplate> localVarResponse = await UploadGroupNameplateImageWithHttpInfoAsync(groupId, file, nameplateAnchor, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadGroupNameplateImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload Group Nameplate Image Sets the group&#39;s nameplate image and its anchor.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Must be a valid group ID.</param>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="nameplateAnchor"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupNameplate)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupNameplate>> UploadGroupNameplateImageWithHttpInfoAsync(string groupId, FileParameter file, GroupNameplateAnchor? nameplateAnchor = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UploadGroupNameplateImage");

            // verify the required parameter 'file' is set
            if (file == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'file' when calling GroupsApi->UploadGroupNameplateImage");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "multipart/form-data"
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
            localVarRequestOptions.FileParameters.Add("file", file);
            if (nameplateAnchor != null)
            {
                localVarRequestOptions.FormParameters.Add("nameplateAnchor", VRChat.API.Client.ClientUtils.ParameterToString(nameplateAnchor)); // form parameter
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
                var localVarResponse = await this.AsynchronousClient.PostAsync<GroupNameplate>("/groups/{groupId}/nameplate/image", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupNameplate>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupNameplate), ex.Message);
            }
        }

    }
}
