namespace Microsoft.Office.CompliancePolicy.SharePoint;

public static class SPPolicyConstants
{
	internal const string WorkloadProperty_PolicyCenterSiteUrl = "PolicyCenterSiteUrl";

	public const string IPUnifiedPolicySync_FeatureDisabled = "IPUnifiedPolicySync flight is not enabled";

	public const string IPUnifiedPolicySync_UnifiedPolicySyncTimerJobNotProvisioned = "Unified Policy Sync Timer Job is not provisioned";

	public const string IPUnifiedPolicySync_UnifiedPolicySyncStatusUpdateTimerJobNotProvisioned = "Unified Policy Sync Status Update Timer Job is not provisioned";

	public const string IPUnifiedPolicySync_ValidateCaller_AppContextNull = "The app context is null. This API can only be called from apps.";

	public const string IPUnifiedPolicySync_ValidateCaller_NoFullControl = "This API can only be called from apps having full control permission.";

	public const string IPUnifiedPolicySync_ValidateCaller_NullPrincipal = "Null principal in app context.";

	public const string IPUnifiedPolicySync_ValidateCaller_InsufficientPermissions = "The app does not have permissions to call this API.";
}
