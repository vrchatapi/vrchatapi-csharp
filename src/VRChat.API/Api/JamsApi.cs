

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
    public interface IJamsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete Jam Submission
        /// </summary>
        /// <remarks>
        /// Withdraws a content submission from a jam.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="jamSubmissionId">Must be a valid jam submission ID.</param>
        /// <returns>Success</returns>
        Success DeleteJamSubmission(string jamId, string jamSubmissionId);

        /// <summary>
        /// Delete Jam Submission
        /// </summary>
        /// <remarks>
        /// Withdraws a content submission from a jam.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="jamSubmissionId">Must be a valid jam submission ID.</param>
        /// <returns>ApiResponse of Success</returns>
        ApiResponse<Success> DeleteJamSubmissionWithHttpInfo(string jamId, string jamSubmissionId);
        /// <summary>
        /// Show jam information
        /// </summary>
        /// <remarks>
        /// Returns a jam.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <returns>Jam</returns>
        Jam GetJam(string jamId);

        /// <summary>
        /// Show jam information
        /// </summary>
        /// <remarks>
        /// Returns a jam.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <returns>ApiResponse of Jam</returns>
        ApiResponse<Jam> GetJamWithHttpInfo(string jamId);
        /// <summary>
        /// Show jam submissions
        /// </summary>
        /// <remarks>
        /// Returns all submissions of a jam. Can filter by contentId (for world or avatar jams) or submitterId (for a participant).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="submitterId">Must be a valid user ID. (optional)</param>
        /// <returns>List&lt;JamSubmission&gt;</returns>
        List<JamSubmission> GetJamSubmissions(string jamId, string? contentId = default, string? submitterId = default);

        /// <summary>
        /// Show jam submissions
        /// </summary>
        /// <remarks>
        /// Returns all submissions of a jam. Can filter by contentId (for world or avatar jams) or submitterId (for a participant).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="submitterId">Must be a valid user ID. (optional)</param>
        /// <returns>ApiResponse of List&lt;JamSubmission&gt;</returns>
        ApiResponse<List<JamSubmission>> GetJamSubmissionsWithHttpInfo(string jamId, string? contentId = default, string? submitterId = default);
        /// <summary>
        /// Show jams list
        /// </summary>
        /// <remarks>
        /// Lists World Jams or Avatar Jams, both currently running and ones that have ended.  &#x60;isActive&#x60; is used to select only active or already ended jams.  &#x60;type&#x60; is used to select only world or avatar jams, and can only take &#x60;world&#x60; or &#x60;avatar&#x60;. &#x60;&#x60;
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only show jams of this type (&#x60;avatar&#x60; or &#x60;world&#x60;). (optional)</param>
        /// <param name="states">Only show jams in one of these states. (optional)</param>
        /// <returns>List&lt;Jam&gt;</returns>
        List<Jam> GetJams(string? type = default, List<JamState>? states = default);

        /// <summary>
        /// Show jams list
        /// </summary>
        /// <remarks>
        /// Lists World Jams or Avatar Jams, both currently running and ones that have ended.  &#x60;isActive&#x60; is used to select only active or already ended jams.  &#x60;type&#x60; is used to select only world or avatar jams, and can only take &#x60;world&#x60; or &#x60;avatar&#x60;. &#x60;&#x60;
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only show jams of this type (&#x60;avatar&#x60; or &#x60;world&#x60;). (optional)</param>
        /// <param name="states">Only show jams in one of these states. (optional)</param>
        /// <returns>ApiResponse of List&lt;Jam&gt;</returns>
        ApiResponse<List<Jam>> GetJamsWithHttpInfo(string? type = default, List<JamState>? states = default);
        /// <summary>
        /// Submit Jam Content
        /// </summary>
        /// <remarks>
        /// Submits content to a jam. The content must have been uploaded by the submitter, and both the content upload and jam submission must be made within the jam&#39;s designated times.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="createJamSubmissionRequest"> (optional)</param>
        /// <returns>JamSubmission</returns>
        JamSubmission SubmitJamContent(string jamId, CreateJamSubmissionRequest? createJamSubmissionRequest = default);

        /// <summary>
        /// Submit Jam Content
        /// </summary>
        /// <remarks>
        /// Submits content to a jam. The content must have been uploaded by the submitter, and both the content upload and jam submission must be made within the jam&#39;s designated times.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="createJamSubmissionRequest"> (optional)</param>
        /// <returns>ApiResponse of JamSubmission</returns>
        ApiResponse<JamSubmission> SubmitJamContentWithHttpInfo(string jamId, CreateJamSubmissionRequest? createJamSubmissionRequest = default);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IJamsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete Jam Submission
        /// </summary>
        /// <remarks>
        /// Withdraws a content submission from a jam.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="jamSubmissionId">Must be a valid jam submission ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        System.Threading.Tasks.Task<Success> DeleteJamSubmissionAsync(string jamId, string jamSubmissionId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Jam Submission
        /// </summary>
        /// <remarks>
        /// Withdraws a content submission from a jam.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="jamSubmissionId">Must be a valid jam submission ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        System.Threading.Tasks.Task<ApiResponse<Success>> DeleteJamSubmissionWithHttpInfoAsync(string jamId, string jamSubmissionId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Show jam information
        /// </summary>
        /// <remarks>
        /// Returns a jam.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Jam</returns>
        System.Threading.Tasks.Task<Jam> GetJamAsync(string jamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Show jam information
        /// </summary>
        /// <remarks>
        /// Returns a jam.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Jam)</returns>
        System.Threading.Tasks.Task<ApiResponse<Jam>> GetJamWithHttpInfoAsync(string jamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Show jam submissions
        /// </summary>
        /// <remarks>
        /// Returns all submissions of a jam. Can filter by contentId (for world or avatar jams) or submitterId (for a participant).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="submitterId">Must be a valid user ID. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;JamSubmission&gt;</returns>
        System.Threading.Tasks.Task<List<JamSubmission>> GetJamSubmissionsAsync(string jamId, string? contentId = default, string? submitterId = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Show jam submissions
        /// </summary>
        /// <remarks>
        /// Returns all submissions of a jam. Can filter by contentId (for world or avatar jams) or submitterId (for a participant).
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="submitterId">Must be a valid user ID. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;JamSubmission&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<JamSubmission>>> GetJamSubmissionsWithHttpInfoAsync(string jamId, string? contentId = default, string? submitterId = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Show jams list
        /// </summary>
        /// <remarks>
        /// Lists World Jams or Avatar Jams, both currently running and ones that have ended.  &#x60;isActive&#x60; is used to select only active or already ended jams.  &#x60;type&#x60; is used to select only world or avatar jams, and can only take &#x60;world&#x60; or &#x60;avatar&#x60;. &#x60;&#x60;
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only show jams of this type (&#x60;avatar&#x60; or &#x60;world&#x60;). (optional)</param>
        /// <param name="states">Only show jams in one of these states. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Jam&gt;</returns>
        System.Threading.Tasks.Task<List<Jam>> GetJamsAsync(string? type = default, List<JamState>? states = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Show jams list
        /// </summary>
        /// <remarks>
        /// Lists World Jams or Avatar Jams, both currently running and ones that have ended.  &#x60;isActive&#x60; is used to select only active or already ended jams.  &#x60;type&#x60; is used to select only world or avatar jams, and can only take &#x60;world&#x60; or &#x60;avatar&#x60;. &#x60;&#x60;
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only show jams of this type (&#x60;avatar&#x60; or &#x60;world&#x60;). (optional)</param>
        /// <param name="states">Only show jams in one of these states. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Jam&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Jam>>> GetJamsWithHttpInfoAsync(string? type = default, List<JamState>? states = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit Jam Content
        /// </summary>
        /// <remarks>
        /// Submits content to a jam. The content must have been uploaded by the submitter, and both the content upload and jam submission must be made within the jam&#39;s designated times.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="createJamSubmissionRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of JamSubmission</returns>
        System.Threading.Tasks.Task<JamSubmission> SubmitJamContentAsync(string jamId, CreateJamSubmissionRequest? createJamSubmissionRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Submit Jam Content
        /// </summary>
        /// <remarks>
        /// Submits content to a jam. The content must have been uploaded by the submitter, and both the content upload and jam submission must be made within the jam&#39;s designated times.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="createJamSubmissionRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (JamSubmission)</returns>
        System.Threading.Tasks.Task<ApiResponse<JamSubmission>> SubmitJamContentWithHttpInfoAsync(string jamId, CreateJamSubmissionRequest? createJamSubmissionRequest = default, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IJamsApi : IJamsApiSync, IJamsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class JamsApi : IDisposable, IJamsApi
    {
        private VRChat.API.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="JamsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public JamsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="JamsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public JamsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="JamsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public JamsApi(VRChat.API.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="JamsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public JamsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="JamsApi"/> class.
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
        public JamsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="JamsApi"/> class using Configuration object.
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
        public JamsApi(HttpClient client, VRChat.API.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="JamsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public JamsApi(VRChat.API.Client.ISynchronousClient client, VRChat.API.Client.IAsynchronousClient asyncClient, VRChat.API.Client.IReadableConfiguration configuration)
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
        /// Delete Jam Submission Withdraws a content submission from a jam.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="jamSubmissionId">Must be a valid jam submission ID.</param>
        /// <returns>Success</returns>
        public Success DeleteJamSubmission(string jamId, string jamSubmissionId)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = DeleteJamSubmissionWithHttpInfo(jamId, jamSubmissionId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteJamSubmission", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Jam Submission Withdraws a content submission from a jam.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="jamSubmissionId">Must be a valid jam submission ID.</param>
        /// <returns>ApiResponse of Success</returns>
        public VRChat.API.Client.ApiResponse<Success> DeleteJamSubmissionWithHttpInfo(string jamId, string jamSubmissionId)
        {
            // verify the required parameter 'jamId' is set
            if (jamId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'jamId' when calling JamsApi->DeleteJamSubmission");

            // verify the required parameter 'jamSubmissionId' is set
            if (jamSubmissionId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'jamSubmissionId' when calling JamsApi->DeleteJamSubmission");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("jamId", VRChat.API.Client.ClientUtils.ParameterToString(jamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("jamSubmissionId", VRChat.API.Client.ClientUtils.ParameterToString(jamSubmissionId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<Success>("/jams/{jamId}/submissions/{jamSubmissionId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Delete Jam Submission Withdraws a content submission from a jam.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="jamSubmissionId">Must be a valid jam submission ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Success</returns>
        public async System.Threading.Tasks.Task<Success> DeleteJamSubmissionAsync(string jamId, string jamSubmissionId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Success> localVarResponse = await DeleteJamSubmissionWithHttpInfoAsync(jamId, jamSubmissionId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteJamSubmission", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete Jam Submission Withdraws a content submission from a jam.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="jamSubmissionId">Must be a valid jam submission ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Success)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Success>> DeleteJamSubmissionWithHttpInfoAsync(string jamId, string jamSubmissionId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'jamId' is set
            if (jamId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'jamId' when calling JamsApi->DeleteJamSubmission");

            // verify the required parameter 'jamSubmissionId' is set
            if (jamSubmissionId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'jamSubmissionId' when calling JamsApi->DeleteJamSubmission");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("jamId", VRChat.API.Client.ClientUtils.ParameterToString(jamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("jamSubmissionId", VRChat.API.Client.ClientUtils.ParameterToString(jamSubmissionId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Success>("/jams/{jamId}/submissions/{jamSubmissionId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Success>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Success), ex.Message);
            }
        }

        /// <summary>
        /// Show jam information Returns a jam.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <returns>Jam</returns>
        public Jam GetJam(string jamId)
        {
            VRChat.API.Client.ApiResponse<Jam> localVarResponse = GetJamWithHttpInfo(jamId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetJam", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show jam information Returns a jam.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <returns>ApiResponse of Jam</returns>
        public VRChat.API.Client.ApiResponse<Jam> GetJamWithHttpInfo(string jamId)
        {
            // verify the required parameter 'jamId' is set
            if (jamId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'jamId' when calling JamsApi->GetJam");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("jamId", VRChat.API.Client.ClientUtils.ParameterToString(jamId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<Jam>("/jams/{jamId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Jam>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Jam), ex.Message);
            }
        }

        /// <summary>
        /// Show jam information Returns a jam.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Jam</returns>
        public async System.Threading.Tasks.Task<Jam> GetJamAsync(string jamId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Jam> localVarResponse = await GetJamWithHttpInfoAsync(jamId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetJam", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show jam information Returns a jam.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Jam)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Jam>> GetJamWithHttpInfoAsync(string jamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'jamId' is set
            if (jamId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'jamId' when calling JamsApi->GetJam");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("jamId", VRChat.API.Client.ClientUtils.ParameterToString(jamId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<Jam>("/jams/{jamId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Jam>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Jam), ex.Message);
            }
        }

        /// <summary>
        /// Show jam submissions Returns all submissions of a jam. Can filter by contentId (for world or avatar jams) or submitterId (for a participant).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="submitterId">Must be a valid user ID. (optional)</param>
        /// <returns>List&lt;JamSubmission&gt;</returns>
        public List<JamSubmission> GetJamSubmissions(string jamId, string? contentId = default, string? submitterId = default)
        {
            VRChat.API.Client.ApiResponse<List<JamSubmission>> localVarResponse = GetJamSubmissionsWithHttpInfo(jamId, contentId, submitterId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetJamSubmissions", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show jam submissions Returns all submissions of a jam. Can filter by contentId (for world or avatar jams) or submitterId (for a participant).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="submitterId">Must be a valid user ID. (optional)</param>
        /// <returns>ApiResponse of List&lt;JamSubmission&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<JamSubmission>> GetJamSubmissionsWithHttpInfo(string jamId, string? contentId = default, string? submitterId = default)
        {
            // verify the required parameter 'jamId' is set
            if (jamId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'jamId' when calling JamsApi->GetJamSubmissions");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("jamId", VRChat.API.Client.ClientUtils.ParameterToString(jamId)); // path parameter
            if (contentId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "contentId", contentId));
            }
            if (submitterId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "submitterId", submitterId));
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
                var localVarResponse = this.Client.Get<List<JamSubmission>>("/jams/{jamId}/submissions", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<JamSubmission>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<JamSubmission>), ex.Message);
            }
        }

        /// <summary>
        /// Show jam submissions Returns all submissions of a jam. Can filter by contentId (for world or avatar jams) or submitterId (for a participant).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="submitterId">Must be a valid user ID. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;JamSubmission&gt;</returns>
        public async System.Threading.Tasks.Task<List<JamSubmission>> GetJamSubmissionsAsync(string jamId, string? contentId = default, string? submitterId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<JamSubmission>> localVarResponse = await GetJamSubmissionsWithHttpInfoAsync(jamId, contentId, submitterId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetJamSubmissions", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show jam submissions Returns all submissions of a jam. Can filter by contentId (for world or avatar jams) or submitterId (for a participant).
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="contentId">Filter for particular content submitted, e.g., a groupId, userId, avatarId, etc. (optional)</param>
        /// <param name="submitterId">Must be a valid user ID. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;JamSubmission&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<JamSubmission>>> GetJamSubmissionsWithHttpInfoAsync(string jamId, string? contentId = default, string? submitterId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'jamId' is set
            if (jamId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'jamId' when calling JamsApi->GetJamSubmissions");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("jamId", VRChat.API.Client.ClientUtils.ParameterToString(jamId)); // path parameter
            if (contentId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "contentId", contentId));
            }
            if (submitterId != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("", "submitterId", submitterId));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<JamSubmission>>("/jams/{jamId}/submissions", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<JamSubmission>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<JamSubmission>), ex.Message);
            }
        }

        /// <summary>
        /// Show jams list Lists World Jams or Avatar Jams, both currently running and ones that have ended.  &#x60;isActive&#x60; is used to select only active or already ended jams.  &#x60;type&#x60; is used to select only world or avatar jams, and can only take &#x60;world&#x60; or &#x60;avatar&#x60;. &#x60;&#x60;
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only show jams of this type (&#x60;avatar&#x60; or &#x60;world&#x60;). (optional)</param>
        /// <param name="states">Only show jams in one of these states. (optional)</param>
        /// <returns>List&lt;Jam&gt;</returns>
        public List<Jam> GetJams(string? type = default, List<JamState>? states = default)
        {
            VRChat.API.Client.ApiResponse<List<Jam>> localVarResponse = GetJamsWithHttpInfo(type, states);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetJams", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show jams list Lists World Jams or Avatar Jams, both currently running and ones that have ended.  &#x60;isActive&#x60; is used to select only active or already ended jams.  &#x60;type&#x60; is used to select only world or avatar jams, and can only take &#x60;world&#x60; or &#x60;avatar&#x60;. &#x60;&#x60;
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only show jams of this type (&#x60;avatar&#x60; or &#x60;world&#x60;). (optional)</param>
        /// <param name="states">Only show jams in one of these states. (optional)</param>
        /// <returns>ApiResponse of List&lt;Jam&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<Jam>> GetJamsWithHttpInfo(string? type = default, List<JamState>? states = default)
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
            if (states != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "states", states));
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
                var localVarResponse = this.Client.Get<List<Jam>>("/jams", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Jam>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Jam>), ex.Message);
            }
        }

        /// <summary>
        /// Show jams list Lists World Jams or Avatar Jams, both currently running and ones that have ended.  &#x60;isActive&#x60; is used to select only active or already ended jams.  &#x60;type&#x60; is used to select only world or avatar jams, and can only take &#x60;world&#x60; or &#x60;avatar&#x60;. &#x60;&#x60;
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only show jams of this type (&#x60;avatar&#x60; or &#x60;world&#x60;). (optional)</param>
        /// <param name="states">Only show jams in one of these states. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Jam&gt;</returns>
        public async System.Threading.Tasks.Task<List<Jam>> GetJamsAsync(string? type = default, List<JamState>? states = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<Jam>> localVarResponse = await GetJamsWithHttpInfoAsync(type, states, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetJams", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Show jams list Lists World Jams or Avatar Jams, both currently running and ones that have ended.  &#x60;isActive&#x60; is used to select only active or already ended jams.  &#x60;type&#x60; is used to select only world or avatar jams, and can only take &#x60;world&#x60; or &#x60;avatar&#x60;. &#x60;&#x60;
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="type">Only show jams of this type (&#x60;avatar&#x60; or &#x60;world&#x60;). (optional)</param>
        /// <param name="states">Only show jams in one of these states. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Jam&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<Jam>>> GetJamsWithHttpInfoAsync(string? type = default, List<JamState>? states = default, System.Threading.CancellationToken cancellationToken = default)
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
            if (states != null)
            {
                localVarRequestOptions.QueryParameters.Add(VRChat.API.Client.ClientUtils.ParameterToMultiMap("multi", "states", states));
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<Jam>>("/jams", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Jam>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Jam>), ex.Message);
            }
        }

        /// <summary>
        /// Submit Jam Content Submits content to a jam. The content must have been uploaded by the submitter, and both the content upload and jam submission must be made within the jam&#39;s designated times.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="createJamSubmissionRequest"> (optional)</param>
        /// <returns>JamSubmission</returns>
        public JamSubmission SubmitJamContent(string jamId, CreateJamSubmissionRequest? createJamSubmissionRequest = default)
        {
            VRChat.API.Client.ApiResponse<JamSubmission> localVarResponse = SubmitJamContentWithHttpInfo(jamId, createJamSubmissionRequest);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SubmitJamContent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Submit Jam Content Submits content to a jam. The content must have been uploaded by the submitter, and both the content upload and jam submission must be made within the jam&#39;s designated times.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="createJamSubmissionRequest"> (optional)</param>
        /// <returns>ApiResponse of JamSubmission</returns>
        public VRChat.API.Client.ApiResponse<JamSubmission> SubmitJamContentWithHttpInfo(string jamId, CreateJamSubmissionRequest? createJamSubmissionRequest = default)
        {
            // verify the required parameter 'jamId' is set
            if (jamId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'jamId' when calling JamsApi->SubmitJamContent");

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

            localVarRequestOptions.PathParameters.Add("jamId", VRChat.API.Client.ClientUtils.ParameterToString(jamId)); // path parameter
            localVarRequestOptions.Data = createJamSubmissionRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Post<JamSubmission>("/jams/{jamId}/submissions", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<JamSubmission>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(JamSubmission), ex.Message);
            }
        }

        /// <summary>
        /// Submit Jam Content Submits content to a jam. The content must have been uploaded by the submitter, and both the content upload and jam submission must be made within the jam&#39;s designated times.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="createJamSubmissionRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of JamSubmission</returns>
        public async System.Threading.Tasks.Task<JamSubmission> SubmitJamContentAsync(string jamId, CreateJamSubmissionRequest? createJamSubmissionRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<JamSubmission> localVarResponse = await SubmitJamContentWithHttpInfoAsync(jamId, createJamSubmissionRequest, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SubmitJamContent", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Submit Jam Content Submits content to a jam. The content must have been uploaded by the submitter, and both the content upload and jam submission must be made within the jam&#39;s designated times.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jamId">Must be a valid jam ID.</param>
        /// <param name="createJamSubmissionRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (JamSubmission)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<JamSubmission>> SubmitJamContentWithHttpInfoAsync(string jamId, CreateJamSubmissionRequest? createJamSubmissionRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'jamId' is set
            if (jamId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'jamId' when calling JamsApi->SubmitJamContent");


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

            localVarRequestOptions.PathParameters.Add("jamId", VRChat.API.Client.ClientUtils.ParameterToString(jamId)); // path parameter
            localVarRequestOptions.Data = createJamSubmissionRequest;

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.PostAsync<JamSubmission>("/jams/{jamId}/submissions", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<JamSubmission>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(JamSubmission), ex.Message);
            }
        }

    }
}
