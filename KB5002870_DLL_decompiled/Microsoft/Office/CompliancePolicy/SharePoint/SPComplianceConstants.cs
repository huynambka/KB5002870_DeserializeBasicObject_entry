using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public static class SPComplianceConstants
{
	public const string OfficeClientHttpHeaderApplication = "X-Office-Application";

	public const string OfficeClientHttpHeaderVersion = "X-Office-Version";

	public const string SearchBoolValueTrue = "true";

	public const string SearchBoolValueFalse = "false";

	public const char MultiValueSearchValueDelimiter = ';';

	public const string PolicyTagsPropertyName = "PolicyTags";

	public const int SearchPageSize = 200;

	public const string SPWorkloadIdentifier = "SharePoint";

	public const int BulkOperationBatchSize = 100;

	public const int ScopeCleanUpInterval = 30;

	public const int TimeUsageWeight = 3;

	public const int RunningTaskUsageWeight = 2;

	public const int PolicyCenterSiteWebTemplateId = 3500;

	public const int ReviewCenterSiteWebTemplateId = 6000;

	public const int MaxNumOfDatabaseERTimes = 5;

	public const int DlpApplicationIntervalInMinutes = 15;

	public const string ListPolicyDefinitionIdProperty = "ip_listPolicyDefinitionId";

	public const string ListPolicyRuleIdProperty = "ip_listRetentionRuleId";

	public const string SiteLastScopeCleanUpProperty = "ip_LastScopeScleanUp";

	public const string ListHasCompliancePolicyFields = "ip_listHasCompliancePolicyFields";

	public const string PolicySyncTenantInfo = "UnifiedPolicySyncTenantInfo";

	public const string PolicySyncTenantInfoOfOD4B = "UnifiedPolicySyncTenantInfoOfOD4B";

	public const string PolicySyncTenantInfoOfGroups = "UnifiedPolicySyncTenantInfoOfGroups";

	public const string PolicyFileSyncTenantInfo = "UnifiedPolicyFileSyncTenantInfo";

	public const string EOPAppPrincipalId = "00000007-0000-0ff1-ce00-000000000000";

	public const string ContentAppPermissionProviderTypeId = "f81d8446-53a4-4752-a2d4-834f87a2e267";

	public const string SubstrateAzureConnectionScopes = "IPSubstrate.AzureConnection.Read";

	public const string ClientRequestIdHeaderName = "client-request-id";

	public const string AzureWsEndpoint = "https://substrate.office.com/IPSubstrate/v1/AzureStorageConnections";

	public const int SiteCollectionBindingDepth = 2147483644;

	public const int SiteCollectionTemplateBindingDepth = 2147483645;

	public const int RetentionExpirationPeriod = 5;

	public const int MaxBulkOperationBatchSize = 200;

	public const int PolicyEventExpirationPeriod = 1;

	public const int NumberOfEventTagRetries = 3;

	public const string AzureConnectionProperty = "IPAzureConnection";

	public const string AppName = "OneDriveForBusiness";

	public const string RetentionActionPropertyName = "RetentionAction";

	public const string RetentionTypePropertyName = "RetentionType";

	public const string IsRecordLablePropertyName = "IsRecordLabel";

	public const string AssetIdPropertyName = "ComplianceAssetId";

	public const string LabelActionDisabled = "disabled";

	public const string LabelActionEnabled = "enabled";

	public const string LabelActionProtectionByTemplate = "Template";

	public static readonly Guid DarTaskInfoWorkItemType = new Guid("29A8C505-1DAA-44E9-8974-B7BA3996794B");

	public static readonly string CompliancePolicyCenterTemplate = "POLICYCTR#0";

	public static readonly string MySiteTemplate = "SPSPERS";

	public static readonly string GroupSiteTemplate = "GROUP";

	public static readonly string LastPolicyProcessTimeTag = "ip_lastCompliancePolicyProcessTime";

	public static readonly string TenantPolicyConfigProperty = "ip_tenantPolicyConfig";

	public static readonly string TenantHoldErStampInfo = "ip_tenantHoldErStampInfo";

	public static readonly string LastPolicyProcessTimeTagForSite = "ip_lastCompliancePolicyProcessTimeForSite";

	public static readonly string LastTenantPolicyProcessedSiteAndDb = "ip_LastTenantPolicyProcessedSiteAndDb";

	public static readonly string RetentionServiceMaxRunningTimeInMinutes = "ip_retentionmaxruntimeinminutes";

	public static readonly string PolicyAssemblyFullName = "Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public static readonly string TenantRetentionServiceRunningInfo = "ip_tenantRetentionServiceInfo";

	public static readonly string TenantGracePeriodInDays = "ip_tenantGracePeriodInDays";

	public static readonly string TenantEnableReviewBasedTag = "ip_tenanttagrevieweenabled";

	public static readonly string ReviewCenterSite = "ReviewCenterForRetention";

	public static readonly string TenantPolicyBindingScopeNameFixed = "ip_FixedPolicyBindingScopeName";

	public static readonly string TenantPolicyAssociationWorkloadFixed = "ip_FixedPolicyAssociationWorkload";

	public static readonly string TenantPolicyBindingWorkloadFixed = "ip_FixedPolicyBindingWorkload";

	public static readonly string TagEventDateProperty = "TagEventDate";

	public static readonly Guid TagEventDateFieldGuid = new Guid("F4EBD738-21DB-4797-9229-2E817DD2367D");

	public static readonly Guid LocalSharePointSourceGuid = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");

	internal static readonly IEnumerable<int> ChangeCheckExcludeRootWebTemplateIds = new int[4] { 3, 16, 3500, 10043 };

	internal static readonly List<string> ExcludedSiteTemplates = new List<string> { "POLICYCTR", "EDISC", "TBH", "TENANTADMIN", "OFFILE", "FUNSITE", "CENTRALADMIN", "MYSITE", "SPSMSITEHOST", "REVIEWCTR" };

	internal static readonly List<int> ExcludedSiteTemplateIds = new List<int> { 3500, 3300, 3400, 16, 14483, 10043, 3, 22, 6000 };
}
