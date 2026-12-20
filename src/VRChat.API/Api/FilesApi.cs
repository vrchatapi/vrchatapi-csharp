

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
    public interface IFilesApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Create File
        /// </summary>
        /// <remarks>
        /// Creates a new File object
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFileRequest"> (optional)</param>
        /// <returns>File</returns>
        File CreateFile(CreateFileRequest? createFileRequest = default);

        /// <summary>
        /// Create File
        /// </summary>
        /// <remarks>
        /// Creates a new File object
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFileRequest"> (optional)</param>
        /// <returns>ApiResponse of File</returns>
        ApiResponse<File> CreateFileWithHttpInfo(CreateFileRequest? createFileRequest = default);
        /// <summary>
        /// Create File Version
        /// </summary>
        /// <remarks>
        /// Creates a new FileVersion. Once a Version has been created, proceed to the &#x60;/file/{fileId}/{versionId}/file/start&#x60; endpoint to start a file upload.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="createFileVersionRequest"> (optional)</param>
        /// <returns>File</returns>
        File CreateFileVersion(string fileId, CreateFileVersionRequest? createFileVersionRequest = default);

        /// <summary>
        /// Create File Version
        /// </summary>
        /// <remarks>
        /// Creates a new FileVersion. Once a Version has been created, proceed to the &#x60;/file/{fileId}/{versionId}/file/start&#x60; endpoint to start a file upload.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="createFileVersionRequest"> (optional)</param>
        /// <returns>ApiResponse of File</returns>
        ApiResponse<File> CreateFileVersionWithHttpInfo(string fileId, CreateFileVersionRequest? createFileVersionRequest = default);
        /// <summary>
        /// Delete File
        /// </summary>
        /// <remarks>
        /// Deletes a File object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <returns>File</returns>
        File DeleteFile(string fileId);

        /// <summary>
        /// Delete File
        /// </summary>
        /// <remarks>
        /// Deletes a File object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <returns>ApiResponse of File</returns>
        ApiResponse<File> DeleteFileWithHttpInfo(string fileId);
        /// <summary>
        /// Delete File Version
        /// </summary>
        /// <remarks>
        /// Delete a specific version of a file. You can only delete the latest version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>File</returns>
        File DeleteFileVersion(string fileId, int versionId);

        /// <summary>
        /// Delete File Version
        /// </summary>
        /// <remarks>
        /// Delete a specific version of a file. You can only delete the latest version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of File</returns>
        ApiResponse<File> DeleteFileVersionWithHttpInfo(string fileId, int versionId);
        /// <summary>
        /// Download File Version
        /// </summary>
        /// <remarks>
        /// Downloads the file with the provided version number.  **Version Note:** Version 0 is always when the file was created. The real data is usually always located in version 1 and up.  **Extension Note:** Files are not guaranteed to have a file extensions. UnityPackage files tends to have it, images through this endpoint do not. You are responsible for appending file extension from the &#x60;extension&#x60; field when necessary.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>FileParameter</returns>
        FileParameter DownloadFileVersion(string fileId, int versionId);

        /// <summary>
        /// Download File Version
        /// </summary>
        /// <remarks>
        /// Downloads the file with the provided version number.  **Version Note:** Version 0 is always when the file was created. The real data is usually always located in version 1 and up.  **Extension Note:** Files are not guaranteed to have a file extensions. UnityPackage files tends to have it, images through this endpoint do not. You are responsible for appending file extension from the &#x60;extension&#x60; field when necessary.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of FileParameter</returns>
        ApiResponse<FileParameter> DownloadFileVersionWithHttpInfo(string fileId, int versionId);
        /// <summary>
        /// Finish FileData Upload
        /// </summary>
        /// <remarks>
        /// Finish an upload of a FileData. This will mark it as \&quot;complete\&quot;. After uploading the &#x60;file&#x60; for Avatars and Worlds you then have to upload a &#x60;signature&#x60; file.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="finishFileDataUploadRequest">Please see documentation on ETag&#39;s: [https://teppen.io/2018/06/23/aws_s3_etags/](https://teppen.io/2018/06/23/aws_s3_etags/)  ETag&#39;s should NOT be present when uploading a &#x60;signature&#x60;. (optional)</param>
        /// <returns>File</returns>
        File FinishFileDataUpload(string fileId, int versionId, FileDataType fileType, FinishFileDataUploadRequest? finishFileDataUploadRequest = default);

        /// <summary>
        /// Finish FileData Upload
        /// </summary>
        /// <remarks>
        /// Finish an upload of a FileData. This will mark it as \&quot;complete\&quot;. After uploading the &#x60;file&#x60; for Avatars and Worlds you then have to upload a &#x60;signature&#x60; file.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="finishFileDataUploadRequest">Please see documentation on ETag&#39;s: [https://teppen.io/2018/06/23/aws_s3_etags/](https://teppen.io/2018/06/23/aws_s3_etags/)  ETag&#39;s should NOT be present when uploading a &#x60;signature&#x60;. (optional)</param>
        /// <returns>ApiResponse of File</returns>
        ApiResponse<File> FinishFileDataUploadWithHttpInfo(string fileId, int versionId, FileDataType fileType, FinishFileDataUploadRequest? finishFileDataUploadRequest = default);
        /// <summary>
        /// Get AdminAssetBundle
        /// </summary>
        /// <remarks>
        /// Returns an AdminAssetBundle
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="adminAssetBundleId">Must be a valid admin asset bundle ID.</param>
        /// <returns>AdminAssetBundle</returns>
        AdminAssetBundle GetAdminAssetBundle(string adminAssetBundleId);

        /// <summary>
        /// Get AdminAssetBundle
        /// </summary>
        /// <remarks>
        /// Returns an AdminAssetBundle
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="adminAssetBundleId">Must be a valid admin asset bundle ID.</param>
        /// <returns>ApiResponse of AdminAssetBundle</returns>
        ApiResponse<AdminAssetBundle> GetAdminAssetBundleWithHttpInfo(string adminAssetBundleId);
        /// <summary>
        /// Get Content Agreement Status
        /// </summary>
        /// <remarks>
        /// Returns the agreement status of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementCode">The type of agreement (currently content.copyright.owned)</param>
        /// <param name="contentId">The id of the content being uploaded, such as a WorldID, AvatarID, or PropID</param>
        /// <param name="version">The version of the agreement (currently 1)</param>
        /// <returns>AgreementStatus</returns>
        AgreementStatus GetContentAgreementStatus(AgreementCode agreementCode, string contentId, int version);

        /// <summary>
        /// Get Content Agreement Status
        /// </summary>
        /// <remarks>
        /// Returns the agreement status of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementCode">The type of agreement (currently content.copyright.owned)</param>
        /// <param name="contentId">The id of the content being uploaded, such as a WorldID, AvatarID, or PropID</param>
        /// <param name="version">The version of the agreement (currently 1)</param>
        /// <returns>ApiResponse of AgreementStatus</returns>
        ApiResponse<AgreementStatus> GetContentAgreementStatusWithHttpInfo(AgreementCode agreementCode, string contentId, int version);
        /// <summary>
        /// Show File
        /// </summary>
        /// <remarks>
        /// Shows general information about the \&quot;File\&quot; object. Each File can have several \&quot;Version\&quot;&#39;s, and each Version can have multiple real files or \&quot;Data\&quot; blobs.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <returns>File</returns>
        File GetFile(string fileId);

        /// <summary>
        /// Show File
        /// </summary>
        /// <remarks>
        /// Shows general information about the \&quot;File\&quot; object. Each File can have several \&quot;Version\&quot;&#39;s, and each Version can have multiple real files or \&quot;Data\&quot; blobs.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <returns>ApiResponse of File</returns>
        ApiResponse<File> GetFileWithHttpInfo(string fileId);
        /// <summary>
        /// Get File Version Analysis
        /// </summary>
        /// <remarks>
        /// Get the performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>FileAnalysis</returns>
        FileAnalysis GetFileAnalysis(string fileId, int versionId);

        /// <summary>
        /// Get File Version Analysis
        /// </summary>
        /// <remarks>
        /// Get the performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of FileAnalysis</returns>
        ApiResponse<FileAnalysis> GetFileAnalysisWithHttpInfo(string fileId, int versionId);
        /// <summary>
        /// Get File Version Analysis Security
        /// </summary>
        /// <remarks>
        /// Get the security performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>FileAnalysis</returns>
        FileAnalysis GetFileAnalysisSecurity(string fileId, int versionId);

        /// <summary>
        /// Get File Version Analysis Security
        /// </summary>
        /// <remarks>
        /// Get the security performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of FileAnalysis</returns>
        ApiResponse<FileAnalysis> GetFileAnalysisSecurityWithHttpInfo(string fileId, int versionId);
        /// <summary>
        /// Get File Version Analysis Standard
        /// </summary>
        /// <remarks>
        /// Get the standard performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>FileAnalysis</returns>
        FileAnalysis GetFileAnalysisStandard(string fileId, int versionId);

        /// <summary>
        /// Get File Version Analysis Standard
        /// </summary>
        /// <remarks>
        /// Get the standard performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of FileAnalysis</returns>
        ApiResponse<FileAnalysis> GetFileAnalysisStandardWithHttpInfo(string fileId, int versionId);
        /// <summary>
        /// Check FileData Upload Status
        /// </summary>
        /// <remarks>
        /// Retrieves the upload status for file upload. Can currently only be accessed when &#x60;status&#x60; is &#x60;waiting&#x60;. Trying to access it on a file version already uploaded currently times out.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <returns>FileVersionUploadStatus</returns>
        FileVersionUploadStatus GetFileDataUploadStatus(string fileId, int versionId, FileDataType fileType);

        /// <summary>
        /// Check FileData Upload Status
        /// </summary>
        /// <remarks>
        /// Retrieves the upload status for file upload. Can currently only be accessed when &#x60;status&#x60; is &#x60;waiting&#x60;. Trying to access it on a file version already uploaded currently times out.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <returns>ApiResponse of FileVersionUploadStatus</returns>
        ApiResponse<FileVersionUploadStatus> GetFileDataUploadStatusWithHttpInfo(string fileId, int versionId, FileDataType fileType);
        /// <summary>
        /// List Files
        /// </summary>
        /// <remarks>
        /// Returns a list of files
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="galleryId">The avatar whose gallery to list. Required when &#x60;tag&#x60; is &#x60;avatargallery&#x60;. (optional)</param>
        /// <param name="tag">Tag, for example \&quot;icon\&quot; or \&quot;gallery\&quot;, not included by default. (optional)</param>
        /// <param name="userId">UserID, will always generate a 500 permission error. (optional) (deprecated)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;File&gt;</returns>
        List<File> GetFiles(string? galleryId = default, string? tag = default, string? userId = default, int? n = default, int? offset = default);

        /// <summary>
        /// List Files
        /// </summary>
        /// <remarks>
        /// Returns a list of files
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="galleryId">The avatar whose gallery to list. Required when &#x60;tag&#x60; is &#x60;avatargallery&#x60;. (optional)</param>
        /// <param name="tag">Tag, for example \&quot;icon\&quot; or \&quot;gallery\&quot;, not included by default. (optional)</param>
        /// <param name="userId">UserID, will always generate a 500 permission error. (optional) (deprecated)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;File&gt;</returns>
        ApiResponse<List<File>> GetFilesWithHttpInfo(string? galleryId = default, string? tag = default, string? userId = default, int? n = default, int? offset = default);
        /// <summary>
        /// Set Group Gallery File Order
        /// </summary>
        /// <remarks>
        /// Set the order of the files in a group gallery
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupGalleryFileOrderRequest"> (optional)</param>
        /// <returns>GroupGalleryFileOrder</returns>
        GroupGalleryFileOrder SetGroupGalleryFileOrder(GroupGalleryFileOrderRequest? groupGalleryFileOrderRequest = default);

        /// <summary>
        /// Set Group Gallery File Order
        /// </summary>
        /// <remarks>
        /// Set the order of the files in a group gallery
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupGalleryFileOrderRequest"> (optional)</param>
        /// <returns>ApiResponse of GroupGalleryFileOrder</returns>
        ApiResponse<GroupGalleryFileOrder> SetGroupGalleryFileOrderWithHttpInfo(GroupGalleryFileOrderRequest? groupGalleryFileOrderRequest = default);
        /// <summary>
        /// Start FileData Upload
        /// </summary>
        /// <remarks>
        /// Starts an upload of a specific FilePart. This endpoint will return an AWS URL which you can PUT data to. You need to call this and receive a new AWS API URL for each &#x60;partNumber&#x60;. Please see AWS&#39;s REST documentation on \&quot;PUT Object to S3\&quot; on how to upload. Once all parts has been uploaded, proceed to &#x60;/finish&#x60; endpoint.  **Note:** &#x60;nextPartNumber&#x60; seems like it is always ignored. Despite it returning 0, first partNumber is always 1.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="partNumber">The part number to start uploading. If not provided, the first part will be started. (optional) (deprecated)</param>
        /// <returns>FileUploadURL</returns>
        FileUploadURL StartFileDataUpload(string fileId, int versionId, FileDataType fileType, int? partNumber = default);

        /// <summary>
        /// Start FileData Upload
        /// </summary>
        /// <remarks>
        /// Starts an upload of a specific FilePart. This endpoint will return an AWS URL which you can PUT data to. You need to call this and receive a new AWS API URL for each &#x60;partNumber&#x60;. Please see AWS&#39;s REST documentation on \&quot;PUT Object to S3\&quot; on how to upload. Once all parts has been uploaded, proceed to &#x60;/finish&#x60; endpoint.  **Note:** &#x60;nextPartNumber&#x60; seems like it is always ignored. Despite it returning 0, first partNumber is always 1.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="partNumber">The part number to start uploading. If not provided, the first part will be started. (optional) (deprecated)</param>
        /// <returns>ApiResponse of FileUploadURL</returns>
        ApiResponse<FileUploadURL> StartFileDataUploadWithHttpInfo(string fileId, int versionId, FileDataType fileType, int? partNumber = default);
        /// <summary>
        /// Submit Content Agreement
        /// </summary>
        /// <remarks>
        /// Returns the agreement of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementRequest"> (optional)</param>
        /// <returns>Agreement</returns>
        Agreement SubmitContentAgreement(AgreementRequest? agreementRequest = default);

        /// <summary>
        /// Submit Content Agreement
        /// </summary>
        /// <remarks>
        /// Returns the agreement of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementRequest"> (optional)</param>
        /// <returns>ApiResponse of Agreement</returns>
        ApiResponse<Agreement> SubmitContentAgreementWithHttpInfo(AgreementRequest? agreementRequest = default);
        /// <summary>
        /// Update Asset Review Notes
        /// </summary>
        /// <remarks>
        /// Update notes regarding an asset review.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="assetReviewId">Must be an valid asset review ID.</param>
        /// <param name="updateAssetReviewNotesRequest"> (optional)</param>
        /// <returns></returns>
        void UpdateAssetReviewNotes(string assetReviewId, UpdateAssetReviewNotesRequest? updateAssetReviewNotesRequest = default);

        /// <summary>
        /// Update Asset Review Notes
        /// </summary>
        /// <remarks>
        /// Update notes regarding an asset review.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="assetReviewId">Must be an valid asset review ID.</param>
        /// <param name="updateAssetReviewNotesRequest"> (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> UpdateAssetReviewNotesWithHttpInfo(string assetReviewId, UpdateAssetReviewNotesRequest? updateAssetReviewNotesRequest = default);
        /// <summary>
        /// Upload gallery image
        /// </summary>
        /// <remarks>
        /// Upload a gallery image
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <returns>File</returns>
        File UploadGalleryImage(FileParameter file);

        /// <summary>
        /// Upload gallery image
        /// </summary>
        /// <remarks>
        /// Upload a gallery image
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <returns>ApiResponse of File</returns>
        ApiResponse<File> UploadGalleryImageWithHttpInfo(FileParameter file);
        /// <summary>
        /// Upload icon
        /// </summary>
        /// <remarks>
        /// Upload an icon
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <returns>File</returns>
        File UploadIcon(FileParameter file);

        /// <summary>
        /// Upload icon
        /// </summary>
        /// <remarks>
        /// Upload an icon
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <returns>ApiResponse of File</returns>
        ApiResponse<File> UploadIconWithHttpInfo(FileParameter file);
        /// <summary>
        /// Upload gallery image, icon, emoji or sticker
        /// </summary>
        /// <remarks>
        /// Upload an image, which can be an icon, gallery image, sticker or emoji
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="tag"></param>
        /// <param name="animationStyle"> (optional)</param>
        /// <param name="frames">Required for animated images. Total number of frames of the spritesheet to be animated. (optional)</param>
        /// <param name="framesOverTime">Required for animated images. Animation frames per second. (optional)</param>
        /// <param name="loopStyle"> (optional)</param>
        /// <param name="maskTag"> (optional)</param>
        /// <returns>File</returns>
        File UploadImage(FileParameter file, ImagePurpose tag, ImageAnimationStyle? animationStyle = default, int? frames = default, int? framesOverTime = default, ImageLoopStyle? loopStyle = default, ImageMask? maskTag = default);

        /// <summary>
        /// Upload gallery image, icon, emoji or sticker
        /// </summary>
        /// <remarks>
        /// Upload an image, which can be an icon, gallery image, sticker or emoji
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="tag"></param>
        /// <param name="animationStyle"> (optional)</param>
        /// <param name="frames">Required for animated images. Total number of frames of the spritesheet to be animated. (optional)</param>
        /// <param name="framesOverTime">Required for animated images. Animation frames per second. (optional)</param>
        /// <param name="loopStyle"> (optional)</param>
        /// <param name="maskTag"> (optional)</param>
        /// <returns>ApiResponse of File</returns>
        ApiResponse<File> UploadImageWithHttpInfo(FileParameter file, ImagePurpose tag, ImageAnimationStyle? animationStyle = default, int? frames = default, int? framesOverTime = default, ImageLoopStyle? loopStyle = default, ImageMask? maskTag = default);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IFilesApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Create File
        /// </summary>
        /// <remarks>
        /// Creates a new File object
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFileRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        System.Threading.Tasks.Task<File> CreateFileAsync(CreateFileRequest? createFileRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create File
        /// </summary>
        /// <remarks>
        /// Creates a new File object
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFileRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        System.Threading.Tasks.Task<ApiResponse<File>> CreateFileWithHttpInfoAsync(CreateFileRequest? createFileRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create File Version
        /// </summary>
        /// <remarks>
        /// Creates a new FileVersion. Once a Version has been created, proceed to the &#x60;/file/{fileId}/{versionId}/file/start&#x60; endpoint to start a file upload.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="createFileVersionRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        System.Threading.Tasks.Task<File> CreateFileVersionAsync(string fileId, CreateFileVersionRequest? createFileVersionRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create File Version
        /// </summary>
        /// <remarks>
        /// Creates a new FileVersion. Once a Version has been created, proceed to the &#x60;/file/{fileId}/{versionId}/file/start&#x60; endpoint to start a file upload.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="createFileVersionRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        System.Threading.Tasks.Task<ApiResponse<File>> CreateFileVersionWithHttpInfoAsync(string fileId, CreateFileVersionRequest? createFileVersionRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete File
        /// </summary>
        /// <remarks>
        /// Deletes a File object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        System.Threading.Tasks.Task<File> DeleteFileAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete File
        /// </summary>
        /// <remarks>
        /// Deletes a File object.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        System.Threading.Tasks.Task<ApiResponse<File>> DeleteFileWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete File Version
        /// </summary>
        /// <remarks>
        /// Delete a specific version of a file. You can only delete the latest version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        System.Threading.Tasks.Task<File> DeleteFileVersionAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete File Version
        /// </summary>
        /// <remarks>
        /// Delete a specific version of a file. You can only delete the latest version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        System.Threading.Tasks.Task<ApiResponse<File>> DeleteFileVersionWithHttpInfoAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download File Version
        /// </summary>
        /// <remarks>
        /// Downloads the file with the provided version number.  **Version Note:** Version 0 is always when the file was created. The real data is usually always located in version 1 and up.  **Extension Note:** Files are not guaranteed to have a file extensions. UnityPackage files tends to have it, images through this endpoint do not. You are responsible for appending file extension from the &#x60;extension&#x60; field when necessary.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileParameter</returns>
        System.Threading.Tasks.Task<FileParameter> DownloadFileVersionAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Download File Version
        /// </summary>
        /// <remarks>
        /// Downloads the file with the provided version number.  **Version Note:** Version 0 is always when the file was created. The real data is usually always located in version 1 and up.  **Extension Note:** Files are not guaranteed to have a file extensions. UnityPackage files tends to have it, images through this endpoint do not. You are responsible for appending file extension from the &#x60;extension&#x60; field when necessary.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileParameter)</returns>
        System.Threading.Tasks.Task<ApiResponse<FileParameter>> DownloadFileVersionWithHttpInfoAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Finish FileData Upload
        /// </summary>
        /// <remarks>
        /// Finish an upload of a FileData. This will mark it as \&quot;complete\&quot;. After uploading the &#x60;file&#x60; for Avatars and Worlds you then have to upload a &#x60;signature&#x60; file.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="finishFileDataUploadRequest">Please see documentation on ETag&#39;s: [https://teppen.io/2018/06/23/aws_s3_etags/](https://teppen.io/2018/06/23/aws_s3_etags/)  ETag&#39;s should NOT be present when uploading a &#x60;signature&#x60;. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        System.Threading.Tasks.Task<File> FinishFileDataUploadAsync(string fileId, int versionId, FileDataType fileType, FinishFileDataUploadRequest? finishFileDataUploadRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Finish FileData Upload
        /// </summary>
        /// <remarks>
        /// Finish an upload of a FileData. This will mark it as \&quot;complete\&quot;. After uploading the &#x60;file&#x60; for Avatars and Worlds you then have to upload a &#x60;signature&#x60; file.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="finishFileDataUploadRequest">Please see documentation on ETag&#39;s: [https://teppen.io/2018/06/23/aws_s3_etags/](https://teppen.io/2018/06/23/aws_s3_etags/)  ETag&#39;s should NOT be present when uploading a &#x60;signature&#x60;. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        System.Threading.Tasks.Task<ApiResponse<File>> FinishFileDataUploadWithHttpInfoAsync(string fileId, int versionId, FileDataType fileType, FinishFileDataUploadRequest? finishFileDataUploadRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get AdminAssetBundle
        /// </summary>
        /// <remarks>
        /// Returns an AdminAssetBundle
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="adminAssetBundleId">Must be a valid admin asset bundle ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AdminAssetBundle</returns>
        System.Threading.Tasks.Task<AdminAssetBundle> GetAdminAssetBundleAsync(string adminAssetBundleId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get AdminAssetBundle
        /// </summary>
        /// <remarks>
        /// Returns an AdminAssetBundle
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="adminAssetBundleId">Must be a valid admin asset bundle ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AdminAssetBundle)</returns>
        System.Threading.Tasks.Task<ApiResponse<AdminAssetBundle>> GetAdminAssetBundleWithHttpInfoAsync(string adminAssetBundleId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Content Agreement Status
        /// </summary>
        /// <remarks>
        /// Returns the agreement status of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementCode">The type of agreement (currently content.copyright.owned)</param>
        /// <param name="contentId">The id of the content being uploaded, such as a WorldID, AvatarID, or PropID</param>
        /// <param name="version">The version of the agreement (currently 1)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AgreementStatus</returns>
        System.Threading.Tasks.Task<AgreementStatus> GetContentAgreementStatusAsync(AgreementCode agreementCode, string contentId, int version, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Content Agreement Status
        /// </summary>
        /// <remarks>
        /// Returns the agreement status of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementCode">The type of agreement (currently content.copyright.owned)</param>
        /// <param name="contentId">The id of the content being uploaded, such as a WorldID, AvatarID, or PropID</param>
        /// <param name="version">The version of the agreement (currently 1)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AgreementStatus)</returns>
        System.Threading.Tasks.Task<ApiResponse<AgreementStatus>> GetContentAgreementStatusWithHttpInfoAsync(AgreementCode agreementCode, string contentId, int version, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Show File
        /// </summary>
        /// <remarks>
        /// Shows general information about the \&quot;File\&quot; object. Each File can have several \&quot;Version\&quot;&#39;s, and each Version can have multiple real files or \&quot;Data\&quot; blobs.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        System.Threading.Tasks.Task<File> GetFileAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Show File
        /// </summary>
        /// <remarks>
        /// Shows general information about the \&quot;File\&quot; object. Each File can have several \&quot;Version\&quot;&#39;s, and each Version can have multiple real files or \&quot;Data\&quot; blobs.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        System.Threading.Tasks.Task<ApiResponse<File>> GetFileWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get File Version Analysis
        /// </summary>
        /// <remarks>
        /// Get the performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileAnalysis</returns>
        System.Threading.Tasks.Task<FileAnalysis> GetFileAnalysisAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get File Version Analysis
        /// </summary>
        /// <remarks>
        /// Get the performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileAnalysis)</returns>
        System.Threading.Tasks.Task<ApiResponse<FileAnalysis>> GetFileAnalysisWithHttpInfoAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get File Version Analysis Security
        /// </summary>
        /// <remarks>
        /// Get the security performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileAnalysis</returns>
        System.Threading.Tasks.Task<FileAnalysis> GetFileAnalysisSecurityAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get File Version Analysis Security
        /// </summary>
        /// <remarks>
        /// Get the security performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileAnalysis)</returns>
        System.Threading.Tasks.Task<ApiResponse<FileAnalysis>> GetFileAnalysisSecurityWithHttpInfoAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get File Version Analysis Standard
        /// </summary>
        /// <remarks>
        /// Get the standard performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileAnalysis</returns>
        System.Threading.Tasks.Task<FileAnalysis> GetFileAnalysisStandardAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get File Version Analysis Standard
        /// </summary>
        /// <remarks>
        /// Get the standard performance analysis for the uploaded assets of an avatar
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileAnalysis)</returns>
        System.Threading.Tasks.Task<ApiResponse<FileAnalysis>> GetFileAnalysisStandardWithHttpInfoAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check FileData Upload Status
        /// </summary>
        /// <remarks>
        /// Retrieves the upload status for file upload. Can currently only be accessed when &#x60;status&#x60; is &#x60;waiting&#x60;. Trying to access it on a file version already uploaded currently times out.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileVersionUploadStatus</returns>
        System.Threading.Tasks.Task<FileVersionUploadStatus> GetFileDataUploadStatusAsync(string fileId, int versionId, FileDataType fileType, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Check FileData Upload Status
        /// </summary>
        /// <remarks>
        /// Retrieves the upload status for file upload. Can currently only be accessed when &#x60;status&#x60; is &#x60;waiting&#x60;. Trying to access it on a file version already uploaded currently times out.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileVersionUploadStatus)</returns>
        System.Threading.Tasks.Task<ApiResponse<FileVersionUploadStatus>> GetFileDataUploadStatusWithHttpInfoAsync(string fileId, int versionId, FileDataType fileType, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Files
        /// </summary>
        /// <remarks>
        /// Returns a list of files
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="galleryId">The avatar whose gallery to list. Required when &#x60;tag&#x60; is &#x60;avatargallery&#x60;. (optional)</param>
        /// <param name="tag">Tag, for example \&quot;icon\&quot; or \&quot;gallery\&quot;, not included by default. (optional)</param>
        /// <param name="userId">UserID, will always generate a 500 permission error. (optional) (deprecated)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;File&gt;</returns>
        System.Threading.Tasks.Task<List<File>> GetFilesAsync(string? galleryId = default, string? tag = default, string? userId = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Files
        /// </summary>
        /// <remarks>
        /// Returns a list of files
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="galleryId">The avatar whose gallery to list. Required when &#x60;tag&#x60; is &#x60;avatargallery&#x60;. (optional)</param>
        /// <param name="tag">Tag, for example \&quot;icon\&quot; or \&quot;gallery\&quot;, not included by default. (optional)</param>
        /// <param name="userId">UserID, will always generate a 500 permission error. (optional) (deprecated)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;File&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<File>>> GetFilesWithHttpInfoAsync(string? galleryId = default, string? tag = default, string? userId = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Group Gallery File Order
        /// </summary>
        /// <remarks>
        /// Set the order of the files in a group gallery
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupGalleryFileOrderRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupGalleryFileOrder</returns>
        System.Threading.Tasks.Task<GroupGalleryFileOrder> SetGroupGalleryFileOrderAsync(GroupGalleryFileOrderRequest? groupGalleryFileOrderRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Set Group Gallery File Order
        /// </summary>
        /// <remarks>
        /// Set the order of the files in a group gallery
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupGalleryFileOrderRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupGalleryFileOrder)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupGalleryFileOrder>> SetGroupGalleryFileOrderWithHttpInfoAsync(GroupGalleryFileOrderRequest? groupGalleryFileOrderRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Start FileData Upload
        /// </summary>
        /// <remarks>
        /// Starts an upload of a specific FilePart. This endpoint will return an AWS URL which you can PUT data to. You need to call this and receive a new AWS API URL for each &#x60;partNumber&#x60;. Please see AWS&#39;s REST documentation on \&quot;PUT Object to S3\&quot; on how to upload. Once all parts has been uploaded, proceed to &#x60;/finish&#x60; endpoint.  **Note:** &#x60;nextPartNumber&#x60; seems like it is always ignored. Despite it returning 0, first partNumber is always 1.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="partNumber">The part number to start uploading. If not provided, the first part will be started. (optional) (deprecated)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileUploadURL</returns>
        System.Threading.Tasks.Task<FileUploadURL> StartFileDataUploadAsync(string fileId, int versionId, FileDataType fileType, int? partNumber = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Start FileData Upload
        /// </summary>
        /// <remarks>
        /// Starts an upload of a specific FilePart. This endpoint will return an AWS URL which you can PUT data to. You need to call this and receive a new AWS API URL for each &#x60;partNumber&#x60;. Please see AWS&#39;s REST documentation on \&quot;PUT Object to S3\&quot; on how to upload. Once all parts has been uploaded, proceed to &#x60;/finish&#x60; endpoint.  **Note:** &#x60;nextPartNumber&#x60; seems like it is always ignored. Despite it returning 0, first partNumber is always 1.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="partNumber">The part number to start uploading. If not provided, the first part will be started. (optional) (deprecated)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileUploadURL)</returns>
        System.Threading.Tasks.Task<ApiResponse<FileUploadURL>> StartFileDataUploadWithHttpInfoAsync(string fileId, int versionId, FileDataType fileType, int? partNumber = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit Content Agreement
        /// </summary>
        /// <remarks>
        /// Returns the agreement of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Agreement</returns>
        System.Threading.Tasks.Task<Agreement> SubmitContentAgreementAsync(AgreementRequest? agreementRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Submit Content Agreement
        /// </summary>
        /// <remarks>
        /// Returns the agreement of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Agreement)</returns>
        System.Threading.Tasks.Task<ApiResponse<Agreement>> SubmitContentAgreementWithHttpInfoAsync(AgreementRequest? agreementRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Asset Review Notes
        /// </summary>
        /// <remarks>
        /// Update notes regarding an asset review.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="assetReviewId">Must be an valid asset review ID.</param>
        /// <param name="updateAssetReviewNotesRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task UpdateAssetReviewNotesAsync(string assetReviewId, UpdateAssetReviewNotesRequest? updateAssetReviewNotesRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Asset Review Notes
        /// </summary>
        /// <remarks>
        /// Update notes regarding an asset review.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="assetReviewId">Must be an valid asset review ID.</param>
        /// <param name="updateAssetReviewNotesRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> UpdateAssetReviewNotesWithHttpInfoAsync(string assetReviewId, UpdateAssetReviewNotesRequest? updateAssetReviewNotesRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload gallery image
        /// </summary>
        /// <remarks>
        /// Upload a gallery image
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        System.Threading.Tasks.Task<File> UploadGalleryImageAsync(FileParameter file, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload gallery image
        /// </summary>
        /// <remarks>
        /// Upload a gallery image
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        System.Threading.Tasks.Task<ApiResponse<File>> UploadGalleryImageWithHttpInfoAsync(FileParameter file, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload icon
        /// </summary>
        /// <remarks>
        /// Upload an icon
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        System.Threading.Tasks.Task<File> UploadIconAsync(FileParameter file, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload icon
        /// </summary>
        /// <remarks>
        /// Upload an icon
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        System.Threading.Tasks.Task<ApiResponse<File>> UploadIconWithHttpInfoAsync(FileParameter file, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload gallery image, icon, emoji or sticker
        /// </summary>
        /// <remarks>
        /// Upload an image, which can be an icon, gallery image, sticker or emoji
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="tag"></param>
        /// <param name="animationStyle"> (optional)</param>
        /// <param name="frames">Required for animated images. Total number of frames of the spritesheet to be animated. (optional)</param>
        /// <param name="framesOverTime">Required for animated images. Animation frames per second. (optional)</param>
        /// <param name="loopStyle"> (optional)</param>
        /// <param name="maskTag"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        System.Threading.Tasks.Task<File> UploadImageAsync(FileParameter file, ImagePurpose tag, ImageAnimationStyle? animationStyle = default, int? frames = default, int? framesOverTime = default, ImageLoopStyle? loopStyle = default, ImageMask? maskTag = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload gallery image, icon, emoji or sticker
        /// </summary>
        /// <remarks>
        /// Upload an image, which can be an icon, gallery image, sticker or emoji
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="tag"></param>
        /// <param name="animationStyle"> (optional)</param>
        /// <param name="frames">Required for animated images. Total number of frames of the spritesheet to be animated. (optional)</param>
        /// <param name="framesOverTime">Required for animated images. Animation frames per second. (optional)</param>
        /// <param name="loopStyle"> (optional)</param>
        /// <param name="maskTag"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        System.Threading.Tasks.Task<ApiResponse<File>> UploadImageWithHttpInfoAsync(FileParameter file, ImagePurpose tag, ImageAnimationStyle? animationStyle = default, int? frames = default, int? framesOverTime = default, ImageLoopStyle? loopStyle = default, ImageMask? maskTag = default, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IFilesApi : IFilesApiSync, IFilesApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class FilesApi : IDisposable, IFilesApi
    {
        private VRChat.API.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="FilesApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public FilesApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FilesApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public FilesApi(string basePath)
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
        /// Initializes a new instance of the <see cref="FilesApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public FilesApi(VRChat.API.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="FilesApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public FilesApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FilesApi"/> class.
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
        public FilesApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="FilesApi"/> class using Configuration object.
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
        public FilesApi(HttpClient client, VRChat.API.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="FilesApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public FilesApi(VRChat.API.Client.ISynchronousClient client, VRChat.API.Client.IAsynchronousClient asyncClient, VRChat.API.Client.IReadableConfiguration configuration)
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
        /// Create File Creates a new File object
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFileRequest"> (optional)</param>
        /// <returns>File</returns>
        public File CreateFile(CreateFileRequest? createFileRequest = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = CreateFileWithHttpInfo(createFileRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateFile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create File Creates a new File object
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFileRequest"> (optional)</param>
        /// <returns>ApiResponse of File</returns>
        public VRChat.API.Client.ApiResponse<File> CreateFileWithHttpInfo(CreateFileRequest? createFileRequest = default)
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

            localVarRequestOptions.Data = createFileRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<File>("/file", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Create File Creates a new File object
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFileRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        public async System.Threading.Tasks.Task<File> CreateFileAsync(CreateFileRequest? createFileRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = await CreateFileWithHttpInfoAsync(createFileRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateFile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create File Creates a new File object
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFileRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<File>> CreateFileWithHttpInfoAsync(CreateFileRequest? createFileRequest = default, System.Threading.CancellationToken cancellationToken = default)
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

            localVarRequestOptions.Data = createFileRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<File>("/file", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Create File Version Creates a new FileVersion. Once a Version has been created, proceed to the &#x60;/file/{fileId}/{versionId}/file/start&#x60; endpoint to start a file upload.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="createFileVersionRequest"> (optional)</param>
        /// <returns>File</returns>
        public File CreateFileVersion(string fileId, CreateFileVersionRequest? createFileVersionRequest = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = CreateFileVersionWithHttpInfo(fileId, createFileVersionRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateFileVersion", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create File Version Creates a new FileVersion. Once a Version has been created, proceed to the &#x60;/file/{fileId}/{versionId}/file/start&#x60; endpoint to start a file upload.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="createFileVersionRequest"> (optional)</param>
        /// <returns>ApiResponse of File</returns>
        public VRChat.API.Client.ApiResponse<File> CreateFileVersionWithHttpInfo(string fileId, CreateFileVersionRequest? createFileVersionRequest = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->CreateFileVersion");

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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
            localVarRequestOptions.Data = createFileVersionRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<File>("/file/{fileId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Create File Version Creates a new FileVersion. Once a Version has been created, proceed to the &#x60;/file/{fileId}/{versionId}/file/start&#x60; endpoint to start a file upload.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="createFileVersionRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        public async System.Threading.Tasks.Task<File> CreateFileVersionAsync(string fileId, CreateFileVersionRequest? createFileVersionRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = await CreateFileVersionWithHttpInfoAsync(fileId, createFileVersionRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateFileVersion", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create File Version Creates a new FileVersion. Once a Version has been created, proceed to the &#x60;/file/{fileId}/{versionId}/file/start&#x60; endpoint to start a file upload.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="createFileVersionRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<File>> CreateFileVersionWithHttpInfoAsync(string fileId, CreateFileVersionRequest? createFileVersionRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->CreateFileVersion");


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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
            localVarRequestOptions.Data = createFileVersionRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<File>("/file/{fileId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Delete File Deletes a File object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <returns>File</returns>
        public File DeleteFile(string fileId)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = DeleteFileWithHttpInfo(fileId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteFile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete File Deletes a File object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <returns>ApiResponse of File</returns>
        public VRChat.API.Client.ApiResponse<File> DeleteFileWithHttpInfo(string fileId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->DeleteFile");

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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<File>("/file/{fileId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Delete File Deletes a File object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        public async System.Threading.Tasks.Task<File> DeleteFileAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = await DeleteFileWithHttpInfoAsync(fileId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteFile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete File Deletes a File object.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<File>> DeleteFileWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->DeleteFile");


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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<File>("/file/{fileId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Delete File Version Delete a specific version of a file. You can only delete the latest version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>File</returns>
        public File DeleteFileVersion(string fileId, int versionId)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = DeleteFileVersionWithHttpInfo(fileId, versionId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteFileVersion", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete File Version Delete a specific version of a file. You can only delete the latest version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of File</returns>
        public VRChat.API.Client.ApiResponse<File> DeleteFileVersionWithHttpInfo(string fileId, int versionId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->DeleteFileVersion");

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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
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
                var localVarResponse = this.Client.Delete<File>("/file/{fileId}/{versionId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Delete File Version Delete a specific version of a file. You can only delete the latest version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        public async System.Threading.Tasks.Task<File> DeleteFileVersionAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = await DeleteFileVersionWithHttpInfoAsync(fileId, versionId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteFileVersion", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete File Version Delete a specific version of a file. You can only delete the latest version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<File>> DeleteFileVersionWithHttpInfoAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->DeleteFileVersion");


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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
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
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<File>("/file/{fileId}/{versionId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Download File Version Downloads the file with the provided version number.  **Version Note:** Version 0 is always when the file was created. The real data is usually always located in version 1 and up.  **Extension Note:** Files are not guaranteed to have a file extensions. UnityPackage files tends to have it, images through this endpoint do not. You are responsible for appending file extension from the &#x60;extension&#x60; field when necessary.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>FileParameter</returns>
        public FileParameter DownloadFileVersion(string fileId, int versionId)
        {
            VRChat.API.Client.ApiResponse<FileParameter> localVarResponse = DownloadFileVersionWithHttpInfo(fileId, versionId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DownloadFileVersion", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Download File Version Downloads the file with the provided version number.  **Version Note:** Version 0 is always when the file was created. The real data is usually always located in version 1 and up.  **Extension Note:** Files are not guaranteed to have a file extensions. UnityPackage files tends to have it, images through this endpoint do not. You are responsible for appending file extension from the &#x60;extension&#x60; field when necessary.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of FileParameter</returns>
        public VRChat.API.Client.ApiResponse<FileParameter> DownloadFileVersionWithHttpInfo(string fileId, int versionId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->DownloadFileVersion");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "image/*",
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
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
                var localVarResponse = this.Client.Get<FileParameter>("/file/{fileId}/{versionId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileParameter>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileParameter), ex.Message);
            }
        }

        /// <summary>
        /// Download File Version Downloads the file with the provided version number.  **Version Note:** Version 0 is always when the file was created. The real data is usually always located in version 1 and up.  **Extension Note:** Files are not guaranteed to have a file extensions. UnityPackage files tends to have it, images through this endpoint do not. You are responsible for appending file extension from the &#x60;extension&#x60; field when necessary.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileParameter</returns>
        public async System.Threading.Tasks.Task<FileParameter> DownloadFileVersionAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<FileParameter> localVarResponse = await DownloadFileVersionWithHttpInfoAsync(fileId, versionId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DownloadFileVersion", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Download File Version Downloads the file with the provided version number.  **Version Note:** Version 0 is always when the file was created. The real data is usually always located in version 1 and up.  **Extension Note:** Files are not guaranteed to have a file extensions. UnityPackage files tends to have it, images through this endpoint do not. You are responsible for appending file extension from the &#x60;extension&#x60; field when necessary.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileParameter)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<FileParameter>> DownloadFileVersionWithHttpInfoAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->DownloadFileVersion");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "image/*",
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<FileParameter>("/file/{fileId}/{versionId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileParameter>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileParameter), ex.Message);
            }
        }

        /// <summary>
        /// Finish FileData Upload Finish an upload of a FileData. This will mark it as \&quot;complete\&quot;. After uploading the &#x60;file&#x60; for Avatars and Worlds you then have to upload a &#x60;signature&#x60; file.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="finishFileDataUploadRequest">Please see documentation on ETag&#39;s: [https://teppen.io/2018/06/23/aws_s3_etags/](https://teppen.io/2018/06/23/aws_s3_etags/)  ETag&#39;s should NOT be present when uploading a &#x60;signature&#x60;. (optional)</param>
        /// <returns>File</returns>
        public File FinishFileDataUpload(string fileId, int versionId, FileDataType fileType, FinishFileDataUploadRequest? finishFileDataUploadRequest = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = FinishFileDataUploadWithHttpInfo(fileId, versionId, fileType, finishFileDataUploadRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("FinishFileDataUpload", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Finish FileData Upload Finish an upload of a FileData. This will mark it as \&quot;complete\&quot;. After uploading the &#x60;file&#x60; for Avatars and Worlds you then have to upload a &#x60;signature&#x60; file.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="finishFileDataUploadRequest">Please see documentation on ETag&#39;s: [https://teppen.io/2018/06/23/aws_s3_etags/](https://teppen.io/2018/06/23/aws_s3_etags/)  ETag&#39;s should NOT be present when uploading a &#x60;signature&#x60;. (optional)</param>
        /// <returns>ApiResponse of File</returns>
        public VRChat.API.Client.ApiResponse<File> FinishFileDataUploadWithHttpInfo(string fileId, int versionId, FileDataType fileType, FinishFileDataUploadRequest? finishFileDataUploadRequest = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->FinishFileDataUpload");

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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
            localVarRequestOptions.PathParameters.Add("versionId", VRChat.API.Client.ClientUtils.ParameterToString(versionId)); // path parameter
            localVarRequestOptions.PathParameters.Add("fileType", VRChat.API.Client.ClientUtils.ParameterToString(fileType)); // path parameter
            localVarRequestOptions.Data = finishFileDataUploadRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<File>("/file/{fileId}/{versionId}/{fileType}/finish", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Finish FileData Upload Finish an upload of a FileData. This will mark it as \&quot;complete\&quot;. After uploading the &#x60;file&#x60; for Avatars and Worlds you then have to upload a &#x60;signature&#x60; file.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="finishFileDataUploadRequest">Please see documentation on ETag&#39;s: [https://teppen.io/2018/06/23/aws_s3_etags/](https://teppen.io/2018/06/23/aws_s3_etags/)  ETag&#39;s should NOT be present when uploading a &#x60;signature&#x60;. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        public async System.Threading.Tasks.Task<File> FinishFileDataUploadAsync(string fileId, int versionId, FileDataType fileType, FinishFileDataUploadRequest? finishFileDataUploadRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = await FinishFileDataUploadWithHttpInfoAsync(fileId, versionId, fileType, finishFileDataUploadRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("FinishFileDataUpload", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Finish FileData Upload Finish an upload of a FileData. This will mark it as \&quot;complete\&quot;. After uploading the &#x60;file&#x60; for Avatars and Worlds you then have to upload a &#x60;signature&#x60; file.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="finishFileDataUploadRequest">Please see documentation on ETag&#39;s: [https://teppen.io/2018/06/23/aws_s3_etags/](https://teppen.io/2018/06/23/aws_s3_etags/)  ETag&#39;s should NOT be present when uploading a &#x60;signature&#x60;. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<File>> FinishFileDataUploadWithHttpInfoAsync(string fileId, int versionId, FileDataType fileType, FinishFileDataUploadRequest? finishFileDataUploadRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->FinishFileDataUpload");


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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
            localVarRequestOptions.PathParameters.Add("versionId", VRChat.API.Client.ClientUtils.ParameterToString(versionId)); // path parameter
            localVarRequestOptions.PathParameters.Add("fileType", VRChat.API.Client.ClientUtils.ParameterToString(fileType)); // path parameter
            localVarRequestOptions.Data = finishFileDataUploadRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<File>("/file/{fileId}/{versionId}/{fileType}/finish", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Get AdminAssetBundle Returns an AdminAssetBundle
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="adminAssetBundleId">Must be a valid admin asset bundle ID.</param>
        /// <returns>AdminAssetBundle</returns>
        public AdminAssetBundle GetAdminAssetBundle(string adminAssetBundleId)
        {
            VRChat.API.Client.ApiResponse<AdminAssetBundle> localVarResponse = GetAdminAssetBundleWithHttpInfo(adminAssetBundleId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAdminAssetBundle", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get AdminAssetBundle Returns an AdminAssetBundle
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="adminAssetBundleId">Must be a valid admin asset bundle ID.</param>
        /// <returns>ApiResponse of AdminAssetBundle</returns>
        public VRChat.API.Client.ApiResponse<AdminAssetBundle> GetAdminAssetBundleWithHttpInfo(string adminAssetBundleId)
        {
            // verify the required parameter 'adminAssetBundleId' is set
            if (adminAssetBundleId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'adminAssetBundleId' when calling FilesApi->GetAdminAssetBundle");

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

            localVarRequestOptions.PathParameters.Add("adminAssetBundleId", VRChat.API.Client.ClientUtils.ParameterToString(adminAssetBundleId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<AdminAssetBundle>("/adminassetbundles/{adminAssetBundleId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<AdminAssetBundle>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(AdminAssetBundle), ex.Message);
            }
        }

        /// <summary>
        /// Get AdminAssetBundle Returns an AdminAssetBundle
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="adminAssetBundleId">Must be a valid admin asset bundle ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AdminAssetBundle</returns>
        public async System.Threading.Tasks.Task<AdminAssetBundle> GetAdminAssetBundleAsync(string adminAssetBundleId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<AdminAssetBundle> localVarResponse = await GetAdminAssetBundleWithHttpInfoAsync(adminAssetBundleId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAdminAssetBundle", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get AdminAssetBundle Returns an AdminAssetBundle
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="adminAssetBundleId">Must be a valid admin asset bundle ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AdminAssetBundle)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<AdminAssetBundle>> GetAdminAssetBundleWithHttpInfoAsync(string adminAssetBundleId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'adminAssetBundleId' is set
            if (adminAssetBundleId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'adminAssetBundleId' when calling FilesApi->GetAdminAssetBundle");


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

            localVarRequestOptions.PathParameters.Add("adminAssetBundleId", VRChat.API.Client.ClientUtils.ParameterToString(adminAssetBundleId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<AdminAssetBundle>("/adminassetbundles/{adminAssetBundleId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<AdminAssetBundle>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(AdminAssetBundle), ex.Message);
            }
        }

        /// <summary>
        /// Get Content Agreement Status Returns the agreement status of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementCode">The type of agreement (currently content.copyright.owned)</param>
        /// <param name="contentId">The id of the content being uploaded, such as a WorldID, AvatarID, or PropID</param>
        /// <param name="version">The version of the agreement (currently 1)</param>
        /// <returns>AgreementStatus</returns>
        public AgreementStatus GetContentAgreementStatus(AgreementCode agreementCode, string contentId, int version)
        {
            VRChat.API.Client.ApiResponse<AgreementStatus> localVarResponse = GetContentAgreementStatusWithHttpInfo(agreementCode, contentId, version);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetContentAgreementStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Content Agreement Status Returns the agreement status of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementCode">The type of agreement (currently content.copyright.owned)</param>
        /// <param name="contentId">The id of the content being uploaded, such as a WorldID, AvatarID, or PropID</param>
        /// <param name="version">The version of the agreement (currently 1)</param>
        /// <returns>ApiResponse of AgreementStatus</returns>
        public VRChat.API.Client.ApiResponse<AgreementStatus> GetContentAgreementStatusWithHttpInfo(AgreementCode agreementCode, string contentId, int version)
        {
            // verify the required parameter 'contentId' is set
            if (contentId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'contentId' when calling FilesApi->GetContentAgreementStatus");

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

            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "agreementCode", agreementCode));
            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "contentId", contentId));
            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "version", version));

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<AgreementStatus>("/agreement", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<AgreementStatus>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(AgreementStatus), ex.Message);
            }
        }

        /// <summary>
        /// Get Content Agreement Status Returns the agreement status of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementCode">The type of agreement (currently content.copyright.owned)</param>
        /// <param name="contentId">The id of the content being uploaded, such as a WorldID, AvatarID, or PropID</param>
        /// <param name="version">The version of the agreement (currently 1)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AgreementStatus</returns>
        public async System.Threading.Tasks.Task<AgreementStatus> GetContentAgreementStatusAsync(AgreementCode agreementCode, string contentId, int version, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<AgreementStatus> localVarResponse = await GetContentAgreementStatusWithHttpInfoAsync(agreementCode, contentId, version, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetContentAgreementStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Content Agreement Status Returns the agreement status of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementCode">The type of agreement (currently content.copyright.owned)</param>
        /// <param name="contentId">The id of the content being uploaded, such as a WorldID, AvatarID, or PropID</param>
        /// <param name="version">The version of the agreement (currently 1)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AgreementStatus)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<AgreementStatus>> GetContentAgreementStatusWithHttpInfoAsync(AgreementCode agreementCode, string contentId, int version, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'contentId' is set
            if (contentId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'contentId' when calling FilesApi->GetContentAgreementStatus");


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

            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "agreementCode", agreementCode));
            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "contentId", contentId));
            localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "version", version));

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<AgreementStatus>("/agreement", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<AgreementStatus>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(AgreementStatus), ex.Message);
            }
        }

        /// <summary>
        /// Show File Shows general information about the \&quot;File\&quot; object. Each File can have several \&quot;Version\&quot;&#39;s, and each Version can have multiple real files or \&quot;Data\&quot; blobs.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <returns>File</returns>
        public File GetFile(string fileId)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = GetFileWithHttpInfo(fileId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show File Shows general information about the \&quot;File\&quot; object. Each File can have several \&quot;Version\&quot;&#39;s, and each Version can have multiple real files or \&quot;Data\&quot; blobs.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <returns>ApiResponse of File</returns>
        public VRChat.API.Client.ApiResponse<File> GetFileWithHttpInfo(string fileId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFile");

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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<File>("/file/{fileId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Show File Shows general information about the \&quot;File\&quot; object. Each File can have several \&quot;Version\&quot;&#39;s, and each Version can have multiple real files or \&quot;Data\&quot; blobs.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        public async System.Threading.Tasks.Task<File> GetFileAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = await GetFileWithHttpInfoAsync(fileId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFile", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show File Shows general information about the \&quot;File\&quot; object. Each File can have several \&quot;Version\&quot;&#39;s, and each Version can have multiple real files or \&quot;Data\&quot; blobs.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<File>> GetFileWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFile");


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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<File>("/file/{fileId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Get File Version Analysis Get the performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>FileAnalysis</returns>
        public FileAnalysis GetFileAnalysis(string fileId, int versionId)
        {
            VRChat.API.Client.ApiResponse<FileAnalysis> localVarResponse = GetFileAnalysisWithHttpInfo(fileId, versionId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileAnalysis", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get File Version Analysis Get the performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of FileAnalysis</returns>
        public VRChat.API.Client.ApiResponse<FileAnalysis> GetFileAnalysisWithHttpInfo(string fileId, int versionId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileAnalysis");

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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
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
                var localVarResponse = this.Client.Get<FileAnalysis>("/analysis/{fileId}/{versionId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileAnalysis>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileAnalysis), ex.Message);
            }
        }

        /// <summary>
        /// Get File Version Analysis Get the performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileAnalysis</returns>
        public async System.Threading.Tasks.Task<FileAnalysis> GetFileAnalysisAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<FileAnalysis> localVarResponse = await GetFileAnalysisWithHttpInfoAsync(fileId, versionId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileAnalysis", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get File Version Analysis Get the performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileAnalysis)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<FileAnalysis>> GetFileAnalysisWithHttpInfoAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileAnalysis");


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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<FileAnalysis>("/analysis/{fileId}/{versionId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileAnalysis>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileAnalysis), ex.Message);
            }
        }

        /// <summary>
        /// Get File Version Analysis Security Get the security performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>FileAnalysis</returns>
        public FileAnalysis GetFileAnalysisSecurity(string fileId, int versionId)
        {
            VRChat.API.Client.ApiResponse<FileAnalysis> localVarResponse = GetFileAnalysisSecurityWithHttpInfo(fileId, versionId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileAnalysisSecurity", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get File Version Analysis Security Get the security performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of FileAnalysis</returns>
        public VRChat.API.Client.ApiResponse<FileAnalysis> GetFileAnalysisSecurityWithHttpInfo(string fileId, int versionId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileAnalysisSecurity");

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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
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
                var localVarResponse = this.Client.Get<FileAnalysis>("/analysis/{fileId}/{versionId}/security", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileAnalysis>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileAnalysis), ex.Message);
            }
        }

        /// <summary>
        /// Get File Version Analysis Security Get the security performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileAnalysis</returns>
        public async System.Threading.Tasks.Task<FileAnalysis> GetFileAnalysisSecurityAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<FileAnalysis> localVarResponse = await GetFileAnalysisSecurityWithHttpInfoAsync(fileId, versionId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileAnalysisSecurity", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get File Version Analysis Security Get the security performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileAnalysis)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<FileAnalysis>> GetFileAnalysisSecurityWithHttpInfoAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileAnalysisSecurity");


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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<FileAnalysis>("/analysis/{fileId}/{versionId}/security", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileAnalysis>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileAnalysis), ex.Message);
            }
        }

        /// <summary>
        /// Get File Version Analysis Standard Get the standard performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>FileAnalysis</returns>
        public FileAnalysis GetFileAnalysisStandard(string fileId, int versionId)
        {
            VRChat.API.Client.ApiResponse<FileAnalysis> localVarResponse = GetFileAnalysisStandardWithHttpInfo(fileId, versionId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileAnalysisStandard", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get File Version Analysis Standard Get the standard performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <returns>ApiResponse of FileAnalysis</returns>
        public VRChat.API.Client.ApiResponse<FileAnalysis> GetFileAnalysisStandardWithHttpInfo(string fileId, int versionId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileAnalysisStandard");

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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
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
                var localVarResponse = this.Client.Get<FileAnalysis>("/analysis/{fileId}/{versionId}/standard", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileAnalysis>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileAnalysis), ex.Message);
            }
        }

        /// <summary>
        /// Get File Version Analysis Standard Get the standard performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileAnalysis</returns>
        public async System.Threading.Tasks.Task<FileAnalysis> GetFileAnalysisStandardAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<FileAnalysis> localVarResponse = await GetFileAnalysisStandardWithHttpInfoAsync(fileId, versionId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileAnalysisStandard", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get File Version Analysis Standard Get the standard performance analysis for the uploaded assets of an avatar
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileAnalysis)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<FileAnalysis>> GetFileAnalysisStandardWithHttpInfoAsync(string fileId, int versionId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileAnalysisStandard");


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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<FileAnalysis>("/analysis/{fileId}/{versionId}/standard", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileAnalysis>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileAnalysis), ex.Message);
            }
        }

        /// <summary>
        /// Check FileData Upload Status Retrieves the upload status for file upload. Can currently only be accessed when &#x60;status&#x60; is &#x60;waiting&#x60;. Trying to access it on a file version already uploaded currently times out.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <returns>FileVersionUploadStatus</returns>
        public FileVersionUploadStatus GetFileDataUploadStatus(string fileId, int versionId, FileDataType fileType)
        {
            VRChat.API.Client.ApiResponse<FileVersionUploadStatus> localVarResponse = GetFileDataUploadStatusWithHttpInfo(fileId, versionId, fileType);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileDataUploadStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Check FileData Upload Status Retrieves the upload status for file upload. Can currently only be accessed when &#x60;status&#x60; is &#x60;waiting&#x60;. Trying to access it on a file version already uploaded currently times out.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <returns>ApiResponse of FileVersionUploadStatus</returns>
        public VRChat.API.Client.ApiResponse<FileVersionUploadStatus> GetFileDataUploadStatusWithHttpInfo(string fileId, int versionId, FileDataType fileType)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileDataUploadStatus");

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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
            localVarRequestOptions.PathParameters.Add("versionId", VRChat.API.Client.ClientUtils.ParameterToString(versionId)); // path parameter
            localVarRequestOptions.PathParameters.Add("fileType", VRChat.API.Client.ClientUtils.ParameterToString(fileType)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<FileVersionUploadStatus>("/file/{fileId}/{versionId}/{fileType}/status", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileVersionUploadStatus>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileVersionUploadStatus), ex.Message);
            }
        }

        /// <summary>
        /// Check FileData Upload Status Retrieves the upload status for file upload. Can currently only be accessed when &#x60;status&#x60; is &#x60;waiting&#x60;. Trying to access it on a file version already uploaded currently times out.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileVersionUploadStatus</returns>
        public async System.Threading.Tasks.Task<FileVersionUploadStatus> GetFileDataUploadStatusAsync(string fileId, int versionId, FileDataType fileType, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<FileVersionUploadStatus> localVarResponse = await GetFileDataUploadStatusWithHttpInfoAsync(fileId, versionId, fileType, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileDataUploadStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Check FileData Upload Status Retrieves the upload status for file upload. Can currently only be accessed when &#x60;status&#x60; is &#x60;waiting&#x60;. Trying to access it on a file version already uploaded currently times out.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileVersionUploadStatus)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<FileVersionUploadStatus>> GetFileDataUploadStatusWithHttpInfoAsync(string fileId, int versionId, FileDataType fileType, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileDataUploadStatus");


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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
            localVarRequestOptions.PathParameters.Add("versionId", VRChat.API.Client.ClientUtils.ParameterToString(versionId)); // path parameter
            localVarRequestOptions.PathParameters.Add("fileType", VRChat.API.Client.ClientUtils.ParameterToString(fileType)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<FileVersionUploadStatus>("/file/{fileId}/{versionId}/{fileType}/status", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileVersionUploadStatus>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileVersionUploadStatus), ex.Message);
            }
        }

        /// <summary>
        /// List Files Returns a list of files
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="galleryId">The avatar whose gallery to list. Required when &#x60;tag&#x60; is &#x60;avatargallery&#x60;. (optional)</param>
        /// <param name="tag">Tag, for example \&quot;icon\&quot; or \&quot;gallery\&quot;, not included by default. (optional)</param>
        /// <param name="userId">UserID, will always generate a 500 permission error. (optional) (deprecated)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;File&gt;</returns>
        public List<File> GetFiles(string? galleryId = default, string? tag = default, string? userId = default, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<File>> localVarResponse = GetFilesWithHttpInfo(galleryId, tag, userId, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFiles", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Files Returns a list of files
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="galleryId">The avatar whose gallery to list. Required when &#x60;tag&#x60; is &#x60;avatargallery&#x60;. (optional)</param>
        /// <param name="tag">Tag, for example \&quot;icon\&quot; or \&quot;gallery\&quot;, not included by default. (optional)</param>
        /// <param name="userId">UserID, will always generate a 500 permission error. (optional) (deprecated)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;File&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<File>> GetFilesWithHttpInfo(string? galleryId = default, string? tag = default, string? userId = default, int? n = default, int? offset = default)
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

            if (galleryId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "galleryId", galleryId));
            }
            if (tag != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "tag", tag));
            }
            if (userId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "userId", userId));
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
                var localVarResponse = this.Client.Get<List<File>>("/files", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<File>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<File>), ex.Message);
            }
        }

        /// <summary>
        /// List Files Returns a list of files
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="galleryId">The avatar whose gallery to list. Required when &#x60;tag&#x60; is &#x60;avatargallery&#x60;. (optional)</param>
        /// <param name="tag">Tag, for example \&quot;icon\&quot; or \&quot;gallery\&quot;, not included by default. (optional)</param>
        /// <param name="userId">UserID, will always generate a 500 permission error. (optional) (deprecated)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;File&gt;</returns>
        public async System.Threading.Tasks.Task<List<File>> GetFilesAsync(string? galleryId = default, string? tag = default, string? userId = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<File>> localVarResponse = await GetFilesWithHttpInfoAsync(galleryId, tag, userId, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFiles", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// List Files Returns a list of files
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="galleryId">The avatar whose gallery to list. Required when &#x60;tag&#x60; is &#x60;avatargallery&#x60;. (optional)</param>
        /// <param name="tag">Tag, for example \&quot;icon\&quot; or \&quot;gallery\&quot;, not included by default. (optional)</param>
        /// <param name="userId">UserID, will always generate a 500 permission error. (optional) (deprecated)</param>
        /// <param name="n">The number of objects to return. (optional, default to 60)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;File&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<File>>> GetFilesWithHttpInfoAsync(string? galleryId = default, string? tag = default, string? userId = default, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (galleryId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "galleryId", galleryId));
            }
            if (tag != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "tag", tag));
            }
            if (userId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "userId", userId));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<File>>("/files", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<File>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<File>), ex.Message);
            }
        }

        /// <summary>
        /// Set Group Gallery File Order Set the order of the files in a group gallery
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupGalleryFileOrderRequest"> (optional)</param>
        /// <returns>GroupGalleryFileOrder</returns>
        public GroupGalleryFileOrder SetGroupGalleryFileOrder(GroupGalleryFileOrderRequest? groupGalleryFileOrderRequest = default)
        {
            VRChat.API.Client.ApiResponse<GroupGalleryFileOrder> localVarResponse = SetGroupGalleryFileOrderWithHttpInfo(groupGalleryFileOrderRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetGroupGalleryFileOrder", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set Group Gallery File Order Set the order of the files in a group gallery
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupGalleryFileOrderRequest"> (optional)</param>
        /// <returns>ApiResponse of GroupGalleryFileOrder</returns>
        public VRChat.API.Client.ApiResponse<GroupGalleryFileOrder> SetGroupGalleryFileOrderWithHttpInfo(GroupGalleryFileOrderRequest? groupGalleryFileOrderRequest = default)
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

            localVarRequestOptions.Data = groupGalleryFileOrderRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<GroupGalleryFileOrder>("/files/order", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupGalleryFileOrder>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupGalleryFileOrder), ex.Message);
            }
        }

        /// <summary>
        /// Set Group Gallery File Order Set the order of the files in a group gallery
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupGalleryFileOrderRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupGalleryFileOrder</returns>
        public async System.Threading.Tasks.Task<GroupGalleryFileOrder> SetGroupGalleryFileOrderAsync(GroupGalleryFileOrderRequest? groupGalleryFileOrderRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<GroupGalleryFileOrder> localVarResponse = await SetGroupGalleryFileOrderWithHttpInfoAsync(groupGalleryFileOrderRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetGroupGalleryFileOrder", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set Group Gallery File Order Set the order of the files in a group gallery
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupGalleryFileOrderRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupGalleryFileOrder)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<GroupGalleryFileOrder>> SetGroupGalleryFileOrderWithHttpInfoAsync(GroupGalleryFileOrderRequest? groupGalleryFileOrderRequest = default, System.Threading.CancellationToken cancellationToken = default)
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

            localVarRequestOptions.Data = groupGalleryFileOrderRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<GroupGalleryFileOrder>("/files/order", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<GroupGalleryFileOrder>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(GroupGalleryFileOrder), ex.Message);
            }
        }

        /// <summary>
        /// Start FileData Upload Starts an upload of a specific FilePart. This endpoint will return an AWS URL which you can PUT data to. You need to call this and receive a new AWS API URL for each &#x60;partNumber&#x60;. Please see AWS&#39;s REST documentation on \&quot;PUT Object to S3\&quot; on how to upload. Once all parts has been uploaded, proceed to &#x60;/finish&#x60; endpoint.  **Note:** &#x60;nextPartNumber&#x60; seems like it is always ignored. Despite it returning 0, first partNumber is always 1.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="partNumber">The part number to start uploading. If not provided, the first part will be started. (optional) (deprecated)</param>
        /// <returns>FileUploadURL</returns>
        public FileUploadURL StartFileDataUpload(string fileId, int versionId, FileDataType fileType, int? partNumber = default)
        {
            VRChat.API.Client.ApiResponse<FileUploadURL> localVarResponse = StartFileDataUploadWithHttpInfo(fileId, versionId, fileType, partNumber);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("StartFileDataUpload", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Start FileData Upload Starts an upload of a specific FilePart. This endpoint will return an AWS URL which you can PUT data to. You need to call this and receive a new AWS API URL for each &#x60;partNumber&#x60;. Please see AWS&#39;s REST documentation on \&quot;PUT Object to S3\&quot; on how to upload. Once all parts has been uploaded, proceed to &#x60;/finish&#x60; endpoint.  **Note:** &#x60;nextPartNumber&#x60; seems like it is always ignored. Despite it returning 0, first partNumber is always 1.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="partNumber">The part number to start uploading. If not provided, the first part will be started. (optional) (deprecated)</param>
        /// <returns>ApiResponse of FileUploadURL</returns>
        public VRChat.API.Client.ApiResponse<FileUploadURL> StartFileDataUploadWithHttpInfo(string fileId, int versionId, FileDataType fileType, int? partNumber = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->StartFileDataUpload");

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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
            localVarRequestOptions.PathParameters.Add("versionId", VRChat.API.Client.ClientUtils.ParameterToString(versionId)); // path parameter
            localVarRequestOptions.PathParameters.Add("fileType", VRChat.API.Client.ClientUtils.ParameterToString(fileType)); // path parameter
            if (partNumber != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "partNumber", partNumber));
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
                var localVarResponse = this.Client.Put<FileUploadURL>("/file/{fileId}/{versionId}/{fileType}/start", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileUploadURL>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileUploadURL), ex.Message);
            }
        }

        /// <summary>
        /// Start FileData Upload Starts an upload of a specific FilePart. This endpoint will return an AWS URL which you can PUT data to. You need to call this and receive a new AWS API URL for each &#x60;partNumber&#x60;. Please see AWS&#39;s REST documentation on \&quot;PUT Object to S3\&quot; on how to upload. Once all parts has been uploaded, proceed to &#x60;/finish&#x60; endpoint.  **Note:** &#x60;nextPartNumber&#x60; seems like it is always ignored. Despite it returning 0, first partNumber is always 1.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="partNumber">The part number to start uploading. If not provided, the first part will be started. (optional) (deprecated)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileUploadURL</returns>
        public async System.Threading.Tasks.Task<FileUploadURL> StartFileDataUploadAsync(string fileId, int versionId, FileDataType fileType, int? partNumber = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<FileUploadURL> localVarResponse = await StartFileDataUploadWithHttpInfoAsync(fileId, versionId, fileType, partNumber, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("StartFileDataUpload", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Start FileData Upload Starts an upload of a specific FilePart. This endpoint will return an AWS URL which you can PUT data to. You need to call this and receive a new AWS API URL for each &#x60;partNumber&#x60;. Please see AWS&#39;s REST documentation on \&quot;PUT Object to S3\&quot; on how to upload. Once all parts has been uploaded, proceed to &#x60;/finish&#x60; endpoint.  **Note:** &#x60;nextPartNumber&#x60; seems like it is always ignored. Despite it returning 0, first partNumber is always 1.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">Must be a valid file ID.</param>
        /// <param name="versionId">Version ID of the asset.</param>
        /// <param name="fileType">Type of file.</param>
        /// <param name="partNumber">The part number to start uploading. If not provided, the first part will be started. (optional) (deprecated)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileUploadURL)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<FileUploadURL>> StartFileDataUploadWithHttpInfoAsync(string fileId, int versionId, FileDataType fileType, int? partNumber = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->StartFileDataUpload");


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

            localVarRequestOptions.PathParameters.Add("fileId", VRChat.API.Client.ClientUtils.ParameterToString(fileId)); // path parameter
            localVarRequestOptions.PathParameters.Add("versionId", VRChat.API.Client.ClientUtils.ParameterToString(versionId)); // path parameter
            localVarRequestOptions.PathParameters.Add("fileType", VRChat.API.Client.ClientUtils.ParameterToString(fileType)); // path parameter
            if (partNumber != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "partNumber", partNumber));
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
                var localVarResponse = await this.AsynchronousClient.PutAsync<FileUploadURL>("/file/{fileId}/{versionId}/{fileType}/start", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<FileUploadURL>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(FileUploadURL), ex.Message);
            }
        }

        /// <summary>
        /// Submit Content Agreement Returns the agreement of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementRequest"> (optional)</param>
        /// <returns>Agreement</returns>
        public Agreement SubmitContentAgreement(AgreementRequest? agreementRequest = default)
        {
            VRChat.API.Client.ApiResponse<Agreement> localVarResponse = SubmitContentAgreementWithHttpInfo(agreementRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SubmitContentAgreement", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Submit Content Agreement Returns the agreement of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementRequest"> (optional)</param>
        /// <returns>ApiResponse of Agreement</returns>
        public VRChat.API.Client.ApiResponse<Agreement> SubmitContentAgreementWithHttpInfo(AgreementRequest? agreementRequest = default)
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

            localVarRequestOptions.Data = agreementRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<Agreement>("/agreement", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Agreement>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Agreement), ex.Message);
            }
        }

        /// <summary>
        /// Submit Content Agreement Returns the agreement of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Agreement</returns>
        public async System.Threading.Tasks.Task<Agreement> SubmitContentAgreementAsync(AgreementRequest? agreementRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Agreement> localVarResponse = await SubmitContentAgreementWithHttpInfoAsync(agreementRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SubmitContentAgreement", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Submit Content Agreement Returns the agreement of the currently authenticated user for the given agreementCode, contentId, and version.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="agreementRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Agreement)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Agreement>> SubmitContentAgreementWithHttpInfoAsync(AgreementRequest? agreementRequest = default, System.Threading.CancellationToken cancellationToken = default)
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

            localVarRequestOptions.Data = agreementRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<Agreement>("/agreement", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Agreement>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Agreement), ex.Message);
            }
        }

        /// <summary>
        /// Update Asset Review Notes Update notes regarding an asset review.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="assetReviewId">Must be an valid asset review ID.</param>
        /// <param name="updateAssetReviewNotesRequest"> (optional)</param>
        /// <returns></returns>
        public void UpdateAssetReviewNotes(string assetReviewId, UpdateAssetReviewNotesRequest? updateAssetReviewNotesRequest = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = UpdateAssetReviewNotesWithHttpInfo(assetReviewId, updateAssetReviewNotesRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateAssetReviewNotes", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Update Asset Review Notes Update notes regarding an asset review.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="assetReviewId">Must be an valid asset review ID.</param>
        /// <param name="updateAssetReviewNotesRequest"> (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> UpdateAssetReviewNotesWithHttpInfo(string assetReviewId, UpdateAssetReviewNotesRequest? updateAssetReviewNotesRequest = default)
        {
            // verify the required parameter 'assetReviewId' is set
            if (assetReviewId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'assetReviewId' when calling FilesApi->UpdateAssetReviewNotes");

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

            localVarRequestOptions.PathParameters.Add("assetReviewId", VRChat.API.Client.ClientUtils.ParameterToString(assetReviewId)); // path parameter
            localVarRequestOptions.Data = updateAssetReviewNotesRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Put<Object>("/assetReview/{assetReviewId}/notes", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Update Asset Review Notes Update notes regarding an asset review.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="assetReviewId">Must be an valid asset review ID.</param>
        /// <param name="updateAssetReviewNotesRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task UpdateAssetReviewNotesAsync(string assetReviewId, UpdateAssetReviewNotesRequest? updateAssetReviewNotesRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await UpdateAssetReviewNotesWithHttpInfoAsync(assetReviewId, updateAssetReviewNotesRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateAssetReviewNotes", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Update Asset Review Notes Update notes regarding an asset review.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="assetReviewId">Must be an valid asset review ID.</param>
        /// <param name="updateAssetReviewNotesRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> UpdateAssetReviewNotesWithHttpInfoAsync(string assetReviewId, UpdateAssetReviewNotesRequest? updateAssetReviewNotesRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'assetReviewId' is set
            if (assetReviewId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'assetReviewId' when calling FilesApi->UpdateAssetReviewNotes");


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

            localVarRequestOptions.PathParameters.Add("assetReviewId", VRChat.API.Client.ClientUtils.ParameterToString(assetReviewId)); // path parameter
            localVarRequestOptions.Data = updateAssetReviewNotesRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/assetReview/{assetReviewId}/notes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Upload gallery image Upload a gallery image
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <returns>File</returns>
        public File UploadGalleryImage(FileParameter file)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = UploadGalleryImageWithHttpInfo(file);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadGalleryImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload gallery image Upload a gallery image
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <returns>ApiResponse of File</returns>
        public VRChat.API.Client.ApiResponse<File> UploadGalleryImageWithHttpInfo(FileParameter file)
        {
            // verify the required parameter 'file' is set
            if (file == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'file' when calling FilesApi->UploadGalleryImage");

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

            localVarRequestOptions.FileParameters.Add("file", file);

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<File>("/gallery", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Upload gallery image Upload a gallery image
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        public async System.Threading.Tasks.Task<File> UploadGalleryImageAsync(FileParameter file, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = await UploadGalleryImageWithHttpInfoAsync(file, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadGalleryImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload gallery image Upload a gallery image
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<File>> UploadGalleryImageWithHttpInfoAsync(FileParameter file, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'file' is set
            if (file == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'file' when calling FilesApi->UploadGalleryImage");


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

            localVarRequestOptions.FileParameters.Add("file", file);

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<File>("/gallery", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Upload icon Upload an icon
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <returns>File</returns>
        public File UploadIcon(FileParameter file)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = UploadIconWithHttpInfo(file);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadIcon", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload icon Upload an icon
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <returns>ApiResponse of File</returns>
        public VRChat.API.Client.ApiResponse<File> UploadIconWithHttpInfo(FileParameter file)
        {
            // verify the required parameter 'file' is set
            if (file == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'file' when calling FilesApi->UploadIcon");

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

            localVarRequestOptions.FileParameters.Add("file", file);

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<File>("/icon", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Upload icon Upload an icon
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        public async System.Threading.Tasks.Task<File> UploadIconAsync(FileParameter file, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = await UploadIconWithHttpInfoAsync(file, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadIcon", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload icon Upload an icon
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<File>> UploadIconWithHttpInfoAsync(FileParameter file, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'file' is set
            if (file == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'file' when calling FilesApi->UploadIcon");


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

            localVarRequestOptions.FileParameters.Add("file", file);

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<File>("/icon", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Upload gallery image, icon, emoji or sticker Upload an image, which can be an icon, gallery image, sticker or emoji
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="tag"></param>
        /// <param name="animationStyle"> (optional)</param>
        /// <param name="frames">Required for animated images. Total number of frames of the spritesheet to be animated. (optional)</param>
        /// <param name="framesOverTime">Required for animated images. Animation frames per second. (optional)</param>
        /// <param name="loopStyle"> (optional)</param>
        /// <param name="maskTag"> (optional)</param>
        /// <returns>File</returns>
        public File UploadImage(FileParameter file, ImagePurpose tag, ImageAnimationStyle? animationStyle = default, int? frames = default, int? framesOverTime = default, ImageLoopStyle? loopStyle = default, ImageMask? maskTag = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = UploadImageWithHttpInfo(file, tag, animationStyle, frames, framesOverTime, loopStyle, maskTag);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload gallery image, icon, emoji or sticker Upload an image, which can be an icon, gallery image, sticker or emoji
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="tag"></param>
        /// <param name="animationStyle"> (optional)</param>
        /// <param name="frames">Required for animated images. Total number of frames of the spritesheet to be animated. (optional)</param>
        /// <param name="framesOverTime">Required for animated images. Animation frames per second. (optional)</param>
        /// <param name="loopStyle"> (optional)</param>
        /// <param name="maskTag"> (optional)</param>
        /// <returns>ApiResponse of File</returns>
        public VRChat.API.Client.ApiResponse<File> UploadImageWithHttpInfo(FileParameter file, ImagePurpose tag, ImageAnimationStyle? animationStyle = default, int? frames = default, int? framesOverTime = default, ImageLoopStyle? loopStyle = default, ImageMask? maskTag = default)
        {
            // verify the required parameter 'file' is set
            if (file == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'file' when calling FilesApi->UploadImage");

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

            if (animationStyle != null)
            {
                localVarRequestOptions.FormParameters.Add("animationStyle", VRChat.API.Client.ClientUtils.ParameterToString(animationStyle)); // form parameter
            }
            localVarRequestOptions.FileParameters.Add("file", file);
            if (frames != null)
            {
                localVarRequestOptions.FormParameters.Add("frames", VRChat.API.Client.ClientUtils.ParameterToString(frames)); // form parameter
            }
            if (framesOverTime != null)
            {
                localVarRequestOptions.FormParameters.Add("framesOverTime", VRChat.API.Client.ClientUtils.ParameterToString(framesOverTime)); // form parameter
            }
            if (loopStyle != null)
            {
                localVarRequestOptions.FormParameters.Add("loopStyle", VRChat.API.Client.ClientUtils.ParameterToString(loopStyle)); // form parameter
            }
            if (maskTag != null)
            {
                localVarRequestOptions.FormParameters.Add("maskTag", VRChat.API.Client.ClientUtils.ParameterToString(maskTag)); // form parameter
            }
            localVarRequestOptions.FormParameters.Add("tag", VRChat.API.Client.ClientUtils.ParameterToString(tag)); // form parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<File>("/file/image", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

        /// <summary>
        /// Upload gallery image, icon, emoji or sticker Upload an image, which can be an icon, gallery image, sticker or emoji
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="tag"></param>
        /// <param name="animationStyle"> (optional)</param>
        /// <param name="frames">Required for animated images. Total number of frames of the spritesheet to be animated. (optional)</param>
        /// <param name="framesOverTime">Required for animated images. Animation frames per second. (optional)</param>
        /// <param name="loopStyle"> (optional)</param>
        /// <param name="maskTag"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of File</returns>
        public async System.Threading.Tasks.Task<File> UploadImageAsync(FileParameter file, ImagePurpose tag, ImageAnimationStyle? animationStyle = default, int? frames = default, int? framesOverTime = default, ImageLoopStyle? loopStyle = default, ImageMask? maskTag = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<File> localVarResponse = await UploadImageWithHttpInfoAsync(file, tag, animationStyle, frames, framesOverTime, loopStyle, maskTag, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadImage", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload gallery image, icon, emoji or sticker Upload an image, which can be an icon, gallery image, sticker or emoji
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="file">The binary blob of the png file.</param>
        /// <param name="tag"></param>
        /// <param name="animationStyle"> (optional)</param>
        /// <param name="frames">Required for animated images. Total number of frames of the spritesheet to be animated. (optional)</param>
        /// <param name="framesOverTime">Required for animated images. Animation frames per second. (optional)</param>
        /// <param name="loopStyle"> (optional)</param>
        /// <param name="maskTag"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (File)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<File>> UploadImageWithHttpInfoAsync(FileParameter file, ImagePurpose tag, ImageAnimationStyle? animationStyle = default, int? frames = default, int? framesOverTime = default, ImageLoopStyle? loopStyle = default, ImageMask? maskTag = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'file' is set
            if (file == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'file' when calling FilesApi->UploadImage");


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

            if (animationStyle != null)
            {
                localVarRequestOptions.FormParameters.Add("animationStyle", VRChat.API.Client.ClientUtils.ParameterToString(animationStyle)); // form parameter
            }
            localVarRequestOptions.FileParameters.Add("file", file);
            if (frames != null)
            {
                localVarRequestOptions.FormParameters.Add("frames", VRChat.API.Client.ClientUtils.ParameterToString(frames)); // form parameter
            }
            if (framesOverTime != null)
            {
                localVarRequestOptions.FormParameters.Add("framesOverTime", VRChat.API.Client.ClientUtils.ParameterToString(framesOverTime)); // form parameter
            }
            if (loopStyle != null)
            {
                localVarRequestOptions.FormParameters.Add("loopStyle", VRChat.API.Client.ClientUtils.ParameterToString(loopStyle)); // form parameter
            }
            if (maskTag != null)
            {
                localVarRequestOptions.FormParameters.Add("maskTag", VRChat.API.Client.ClientUtils.ParameterToString(maskTag)); // form parameter
            }
            localVarRequestOptions.FormParameters.Add("tag", VRChat.API.Client.ClientUtils.ParameterToString(tag)); // form parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<File>("/file/image", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<File>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(File), ex.Message);
            }
        }

    }
}
