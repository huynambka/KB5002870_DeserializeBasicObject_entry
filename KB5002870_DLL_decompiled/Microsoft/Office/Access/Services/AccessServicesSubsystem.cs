namespace Microsoft.Office.Access.Services;

public enum AccessServicesSubsystem
{
	Unknown = -1,
	WFE,
	WFEProxy,
	ADS,
	SQLCallFromADS,
	DatabaseStorage,
	BlobStorage,
	DisasterRecovery,
	SecureStore,
	DatabaseServer,
	CustomerAction,
	DataPipeline,
	ActionEvents,
	Database,
	TenantMove,
	DatabaseRecovery,
	ExportToSharePointList,
	PackageApp
}
