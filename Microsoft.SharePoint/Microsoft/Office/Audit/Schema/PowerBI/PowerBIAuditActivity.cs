using System;

namespace Microsoft.Office.Audit.Schema.PowerBI
{
	// Token: 0x02000366 RID: 870
	public enum PowerBIAuditActivity
	{
		// Token: 0x04001E64 RID: 7780
		ViewDashboard,
		// Token: 0x04001E65 RID: 7781
		CreateDashboard,
		// Token: 0x04001E66 RID: 7782
		EditDashboard,
		// Token: 0x04001E67 RID: 7783
		DeleteDashboard,
		// Token: 0x04001E68 RID: 7784
		ShareDashboard,
		// Token: 0x04001E69 RID: 7785
		PrintDashboard,
		// Token: 0x04001E6A RID: 7786
		ViewTile,
		// Token: 0x04001E6B RID: 7787
		EditTile,
		// Token: 0x04001E6C RID: 7788
		EditWidgetTile,
		// Token: 0x04001E6D RID: 7789
		ExportTile,
		// Token: 0x04001E6E RID: 7790
		PinTile,
		// Token: 0x04001E6F RID: 7791
		PinWidgetTile,
		// Token: 0x04001E70 RID: 7792
		ViewReport,
		// Token: 0x04001E71 RID: 7793
		CreateReport,
		// Token: 0x04001E72 RID: 7794
		EditReport,
		// Token: 0x04001E73 RID: 7795
		DeleteReport,
		// Token: 0x04001E74 RID: 7796
		PrintReport,
		// Token: 0x04001E75 RID: 7797
		PublishToWebReport,
		// Token: 0x04001E76 RID: 7798
		ExportReport,
		// Token: 0x04001E77 RID: 7799
		AnalyzeInExcelReport,
		// Token: 0x04001E78 RID: 7800
		CreateDataset,
		// Token: 0x04001E79 RID: 7801
		ExploreDataset,
		// Token: 0x04001E7A RID: 7802
		DeleteDataset,
		// Token: 0x04001E7B RID: 7803
		AnalyzeInExcelDataset,
		// Token: 0x04001E7C RID: 7804
		CreateGroup,
		// Token: 0x04001E7D RID: 7805
		AddGroupMembers,
		// Token: 0x04001E7E RID: 7806
		DeleteGroupMembers,
		// Token: 0x04001E7F RID: 7807
		CreateOrgApp,
		// Token: 0x04001E80 RID: 7808
		InstantiateApp,
		// Token: 0x04001E81 RID: 7809
		UpdatedAdminFeatureSwitch,
		// Token: 0x04001E82 RID: 7810
		ViewUsageMetrics,
		// Token: 0x04001E83 RID: 7811
		DownloadReport,
		// Token: 0x04001E84 RID: 7812
		OptInForProTrial,
		// Token: 0x04001E85 RID: 7813
		AnalyzedByExternalApplication,
		// Token: 0x04001E86 RID: 7814
		CreateApp,
		// Token: 0x04001E87 RID: 7815
		UpdateApp,
		// Token: 0x04001E88 RID: 7816
		InstallApp,
		// Token: 0x04001E89 RID: 7817
		CreateWorkspace,
		// Token: 0x04001E8A RID: 7818
		ModifyWorkspaceCapacity,
		// Token: 0x04001E8B RID: 7819
		DeleteGroupWorkspace,
		// Token: 0x04001E8C RID: 7820
		UpdateCapacityUsersAssignment,
		// Token: 0x04001E8D RID: 7821
		UpdateCapacityDisplayName,
		// Token: 0x04001E8E RID: 7822
		ChangeCapacityState,
		// Token: 0x04001E8F RID: 7823
		MigrateWorkspaceIntoCapacity,
		// Token: 0x04001E90 RID: 7824
		RemoveWorkspacesFromCapacity,
		// Token: 0x04001E91 RID: 7825
		OptInForExtendedProTrial,
		// Token: 0x04001E92 RID: 7826
		CreateGateway,
		// Token: 0x04001E93 RID: 7827
		DeleteGateway,
		// Token: 0x04001E94 RID: 7828
		AddDatasourceToGateway,
		// Token: 0x04001E95 RID: 7829
		RemoveDatasourceFromGateway,
		// Token: 0x04001E96 RID: 7830
		ChangeGatewayAdministrators,
		// Token: 0x04001E97 RID: 7831
		ChangeGatewayDatasourceUsers,
		// Token: 0x04001E98 RID: 7832
		SetScheduledRefresh,
		// Token: 0x04001E99 RID: 7833
		UnpublishApp,
		// Token: 0x04001E9A RID: 7834
		DeleteOrgApp,
		// Token: 0x04001E9B RID: 7835
		EditDataset,
		// Token: 0x04001E9C RID: 7836
		UpdateCapacityAdmins,
		// Token: 0x04001E9D RID: 7837
		RenameDashboard,
		// Token: 0x04001E9E RID: 7838
		ShareReport,
		// Token: 0x04001E9F RID: 7839
		GenerateEmbedToken,
		// Token: 0x04001EA0 RID: 7840
		GetDatasources,
		// Token: 0x04001EA1 RID: 7841
		UpdateDatasources,
		// Token: 0x04001EA2 RID: 7842
		RefreshDataset,
		// Token: 0x04001EA3 RID: 7843
		BindToGateway,
		// Token: 0x04001EA4 RID: 7844
		SetAllConnections,
		// Token: 0x04001EA5 RID: 7845
		TakeOverDataset,
		// Token: 0x04001EA6 RID: 7846
		UpdateDatasourceCredentials,
		// Token: 0x04001EA7 RID: 7847
		Import,
		// Token: 0x04001EA8 RID: 7848
		UpdateDatasetParameters,
		// Token: 0x04001EA9 RID: 7849
		GenerateCdsaAccessToken,
		// Token: 0x04001EAA RID: 7850
		CreateCdsaModel,
		// Token: 0x04001EAB RID: 7851
		UpdateCdsaModel,
		// Token: 0x04001EAC RID: 7852
		DeleteCdsaModel,
		// Token: 0x04001EAD RID: 7853
		ViewCdsaModel,
		// Token: 0x04001EAE RID: 7854
		ExportCdsaModel,
		// Token: 0x04001EAF RID: 7855
		SetScheduledRefreshOnCdsaModel,
		// Token: 0x04001EB0 RID: 7856
		RefreshNowCdsaModel
	}
}
