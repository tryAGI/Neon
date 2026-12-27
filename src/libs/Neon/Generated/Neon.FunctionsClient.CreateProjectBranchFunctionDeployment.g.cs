
#nullable enable

namespace Neon
{
    public partial class FunctionsClient
    {


        private static readonly global::Neon.EndPointSecurityRequirement s_CreateProjectBranchFunctionDeploymentSecurityRequirement0 =
            new global::Neon.EndPointSecurityRequirement
            {
                Authorizations = new global::Neon.EndPointAuthorizationRequirement[]
                {                    new global::Neon.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::Neon.EndPointSecurityRequirement[] s_CreateProjectBranchFunctionDeploymentSecurityRequirements =
            new global::Neon.EndPointSecurityRequirement[]
            {                s_CreateProjectBranchFunctionDeploymentSecurityRequirement0,
            };
        partial void PrepareCreateProjectBranchFunctionDeploymentArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string projectId,
            ref string branchId,
            ref string slug,
            global::Neon.FunctionDeployRequest request);
        partial void PrepareCreateProjectBranchFunctionDeploymentRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string projectId,
            string branchId,
            string slug,
            global::Neon.FunctionDeployRequest request);
        partial void ProcessCreateProjectBranchFunctionDeploymentResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessCreateProjectBranchFunctionDeploymentResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Deploy code to a function<br/>
        /// Creates a deployment for the function. Supply any subset of zip,<br/>
        /// environment, config, runtime, and concurrency; omitted fields inherit<br/>
        /// the function's latest successful deployment. A deployment whose build<br/>
        /// failed is never inherited from, so resend its changes with the next<br/>
        /// deployment. At least one field must be supplied. The first deployment<br/>
        /// of a function must include zip. The newest deployment becomes active.<br/>
        /// A deployment that changes only concurrency reuses the latest successful<br/>
        /// deployment's bundle.<br/>
        /// Environment variables are classified per name as either a **secret**<br/>
        /// (write-only; set through `environment`) or **config** (readable; set<br/>
        /// through `config`). A name is in exactly one class. A secret can never be<br/>
        /// reclassified as config (`409`); a config variable can be made a secret by<br/>
        /// setting it through `environment`.<br/>
        /// **Note**: This endpoint is currently in Beta.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="slug"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Neon.NeonFunctionDeploymentResponse> CreateProjectBranchFunctionDeploymentAsync(
            string projectId,
            string branchId,
            string slug,

            global::Neon.FunctionDeployRequest request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await CreateProjectBranchFunctionDeploymentAsResponseAsync(
                projectId: projectId,
                branchId: branchId,
                slug: slug,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Deploy code to a function<br/>
        /// Creates a deployment for the function. Supply any subset of zip,<br/>
        /// environment, config, runtime, and concurrency; omitted fields inherit<br/>
        /// the function's latest successful deployment. A deployment whose build<br/>
        /// failed is never inherited from, so resend its changes with the next<br/>
        /// deployment. At least one field must be supplied. The first deployment<br/>
        /// of a function must include zip. The newest deployment becomes active.<br/>
        /// A deployment that changes only concurrency reuses the latest successful<br/>
        /// deployment's bundle.<br/>
        /// Environment variables are classified per name as either a **secret**<br/>
        /// (write-only; set through `environment`) or **config** (readable; set<br/>
        /// through `config`). A name is in exactly one class. A secret can never be<br/>
        /// reclassified as config (`409`); a config variable can be made a secret by<br/>
        /// setting it through `environment`.<br/>
        /// **Note**: This endpoint is currently in Beta.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="slug"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.NeonFunctionDeploymentResponse>> CreateProjectBranchFunctionDeploymentAsResponseAsync(
            string projectId,
            string branchId,
            string slug,

            global::Neon.FunctionDeployRequest request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareCreateProjectBranchFunctionDeploymentArguments(
                httpClient: HttpClient,
                projectId: ref projectId,
                branchId: ref branchId,
                slug: ref slug,
                request: request);


            var __authorizations = global::Neon.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateProjectBranchFunctionDeploymentSecurityRequirements,
                operationName: "CreateProjectBranchFunctionDeploymentAsync");

            using var __timeoutCancellationTokenSource = global::Neon.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Neon.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Neon.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Neon.PathBuilder(
                                path: $"/projects/{projectId}/branches/{branchId}/functions/{slug}/deployments",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::Neon.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            if (request.Zip != default)
                            {

                                var __contentZip = new global::System.Net.Http.ByteArrayContent(request.Zip ?? global::System.Array.Empty<byte>());
                                __contentZip.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                    request.Zipname is null
                                        ? "application/octet-stream"
                                        : (global::System.IO.Path.GetExtension(request.Zipname) ?? string.Empty).ToLowerInvariant() switch
                                        {
                                            ".aac" => "audio/aac",
                                            ".flac" => "audio/flac",
                                            ".gif" => "image/gif",
                                            ".jpeg" => "image/jpeg",
                                            ".jpg" => "image/jpeg",
                                            ".json" => "application/json",
                                            ".m4a" => "audio/mp4",
                                            ".mp3" => "audio/mpeg",
                                            ".mp4" => "video/mp4",
                                            ".mpeg" => "audio/mpeg",
                                            ".mpga" => "audio/mpeg",
                                            ".oga" => "audio/ogg",
                                            ".ogg" => "audio/ogg",
                                            ".opus" => "audio/ogg",
                                            ".pdf" => "application/pdf",
                                            ".png" => "image/png",
                                            ".txt" => "text/plain",
                                            ".wav" => "audio/wav",
                                            ".weba" => "audio/webm",
                                            ".webm" => "video/webm",
                                            ".webp" => "image/webp",
                                            _ => "application/octet-stream",
                                        });
                                __httpRequestContent.Add(
                                    content: __contentZip,
                                    name: "\"zip\"",
                                    fileName: request.Zipname != null ? $"\"{request.Zipname}\"" : string.Empty);
                                if (__contentZip.Headers.ContentDisposition != null)
                                {
                                    __contentZip.Headers.ContentDisposition.FileNameStar = null;
                                }

                            }
                            if (request.Runtime != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.Runtime).HasValue ? (request.Runtime).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"runtime\"");

                            }
                            if (request.Environment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Environment ?? string.Empty),
                                    name: "\"environment\"");

                            }
                            if (request.Config != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Config ?? string.Empty),
                                    name: "\"config\"");

                            }
                            if (request.Concurrency != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.Concurrency, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"concurrency\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::Neon.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateProjectBranchFunctionDeploymentRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    projectId: projectId,
                    branchId: branchId,
                    slug: slug,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::Neon.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Neon.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CreateProjectBranchFunctionDeployment",
                                methodName: "CreateProjectBranchFunctionDeploymentAsync",
                                pathTemplate: "$\"/projects/{projectId}/branches/{branchId}/functions/{slug}/deployments\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::Neon.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Neon.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Neon.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Neon.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CreateProjectBranchFunctionDeployment",
                                methodName: "CreateProjectBranchFunctionDeploymentAsync",
                                pathTemplate: "$\"/projects/{projectId}/branches/{branchId}/functions/{slug}/deployments\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Neon.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::Neon.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Neon.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Neon.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Neon.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Neon.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CreateProjectBranchFunctionDeployment",
                                methodName: "CreateProjectBranchFunctionDeploymentAsync",
                                pathTemplate: "$\"/projects/{projectId}/branches/{branchId}/functions/{slug}/deployments\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Neon.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessCreateProjectBranchFunctionDeploymentResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Neon.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Neon.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CreateProjectBranchFunctionDeployment",
                                methodName: "CreateProjectBranchFunctionDeploymentAsync",
                                pathTemplate: "$\"/projects/{projectId}/branches/{branchId}/functions/{slug}/deployments\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::Neon.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Neon.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CreateProjectBranchFunctionDeployment",
                                methodName: "CreateProjectBranchFunctionDeploymentAsync",
                                pathTemplate: "$\"/projects/{projectId}/branches/{branchId}/functions/{slug}/deployments\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // General Error.  HTTP `403` uses this shared envelope. Spending-limit denials return `code: SPENDING_LIMIT_EXCEEDED`; raise or disable the limit before retrying. Non-admin spending-limit writes return `code: INSUFFICIENT_ORG_PERMISSIONS`. Billing settings and recovery operations remain available during suspension.  The request may or may not be safe to retry, depending on the HTTP method, response status code, and whether a response was received.  - If no response is returned from the API, a network error or timeout likely occurred. - In some cases, the request may have reached the server and been successfully processed, but the response failed to reach the client. As a result, retrying non-idempotent requests can lead to unintended results.  The following HTTP methods are considered non-idempotent: `POST`, `PATCH`, `DELETE`, and `PUT`. Retrying these methods is generally **not safe**. The following methods are considered idempotent: `GET`, `HEAD`, and `OPTIONS`. Retrying these methods is **safe** in the event of a network error or timeout.  Any request that returns a `503 Service Unavailable` response is always safe to retry.  Any request that returns a `423 Locked` response is safe to retry. `423 Locked` indicates that the resource is temporarily locked, for example, due to another operation in progress.
                            if (!__response.IsSuccessStatusCode)
                            {
                                string? __content_default = null;
                                global::System.Exception? __exception_default = null;
                                global::Neon.GeneralError? __value_default = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_default = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_default = __content_default is not { Length: > 0 } ? null : global::Neon.GeneralError.FromJson(__content_default, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_default = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_default = __content_default is not { Length: > 0 } ? null : global::Neon.GeneralError.FromJson(__content_default, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_default = __ex;
                                }


                                throw global::Neon.ApiException<global::Neon.GeneralError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_default is { Length: > 0 } ? __content_default : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_default,
                                    responseBody: __content_default,
                                    responseObject: __value_default,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCreateProjectBranchFunctionDeploymentResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Neon.NeonFunctionDeploymentResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Neon.AutoSDKHttpResponse<global::Neon.NeonFunctionDeploymentResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Neon.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Neon.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::Neon.NeonFunctionDeploymentResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Neon.AutoSDKHttpResponse<global::Neon.NeonFunctionDeploymentResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Neon.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::Neon.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Deploy code to a function<br/>
        /// Creates a deployment for the function. Supply any subset of zip,<br/>
        /// environment, config, runtime, and concurrency; omitted fields inherit<br/>
        /// the function's latest successful deployment. A deployment whose build<br/>
        /// failed is never inherited from, so resend its changes with the next<br/>
        /// deployment. At least one field must be supplied. The first deployment<br/>
        /// of a function must include zip. The newest deployment becomes active.<br/>
        /// A deployment that changes only concurrency reuses the latest successful<br/>
        /// deployment's bundle.<br/>
        /// Environment variables are classified per name as either a **secret**<br/>
        /// (write-only; set through `environment`) or **config** (readable; set<br/>
        /// through `config`). A name is in exactly one class. A secret can never be<br/>
        /// reclassified as config (`409`); a config variable can be made a secret by<br/>
        /// setting it through `environment`.<br/>
        /// **Note**: This endpoint is currently in Beta.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="slug"></param>
        /// <param name="zip">
        /// Optional ZIP archive of the function source code. Omit to reuse the<br/>
        /// latest successful deployment's bundle (a config-only change).<br/>
        /// Required for the first deployment of a function.<br/>
        /// Place `index.mjs` or `index.js` at the archive root, without a<br/>
        /// containing directory. If both exist, `index.mjs` is loaded. Export a<br/>
        /// request handler function or an object with a `fetch` method. Use<br/>
        /// `export default` for ESM or `module.exports` for CommonJS; prefer<br/>
        /// `index.mjs` for ESM.<br/>
        /// Upload JavaScript ready to run on Node.js 24. Compile TypeScript<br/>
        /// before uploading. Bundle dependencies into the entry module, or<br/>
        /// include the required modules and assets in the archive with their<br/>
        /// relative paths preserved (including `node_modules` for external<br/>
        /// packages). Node.js built-in modules do not need to be bundled.<br/>
        /// The API does not transpile, bundle, or install dependencies.<br/>
        /// The ZIP is limited to 256 MiB compressed and 1 GiB extracted, with<br/>
        /// at most 262,144 entries and 262,144 directories (counting those its<br/>
        /// file paths imply). A single file may be as large as the whole<br/>
        /// 1 GiB. Archives with more than 65,535 entries need ZIP64, which<br/>
        /// standard zip tools write automatically. Bundle large dependency<br/>
        /// trees to keep the archive small. ZIPs larger than 256 MiB are<br/>
        /// rejected with HTTP 413 before creating a deployment. The<br/>
        /// extracted-size, entry and directory limits are enforced during the<br/>
        /// asynchronous build; an accepted upload that exceeds them fails the<br/>
        /// build.<br/>
        /// The build also repackages the files into a compressed image that<br/>
        /// must fit in the build's 256 MiB of scratch space, so a little under<br/>
        /// 256 MiB in practice. The image is usually no larger than the<br/>
        /// ZIP, but large, highly compressible files (such as big source maps<br/>
        /// or generated JavaScript) can make it a few percent larger, so a ZIP<br/>
        /// close to 256 MiB made mostly of such files can fail the build with<br/>
        /// an `image_too_large` error. Remove files the function does not<br/>
        /// need, or split the code across several functions.<br/>
        /// For example, a self-contained ESM bundle needs only `index.mjs`<br/>
        /// at the ZIP root. The Neon CLI bundles source into this layout by<br/>
        /// default; `neon function deploy --no-bundle` packages a prebuilt<br/>
        /// directory or an entry file named `index.mjs` or `index.js`.
        /// </param>
        /// <param name="zipname">
        /// Optional ZIP archive of the function source code. Omit to reuse the<br/>
        /// latest successful deployment's bundle (a config-only change).<br/>
        /// Required for the first deployment of a function.<br/>
        /// Place `index.mjs` or `index.js` at the archive root, without a<br/>
        /// containing directory. If both exist, `index.mjs` is loaded. Export a<br/>
        /// request handler function or an object with a `fetch` method. Use<br/>
        /// `export default` for ESM or `module.exports` for CommonJS; prefer<br/>
        /// `index.mjs` for ESM.<br/>
        /// Upload JavaScript ready to run on Node.js 24. Compile TypeScript<br/>
        /// before uploading. Bundle dependencies into the entry module, or<br/>
        /// include the required modules and assets in the archive with their<br/>
        /// relative paths preserved (including `node_modules` for external<br/>
        /// packages). Node.js built-in modules do not need to be bundled.<br/>
        /// The API does not transpile, bundle, or install dependencies.<br/>
        /// The ZIP is limited to 256 MiB compressed and 1 GiB extracted, with<br/>
        /// at most 262,144 entries and 262,144 directories (counting those its<br/>
        /// file paths imply). A single file may be as large as the whole<br/>
        /// 1 GiB. Archives with more than 65,535 entries need ZIP64, which<br/>
        /// standard zip tools write automatically. Bundle large dependency<br/>
        /// trees to keep the archive small. ZIPs larger than 256 MiB are<br/>
        /// rejected with HTTP 413 before creating a deployment. The<br/>
        /// extracted-size, entry and directory limits are enforced during the<br/>
        /// asynchronous build; an accepted upload that exceeds them fails the<br/>
        /// build.<br/>
        /// The build also repackages the files into a compressed image that<br/>
        /// must fit in the build's 256 MiB of scratch space, so a little under<br/>
        /// 256 MiB in practice. The image is usually no larger than the<br/>
        /// ZIP, but large, highly compressible files (such as big source maps<br/>
        /// or generated JavaScript) can make it a few percent larger, so a ZIP<br/>
        /// close to 256 MiB made mostly of such files can fail the build with<br/>
        /// an `image_too_large` error. Remove files the function does not<br/>
        /// need, or split the code across several functions.<br/>
        /// For example, a self-contained ESM bundle needs only `index.mjs`<br/>
        /// at the ZIP root. The Neon CLI bundles source into this layout by<br/>
        /// default; `neon function deploy --no-bundle` packages a prebuilt<br/>
        /// directory or an entry file named `index.mjs` or `index.js`.
        /// </param>
        /// <param name="runtime">
        /// The function's runtime. Without it, a new function runs on<br/>
        /// `nodejs24` and an existing one keeps its runtime; a function's<br/>
        /// runtime never changes, so naming a different one is refused.<br/>
        /// `python314` runs a Python ASGI app from a bundle the Neon CLI<br/>
        /// builds. It is available only to accounts it is enabled for;<br/>
        /// others get HTTP 403 with code `function_runtime_unavailable`.
        /// </param>
        /// <param name="environment">
        /// Optional JSON object (a string-to-string map) patching the<br/>
        /// deployment's SECRET variables, e.g. {"KEY":"VALUE"}: a non-empty<br/>
        /// value upserts, an empty string deletes, and names absent from the<br/>
        /// patch are inherited from the latest successful deployment. Carried<br/>
        /// as a JSON-encoded string because multipart form data does not<br/>
        /// support typed object parts.<br/>
        /// Secret values are write-only: they are encrypted at rest, and<br/>
        /// responses carry only their names (the `secrets` array and the<br/>
        /// `environment` union), never the values. Setting a value here for a<br/>
        /// name that is currently config moves it to the secret set. A name<br/>
        /// given in both `environment` and `config` is rejected (400).
        /// </param>
        /// <param name="config">
        /// Optional JSON object (a string-to-string map) patching the<br/>
        /// deployment's CONFIG variables, with the same patch semantics as<br/>
        /// `environment`. Config values are encrypted at rest but ARE returned<br/>
        /// by the API (the `config` map), so use it only for values that may<br/>
        /// be read back. Setting a value for a name that is currently a secret<br/>
        /// is rejected (409, `secret_reclassified`): a secret never becomes<br/>
        /// readable. Delete the secret first, then set the config variable in a<br/>
        /// later deployment. While config variables are not yet available for<br/>
        /// the project, a deployment that supplies `config` is rejected (400,<br/>
        /// `function_config_variables_unavailable`).
        /// </param>
        /// <param name="concurrency">
        /// Maximum number of WebSocket connections one instance of the<br/>
        /// function holds at the same time. A WebSocket stays on the<br/>
        /// instance that accepted it until it closes, so this bounds how<br/>
        /// many sessions share one instance's CPU, memory and failures.<br/>
        /// HTTP requests do not count toward it; Neon sets HTTP<br/>
        /// concurrency per instance. If you omit it, Neon keeps the value<br/>
        /// you last set on a successful deployment, or applies its<br/>
        /// default. Supplying it is rejected with 400 where it is not<br/>
        /// available for your project, and so are values above the limit<br/>
        /// currently allowed for your project.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::Neon.NeonFunctionDeploymentResponse> CreateProjectBranchFunctionDeploymentAsync(
            string projectId,
            string branchId,
            string slug,
            byte[]? zip = default,
            string? zipname = default,
            global::Neon.FunctionDeployRequestRuntime? runtime = default,
            string? environment = default,
            string? config = default,
            int? concurrency = default,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Neon.FunctionDeployRequest
            {
                Zip = zip,
                Zipname = zipname,
                Runtime = runtime,
                Environment = environment,
                Config = config,
                Concurrency = concurrency,
            };

            return await CreateProjectBranchFunctionDeploymentAsync(
                projectId: projectId,
                branchId: branchId,
                slug: slug,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}