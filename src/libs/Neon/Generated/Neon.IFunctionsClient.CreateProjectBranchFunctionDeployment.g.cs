#nullable enable

namespace Neon
{
    public partial interface IFunctionsClient
    {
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
        global::System.Threading.Tasks.Task<global::Neon.NeonFunctionDeploymentResponse> CreateProjectBranchFunctionDeploymentAsync(
            string projectId,
            string branchId,
            string slug,

            global::Neon.FunctionDeployRequest request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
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
        global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.NeonFunctionDeploymentResponse>> CreateProjectBranchFunctionDeploymentAsResponseAsync(
            string projectId,
            string branchId,
            string slug,

            global::Neon.FunctionDeployRequest request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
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
        global::System.Threading.Tasks.Task<global::Neon.NeonFunctionDeploymentResponse> CreateProjectBranchFunctionDeploymentAsync(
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
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}