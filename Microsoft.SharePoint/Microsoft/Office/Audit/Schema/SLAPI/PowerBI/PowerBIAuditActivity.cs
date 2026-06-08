using System;

namespace Microsoft.Office.Audit.Schema.SLAPI.PowerBI
{
	// Token: 0x02000367 RID: 871
	public enum PowerBIAuditActivity
	{
		// Token: 0x04001EB2 RID: 7858
		ViewDashboard,
		// Token: 0x04001EB3 RID: 7859
		CreateDashboard,
		// Token: 0x04001EB4 RID: 7860
		EditDashboard,
		// Token: 0x04001EB5 RID: 7861
		DeleteDashboard,
		// Token: 0x04001EB6 RID: 7862
		ShareDashboard,
		// Token: 0x04001EB7 RID: 7863
		PrintDashboard,
		// Token: 0x04001EB8 RID: 7864
		ViewTile,
		// Token: 0x04001EB9 RID: 7865
		EditTile,
		// Token: 0x04001EBA RID: 7866
		EditWidgetTile,
		// Token: 0x04001EBB RID: 7867
		ExportTile,
		// Token: 0x04001EBC RID: 7868
		PinTile,
		// Token: 0x04001EBD RID: 7869
		PinWidgetTile,
		// Token: 0x04001EBE RID: 7870
		ViewReport,
		// Token: 0x04001EBF RID: 7871
		CreateReport,
		// Token: 0x04001EC0 RID: 7872
		EditReport,
		// Token: 0x04001EC1 RID: 7873
		DeleteReport,
		// Token: 0x04001EC2 RID: 7874
		PrintReport,
		// Token: 0x04001EC3 RID: 7875
		PublishToWebReport,
		// Token: 0x04001EC4 RID: 7876
		ExportReport,
		// Token: 0x04001EC5 RID: 7877
		AnalyzeInExcelReport,
		// Token: 0x04001EC6 RID: 7878
		CreateDataset,
		// Token: 0x04001EC7 RID: 7879
		ExploreDataset,
		// Token: 0x04001EC8 RID: 7880
		DeleteDataset,
		// Token: 0x04001EC9 RID: 7881
		AnalyzeInExcelDataset,
		// Token: 0x04001ECA RID: 7882
		CreateGroup,
		// Token: 0x04001ECB RID: 7883
		AddGroupMembers,
		// Token: 0x04001ECC RID: 7884
		DeleteGroupMembers,
		// Token: 0x04001ECD RID: 7885
		CreateOrgApp,
		// Token: 0x04001ECE RID: 7886
		InstantiateApp,
		// Token: 0x04001ECF RID: 7887
		UpdatedAdminFeatureSwitch,
		// Token: 0x04001ED0 RID: 7888
		ViewUsageMetrics,
		// Token: 0x04001ED1 RID: 7889
		DownloadReport,
		// Token: 0x04001ED2 RID: 7890
		OptInForProTrial,
		// Token: 0x04001ED3 RID: 7891
		AnalyzedByExternalApplication,
		// Token: 0x04001ED4 RID: 7892
		CreateApp,
		// Token: 0x04001ED5 RID: 7893
		UpdateApp,
		// Token: 0x04001ED6 RID: 7894
		InstallApp,
		// Token: 0x04001ED7 RID: 7895
		CreateWorkspace,
		// Token: 0x04001ED8 RID: 7896
		ModifyWorkspaceCapacity,
		// Token: 0x04001ED9 RID: 7897
		DeleteGroupWorkspace,
		// Token: 0x04001EDA RID: 7898
		UpdateCapacityUsersAssignment,
		// Token: 0x04001EDB RID: 7899
		UpdateCapacityDisplayName,
		// Token: 0x04001EDC RID: 7900
		ChangeCapacityState,
		// Token: 0x04001EDD RID: 7901
		MigrateWorkspaceIntoCapacity,
		// Token: 0x04001EDE RID: 7902
		RemoveWorkspacesFromCapacity,
		// Token: 0x04001EDF RID: 7903
		OptInForExtendedProTrial,
		// Token: 0x04001EE0 RID: 7904
		CreateGateway,
		// Token: 0x04001EE1 RID: 7905
		DeleteGateway,
		// Token: 0x04001EE2 RID: 7906
		AddDatasourceToGateway,
		// Token: 0x04001EE3 RID: 7907
		RemoveDatasourceFromGateway,
		// Token: 0x04001EE4 RID: 7908
		ChangeGatewayAdministrators,
		// Token: 0x04001EE5 RID: 7909
		ChangeGatewayDatasourceUsers,
		// Token: 0x04001EE6 RID: 7910
		SetScheduledRefresh,
		// Token: 0x04001EE7 RID: 7911
		UnpublishApp,
		// Token: 0x04001EE8 RID: 7912
		DeleteOrgApp,
		// Token: 0x04001EE9 RID: 7913
		EditDataset,
		// Token: 0x04001EEA RID: 7914
		UpdateCapacityAdmins,
		// Token: 0x04001EEB RID: 7915
		RenameDashboard,
		// Token: 0x04001EEC RID: 7916
		ShareReport,
		// Token: 0x04001EED RID: 7917
		GenerateEmbedToken,
		// Token: 0x04001EEE RID: 7918
		GetDatasources,
		// Token: 0x04001EEF RID: 7919
		UpdateDatasources,
		// Token: 0x04001EF0 RID: 7920
		RefreshDataset,
		// Token: 0x04001EF1 RID: 7921
		BindToGateway,
		// Token: 0x04001EF2 RID: 7922
		SetAllConnections,
		// Token: 0x04001EF3 RID: 7923
		TakeOverDataset,
		// Token: 0x04001EF4 RID: 7924
		UpdateDatasourceCredentials,
		// Token: 0x04001EF5 RID: 7925
		Import,
		// Token: 0x04001EF6 RID: 7926
		UpdateDatasetParameters,
		// Token: 0x04001EF7 RID: 7927
		GenerateCdsaAccessToken,
		// Token: 0x04001EF8 RID: 7928
		CreateCdsaModel,
		// Token: 0x04001EF9 RID: 7929
		UpdateCdsaModel,
		// Token: 0x04001EFA RID: 7930
		DeleteCdsaModel,
		// Token: 0x04001EFB RID: 7931
		ViewCdsaModel,
		// Token: 0x04001EFC RID: 7932
		ExportCdsaModel,
		// Token: 0x04001EFD RID: 7933
		SetScheduledRefreshOnCdsaModel,
		// Token: 0x04001EFE RID: 7934
		RefreshNowCdsaModel
	}
}
