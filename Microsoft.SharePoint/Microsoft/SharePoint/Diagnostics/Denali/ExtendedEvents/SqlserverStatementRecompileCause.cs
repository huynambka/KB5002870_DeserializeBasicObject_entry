using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002802 RID: 10242
	internal enum SqlserverStatementRecompileCause
	{
		// Token: 0x0401011D RID: 65821
		SchemaChanged = 1,
		// Token: 0x0401011E RID: 65822
		StatisticsChanged,
		// Token: 0x0401011F RID: 65823
		DeferredCompile,
		// Token: 0x04010120 RID: 65824
		SetOptionChange,
		// Token: 0x04010121 RID: 65825
		TempTableChanged,
		// Token: 0x04010122 RID: 65826
		RemoteRowsetChanged,
		// Token: 0x04010123 RID: 65827
		ForBrowsePermissionsChanged,
		// Token: 0x04010124 RID: 65828
		QueryNotificationEnvironmentChanged,
		// Token: 0x04010125 RID: 65829
		PartitionViewChanged,
		// Token: 0x04010126 RID: 65830
		CursorOptionsChanged,
		// Token: 0x04010127 RID: 65831
		OptionRecompileRequested,
		// Token: 0x04010128 RID: 65832
		ParameterizedPlanFlushed,
		// Token: 0x04010129 RID: 65833
		TestPlanLinearization,
		// Token: 0x0401012A RID: 65834
		PlanAffectingDatabaseVersionChanged
	}
}
