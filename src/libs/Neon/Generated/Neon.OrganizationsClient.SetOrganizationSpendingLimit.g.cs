
#nullable enable

namespace Neon
{
    public partial class OrganizationsClient
    {


        private static readonly global::Neon.EndPointSecurityRequirement s_SetOrganizationSpendingLimitSecurityRequirement0 =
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
        private static readonly global::Neon.EndPointSecurityRequirement[] s_SetOrganizationSpendingLimitSecurityRequirements =
            new global::Neon.EndPointSecurityRequirement[]
            {                s_SetOrganizationSpendingLimitSecurityRequirement0,
            };
        partial void PrepareSetOrganizationSpendingLimitArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string orgId,
            global::Neon.SpendingLimitUpdateRequest request);
        partial void PrepareSetOrganizationSpendingLimitRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string orgId,
            global::Neon.SpendingLimitUpdateRequest request);
        partial void ProcessSetOrganizationSpendingLimitResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessSetOrganizationSpendingLimitResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Set organization spending notification threshold<br/>
        /// Sets the monthly spending limit for the specified organization.<br/>
        /// To remove a previously configured limit, send a DELETE request to this endpoint.<br/>
        /// When a limit is configured, email notifications are sent at 80% and 100% of the limit.<br/>
        /// New limits default to suspension when service suspension is available for the organization.<br/>
        /// Set `spending_limit_enabled` to false to create a notification-only limit.<br/>
        /// When `spending_limit_enabled` is true, reaching the observed current-invoice limit suspends eligible services.<br/>
        /// Amount-only updates to existing limits preserve the current enforcement setting.<br/>
        /// Configuration is saved even before current-invoice usage is available. An enabled limit<br/>
        /// awaiting evaluation returns null usage and observation time, with status and enforcement_status<br/>
        /// pending. An existing unexpired restriction continues to report reached until a valid decision<br/>
        /// clears it or it expires; increases and disables can recover without a fresh observation.<br/>
        /// Available to organization admins on Launch V3 and Scale V3. Other paid plans require<br/>
        /// the organization spending-limit rollout. Free plans and paid plans outside their<br/>
        /// required rollout return `422`.<br/>
        /// See [Spending notifications](https://neon.com/docs/introduction/spending-notifications).
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Neon.SpendingLimitResponse> SetOrganizationSpendingLimitAsync(
            string orgId,

            global::Neon.SpendingLimitUpdateRequest request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await SetOrganizationSpendingLimitAsResponseAsync(
                orgId: orgId,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Set organization spending notification threshold<br/>
        /// Sets the monthly spending limit for the specified organization.<br/>
        /// To remove a previously configured limit, send a DELETE request to this endpoint.<br/>
        /// When a limit is configured, email notifications are sent at 80% and 100% of the limit.<br/>
        /// New limits default to suspension when service suspension is available for the organization.<br/>
        /// Set `spending_limit_enabled` to false to create a notification-only limit.<br/>
        /// When `spending_limit_enabled` is true, reaching the observed current-invoice limit suspends eligible services.<br/>
        /// Amount-only updates to existing limits preserve the current enforcement setting.<br/>
        /// Configuration is saved even before current-invoice usage is available. An enabled limit<br/>
        /// awaiting evaluation returns null usage and observation time, with status and enforcement_status<br/>
        /// pending. An existing unexpired restriction continues to report reached until a valid decision<br/>
        /// clears it or it expires; increases and disables can recover without a fresh observation.<br/>
        /// Available to organization admins on Launch V3 and Scale V3. Other paid plans require<br/>
        /// the organization spending-limit rollout. Free plans and paid plans outside their<br/>
        /// required rollout return `422`.<br/>
        /// See [Spending notifications](https://neon.com/docs/introduction/spending-notifications).
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.SpendingLimitResponse>> SetOrganizationSpendingLimitAsResponseAsync(
            string orgId,

            global::Neon.SpendingLimitUpdateRequest request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareSetOrganizationSpendingLimitArguments(
                httpClient: HttpClient,
                orgId: ref orgId,
                request: request);


            var __authorizations = global::Neon.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_SetOrganizationSpendingLimitSecurityRequirements,
                operationName: "SetOrganizationSpendingLimitAsync");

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
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Neon.PathBuilder(
                                path: $"/organizations/{orgId}/billing/spending_limit",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::Neon.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Put,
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
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::Neon.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareSetOrganizationSpendingLimitRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    orgId: orgId,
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
                                operationId: "SetOrganizationSpendingLimit",
                                methodName: "SetOrganizationSpendingLimitAsync",
                                pathTemplate: "$\"/organizations/{orgId}/billing/spending_limit\"",
                                httpMethod: "PUT",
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
                                operationId: "SetOrganizationSpendingLimit",
                                methodName: "SetOrganizationSpendingLimitAsync",
                                pathTemplate: "$\"/organizations/{orgId}/billing/spending_limit\"",
                                httpMethod: "PUT",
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
                                operationId: "SetOrganizationSpendingLimit",
                                methodName: "SetOrganizationSpendingLimitAsync",
                                pathTemplate: "$\"/organizations/{orgId}/billing/spending_limit\"",
                                httpMethod: "PUT",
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
                ProcessSetOrganizationSpendingLimitResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Neon.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Neon.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SetOrganizationSpendingLimit",
                                methodName: "SetOrganizationSpendingLimitAsync",
                                pathTemplate: "$\"/organizations/{orgId}/billing/spending_limit\"",
                                httpMethod: "PUT",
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
                                operationId: "SetOrganizationSpendingLimit",
                                methodName: "SetOrganizationSpendingLimitAsync",
                                pathTemplate: "$\"/organizations/{orgId}/billing/spending_limit\"",
                                httpMethod: "PUT",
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
                                ProcessSetOrganizationSpendingLimitResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Neon.SpendingLimitResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Neon.AutoSDKHttpResponse<global::Neon.SpendingLimitResponse>(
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

                                    var __value = await global::Neon.SpendingLimitResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Neon.AutoSDKHttpResponse<global::Neon.SpendingLimitResponse>(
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
        /// Set organization spending notification threshold<br/>
        /// Sets the monthly spending limit for the specified organization.<br/>
        /// To remove a previously configured limit, send a DELETE request to this endpoint.<br/>
        /// When a limit is configured, email notifications are sent at 80% and 100% of the limit.<br/>
        /// New limits default to suspension when service suspension is available for the organization.<br/>
        /// Set `spending_limit_enabled` to false to create a notification-only limit.<br/>
        /// When `spending_limit_enabled` is true, reaching the observed current-invoice limit suspends eligible services.<br/>
        /// Amount-only updates to existing limits preserve the current enforcement setting.<br/>
        /// Configuration is saved even before current-invoice usage is available. An enabled limit<br/>
        /// awaiting evaluation returns null usage and observation time, with status and enforcement_status<br/>
        /// pending. An existing unexpired restriction continues to report reached until a valid decision<br/>
        /// clears it or it expires; increases and disables can recover without a fresh observation.<br/>
        /// Available to organization admins on Launch V3 and Scale V3. Other paid plans require<br/>
        /// the organization spending-limit rollout. Free plans and paid plans outside their<br/>
        /// required rollout return `422`.<br/>
        /// See [Spending notifications](https://neon.com/docs/introduction/spending-notifications).
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="spendingLimitCents">
        /// Monthly spending limit in cents. Must be positive. To remove a<br/>
        /// previously configured limit, send a DELETE request to the<br/>
        /// spending_limit endpoint — `0` and `null` are rejected here.<br/>
        /// Notifications fire at 80% and 100%. New limits default to suspension<br/>
        /// when service suspension is available for the organization. Amount-only<br/>
        /// updates to existing limits preserve the current enforcement setting.
        /// </param>
        /// <param name="spendingLimitEnabled">
        /// Suspend eligible services when observed current-invoice usage reaches<br/>
        /// this amount. Omission defaults to true for new limits when service suspension<br/>
        /// is available, and preserves the saved setting for existing limits.<br/>
        /// False disables suspension while retaining spending notifications.<br/>
        /// Monitoring can lag usage by 1-2 hours and storage charges continue.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::Neon.SpendingLimitResponse> SetOrganizationSpendingLimitAsync(
            string orgId,
            long spendingLimitCents,
            bool? spendingLimitEnabled = default,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Neon.SpendingLimitUpdateRequest
            {
                SpendingLimitCents = spendingLimitCents,
                SpendingLimitEnabled = spendingLimitEnabled,
            };

            return await SetOrganizationSpendingLimitAsync(
                orgId: orgId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}