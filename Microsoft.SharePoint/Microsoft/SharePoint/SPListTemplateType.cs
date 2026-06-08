using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014D9 RID: 5337
	[SubsetCallableType]
	[ClientCallableType(Name = "ListTemplateType")]
	public enum SPListTemplateType
	{
		// Token: 0x04008873 RID: 34931
		InvalidType = -1,
		// Token: 0x04008874 RID: 34932
		NoListTemplate,
		// Token: 0x04008875 RID: 34933
		GenericList = 100,
		// Token: 0x04008876 RID: 34934
		DocumentLibrary,
		// Token: 0x04008877 RID: 34935
		Survey,
		// Token: 0x04008878 RID: 34936
		Links,
		// Token: 0x04008879 RID: 34937
		Announcements,
		// Token: 0x0400887A RID: 34938
		Contacts,
		// Token: 0x0400887B RID: 34939
		Events,
		// Token: 0x0400887C RID: 34940
		Tasks,
		// Token: 0x0400887D RID: 34941
		DiscussionBoard,
		// Token: 0x0400887E RID: 34942
		PictureLibrary,
		// Token: 0x0400887F RID: 34943
		DataSources,
		// Token: 0x04008880 RID: 34944
		WebTemplateCatalog,
		// Token: 0x04008881 RID: 34945
		UserInformation,
		// Token: 0x04008882 RID: 34946
		WebPartCatalog,
		// Token: 0x04008883 RID: 34947
		ListTemplateCatalog,
		// Token: 0x04008884 RID: 34948
		XMLForm,
		// Token: 0x04008885 RID: 34949
		MasterPageCatalog,
		// Token: 0x04008886 RID: 34950
		NoCodeWorkflows,
		// Token: 0x04008887 RID: 34951
		WorkflowProcess,
		// Token: 0x04008888 RID: 34952
		WebPageLibrary,
		// Token: 0x04008889 RID: 34953
		CustomGrid,
		// Token: 0x0400888A RID: 34954
		SolutionCatalog,
		// Token: 0x0400888B RID: 34955
		NoCodePublic,
		// Token: 0x0400888C RID: 34956
		ThemeCatalog,
		// Token: 0x0400888D RID: 34957
		DesignCatalog,
		// Token: 0x0400888E RID: 34958
		AppDataCatalog,
		// Token: 0x0400888F RID: 34959
		AppFilesCatalog,
		// Token: 0x04008890 RID: 34960
		DataConnectionLibrary = 130,
		// Token: 0x04008891 RID: 34961
		WorkflowHistory = 140,
		// Token: 0x04008892 RID: 34962
		GanttTasks = 150,
		// Token: 0x04008893 RID: 34963
		HelpLibrary,
		// Token: 0x04008894 RID: 34964
		AccessRequest = 160,
		// Token: 0x04008895 RID: 34965
		PromotedLinks = 170,
		// Token: 0x04008896 RID: 34966
		TasksWithTimelineAndHierarchy,
		// Token: 0x04008897 RID: 34967
		MaintenanceLogs = 175,
		// Token: 0x04008898 RID: 34968
		Meetings = 200,
		// Token: 0x04008899 RID: 34969
		Agenda,
		// Token: 0x0400889A RID: 34970
		MeetingUser,
		// Token: 0x0400889B RID: 34971
		Decision = 204,
		// Token: 0x0400889C RID: 34972
		MeetingObjective = 207,
		// Token: 0x0400889D RID: 34973
		TextBox = 210,
		// Token: 0x0400889E RID: 34974
		ThingsToBring,
		// Token: 0x0400889F RID: 34975
		HomePageLibrary,
		// Token: 0x040088A0 RID: 34976
		Posts = 301,
		// Token: 0x040088A1 RID: 34977
		Comments,
		// Token: 0x040088A2 RID: 34978
		Categories,
		// Token: 0x040088A3 RID: 34979
		Facility = 402,
		// Token: 0x040088A4 RID: 34980
		Whereabouts,
		// Token: 0x040088A5 RID: 34981
		CallTrack,
		// Token: 0x040088A6 RID: 34982
		Circulation,
		// Token: 0x040088A7 RID: 34983
		Timecard = 420,
		// Token: 0x040088A8 RID: 34984
		Holidays,
		// Token: 0x040088A9 RID: 34985
		IMEDic = 499,
		// Token: 0x040088AA RID: 34986
		ExternalList = 600,
		// Token: 0x040088AB RID: 34987
		MySiteDocumentLibrary = 700,
		// Token: 0x040088AC RID: 34988
		IssueTracking = 1100,
		// Token: 0x040088AD RID: 34989
		AdminTasks = 1200,
		// Token: 0x040088AE RID: 34990
		HealthRules = 1220,
		// Token: 0x040088AF RID: 34991
		HealthReports,
		// Token: 0x040088B0 RID: 34992
		DeveloperSiteDraftApps = 1230,
		// Token: 0x040088B1 RID: 34993
		AccessApp = 3100,
		// Token: 0x040088B2 RID: 34994
		AlchemyMobileForm,
		// Token: 0x040088B3 RID: 34995
		AlchemyApprovalWorkflow,
		// Token: 0x040088B4 RID: 34996
		SharingLinks = 3300,
		// Token: 0x040088B5 RID: 34997
		HashtagStore = 3400,
		// Token: 0x040088B6 RID: 34998
		RecipesTable = 3410,
		// Token: 0x040088B7 RID: 34999
		FormulasTable,
		// Token: 0x040088B8 RID: 35000
		WebTemplateExtensionsList = 3415,
		// Token: 0x040088B9 RID: 35001
		ItemReferenceCollection = 3500,
		// Token: 0x040088BA RID: 35002
		ItemReferenceReference,
		// Token: 0x040088BB RID: 35003
		ItemReferenceReferenceCollection
	}
}
