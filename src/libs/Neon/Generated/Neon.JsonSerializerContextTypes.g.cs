
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Neon.VercelResourceTokenIdentity? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PaginationResponse? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Pagination? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EmptyResponse? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PlanDetails? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PlanVersion? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AddProjectJWKSRequest? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Jwks? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectJWKSResponse? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Jwks>? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AdvisorCategory? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AdvisorIssue? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AdvisorIssueFacing? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.AdvisorCategory>? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ApiKeyCreateRequest? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrgApiKeyCreateRequest? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrgApiKeyCreateRequestVariant2? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ApiKeyCreateResponse? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Guid? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrgApiKeyCreateResponse? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrgApiKeyCreateResponseVariant2? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ApiKeyRevokeResponse? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrgApiKeyRevokeResponse? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrgApiKeyRevokeResponseVariant2? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ApiKeysListResponseItem? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ApiKeyCreatorData? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrgApiKeysListResponseItem? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrgApiKeysListResponseItemVariant2? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Operation? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OperationAction? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OperationStatus? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OperationResponse? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OperationsResponse? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Operation>? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectListItem? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DefaultEndpointSettings? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectSettingsData? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectPermissionLevel? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Project? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectOwnerData? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectCreateRequest? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectCreateRequestProject? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RealtimeOptions? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectCreateRequestProjectBranch? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectUpdateRequest? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectUpdateRequestProject? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectTransferRequestResponse? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AcceptProjectTransferRequestSatisfiesPlanError? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.AcceptProjectTransferRequestSatisfiesPlanErrorReason>? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AcceptProjectTransferRequestSatisfiesPlanErrorReason? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectQuota? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllowedIps? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.MaintenanceWindow? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectAuditLogLevel? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PreloadLibraries? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectResponse? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectRecoverResponse? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchesResponse? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectsResponse? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ProjectListItem>? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectsCountResponse? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectPermission? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectPermissions? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ProjectPermission>? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GrantPermissionToProjectRequest? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectRole? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectMemberGrantSource? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectMemberOrgRole? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectMember? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectMembers? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ProjectMember>? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CursorPagination? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SetProjectMemberRoleRequest? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectMemberRoleResponse? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryPerProjectResponse? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryPerProject>? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryPerProject? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryPerProjectV2Response? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryPerProjectV2>? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryPerProjectV2? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryDegradedSource>? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryDegradedSource? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryPerPeriod>? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryPerPeriod? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryPerPeriodV2>? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryPerPeriodV2? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryPerBranchV2Response? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryPerBranchV2>? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryPerBranchV2? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryPerTimeframe>? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryPerTimeframe? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryPerTimeframeV2>? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryPerTimeframeV2? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ConsumptionMetricValue>? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionMetricValue? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryGranularity? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConsumptionHistoryGroupBy? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AvailablePreloadLibrary? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AvailablePreloadLibraries? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.AvailablePreloadLibrary>? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Branch? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchCreatedBy? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BranchRestrictedAction>? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchRestrictedAction? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchRecoveryInfo? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchRecoveryInfoDeletionMethod? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchCreateRequestEndpointOptions? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointType? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointSettingsData? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchAnonymizedCreateRequest? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnnotationCreateValueRequest? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchAnonymizedCreateRequestVariant2? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchCreateRequest? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.MaskingRule>? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.MaskingRule? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BranchCreateRequestEndpointOptions>? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchCreateRequestBranch? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchUpdateRequest? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchUpdateRequestBranch? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchRestoreRequest? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchResponse? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaResponse? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaJSON? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaCompareResponse? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Branch>? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchesCountResponse? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.MaskingRulesResponse? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.MaskingRulesUpdateRequest? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnonymizedBranchStatusResponse? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnonymizationRunMetadata? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConnectionParameters? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConnectionDetails? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConnectionURIResponse? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Endpoint? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointState? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointPoolerMode? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointCreateRequest? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointCreateRequestEndpoint? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointUpdateRequest? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointUpdateRequestEndpoint? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointResponse? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConnectionURIsResponse? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ConnectionDetails>? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ConnectionURIsOptionalResponse? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.VPCEndpointsResponse? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.VPCEndpoint>? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.VPCEndpoint? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.VPCEndpointsWithRegionResponse? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.VPCEndpointWithRegion>? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.VPCEndpointWithRegion? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.VPCEndpointWithRegionVariant2? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.VPCEndpointDetails? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.VPCEndpointAssignment? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointsResponse? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Endpoint>? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointsOptionalResponse? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Realtime? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RealtimeSecret? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Role? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RoleCreateRequest? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RoleCreateRequestRole? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RoleResponse? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.JWKSResponse? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RolesResponse? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Role>? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RolePasswordResponse? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PaymentSourceBankCard? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PaymentSourceBankCardBrand? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PaymentSource? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BillingAccount? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BillingAccountState? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BillingSubscriptionType? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BillingPaymentMethod? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SpendingLimitUpdateRequest? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SpendingLimitResponse? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Database? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseCreateRequest? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseCreateRequestDatabase? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseUpdateRequest? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseUpdateRequestDatabase? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseResponse? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabasesResponse? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Database>? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Invitation? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.MemberRole? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Member? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.MemberUserInfo? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.MemberWithUser? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Organization? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationsResponse? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Organization>? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationInvitationsResponse? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Invitation>? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationInviteCreateRequest? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationInvitesCreateRequest? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.OrganizationInviteCreateRequest>? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationMemberUpdateRequest? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationMembersResponse? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.MemberWithUser>? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RegionVPCEndpointServicesResponse? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ActiveRegionsResponse? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.RegionResponse>? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RegionResponse? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CurrentUserAuthAccount? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.IdentityProviderId? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CurrentUserInfoResponse? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.CurrentUserAuthAccount>? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AuthDetailsResponse? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AuthDetailsResponseAuthMethod? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TransferProjectsToOrganizationRequest? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.LimitsUnsatisfiedResponse? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.LimitsUnsatisfiedResponseLimit>? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.LimitsUnsatisfiedResponseLimit? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectsWithIntegrationResponse? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ProjectsWithIntegrationResponseProject>? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectsWithIntegrationResponseProject? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPISettings? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPICreateRequest? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPICreateRequestAuthProvider? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPICreateResponse? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPIReponse? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPIReponseAuthProvider? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPIUpdateRequest? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthSupportedAuthProvider? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthProviderProjectOwnedBy? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthProviderProjectTransferStatus? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthRedirectURIWhitelistDomain? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthRedirectURIWhitelistResponse? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthRedirectURIWhitelistDomain>? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthAddDomainToRedirectURIWhitelistRequest? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthDeleteDomainFromRedirectURIWhitelistRequest? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthDeleteDomainFromRedirectURIWhitelistItem>? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthDeleteDomainFromRedirectURIWhitelistItem? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthCreateIntegrationRequest? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EnableNeonAuthIntegrationRequest? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthCreateIntegrationResponse? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthCreateAuthProviderSDKKeysRequest? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthCreateNewUserRequest? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateBranchNeonAuthNewUserRequest? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthCreateNewUserResponse? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.UpdateNeonAuthUserRoleRequest? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.UpdateNeonAuthUserRoleResponse? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthLogsExportConfig? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthAllowLocalhostResponse? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.UpdateNeonAuthAllowLocalhostRequest? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOrganizationConfig? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOrganizationConfigCreatorRole? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOrganizationConfigUpdate? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOrganizationConfigUpdateCreatorRole? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthMagicLinkConfig? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthMagicLinkConfigUpdate? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthPhoneNumberConfig? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthPhoneNumberConfigUpdate? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthProviderResource? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthProviderMcp? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthProviderMcpUpdate? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthProviderConfig? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthOAuthProviderResource>? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthProviderConfigUpdate? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientType? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClient? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientCreated? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientCreatedVariant2? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListNeonAuthOAuthClientsResponse? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthOAuthClient>? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientCreateRequest? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientUpdateRequest? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientSecret? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthTransferAuthProviderProjectRequest? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthTransferAuthProviderProjectResponse? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListNeonAuthIntegrationsResponse? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthIntegration>? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthIntegration? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListNeonAuthOauthProvidersResponse? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthOauthProvider>? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOauthProvider? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthPluginConfigs? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfigResponse? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailAndPasswordConfig? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthWebhookConfig? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthWebhookConfigEnabledEvent>? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthWebhookConfigEnabledEvent? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOauthProviderId? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOauthProviderType? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthAddOAuthProviderRequest? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthUpdateOAuthProviderRequest? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SharedEmailServer? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StandardEmailServer? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StandardEmailServerResponse? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfig? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfigDiscriminator? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfigDiscriminatorType? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfigResponseDiscriminator? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfigResponseDiscriminatorType? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SendNeonAuthTestEmailRequest? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SendNeonAuthEmailProviderTestRequest? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SendNeonAuthTestEmailResponse? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailVerificationMethod? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailAndPasswordConfigUpdate? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthConfigUpdate? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthConfigResponse? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GeneralError? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchOperations? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchRecoverResponse? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointOperations? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseOperations? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RoleOperations? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.JWKSCreationOperation? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnnotationData? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnnotationObjectData? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnnotationResponse? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnnotationsMapResponse? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Neon.AnnotationData>? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ApplicationType? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectsApplicationsMapResponse? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::Neon.ApplicationType>>? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ApplicationType>? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectsIntegrationsMapResponse? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CursorPaginationResponse? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Snapshot? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SnapshotUpdateRequest? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SnapshotUpdateRequestSnapshot? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BackupScheduleItem? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BackupSchedule? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BackupScheduleItem>? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BranchSchemaJSONTable>? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaJSONTable? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BranchSchemaJSONTableColumn>? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaJSONTableColumn? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BranchSchemaJSONTableConstraint>? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaJSONTableConstraint? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaJSONTableConstraintReferencedTable? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketAccessLevel? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Bucket? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketCreateRequest? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketCreateRequestAccessLevel? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketResponse? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketsListResponse? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Bucket>? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchStorage? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchStorageNotEnabled? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchStorageNotEnabledReason? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogSource? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogSeverity? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsNotAvailable? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsNotAvailableReason? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsInvalidQuery? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsInvalidQueryReason? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsQueryRequest? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsQueryRequestSortOrder? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogRecord? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsQueryResponse? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ProjectBranchLogRecord>? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogFieldsResponse? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogFieldValuesResponse? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchAiGateway? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchAiGatewayNotEnabled? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchAiGatewayNotEnabledReason? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketObject? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketObjectsListResponse? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BucketObject>? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketObjectsDeletePrefixResponse? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PresignRequest? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PresignRequestOperation? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PresignResponse? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CredentialScope? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GrantedCredentialScope? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateCredentialRequest? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.CredentialScope>? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateCredentialRequestPrincipalType? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateCredentialResponse? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.GrantedCredentialScope>? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CredentialSecret? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RotateCredentialResponse? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RotateCredentialResponsePrincipalType? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CredentialMeta? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListCredentialsResponse? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.CredentialMeta>? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunction? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionDeployment? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionDeploymentStatus? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionResponse? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionsListResponse? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonFunction>? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.FunctionTriggerSchedule? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.FunctionTriggerStorageObjectCreated? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerCreateRequest? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTriggerCreateRequest? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTriggerCreateRequest? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerCreateRequestDiscriminator? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerCreateRequestDiscriminatorType? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTriggerCreateRequestType? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTriggerCreateRequestType? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerUpdateRequest? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTriggerUpdateRequest? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTriggerUpdateRequest? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerUpdateRequestDiscriminator? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerUpdateRequestDiscriminatorType? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTriggerUpdateRequestType? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTriggerUpdateRequestType? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Trigger? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTrigger? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTrigger? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerDiscriminator? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerDiscriminatorType? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTriggerType? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTriggerType? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerResponse? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggersListResponse? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Trigger>? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CustomDomain? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CustomDomainRegisterRequest? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CustomDomainsListResponse? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.CustomDomain>? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionUpdateRequest? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionDeploymentResponse? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.FunctionDeployRequest? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.FunctionDeployRequestRuntime? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateProjectTransferRequestRequest? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AcceptProjectTransferRequestRequest? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DisableNeonAuthRequest? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DeleteNeonAuthIntegrationRequest? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.BranchCreateRequest, global::Neon.AnnotationCreateValueRequest>? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.FinalizeRestoreBranchRequest? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RestoreSnapshotRequest? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GetProjectAdvisorSecurityIssuesMinSeverity? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListProjectBranchesSortBy? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListProjectBranchesSortOrder? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GetOrganizationMembersSortBy? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GetOrganizationMembersSortOrder? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GetProjectAdvisorSecurityIssuesResponse? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.AdvisorIssue>? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ApiKeysListResponseItem>? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ProjectsResponse, global::Neon.PaginationResponse, global::Neon.ProjectsApplicationsMapResponse, global::Neon.ProjectsIntegrationsMapResponse>? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ProjectsResponse, global::Neon.PaginationResponse>? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ProjectResponse, global::Neon.OperationsResponse, global::Neon.UpdateProjectResponse2>? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.UpdateProjectResponse2? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.OperationsResponse, global::Neon.PaginationResponse>? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.BranchesResponse, global::Neon.AnnotationsMapResponse, global::Neon.CursorPaginationResponse>? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.BranchResponse, global::Neon.AnnotationResponse>? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ConsumptionHistoryPerProjectResponse, global::Neon.PaginationResponse>? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ConsumptionHistoryPerProjectV2Response, global::Neon.PaginationResponse>? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ConsumptionHistoryPerBranchV2Response, global::Neon.PaginationResponse>? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.OrgApiKeysListResponseItem>? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.OrganizationMembersResponse, global::Neon.CursorPaginationResponse>? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateSnapshotResponse? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListSnapshotsResponse? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Snapshot>? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.UpdateSnapshotResponse? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.BranchResponse, global::Neon.EndpointsOptionalResponse, global::Neon.OperationsResponse>? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.NeonFunctionsListResponse, global::Neon.CursorPaginationResponse>? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.CustomDomainsListResponse, global::Neon.CursorPaginationResponse>? Type462 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Jwks>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.AdvisorCategory>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Operation>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.AcceptProjectTransferRequestSatisfiesPlanErrorReason>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ProjectListItem>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ProjectPermission>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ProjectMember>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ConsumptionHistoryPerProject>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ConsumptionHistoryPerProjectV2>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ConsumptionHistoryDegradedSource>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ConsumptionHistoryPerPeriod>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ConsumptionHistoryPerPeriodV2>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ConsumptionHistoryPerBranchV2>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ConsumptionHistoryPerTimeframe>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ConsumptionHistoryPerTimeframeV2>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ConsumptionMetricValue>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.AvailablePreloadLibrary>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.BranchRestrictedAction>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.MaskingRule>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.BranchCreateRequestEndpointOptions>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Branch>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<int>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ConnectionDetails>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.VPCEndpoint>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.VPCEndpointWithRegion>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Endpoint>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Role>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Database>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Organization>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Invitation>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.OrganizationInviteCreateRequest>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.MemberWithUser>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.RegionResponse>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.CurrentUserAuthAccount>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.LimitsUnsatisfiedResponseLimit>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ProjectsWithIntegrationResponseProject>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.NeonAuthRedirectURIWhitelistDomain>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.NeonAuthDeleteDomainFromRedirectURIWhitelistItem>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.NeonAuthOAuthProviderResource>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.NeonAuthOAuthClient>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.NeonAuthIntegration>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.NeonAuthOauthProvider>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.NeonAuthWebhookConfigEnabledEvent>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Neon.ApplicationType>>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ApplicationType>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.BackupScheduleItem>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.BranchSchemaJSONTable>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.BranchSchemaJSONTableColumn>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.BranchSchemaJSONTableConstraint>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Bucket>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ProjectBranchLogRecord>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.BucketObject>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.CredentialScope>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.GrantedCredentialScope>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.CredentialMeta>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.NeonFunction>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Trigger>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.CustomDomain>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.AdvisorIssue>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.ApiKeysListResponseItem>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.OrgApiKeysListResponseItem>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.Snapshot>? ListType62 { get; set; }
    }
}