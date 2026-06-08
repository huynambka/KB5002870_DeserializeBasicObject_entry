namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverStatementRecompileCause
{
	SchemaChanged = 1,
	StatisticsChanged,
	DeferredCompile,
	SetOptionChange,
	TempTableChanged,
	RemoteRowsetChanged,
	ForBrowsePermissionsChanged,
	QueryNotificationEnvironmentChanged,
	PartitionViewChanged,
	CursorOptionsChanged,
	OptionRecompileRequested,
	ParameterizedPlanFlushed,
	TestPlanLinearization,
	PlanAffectingDatabaseVersionChanged
}
