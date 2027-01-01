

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
    public interface IPrintsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete Print
        /// </summary>
        /// <remarks>
        /// Deletes a print. The file holding its image is not deleted with it.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <returns></returns>
        void DeletePrint(string printId);

        /// <summary>
        /// Delete Print
        /// </summary>
        /// <remarks>
        /// Deletes a print. The file holding its image is not deleted with it.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> DeletePrintWithHttpInfo(string printId);
        /// <summary>
        /// Edit Print
        /// </summary>
        /// <remarks>
        /// Edits a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <returns>Print</returns>
        Print EditPrint(string printId, FileParameter image, string? note = default);

        /// <summary>
        /// Edit Print
        /// </summary>
        /// <remarks>
        /// Edits a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <returns>ApiResponse of Print</returns>
        ApiResponse<Print> EditPrintWithHttpInfo(string printId, FileParameter image, string? note = default);
        /// <summary>
        /// Get Print
        /// </summary>
        /// <remarks>
        /// Returns a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <returns>Print</returns>
        Print GetPrint(string printId);

        /// <summary>
        /// Get Print
        /// </summary>
        /// <remarks>
        /// Returns a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <returns>ApiResponse of Print</returns>
        ApiResponse<Print> GetPrintWithHttpInfo(string printId);
        /// <summary>
        /// Get Own Prints
        /// </summary>
        /// <remarks>
        /// Returns a list of all prints of the user. User id has to be your own userId, as you can&#39;t request other user&#39;s prints.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of prints to return. (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;Print&gt;</returns>
        List<Print> GetUserPrints(string userId, int? n = default, int? offset = default);

        /// <summary>
        /// Get Own Prints
        /// </summary>
        /// <remarks>
        /// Returns a list of all prints of the user. User id has to be your own userId, as you can&#39;t request other user&#39;s prints.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of prints to return. (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;Print&gt;</returns>
        ApiResponse<List<Print>> GetUserPrintsWithHttpInfo(string userId, int? n = default, int? offset = default);
        /// <summary>
        /// Upload Print
        /// </summary>
        /// <remarks>
        /// Uploads and creates a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="timestamp">The time the image was captured.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="worldId">The id of the world in which the image was captured. (optional)</param>
        /// <param name="worldName">The name of the world in which the image was captured. (optional)</param>
        /// <returns>Print</returns>
        Print UploadPrint(FileParameter image, DateTime timestamp, string? note = default, string? worldId = default, string? worldName = default);

        /// <summary>
        /// Upload Print
        /// </summary>
        /// <remarks>
        /// Uploads and creates a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="timestamp">The time the image was captured.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="worldId">The id of the world in which the image was captured. (optional)</param>
        /// <param name="worldName">The name of the world in which the image was captured. (optional)</param>
        /// <returns>ApiResponse of Print</returns>
        ApiResponse<Print> UploadPrintWithHttpInfo(FileParameter image, DateTime timestamp, string? note = default, string? worldId = default, string? worldName = default);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPrintsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete Print
        /// </summary>
        /// <remarks>
        /// Deletes a print. The file holding its image is not deleted with it.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task DeletePrintAsync(string printId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Print
        /// </summary>
        /// <remarks>
        /// Deletes a print. The file holding its image is not deleted with it.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> DeletePrintWithHttpInfoAsync(string printId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Edit Print
        /// </summary>
        /// <remarks>
        /// Edits a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Print</returns>
        System.Threading.Tasks.Task<Print> EditPrintAsync(string printId, FileParameter image, string? note = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Edit Print
        /// </summary>
        /// <remarks>
        /// Edits a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Print)</returns>
        System.Threading.Tasks.Task<ApiResponse<Print>> EditPrintWithHttpInfoAsync(string printId, FileParameter image, string? note = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Print
        /// </summary>
        /// <remarks>
        /// Returns a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Print</returns>
        System.Threading.Tasks.Task<Print> GetPrintAsync(string printId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Print
        /// </summary>
        /// <remarks>
        /// Returns a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Print)</returns>
        System.Threading.Tasks.Task<ApiResponse<Print>> GetPrintWithHttpInfoAsync(string printId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Own Prints
        /// </summary>
        /// <remarks>
        /// Returns a list of all prints of the user. User id has to be your own userId, as you can&#39;t request other user&#39;s prints.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of prints to return. (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Print&gt;</returns>
        System.Threading.Tasks.Task<List<Print>> GetUserPrintsAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Own Prints
        /// </summary>
        /// <remarks>
        /// Returns a list of all prints of the user. User id has to be your own userId, as you can&#39;t request other user&#39;s prints.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of prints to return. (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Print&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Print>>> GetUserPrintsWithHttpInfoAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload Print
        /// </summary>
        /// <remarks>
        /// Uploads and creates a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="timestamp">The time the image was captured.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="worldId">The id of the world in which the image was captured. (optional)</param>
        /// <param name="worldName">The name of the world in which the image was captured. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Print</returns>
        System.Threading.Tasks.Task<Print> UploadPrintAsync(FileParameter image, DateTime timestamp, string? note = default, string? worldId = default, string? worldName = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload Print
        /// </summary>
        /// <remarks>
        /// Uploads and creates a print.
        /// </remarks>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="timestamp">The time the image was captured.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="worldId">The id of the world in which the image was captured. (optional)</param>
        /// <param name="worldName">The name of the world in which the image was captured. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Print)</returns>
        System.Threading.Tasks.Task<ApiResponse<Print>> UploadPrintWithHttpInfoAsync(FileParameter image, DateTime timestamp, string? note = default, string? worldId = default, string? worldName = default, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPrintsApi : IPrintsApiSync, IPrintsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class PrintsApi : IDisposable, IPrintsApi
    {
        private VRChat.API.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="PrintsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public PrintsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PrintsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public PrintsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="PrintsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public PrintsApi(VRChat.API.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="PrintsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public PrintsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PrintsApi"/> class.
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
        public PrintsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="PrintsApi"/> class using Configuration object.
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
        public PrintsApi(HttpClient client, VRChat.API.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="PrintsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public PrintsApi(VRChat.API.Client.ISynchronousClient client, VRChat.API.Client.IAsynchronousClient asyncClient, VRChat.API.Client.IReadableConfiguration configuration)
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
        /// Delete Print Deletes a print. The file holding its image is not deleted with it.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <returns></returns>
        public void DeletePrint(string printId)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = DeletePrintWithHttpInfo(printId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeletePrint", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Delete Print Deletes a print. The file holding its image is not deleted with it.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public VRChat.API.Client.ApiResponse<Object> DeletePrintWithHttpInfo(string printId)
        {
            // verify the required parameter 'printId' is set
            if (printId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'printId' when calling PrintsApi->DeletePrint");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("printId", VRChat.API.Client.ClientUtils.ParameterToString(printId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Delete<Object>("/prints/{printId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Delete Print Deletes a print. The file holding its image is not deleted with it.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task DeletePrintAsync(string printId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Object> localVarResponse = await DeletePrintWithHttpInfoAsync(printId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeletePrint", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
        }

        /// <summary>
        /// Delete Print Deletes a print. The file holding its image is not deleted with it.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Object>> DeletePrintWithHttpInfoAsync(string printId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'printId' is set
            if (printId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'printId' when calling PrintsApi->DeletePrint");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("printId", VRChat.API.Client.ClientUtils.ParameterToString(printId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/prints/{printId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Object>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Object), ex.Message);
            }
        }

        /// <summary>
        /// Edit Print Edits a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <returns>Print</returns>
        public Print EditPrint(string printId, FileParameter image, string? note = default)
        {
            VRChat.API.Client.ApiResponse<Print> localVarResponse = EditPrintWithHttpInfo(printId, image, note);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("EditPrint", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Edit Print Edits a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <returns>ApiResponse of Print</returns>
        public VRChat.API.Client.ApiResponse<Print> EditPrintWithHttpInfo(string printId, FileParameter image, string? note = default)
        {
            // verify the required parameter 'printId' is set
            if (printId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'printId' when calling PrintsApi->EditPrint");

            // verify the required parameter 'image' is set
            if (image == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'image' when calling PrintsApi->EditPrint");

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

            localVarRequestOptions.PathParameters.Add("printId", VRChat.API.Client.ClientUtils.ParameterToString(printId)); // path parameter
            localVarRequestOptions.FileParameters.Add("image", image);
            if (note != null)
            {
                localVarRequestOptions.FormParameters.Add("note", VRChat.API.Client.ClientUtils.ParameterToString(note)); // form parameter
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
                var localVarResponse = this.Client.Post<Print>("/prints/{printId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Print>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Print), ex.Message);
            }
        }

        /// <summary>
        /// Edit Print Edits a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Print</returns>
        public async System.Threading.Tasks.Task<Print> EditPrintAsync(string printId, FileParameter image, string? note = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Print> localVarResponse = await EditPrintWithHttpInfoAsync(printId, image, note, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("EditPrint", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Edit Print Edits a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Print)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Print>> EditPrintWithHttpInfoAsync(string printId, FileParameter image, string? note = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'printId' is set
            if (printId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'printId' when calling PrintsApi->EditPrint");

            // verify the required parameter 'image' is set
            if (image == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'image' when calling PrintsApi->EditPrint");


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

            localVarRequestOptions.PathParameters.Add("printId", VRChat.API.Client.ClientUtils.ParameterToString(printId)); // path parameter
            localVarRequestOptions.FileParameters.Add("image", image);
            if (note != null)
            {
                localVarRequestOptions.FormParameters.Add("note", VRChat.API.Client.ClientUtils.ParameterToString(note)); // form parameter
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
                var localVarResponse = await this.AsynchronousClient.PostAsync<Print>("/prints/{printId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Print>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Print), ex.Message);
            }
        }

        /// <summary>
        /// Get Print Returns a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <returns>Print</returns>
        public Print GetPrint(string printId)
        {
            VRChat.API.Client.ApiResponse<Print> localVarResponse = GetPrintWithHttpInfo(printId);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPrint", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Print Returns a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <returns>ApiResponse of Print</returns>
        public VRChat.API.Client.ApiResponse<Print> GetPrintWithHttpInfo(string printId)
        {
            // verify the required parameter 'printId' is set
            if (printId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'printId' when calling PrintsApi->GetPrint");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("printId", VRChat.API.Client.ClientUtils.ParameterToString(printId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = this.Client.Get<Print>("/prints/{printId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Print>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Print), ex.Message);
            }
        }

        /// <summary>
        /// Get Print Returns a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Print</returns>
        public async System.Threading.Tasks.Task<Print> GetPrintAsync(string printId, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Print> localVarResponse = await GetPrintWithHttpInfoAsync(printId, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPrint", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Print Returns a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="printId">Print ID.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Print)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Print>> GetPrintWithHttpInfoAsync(string printId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'printId' is set
            if (printId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'printId' when calling PrintsApi->GetPrint");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = VRChat.API.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = VRChat.API.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("printId", VRChat.API.Client.ClientUtils.ParameterToString(printId)); // path parameter

            // authentication (authCookie) required
            // cookie parameter support
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("auth")))
            {
                localVarRequestOptions.Cookies.Add(new Cookie("auth", this.Configuration.GetApiKeyWithPrefix("auth"), "/", "api.vrchat.cloud"));
            }

            // make the HTTP request
            try
            {
                var localVarResponse = await this.AsynchronousClient.GetAsync<Print>("/prints/{printId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Print>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Print), ex.Message);
            }
        }

        /// <summary>
        /// Get Own Prints Returns a list of all prints of the user. User id has to be your own userId, as you can&#39;t request other user&#39;s prints.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of prints to return. (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>List&lt;Print&gt;</returns>
        public List<Print> GetUserPrints(string userId, int? n = default, int? offset = default)
        {
            VRChat.API.Client.ApiResponse<List<Print>> localVarResponse = GetUserPrintsWithHttpInfo(userId, n, offset);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserPrints", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Own Prints Returns a list of all prints of the user. User id has to be your own userId, as you can&#39;t request other user&#39;s prints.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of prints to return. (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <returns>ApiResponse of List&lt;Print&gt;</returns>
        public VRChat.API.Client.ApiResponse<List<Print>> GetUserPrintsWithHttpInfo(string userId, int? n = default, int? offset = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling PrintsApi->GetUserPrints");

            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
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
                var localVarResponse = this.Client.Get<List<Print>>("/prints/user/{userId}", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Print>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Print>), ex.Message);
            }
        }

        /// <summary>
        /// Get Own Prints Returns a list of all prints of the user. User id has to be your own userId, as you can&#39;t request other user&#39;s prints.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of prints to return. (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Print&gt;</returns>
        public async System.Threading.Tasks.Task<List<Print>> GetUserPrintsAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<List<Print>> localVarResponse = await GetUserPrintsWithHttpInfoAsync(userId, n, offset, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserPrints", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Own Prints Returns a list of all prints of the user. User id has to be your own userId, as you can&#39;t request other user&#39;s prints.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">Must be a valid user ID.</param>
        /// <param name="n">The number of prints to return. (optional)</param>
        /// <param name="offset">A zero-based offset from the default object sorting from where search results start. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Print&gt;)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<List<Print>>> GetUserPrintsWithHttpInfoAsync(string userId, int? n = default, int? offset = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'userId' when calling PrintsApi->GetUserPrints");


            VRChat.API.Client.RequestOptions localVarRequestOptions = new VRChat.API.Client.RequestOptions();

            string[] _contentTypes = new string[] {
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
                var localVarResponse = await this.AsynchronousClient.GetAsync<List<Print>>("/prints/user/{userId}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<List<Print>>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(List<Print>), ex.Message);
            }
        }

        /// <summary>
        /// Upload Print Uploads and creates a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="timestamp">The time the image was captured.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="worldId">The id of the world in which the image was captured. (optional)</param>
        /// <param name="worldName">The name of the world in which the image was captured. (optional)</param>
        /// <returns>Print</returns>
        public Print UploadPrint(FileParameter image, DateTime timestamp, string? note = default, string? worldId = default, string? worldName = default)
        {
            VRChat.API.Client.ApiResponse<Print> localVarResponse = UploadPrintWithHttpInfo(image, timestamp, note, worldId, worldName);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadPrint", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload Print Uploads and creates a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="timestamp">The time the image was captured.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="worldId">The id of the world in which the image was captured. (optional)</param>
        /// <param name="worldName">The name of the world in which the image was captured. (optional)</param>
        /// <returns>ApiResponse of Print</returns>
        public VRChat.API.Client.ApiResponse<Print> UploadPrintWithHttpInfo(FileParameter image, DateTime timestamp, string? note = default, string? worldId = default, string? worldName = default)
        {
            // verify the required parameter 'image' is set
            if (image == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'image' when calling PrintsApi->UploadPrint");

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

            localVarRequestOptions.FileParameters.Add("image", image);
            if (note != null)
            {
                localVarRequestOptions.FormParameters.Add("note", VRChat.API.Client.ClientUtils.ParameterToString(note)); // form parameter
            }
            localVarRequestOptions.FormParameters.Add("timestamp", VRChat.API.Client.ClientUtils.ParameterToString(timestamp)); // form parameter
            if (worldId != null)
            {
                localVarRequestOptions.FormParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // form parameter
            }
            if (worldName != null)
            {
                localVarRequestOptions.FormParameters.Add("worldName", VRChat.API.Client.ClientUtils.ParameterToString(worldName)); // form parameter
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
                var localVarResponse = this.Client.Post<Print>("/prints", localVarRequestOptions, this.Configuration);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Print>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Print), ex.Message);
            }
        }

        /// <summary>
        /// Upload Print Uploads and creates a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="timestamp">The time the image was captured.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="worldId">The id of the world in which the image was captured. (optional)</param>
        /// <param name="worldName">The name of the world in which the image was captured. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Print</returns>
        public async System.Threading.Tasks.Task<Print> UploadPrintAsync(FileParameter image, DateTime timestamp, string? note = default, string? worldId = default, string? worldName = default, System.Threading.CancellationToken cancellationToken = default)
        {
            VRChat.API.Client.ApiResponse<Print> localVarResponse = await UploadPrintWithHttpInfoAsync(image, timestamp, note, worldId, worldName, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadPrint", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload Print Uploads and creates a print.
        /// </summary>
        /// <exception cref="VRChat.API.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="image">The binary blob of the png file.</param>
        /// <param name="timestamp">The time the image was captured.</param>
        /// <param name="note">The caption for the image. (optional)</param>
        /// <param name="worldId">The id of the world in which the image was captured. (optional)</param>
        /// <param name="worldName">The name of the world in which the image was captured. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Print)</returns>
        public async System.Threading.Tasks.Task<VRChat.API.Client.ApiResponse<Print>> UploadPrintWithHttpInfoAsync(FileParameter image, DateTime timestamp, string? note = default, string? worldId = default, string? worldName = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'image' is set
            if (image == null)
                throw new VRChat.API.Client.ApiException(400, "Missing required parameter 'image' when calling PrintsApi->UploadPrint");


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

            localVarRequestOptions.FileParameters.Add("image", image);
            if (note != null)
            {
                localVarRequestOptions.FormParameters.Add("note", VRChat.API.Client.ClientUtils.ParameterToString(note)); // form parameter
            }
            localVarRequestOptions.FormParameters.Add("timestamp", VRChat.API.Client.ClientUtils.ParameterToString(timestamp)); // form parameter
            if (worldId != null)
            {
                localVarRequestOptions.FormParameters.Add("worldId", VRChat.API.Client.ClientUtils.ParameterToString(worldId)); // form parameter
            }
            if (worldName != null)
            {
                localVarRequestOptions.FormParameters.Add("worldName", VRChat.API.Client.ClientUtils.ParameterToString(worldName)); // form parameter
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
                var localVarResponse = await this.AsynchronousClient.PostAsync<Print>("/prints", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
                return localVarResponse;
            }
            catch (VRChat.API.Client.ApiException ex)
            {
                // Return response with error information instead of throwing
                return new VRChat.API.Client.ApiResponse<Print>((System.Net.HttpStatusCode)ex.ErrorCode, new VRChat.API.Client.Multimap<string, string>(), default(Print), ex.Message);
            }
        }

    }
}
