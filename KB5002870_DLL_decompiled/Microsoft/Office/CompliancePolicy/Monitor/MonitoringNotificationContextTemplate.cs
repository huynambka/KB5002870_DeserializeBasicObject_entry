namespace Microsoft.Office.CompliancePolicy.Monitor;

public static class MonitoringNotificationContextTemplate
{
	public const string FileSyncAuthEventError = "UnifiedPolicySync.FileSyncAuthError";

	public const string FileSyncOtherEventError = "UnifiedPolicySync.FileSyncOtherError";

	public const string PolicySyncAuthenticationEventError = "UnifiedPolicySync.PolicySyncAuthenticationError";

	public const string PolicySyncTimeExceededEventError = "UnifiedPolicySync.PolicySyncTimeExceededError";

	public const string PolicySyncPermanentError = "UnifiedPolicySync.PermanentError";

	public const string PolicySyncPermanentStatusPublishError = "UnifiedPolicySync.PermanentStatusPublishError";

	public const string PolicySyncSendNotificationError = "UnifiedPolicySync.SendNotificationError";

	public const string PolicyManagementUnexpectedError = "UnifiedPolicy.ManagementUnexpectedError";

	public const string PolicyManagementCorruptedData = "UnifiedPolicy.ManagementCorruptedData";

	public const string DlpGenericError = "UnifiedDlpPolicyApplication.DlpGenericError";

	public const string DlpPolicyLoadingError = "UnifiedDlpPolicyApplication.DlpPolicyLoadingError";

	public const string DlpPagedReaderQueryError = "UnifiedDlpPolicyApplication.DlpPagedReaderQueryError";

	public const string DlpItemProcessingError = "UnifiedDlpPolicyApplication.DlpItemProcessingError";

	public const string TaskGenerateError = "UnifiedPolicy.TaskGeneratorError";

	public const string UnifiedDlpToPnrTranslatorError = "UnifiedPolicy.DlpPnrTranslatorInvalidRule";

	internal const string FileSyncAuthEventErrorContext = "Timestamp={0};FileSyncResponse:{1};Http Response Message:{2}";

	internal const string FileSyncOtherEventErrorContext = "Timestamp={0};Message={1}";

	internal const string PermanentSyncFailure = "NotificationId={0}\r\nTimestamp={1}\r\n{2}";

	internal const string PermanentSyncStatusFailure = "Timestamp={0};Sync status notification Id={1}";

	internal const string ExpectedSyncTimeExceeded = "NotificationId={0};Timestamp={1}\r\nLatencies:\r\nTotalProcessTime={2},TryCount={3}\r\nCurrentCycle:NotifyPickUpDelay={4};Initialization={5};{6}";

	internal const string SyncAuthenticationFailure = "NotificationId={0}\r\nTimestamp={1}\r\n{2}";

	internal const string SendNotificationError = "Workload={0};Timestamp={1}";

	internal const string ManagementUnexpectedError = "Unified Policy Cmdlet failed to execute due to unexpected exception. Call Stack is: {0}";

	internal const string ManagementCorruptedData = "Id={0};Workload={1}";

	internal const string PolicyApplicationCommonContext = "GenericContext:Timestamp={0};TenantId={1};\r\nTaskType={2};TaskId={3};";

	internal const string DlpItemProcessingErrorContext = "GenericContext:\r\n{0}\r\n AlertSpecificContext:\r\nErrorRate={1};ErrorItems={2};ProcessedItems={3}";

	internal const string UnifiedDlpToPnrTranslatorErrorContext = "The Dlp Policy Rule does not represent a valid Policy Nudge Rule.\r\n Rule Name: {0}; Last Modified Date: {1}; Rule Enabled: {2}; Rule Mode: {3}";
}
