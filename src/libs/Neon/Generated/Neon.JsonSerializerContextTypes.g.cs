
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
        public global::Neon.RoleUpdateRequest? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RoleUpdateRequestRole? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RoleUpdateRequestRoleType? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RoleResponse? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.JWKSResponse? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RolesResponse? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Role>? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RolePasswordResponse? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PaymentSourceBankCard? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PaymentSourceBankCardBrand? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PaymentSource? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BillingAccount? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BillingAccountState? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BillingSubscriptionType? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BillingPaymentMethod? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SpendingLimitUpdateRequest? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SpendingLimitStatus? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SpendingLimitEnforcementStatus? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SpendingLimitResponse? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Database? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseCreateRequest? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseCreateRequestDatabase? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseUpdateRequest? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseUpdateRequestDatabase? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseResponse? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabasesResponse? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Database>? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Invitation? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.MemberRole? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Member? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.MemberUserInfo? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.MemberWithUser? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Organization? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationsResponse? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Organization>? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationInvitationsResponse? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Invitation>? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationInviteCreateRequest? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationInvitesCreateRequest? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.OrganizationInviteCreateRequest>? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationMemberUpdateRequest? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.OrganizationMembersResponse? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.MemberWithUser>? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RegionVPCEndpointServicesResponse? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ActiveRegionsResponse? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.RegionResponse>? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RegionResponse? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CurrentUserAuthAccount? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.IdentityProviderId? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CurrentUserInfoResponse? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.CurrentUserAuthAccount>? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AuthDetailsResponse? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AuthDetailsResponseAuthMethod? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TransferProjectsToOrganizationRequest? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.LimitsUnsatisfiedResponse? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.LimitsUnsatisfiedResponseLimit>? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.LimitsUnsatisfiedResponseLimit? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectsWithIntegrationResponse? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ProjectsWithIntegrationResponseProject>? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectsWithIntegrationResponseProject? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPISettings? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPICreateRequest? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPICreateRequestAuthProvider? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPICreateResponse? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPIReponse? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPIReponseAuthProvider? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DataAPIUpdateRequest? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthSupportedAuthProvider? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthProviderProjectOwnedBy? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthProviderProjectTransferStatus? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthRedirectURIWhitelistDomain? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthRedirectURIWhitelistResponse? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthRedirectURIWhitelistDomain>? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthAddDomainToRedirectURIWhitelistRequest? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthDeleteDomainFromRedirectURIWhitelistRequest? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthDeleteDomainFromRedirectURIWhitelistItem>? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthDeleteDomainFromRedirectURIWhitelistItem? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthCreateIntegrationRequest? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EnableNeonAuthIntegrationRequest? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthCreateIntegrationResponse? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthCreateAuthProviderSDKKeysRequest? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthCreateNewUserRequest? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateBranchNeonAuthNewUserRequest? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthCreateNewUserResponse? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.UpdateNeonAuthUserRoleRequest? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.UpdateNeonAuthUserRoleResponse? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthLogsExportConfig? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthAllowLocalhostResponse? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.UpdateNeonAuthAllowLocalhostRequest? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOrganizationConfig? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOrganizationConfigCreatorRole? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOrganizationConfigUpdate? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOrganizationConfigUpdateCreatorRole? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthMagicLinkConfig? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthMagicLinkConfigUpdate? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthPhoneNumberConfig? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthPhoneNumberConfigUpdate? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthProviderResource? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthProviderMcp? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthProviderMcpUpdate? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthProviderConfig? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthOAuthProviderResource>? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthProviderConfigUpdate? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientType? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClient? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientCreated? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientCreatedVariant2? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListNeonAuthOAuthClientsResponse? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthOAuthClient>? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientCreateRequest? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientUpdateRequest? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOAuthClientSecret? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthTransferAuthProviderProjectRequest? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthTransferAuthProviderProjectResponse? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListNeonAuthIntegrationsResponse? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthIntegration>? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthIntegration? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListNeonAuthOauthProvidersResponse? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthOauthProvider>? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOauthProvider? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthPluginConfigs? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfigResponse? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailAndPasswordConfig? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthWebhookConfig? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthWebhookConfigEnabledEvent>? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthWebhookConfigEnabledEvent? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOauthProviderId? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthOauthProviderType? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthAddOAuthProviderRequest? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthUpdateOAuthProviderRequest? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SharedEmailServer? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StandardEmailServer? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StandardEmailServerResponse? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfig? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfigDiscriminator? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfigDiscriminatorType? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfigResponseDiscriminator? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailServerConfigResponseDiscriminatorType? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SendNeonAuthTestEmailRequest? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SendNeonAuthEmailProviderTestRequest? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SendNeonAuthTestEmailResponse? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailVerificationMethod? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthEmailAndPasswordConfigUpdate? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthConfigUpdate? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonAuthConfigResponse? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GeneralError? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchOperations? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchRecoverResponse? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.EndpointOperations? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DatabaseOperations? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RoleOperations? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.JWKSCreationOperation? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnnotationData? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnnotationObjectData? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnnotationResponse? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AnnotationsMapResponse? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Neon.AnnotationData>? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ApplicationType? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectsApplicationsMapResponse? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::Neon.ApplicationType>>? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ApplicationType>? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectsIntegrationsMapResponse? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CursorPaginationResponse? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Snapshot? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SnapshotUpdateRequest? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.SnapshotUpdateRequestSnapshot? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BackupScheduleItem? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BackupSchedule? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BackupScheduleItem>? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BranchSchemaJSONTable>? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaJSONTable? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BranchSchemaJSONTableColumn>? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaJSONTableColumn? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BranchSchemaJSONTableConstraint>? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaJSONTableConstraint? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchSchemaJSONTableConstraintReferencedTable? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketAccessLevel? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Bucket? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketCreateRequest? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketCreateRequestAccessLevel? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketResponse? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketsListResponse? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Bucket>? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchStorage? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchStorageNotEnabled? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchStorageNotEnabledReason? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogSource? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogSeverity? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsNotAvailable? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsNotAvailableReason? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsInvalidQuery? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsInvalidQueryReason? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsQueryRequest? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsQueryRequestSortOrder? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogRecord? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogsQueryResponse? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ProjectBranchLogRecord>? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogFieldsResponse? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ProjectBranchLogFieldValuesResponse? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchAiGateway? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchAiGatewayNotEnabled? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BranchAiGatewayNotEnabledReason? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketObject? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketObjectsListResponse? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.BucketObject>? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.BucketObjectsDeletePrefixResponse? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PresignRequest? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PresignRequestOperation? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.PresignResponse? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CredentialScope? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GrantedCredentialScope? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateCredentialRequest? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.CredentialScope>? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateCredentialRequestPrincipalType? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateCredentialResponse? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.GrantedCredentialScope>? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CredentialSecret? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RotateCredentialResponse? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RotateCredentialResponsePrincipalType? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CredentialMeta? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListCredentialsResponse? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.CredentialMeta>? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunction? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionDeployment? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionDeploymentStatus? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionResponse? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionsListResponse? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.NeonFunction>? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.FunctionTriggerSchedule? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.FunctionTriggerStorageObjectCreated? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerCreateRequest? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTriggerCreateRequest? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTriggerCreateRequest? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerCreateRequestDiscriminator? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerCreateRequestDiscriminatorType? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTriggerCreateRequestType? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTriggerCreateRequestType? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerUpdateRequest? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTriggerUpdateRequest? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTriggerUpdateRequest? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerUpdateRequestDiscriminator? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerUpdateRequestDiscriminatorType? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTriggerUpdateRequestType? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTriggerUpdateRequestType? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.Trigger? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTrigger? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTrigger? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerDiscriminator? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerDiscriminatorType? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ScheduleTriggerType? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.StorageObjectCreatedTriggerType? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggerResponse? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.TriggersListResponse? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Trigger>? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CustomDomain? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CustomDomainRegisterRequest? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CustomDomainsListResponse? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.CustomDomain>? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionUpdateRequest? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.NeonFunctionDeploymentResponse? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.FunctionDeployRequest? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.FunctionDeployRequestRuntime? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateProjectTransferRequestRequest? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AcceptProjectTransferRequestRequest? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DisableNeonAuthRequest? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.DeleteNeonAuthIntegrationRequest? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.BranchCreateRequest, global::Neon.AnnotationCreateValueRequest>? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.FinalizeRestoreBranchRequest? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.RestoreSnapshotRequest? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GetProjectAdvisorSecurityIssuesMinSeverity? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListProjectBranchesSortBy? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListProjectBranchesSortOrder? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GetOrganizationMembersSortBy? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GetOrganizationMembersSortOrder? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.GetProjectAdvisorSecurityIssuesResponse? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.AdvisorIssue>? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.ApiKeysListResponseItem>? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ProjectsResponse, global::Neon.PaginationResponse, global::Neon.ProjectsApplicationsMapResponse, global::Neon.ProjectsIntegrationsMapResponse>? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ProjectsResponse, global::Neon.PaginationResponse>? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ProjectResponse, global::Neon.OperationsResponse, global::Neon.UpdateProjectResponse2>? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.UpdateProjectResponse2? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.OperationsResponse, global::Neon.PaginationResponse>? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.BranchesResponse, global::Neon.AnnotationsMapResponse, global::Neon.CursorPaginationResponse>? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.BranchResponse, global::Neon.AnnotationResponse>? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ConsumptionHistoryPerProjectResponse, global::Neon.PaginationResponse>? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ConsumptionHistoryPerProjectV2Response, global::Neon.PaginationResponse>? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.ConsumptionHistoryPerBranchV2Response, global::Neon.PaginationResponse>? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.OrgApiKeysListResponseItem>? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.OrganizationMembersResponse, global::Neon.CursorPaginationResponse>? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.CreateSnapshotResponse? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.ListSnapshotsResponse? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Neon.Snapshot>? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.UpdateSnapshotResponse? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.BranchResponse, global::Neon.EndpointsOptionalResponse, global::Neon.OperationsResponse>? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.NeonFunctionsListResponse, global::Neon.CursorPaginationResponse>? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Neon.AllOf<global::Neon.CustomDomainsListResponse, global::Neon.CursorPaginationResponse>? Type467 { get; set; }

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