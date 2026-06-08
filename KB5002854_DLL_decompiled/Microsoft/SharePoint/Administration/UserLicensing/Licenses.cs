using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.UserLicensing;

internal static class Licenses
{
	internal const string ProductName = "SharePoint";

	internal const string Foundation = "Foundation";

	internal const string Unlicensed = "Unlicensed";

	internal const string Enterprise = "Enterprise";

	internal const string Standard = "Standard";

	internal const string Project = "Project";

	internal const string WacEdit = "OfficeWebAppsEdit";

	internal const string SpoProfessional = "Tenant_Users";

	internal const string SpoStandard = "SPO_SYS_StandardUsers";

	internal const string SpoEnterprise = "SPO_SYS_EnterpriseUsers";

	internal const string SpoMidsize = "SPO_SYS_MidsizeUsers";

	internal const string SpoWAC = "SPO_SYS_WACEditUsers";

	internal const string SpoProject = "SPO_SYS_ProjectUsers";

	internal const string SpoProjectTeam = "SPO_SYS_ProjectTeamUsers";

	internal const string SpoDuet = "SPO_SYS_DuetUsers";

	internal const string SpoDeskless = "SPO_SYS_DesklessUsers";

	internal const string SpoExtranetEnterprise = "SPO_SYS_EnterpriseExtranetUsers";

	internal const string SpoExtranetProfessional = "SPO_SYS_ProfessionalExtranetUsers";

	internal const string SpoCloudBIUsers = "SPO_SYS_CloudBIUsers";

	internal const string SpoOneDrive = "SPO_SYS_OneDriveUsers";

	internal const string SpoOneDriveEnterprise = "SPO_SYS_OneDriveEnterpriseUsers";

	internal const string SpoOneDriveViral = "SPO_SYS_OneDriveViralUsers";

	internal const string SpoOneDriveLite = "SPO_SYS_OneDriveLiteUsers";

	internal const string SpoVisioOnline = "SPO_SYS_VisioOnlineEditUsers";

	internal const string SpoOneDriveBasic = "SPO_SYS_OneDriveBasicUsers";

	internal static Guid FoundationId = new Guid(829352611u, 36493, 17624, 171, 59, 116, 187, 23, 182, 92, 229);

	internal static Guid UnlicensedId = new Guid(3184062296u, 47719, 18856, 169, 67, 84, 173, 107, 113, 16, 83);

	internal static Guid EnterpriseId = new Guid(321295362u, 45326, 20286, 157, 57, 104, 239, 253, 112, 14, 156);

	internal static Guid StandardId = new Guid(3875132942u, 34104, 16506, 147, 172, 243, 214, 178, 238, 250, 189);

	internal static Guid ProjectId = new Guid(2028088310, 282, 17465, 153, 17, 82, 102, 56, 8, 234, 193);

	internal static Guid WacEditId = new Guid(2073628791u, 32777, 18231, 171, 53, 39, 202, 138, 107, 130, 187);

	internal static Guid SpoProfessionalId = new Guid(3493480098u, 37607, 17955, 183, 130, 83, 5, 244, 151, 158, 212);

	internal static Guid SpoStandardId = new Guid(1828014853u, 52917, 19581, 164, 239, 160, 13, 12, 219, 99, 93);

	internal static Guid SpoEnterpriseId = new Guid(3928930995u, 30993, 18519, 129, 65, 31, 136, 64, 178, 127, 138);

	internal static Guid SpoMidsizeId = new Guid(3420513171u, 22833, 17823, 174, 158, 2, 12, 124, 207, 31, 137);

	internal static Guid SpoWACId = new Guid(1058236361, 5516, 19014, 175, 129, 5, 188, 95, 137, 85, 24);

	internal static Guid SpoProjectId = new Guid(786091538u, 52398, 16612, 173, 138, 176, 233, 88, 92, 155, 85);

	internal static Guid SpoProjectTeamId = new Guid(286403574, 282, 17465, 153, 17, 82, 102, 56, 8, 234, 193);

	internal static Guid SpoDuetId = new Guid(2601910870u, 10004, 18603, 189, 47, 155, 219, 198, 245, 93, 14);

	internal static Guid SpoDesklessId = new Guid(110558000u, 42513, 19359, 145, 233, 131, 128, 47, 4, 27, 2);

	internal static Guid SpoExtranetEnterpriseId = new Guid(2919538748u, 21011, 18983, 171, 99, 85, 44, 129, 180, 61, 129);

	internal static Guid SpoExtranetProfessionalId = new Guid(613057135u, 39395, 19903, 153, 141, 135, 157, 143, 75, 166, 49);

	internal static Guid SpoCloudBIUsersId = new Guid(3059944594u, 59192, 19291, 191, 70, 19, 184, 199, 47, 132, 29);

	internal static Guid SpoOneDriveId = new Guid(3509446971u, 2605, 17159, 179, 197, 107, 242, 187, 61, 152, 105);

	internal static Guid SpoOneDriveEnterpriseId = new Guid(919378813u, 33542, 18833, 137, 26, 86, 107, 211, 225, 111, 179);

	internal static Guid SpoOneDriveViralId = new Guid(2987315491u, 44123, 19677, 178, 237, 135, 251, 24, 81, 45, 116);

	internal static Guid SpoOneDriveLiteId = new Guid(2957681049u, 21227, 19601, 161, 63, 95, 242, 52, 13, 204, 253);

	internal static Guid SpoVisioOnlineId = new Guid(1422015898u, 46349, 18879, 135, 210, 91, 71, 53, 132, 118, 232);

	internal static Guid SpoOneDriveBasicId = new Guid(195946235u, 40235, 19447, 181, 183, 186, 110, 167, 186, 184, 181);

	private static string[] _enterpriseWebParts = new string[18]
	{
		"Microsoft.Sharepoint.Excel.Proxies.WebUI.ExcelWebRenderer", "Microsoft.Office.InfoPath.Server.Controls.WebUI.BrowserFormWebPart", "Microsoft.Office.Server.Search.WebControls.CatalogItemReuseWebPart", "Microsoft.Office.Server.Search.WebControls.ContentBySearchWebPart", "Microsoft.Office.Server.Search.WebControls.TaxonomyRefinementScriptWebPart", "Microsoft.Office.Visio.Server.WebControls.VisioWebAccess", "Microsoft.PerformancePoint.Scorecards.WebControls.FilterWebPart", "Microsoft.PerformancePoint.Scorecards.WebControls.ReportViewWebPart", "Microsoft.PerformancePoint.Scorecards.WebControls.ScorecardWebPart", "Microsoft.PerformancePoint.Scorecards.WebControls.StackWebPart",
		"Microsoft.SharePoint.Portal.WebControls.BusinessDataActionsWebPart", "Microsoft.SharePoint.Portal.WebControls.BusinessDataAssociationWebPart", "Microsoft.SharePoint.Portal.WebControls.BusinessDataDetailsWebPart", "Microsoft.SharePoint.Portal.WebControls.BusinessDataFilterWebPart", "Microsoft.SharePoint.Portal.WebControls.BusinessDataItemBuilder", "Microsoft.SharePoint.Portal.WebControls.BusinessDataListWebPart", "Microsoft.SharePoint.Portal.WebControls.IndicatorWebPart", "Microsoft.SharePoint.Portal.WebControls.KPIListWebPart"
	};

	private static string[] _projectWebParts = new string[19]
	{
		"Microsoft.Office.Project.PWA.WebParts.IssuesPart", "Microsoft.Office.Project.PWA.WebParts.ProjectCenterPart", "Microsoft.Office.Project.PWA.WebParts.ProjectCustomFieldsPart", "Microsoft.Office.Project.PWA.WebParts.ProjectDrillDownPart", "Microsoft.Office.Project.PWA.WebParts.ProjectFieldPart", "Microsoft.Office.Project.PWA.WebParts.ProjectWorkspacesPart", "Microsoft.Office.Project.PWA.WebParts.QueueStatusPart", "Microsoft.Office.Project.PWA.WebParts.RemindersPart", "Microsoft.Office.Project.PWA.WebParts.ResourceAssignmentsPart", "Microsoft.Office.Project.PWA.WebParts.ResourceCenterPart",
		"Microsoft.Office.Project.PWA.WebParts.ResourcePlansPart", "Microsoft.Office.Project.PWA.WebParts.RisksPart", "Microsoft.Office.Project.PWA.WebParts.SchedulePart", "Microsoft.Office.Project.PWA.WebParts.StatusApprovalsPart", "Microsoft.Office.Project.PWA.WebParts.StrategicImpactPart", "Microsoft.Office.Project.PWA.WebParts.TaskPart", "Microsoft.Office.Project.PWA.WebParts.TeamAssignmentsPart", "Microsoft.Office.Project.PWA.WebParts.TimesheetPart", "Microsoft.Office.Project.PWA.WebParts.WorkflowStatusPart"
	};

	internal static Dictionary<string, List<string>> SharePointPlansToSecurityGroupsMap = new Dictionary<string, List<string>>
	{
		{
			"ae978e94-23ef-4c3b-8cd0-ba576f9c455c",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"32c173cd-bbde-4b64-a45c-6234f756e1b2",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"5dba4eee-6994-480c-88d5-44c9c1de647e",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"639e4bc2-37bc-4ec9-8e4a-280d9dbf8649",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"5dbe027f-2339-4123-9542-606e4d348a72",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"6fc31d91-cb7f-45ad-885a-bb357a2c98b5",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"63038b2c-28d0-45f6-bc36-33062963b498",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"3f804828-b016-40cd-be71-fb1368e8dcbb",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"a361d6e2-509e-4e25-a8ad-950060064ef4",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"6c1e1afb-e231-4bff-abf2-5c93e271f694",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"6bfc447a-7497-43af-9561-3ee81260e2b1",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"828c2b6a-bf85-4103-bbc7-d22d36d7dec5",
			new List<string> { "SPO_SYS_EnterpriseUsers" }
		},
		{
			"a1f3d0a8-84c0-4ae0-bae4-685917b8ab48",
			new List<string> { "Tenant_Users", "SPO_SYS_WACEditUsers" }
		},
		{
			"1876e0a3-16c9-4cd1-a75f-d40797badd78",
			new List<string> { "Tenant_Users", "SPO_SYS_WACEditUsers" }
		},
		{
			"aeaf2f0f-7d48-4dd4-a498-dde2f12cc9f4",
			new List<string> { "Tenant_Users", "SPO_SYS_WACEditUsers" }
		},
		{
			"da792a53-cbc0-4184-a10d-e544dd34b3c1",
			new List<string> { "SPO_SYS_OneDriveBasicUsers" }
		},
		{
			"39be5b40-baea-4768-ac2f-c814be691b98",
			new List<string> { "SPO_SYS_OneDriveBasicUsers" }
		},
		{
			"d2310dc8-4e1a-4c32-ba74-d18a378b0581",
			new List<string> { "SPO_SYS_OneDriveBasicUsers" }
		},
		{
			"e51b74f5-07d8-46c2-9fad-dfc75a782427",
			new List<string> { "SPO_SYS_OneDriveBasicUsers" }
		},
		{
			"93839697-a963-4cf8-9cac-fb71c4c07d7b",
			new List<string> { "SPO_SYS_OneDriveBasicUsers" }
		},
		{
			"98709c2e-96b5-4244-95f5-a0ebe139fb8a",
			new List<string> { "SPO_SYS_OneDriveBasicUsers" }
		},
		{
			"13696edf-5a08-49f6-8134-03083ed8ba30",
			new List<string> { "SPO_SYS_OneDriveUsers" }
		},
		{
			"f0488f6e-4b1b-450c-86ec-bcef5fa9e372",
			new List<string> { "SPO_SYS_OneDriveUsers" }
		},
		{
			"afcafa6a-d966-4462-918c-ec0b4e0fe642",
			new List<string> { "SPO_SYS_OneDriveEnterpriseUsers" }
		},
		{
			"e8474baf-0959-45d7-b041-91407b2c358d",
			new List<string> { "SPO_SYS_OneDriveEnterpriseUsers" }
		},
		{
			"595b0f5e-1426-424a-9072-78737b4d9c80",
			new List<string> { "SPO_SYS_OneDriveLiteUsers" }
		},
		{
			"b4ac11a0-32ff-4e78-982d-e039fa803dec",
			new List<string> { "SPO_SYS_OneDriveViralUsers" }
		},
		{
			"e215edf5-828c-4c21-8d1f-f6dc5ab1fca0",
			new List<string> { "SPO_SYS_ExtranetUsers" }
		},
		{
			"d717ba45-d80d-4319-b532-8e2a3e54321d",
			new List<string> { "SPO_SYS_ExtranetUsers" }
		},
		{
			"c7699d2e-19aa-44de-8edf-1736da088ca1",
			new List<string> { "SPO_SYS_StandardUsers" }
		},
		{
			"f9c43823-deb4-46a8-aa65-8b551f0c4f8a",
			new List<string> { "SPO_SYS_StandardUsers" }
		},
		{
			"0a4983bb-d3e5-4a09-95d8-b2d0127b3df5",
			new List<string> { "SPO_SYS_StandardUsers" }
		},
		{
			"bbd6158c-f75c-4ec8-8f2c-a0ba9a204a1a",
			new List<string> { "SPO_SYS_DuetUsers" }
		},
		{
			"0e185953-86c6-4207-a446-e30ea7c33443",
			new List<string> { "SPO_SYS_DuetUsers" }
		},
		{
			"5443cf09-fb2a-4bc2-8fb5-f9003c5a5708",
			new List<string> { "SPO_SYS_DuetUsers" }
		},
		{
			"49192da2-913b-4f83-bd30-5e8579d226ba",
			new List<string> { "SPO_SYS_ProjectUsers" }
		},
		{
			"df681bd4-e256-4520-b7cb-eba884b60f43",
			new List<string> { "SPO_SYS_ProjectUsers" }
		},
		{
			"fe71d6c3-a2ea-4499-9778-da042bf08063",
			new List<string> { "SPO_SYS_ProjectUsers" }
		},
		{
			"e57afa78-1f19-4542-ba13-b32cd4d8f472",
			new List<string> { "SPO_SYS_ProjectUsers" }
		},
		{
			"664a2fed-6c7a-468e-af35-d61740f0ec90",
			new List<string> { "SPO_SYS_ProjectUsers" }
		},
		{
			"1259157c-8581-4875-bca7-2ffb18c51bda",
			new List<string> { "SPO_SYS_ProjectTeamUsers" }
		},
		{
			"fdcb7064-f45c-46fa-b056-7e0e9fdf4bf3",
			new List<string> { "SPO_SYS_ProjectTeamUsers" }
		},
		{
			"e95bec33-7c88-4a70-8e19-b10bd9d0c014",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"8f9f0f3b-ca90-406c-a842-95579171f8ec",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"d4032645-7e29-4830-bfae-4704f28dc0ca",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"9397adca-c8dd-4bc7-8386-84486be3515c",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"e03c7e47-402c-463c-ab25-949079bedb21",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"8fd1d25e-da74-4f8e-98e1-ffe14564f7c5",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"69ed4dbd-e289-4e53-a6a1-97ff0dcfd0e6",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"4a8c22bf-9327-4f11-aa77-ae5733c9f467",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"9279b191-5472-43ba-8a34-a4134ef3a30c",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"527f7cdd-0e86-4c47-b879-f5fd357a3ac6",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"96ad2705-9666-414a-a515-067f2496e4e9",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"166e55b3-5b31-4e33-8769-162de4c2bb39",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"d34d4a9d-ea97-484c-8533-95adb7824939",
			new List<string> { "SPO_SYS_WACEditUsers" }
		},
		{
			"902b47e5-dcb2-4fdc-858b-c63a90a2bdb9",
			new List<string> { "SPO_SYS_DesklessUsers" }
		},
		{
			"b1aeb897-3a19-46e2-8c27-a609413cf193",
			new List<string> { "SPO_SYS_DesklessUsers" }
		},
		{
			"7c156078-6e6c-46c7-adb0-83d1a671b591",
			new List<string> { "SPO_SYS_DesklessUsers" }
		},
		{
			"4f88d6a3-c0be-4854-89e0-302bacd5b1c7",
			new List<string> { "SPO_SYS_DesklessUsers" }
		},
		{
			"6b5b6a67-fc72-4a1f-a2b5-beecf05de761",
			new List<string> { "SPO_SYS_MidsizeUsers" }
		},
		{
			"3d81b4a5-b1bb-4847-a3a8-d70894146dd1",
			new List<string> { "SPO_SYS_CloudBIUsers" }
		},
		{
			"24ed0fa1-5605-4495-820f-8cd9eb1def38",
			new List<string> { "SPO_SYS_CloudBIUsers" }
		},
		{
			"95f4cb04-fdca-4a7f-ac87-78ee937ee654",
			new List<string> { "SPO_SYS_CloudBIUsers" }
		},
		{
			"a461501d-c0b0-443d-8085-0fd0a347831b",
			new List<string> { "SPO_SYS_VisioOnlineEditUsers" }
		},
		{
			"2bdbaf8f-738f-4ac7-9234-3c3ee2ce7d0f",
			new List<string> { "SPO_SYS_VisioOnlineEditUsers" }
		},
		{
			"937fe1ee-87e5-4a0a-a48f-b25ac9a03854",
			new List<string> { "SPO_SYS_VisioOnlineEditUsers" }
		},
		{
			"ccc437a0-69e4-45f5-b4f2-8f2c0e5fcad1",
			new List<string> { "SPO_SYS_VisioOnlineEditUsers" }
		},
		{
			"bda09ceb-339f-44e8-a175-bc5165fcc70c",
			new List<string> { "SPO_SYS_VisioOnlineEditUsers" }
		},
		{
			"8a9ecb07-cfc0-48ab-866c-f83c4d911576",
			new List<string> { "SPO_SYS_VisioOnlineEditUsers" }
		}
	};

	internal static Dictionary<string, UserLicenseInfo> GetLicenses()
	{
		Dictionary<string, UserLicenseInfo> dictionary = new Dictionary<string, UserLicenseInfo>();
		dictionary.Add("Foundation", new UserLicenseInfo(FoundationId, visible: false, new string[0]));
		dictionary.Add("Unlicensed", new UserLicenseInfo(UnlicensedId, visible: false, new string[0]));
		dictionary.Add("Enterprise", new UserLicenseInfo(EnterpriseId, visible: true, AddDefaultEnterpriseWebPartIds(new string[11]
		{
			"AccessServices", "BCS", "Duet", "HostBIEnabled", "IPFS", "PPS", "EntSearch", "VisioServices", "MySites", "CloudStorage",
			"EntSiteTemplate"
		})));
		dictionary.Add("Standard", new UserLicenseInfo(StandardId, visible: true, new string[2] { "MySites", "CloudStorage" }));
		dictionary.Add("Project", new UserLicenseInfo(ProjectId, visible: true, AddDefaultProjectWebPartIds(new string[1] { "Project" })));
		dictionary.Add("OfficeWebAppsEdit", new UserLicenseInfo(WacEditId, visible: true, new string[1] { "OfficeWebAppsEdit" }));
		dictionary.Add("Tenant_Users", new UserLicenseInfo(SpoProfessionalId, visible: false, new string[3] { "AccessServices", "MySites", "CloudStorage" }));
		dictionary.Add("SPO_SYS_StandardUsers", new UserLicenseInfo(SpoStandardId, visible: false, new string[4] { "AccessServices", "MySites", "CloudStorage", "OfficeWebAppsEdit" }));
		string[] existingIds = new string[13]
		{
			"AccessServices", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "MySites", "CloudStorage", "CloudStorageBasic", "CloudStorageEnterprise",
			"CloudStorageDeskless", "EntSiteTemplate", "OfficeWebAppsEdit"
		};
		dictionary.Add("SPO_SYS_EnterpriseUsers", new UserLicenseInfo(SpoEnterpriseId, visible: false, AddDefaultEnterpriseWebPartIds(existingIds)));
		dictionary.Add("SPO_SYS_MidsizeUsers", new UserLicenseInfo(SpoMidsizeId, visible: false, AddDefaultEnterpriseWebPartIds(existingIds)));
		dictionary.Add("SPO_SYS_WACEditUsers", new UserLicenseInfo(SpoWACId, visible: false, new string[1] { "OfficeWebAppsEdit" }));
		dictionary.Add("SPO_SYS_ProjectUsers", new UserLicenseInfo(SpoProjectId, visible: false, AddDefaultProjectWebPartIds(new string[1] { "Project" })));
		dictionary.Add("SPO_SYS_ProjectTeamUsers", new UserLicenseInfo(SpoProjectTeamId, visible: false, AddDefaultProjectWebPartIds(new string[1] { "ProjectTeam" })));
		dictionary.Add("SPO_SYS_DuetUsers", new UserLicenseInfo(SpoDuetId, visible: false, new string[1] { "Duet" }));
		dictionary.Add("SPO_SYS_DesklessUsers", new UserLicenseInfo(SpoDesklessId, visible: false, new string[5] { "AccessServices", "IPFS", "CloudStorage", "CloudStorageDeskless", "OfficeWebAppsEdit" }));
		dictionary.Add("SPO_SYS_EnterpriseExtranetUsers", new UserLicenseInfo(SpoExtranetEnterpriseId, visible: false, AddDefaultEnterpriseWebPartIds(new string[8] { "AccessServices", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "OfficeWebAppsEdit", "PersonalSiteRestriction" })));
		dictionary.Add("SPO_SYS_ProfessionalExtranetUsers", new UserLicenseInfo(SpoExtranetProfessionalId, visible: false, new string[3] { "AccessServices", "PersonalSiteRestriction", "OfficeWebAppsEdit" }));
		dictionary.Add("SPO_SYS_CloudBIUsers", new UserLicenseInfo(SpoCloudBIUsersId, visible: false, new string[1] { "HostExtendedBIEnabled" }));
		dictionary.Add("SPO_SYS_OneDriveUsers", new UserLicenseInfo(SpoOneDriveId, visible: false, new string[8] { "AccessServices", "CloudStorage", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "OfficeWebAppsEdit" }));
		dictionary.Add("SPO_SYS_OneDriveEnterpriseUsers", new UserLicenseInfo(SpoOneDriveEnterpriseId, visible: false, new string[9] { "AccessServices", "CloudStorage", "CloudStorageEnterprise", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "OfficeWebAppsEdit" }));
		dictionary.Add("SPO_SYS_OneDriveViralUsers", new UserLicenseInfo(SpoOneDriveViralId, visible: false, new string[9] { "AccessServices", "CloudStorage", "OneDriveViral", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "OfficeWebAppsEdit" }));
		dictionary.Add("SPO_SYS_OneDriveLiteUsers", new UserLicenseInfo(SpoOneDriveLiteId, visible: false, new string[9] { "AccessServices", "CloudStorage", "OneDriveLite", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "OfficeWebAppsEdit" }));
		dictionary.Add("SPO_SYS_OneDriveBasicUsers", new UserLicenseInfo(SpoOneDriveBasicId, visible: false, new string[3] { "CloudStorage", "CloudStorageBasic", "OfficeWebAppsEdit" }));
		dictionary.Add("SPO_SYS_VisioOnlineEditUsers", new UserLicenseInfo(SpoVisioOnlineId, visible: false, new string[1] { "VisioOnlineEdit" }));
		return dictionary;
	}

	private static string[] AddDefaultEnterpriseWebPartIds(string[] existingIds)
	{
		return AddWebPartIds(existingIds, _enterpriseWebParts);
	}

	private static string[] AddDefaultProjectWebPartIds(string[] existingIds)
	{
		return AddWebPartIds(existingIds, _projectWebParts);
	}

	private static string[] AddWebPartIds(string[] existingIds, string[] webPartIds)
	{
		List<string> list = new List<string>(existingIds.Length + webPartIds.Length);
		list.AddRange(existingIds);
		list.AddRange(webPartIds);
		return list.ToArray();
	}

	internal static bool HasLicenseForEntity(List<string> sharePointPlans, string licenseEntity)
	{
		if (string.IsNullOrWhiteSpace(licenseEntity))
		{
			throw new ArgumentException(null, "licenseEntity");
		}
		if (sharePointPlans == null)
		{
			throw new ArgumentException(null, "sharePointPlans");
		}
		if (sharePointPlans.Count > 0)
		{
			Dictionary<string, UserLicenseInfo> licenses = GetLicenses();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string sharePointPlan in sharePointPlans)
			{
				if (!SharePointPlansToSecurityGroupsMap.ContainsKey(sharePointPlan))
				{
					continue;
				}
				foreach (string item in SharePointPlansToSecurityGroupsMap[sharePointPlan])
				{
					if (!hashSet.Add(item) || !licenses.ContainsKey(item))
					{
						continue;
					}
					UserLicenseInfo userLicenseInfo = licenses[item];
					string[] entities = userLicenseInfo.Entities;
					foreach (string text in entities)
					{
						if (text.Equals(licenseEntity, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}
}
