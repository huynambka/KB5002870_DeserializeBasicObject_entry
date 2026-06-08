using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.UserLicensing
{
	// Token: 0x020026F4 RID: 9972
	internal static class Licenses
	{
		// Token: 0x0601801E RID: 98334 RVA: 0x00914714 File Offset: 0x00912914
		internal static Dictionary<string, UserLicenseInfo> GetLicenses()
		{
			Dictionary<string, UserLicenseInfo> dictionary = new Dictionary<string, UserLicenseInfo>();
			dictionary.Add("Foundation", new UserLicenseInfo(Licenses.FoundationId, false, new string[0]));
			dictionary.Add("Unlicensed", new UserLicenseInfo(Licenses.UnlicensedId, false, new string[0]));
			dictionary.Add("Enterprise", new UserLicenseInfo(Licenses.EnterpriseId, true, Licenses.AddDefaultEnterpriseWebPartIds(new string[]
			{
				"AccessServices", "BCS", "Duet", "HostBIEnabled", "IPFS", "PPS", "EntSearch", "VisioServices", "MySites", "CloudStorage",
				"EntSiteTemplate"
			})));
			dictionary.Add("Standard", new UserLicenseInfo(Licenses.StandardId, true, new string[] { "MySites", "CloudStorage" }));
			dictionary.Add("Project", new UserLicenseInfo(Licenses.ProjectId, true, Licenses.AddDefaultProjectWebPartIds(new string[] { "Project" })));
			dictionary.Add("OfficeWebAppsEdit", new UserLicenseInfo(Licenses.WacEditId, true, new string[] { "OfficeWebAppsEdit" }));
			dictionary.Add("Tenant_Users", new UserLicenseInfo(Licenses.SpoProfessionalId, false, new string[] { "AccessServices", "MySites", "CloudStorage" }));
			dictionary.Add("SPO_SYS_StandardUsers", new UserLicenseInfo(Licenses.SpoStandardId, false, new string[] { "AccessServices", "MySites", "CloudStorage", "OfficeWebAppsEdit" }));
			string[] array = new string[]
			{
				"AccessServices", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "MySites", "CloudStorage", "CloudStorageBasic", "CloudStorageEnterprise",
				"CloudStorageDeskless", "EntSiteTemplate", "OfficeWebAppsEdit"
			};
			dictionary.Add("SPO_SYS_EnterpriseUsers", new UserLicenseInfo(Licenses.SpoEnterpriseId, false, Licenses.AddDefaultEnterpriseWebPartIds(array)));
			dictionary.Add("SPO_SYS_MidsizeUsers", new UserLicenseInfo(Licenses.SpoMidsizeId, false, Licenses.AddDefaultEnterpriseWebPartIds(array)));
			dictionary.Add("SPO_SYS_WACEditUsers", new UserLicenseInfo(Licenses.SpoWACId, false, new string[] { "OfficeWebAppsEdit" }));
			dictionary.Add("SPO_SYS_ProjectUsers", new UserLicenseInfo(Licenses.SpoProjectId, false, Licenses.AddDefaultProjectWebPartIds(new string[] { "Project" })));
			dictionary.Add("SPO_SYS_ProjectTeamUsers", new UserLicenseInfo(Licenses.SpoProjectTeamId, false, Licenses.AddDefaultProjectWebPartIds(new string[] { "ProjectTeam" })));
			dictionary.Add("SPO_SYS_DuetUsers", new UserLicenseInfo(Licenses.SpoDuetId, false, new string[] { "Duet" }));
			dictionary.Add("SPO_SYS_DesklessUsers", new UserLicenseInfo(Licenses.SpoDesklessId, false, new string[] { "AccessServices", "IPFS", "CloudStorage", "CloudStorageDeskless", "OfficeWebAppsEdit" }));
			dictionary.Add("SPO_SYS_EnterpriseExtranetUsers", new UserLicenseInfo(Licenses.SpoExtranetEnterpriseId, false, Licenses.AddDefaultEnterpriseWebPartIds(new string[] { "AccessServices", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "OfficeWebAppsEdit", "PersonalSiteRestriction" })));
			dictionary.Add("SPO_SYS_ProfessionalExtranetUsers", new UserLicenseInfo(Licenses.SpoExtranetProfessionalId, false, new string[] { "AccessServices", "PersonalSiteRestriction", "OfficeWebAppsEdit" }));
			dictionary.Add("SPO_SYS_CloudBIUsers", new UserLicenseInfo(Licenses.SpoCloudBIUsersId, false, new string[] { "HostExtendedBIEnabled" }));
			dictionary.Add("SPO_SYS_OneDriveUsers", new UserLicenseInfo(Licenses.SpoOneDriveId, false, new string[] { "AccessServices", "CloudStorage", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "OfficeWebAppsEdit" }));
			dictionary.Add("SPO_SYS_OneDriveEnterpriseUsers", new UserLicenseInfo(Licenses.SpoOneDriveEnterpriseId, false, new string[] { "AccessServices", "CloudStorage", "CloudStorageEnterprise", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "OfficeWebAppsEdit" }));
			dictionary.Add("SPO_SYS_OneDriveViralUsers", new UserLicenseInfo(Licenses.SpoOneDriveViralId, false, new string[] { "AccessServices", "CloudStorage", "OneDriveViral", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "OfficeWebAppsEdit" }));
			dictionary.Add("SPO_SYS_OneDriveLiteUsers", new UserLicenseInfo(Licenses.SpoOneDriveLiteId, false, new string[] { "AccessServices", "CloudStorage", "OneDriveLite", "BCS", "HostBIEnabled", "IPFS", "EntSearch", "VisioServices", "OfficeWebAppsEdit" }));
			dictionary.Add("SPO_SYS_OneDriveBasicUsers", new UserLicenseInfo(Licenses.SpoOneDriveBasicId, false, new string[] { "CloudStorage", "CloudStorageBasic", "OfficeWebAppsEdit" }));
			dictionary.Add("SPO_SYS_VisioOnlineEditUsers", new UserLicenseInfo(Licenses.SpoVisioOnlineId, false, new string[] { "VisioOnlineEdit" }));
			return dictionary;
		}

		// Token: 0x0601801F RID: 98335 RVA: 0x00914D8D File Offset: 0x00912F8D
		private static string[] AddDefaultEnterpriseWebPartIds(string[] existingIds)
		{
			return Licenses.AddWebPartIds(existingIds, Licenses._enterpriseWebParts);
		}

		// Token: 0x06018020 RID: 98336 RVA: 0x00914D9A File Offset: 0x00912F9A
		private static string[] AddDefaultProjectWebPartIds(string[] existingIds)
		{
			return Licenses.AddWebPartIds(existingIds, Licenses._projectWebParts);
		}

		// Token: 0x06018021 RID: 98337 RVA: 0x00914DA8 File Offset: 0x00912FA8
		private static string[] AddWebPartIds(string[] existingIds, string[] webPartIds)
		{
			List<string> list = new List<string>(existingIds.Length + webPartIds.Length);
			list.AddRange(existingIds);
			list.AddRange(webPartIds);
			return list.ToArray();
		}

		// Token: 0x06018022 RID: 98338 RVA: 0x00914DD8 File Offset: 0x00912FD8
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
				Dictionary<string, UserLicenseInfo> licenses = Licenses.GetLicenses();
				HashSet<string> hashSet = new HashSet<string>();
				foreach (string text in sharePointPlans)
				{
					if (Licenses.SharePointPlansToSecurityGroupsMap.ContainsKey(text))
					{
						foreach (string text2 in Licenses.SharePointPlansToSecurityGroupsMap[text])
						{
							if (hashSet.Add(text2) && licenses.ContainsKey(text2))
							{
								UserLicenseInfo userLicenseInfo = licenses[text2];
								foreach (string text3 in userLicenseInfo.Entities)
								{
									if (text3.Equals(licenseEntity, StringComparison.OrdinalIgnoreCase))
									{
										return true;
									}
								}
							}
						}
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0400F4A4 RID: 62628
		internal const string ProductName = "SharePoint";

		// Token: 0x0400F4A5 RID: 62629
		internal const string Foundation = "Foundation";

		// Token: 0x0400F4A6 RID: 62630
		internal const string Unlicensed = "Unlicensed";

		// Token: 0x0400F4A7 RID: 62631
		internal const string Enterprise = "Enterprise";

		// Token: 0x0400F4A8 RID: 62632
		internal const string Standard = "Standard";

		// Token: 0x0400F4A9 RID: 62633
		internal const string Project = "Project";

		// Token: 0x0400F4AA RID: 62634
		internal const string WacEdit = "OfficeWebAppsEdit";

		// Token: 0x0400F4AB RID: 62635
		internal const string SpoProfessional = "Tenant_Users";

		// Token: 0x0400F4AC RID: 62636
		internal const string SpoStandard = "SPO_SYS_StandardUsers";

		// Token: 0x0400F4AD RID: 62637
		internal const string SpoEnterprise = "SPO_SYS_EnterpriseUsers";

		// Token: 0x0400F4AE RID: 62638
		internal const string SpoMidsize = "SPO_SYS_MidsizeUsers";

		// Token: 0x0400F4AF RID: 62639
		internal const string SpoWAC = "SPO_SYS_WACEditUsers";

		// Token: 0x0400F4B0 RID: 62640
		internal const string SpoProject = "SPO_SYS_ProjectUsers";

		// Token: 0x0400F4B1 RID: 62641
		internal const string SpoProjectTeam = "SPO_SYS_ProjectTeamUsers";

		// Token: 0x0400F4B2 RID: 62642
		internal const string SpoDuet = "SPO_SYS_DuetUsers";

		// Token: 0x0400F4B3 RID: 62643
		internal const string SpoDeskless = "SPO_SYS_DesklessUsers";

		// Token: 0x0400F4B4 RID: 62644
		internal const string SpoExtranetEnterprise = "SPO_SYS_EnterpriseExtranetUsers";

		// Token: 0x0400F4B5 RID: 62645
		internal const string SpoExtranetProfessional = "SPO_SYS_ProfessionalExtranetUsers";

		// Token: 0x0400F4B6 RID: 62646
		internal const string SpoCloudBIUsers = "SPO_SYS_CloudBIUsers";

		// Token: 0x0400F4B7 RID: 62647
		internal const string SpoOneDrive = "SPO_SYS_OneDriveUsers";

		// Token: 0x0400F4B8 RID: 62648
		internal const string SpoOneDriveEnterprise = "SPO_SYS_OneDriveEnterpriseUsers";

		// Token: 0x0400F4B9 RID: 62649
		internal const string SpoOneDriveViral = "SPO_SYS_OneDriveViralUsers";

		// Token: 0x0400F4BA RID: 62650
		internal const string SpoOneDriveLite = "SPO_SYS_OneDriveLiteUsers";

		// Token: 0x0400F4BB RID: 62651
		internal const string SpoVisioOnline = "SPO_SYS_VisioOnlineEditUsers";

		// Token: 0x0400F4BC RID: 62652
		internal const string SpoOneDriveBasic = "SPO_SYS_OneDriveBasicUsers";

		// Token: 0x0400F4BD RID: 62653
		internal static Guid FoundationId = new Guid(829352611U, 36493, 17624, 171, 59, 116, 187, 23, 182, 92, 229);

		// Token: 0x0400F4BE RID: 62654
		internal static Guid UnlicensedId = new Guid(3184062296U, 47719, 18856, 169, 67, 84, 173, 107, 113, 16, 83);

		// Token: 0x0400F4BF RID: 62655
		internal static Guid EnterpriseId = new Guid(321295362U, 45326, 20286, 157, 57, 104, 239, 253, 112, 14, 156);

		// Token: 0x0400F4C0 RID: 62656
		internal static Guid StandardId = new Guid(3875132942U, 34104, 16506, 147, 172, 243, 214, 178, 238, 250, 189);

		// Token: 0x0400F4C1 RID: 62657
		internal static Guid ProjectId = new Guid(2028088310, 282, 17465, 153, 17, 82, 102, 56, 8, 234, 193);

		// Token: 0x0400F4C2 RID: 62658
		internal static Guid WacEditId = new Guid(2073628791U, 32777, 18231, 171, 53, 39, 202, 138, 107, 130, 187);

		// Token: 0x0400F4C3 RID: 62659
		internal static Guid SpoProfessionalId = new Guid(3493480098U, 37607, 17955, 183, 130, 83, 5, 244, 151, 158, 212);

		// Token: 0x0400F4C4 RID: 62660
		internal static Guid SpoStandardId = new Guid(1828014853U, 52917, 19581, 164, 239, 160, 13, 12, 219, 99, 93);

		// Token: 0x0400F4C5 RID: 62661
		internal static Guid SpoEnterpriseId = new Guid(3928930995U, 30993, 18519, 129, 65, 31, 136, 64, 178, 127, 138);

		// Token: 0x0400F4C6 RID: 62662
		internal static Guid SpoMidsizeId = new Guid(3420513171U, 22833, 17823, 174, 158, 2, 12, 124, 207, 31, 137);

		// Token: 0x0400F4C7 RID: 62663
		internal static Guid SpoWACId = new Guid(1058236361, 5516, 19014, 175, 129, 5, 188, 95, 137, 85, 24);

		// Token: 0x0400F4C8 RID: 62664
		internal static Guid SpoProjectId = new Guid(786091538U, 52398, 16612, 173, 138, 176, 233, 88, 92, 155, 85);

		// Token: 0x0400F4C9 RID: 62665
		internal static Guid SpoProjectTeamId = new Guid(286403574, 282, 17465, 153, 17, 82, 102, 56, 8, 234, 193);

		// Token: 0x0400F4CA RID: 62666
		internal static Guid SpoDuetId = new Guid(2601910870U, 10004, 18603, 189, 47, 155, 219, 198, 245, 93, 14);

		// Token: 0x0400F4CB RID: 62667
		internal static Guid SpoDesklessId = new Guid(110558000U, 42513, 19359, 145, 233, 131, 128, 47, 4, 27, 2);

		// Token: 0x0400F4CC RID: 62668
		internal static Guid SpoExtranetEnterpriseId = new Guid(2919538748U, 21011, 18983, 171, 99, 85, 44, 129, 180, 61, 129);

		// Token: 0x0400F4CD RID: 62669
		internal static Guid SpoExtranetProfessionalId = new Guid(613057135U, 39395, 19903, 153, 141, 135, 157, 143, 75, 166, 49);

		// Token: 0x0400F4CE RID: 62670
		internal static Guid SpoCloudBIUsersId = new Guid(3059944594U, 59192, 19291, 191, 70, 19, 184, 199, 47, 132, 29);

		// Token: 0x0400F4CF RID: 62671
		internal static Guid SpoOneDriveId = new Guid(3509446971U, 2605, 17159, 179, 197, 107, 242, 187, 61, 152, 105);

		// Token: 0x0400F4D0 RID: 62672
		internal static Guid SpoOneDriveEnterpriseId = new Guid(919378813U, 33542, 18833, 137, 26, 86, 107, 211, 225, 111, 179);

		// Token: 0x0400F4D1 RID: 62673
		internal static Guid SpoOneDriveViralId = new Guid(2987315491U, 44123, 19677, 178, 237, 135, 251, 24, 81, 45, 116);

		// Token: 0x0400F4D2 RID: 62674
		internal static Guid SpoOneDriveLiteId = new Guid(2957681049U, 21227, 19601, 161, 63, 95, 242, 52, 13, 204, 253);

		// Token: 0x0400F4D3 RID: 62675
		internal static Guid SpoVisioOnlineId = new Guid(1422015898U, 46349, 18879, 135, 210, 91, 71, 53, 132, 118, 232);

		// Token: 0x0400F4D4 RID: 62676
		internal static Guid SpoOneDriveBasicId = new Guid(195946235U, 40235, 19447, 181, 183, 186, 110, 167, 186, 184, 181);

		// Token: 0x0400F4D5 RID: 62677
		private static string[] _enterpriseWebParts = new string[]
		{
			"Microsoft.Sharepoint.Excel.Proxies.WebUI.ExcelWebRenderer", "Microsoft.Office.InfoPath.Server.Controls.WebUI.BrowserFormWebPart", "Microsoft.Office.Server.Search.WebControls.CatalogItemReuseWebPart", "Microsoft.Office.Server.Search.WebControls.ContentBySearchWebPart", "Microsoft.Office.Server.Search.WebControls.TaxonomyRefinementScriptWebPart", "Microsoft.Office.Visio.Server.WebControls.VisioWebAccess", "Microsoft.PerformancePoint.Scorecards.WebControls.FilterWebPart", "Microsoft.PerformancePoint.Scorecards.WebControls.ReportViewWebPart", "Microsoft.PerformancePoint.Scorecards.WebControls.ScorecardWebPart", "Microsoft.PerformancePoint.Scorecards.WebControls.StackWebPart",
			"Microsoft.SharePoint.Portal.WebControls.BusinessDataActionsWebPart", "Microsoft.SharePoint.Portal.WebControls.BusinessDataAssociationWebPart", "Microsoft.SharePoint.Portal.WebControls.BusinessDataDetailsWebPart", "Microsoft.SharePoint.Portal.WebControls.BusinessDataFilterWebPart", "Microsoft.SharePoint.Portal.WebControls.BusinessDataItemBuilder", "Microsoft.SharePoint.Portal.WebControls.BusinessDataListWebPart", "Microsoft.SharePoint.Portal.WebControls.IndicatorWebPart", "Microsoft.SharePoint.Portal.WebControls.KPIListWebPart"
		};

		// Token: 0x0400F4D6 RID: 62678
		private static string[] _projectWebParts = new string[]
		{
			"Microsoft.Office.Project.PWA.WebParts.IssuesPart", "Microsoft.Office.Project.PWA.WebParts.ProjectCenterPart", "Microsoft.Office.Project.PWA.WebParts.ProjectCustomFieldsPart", "Microsoft.Office.Project.PWA.WebParts.ProjectDrillDownPart", "Microsoft.Office.Project.PWA.WebParts.ProjectFieldPart", "Microsoft.Office.Project.PWA.WebParts.ProjectWorkspacesPart", "Microsoft.Office.Project.PWA.WebParts.QueueStatusPart", "Microsoft.Office.Project.PWA.WebParts.RemindersPart", "Microsoft.Office.Project.PWA.WebParts.ResourceAssignmentsPart", "Microsoft.Office.Project.PWA.WebParts.ResourceCenterPart",
			"Microsoft.Office.Project.PWA.WebParts.ResourcePlansPart", "Microsoft.Office.Project.PWA.WebParts.RisksPart", "Microsoft.Office.Project.PWA.WebParts.SchedulePart", "Microsoft.Office.Project.PWA.WebParts.StatusApprovalsPart", "Microsoft.Office.Project.PWA.WebParts.StrategicImpactPart", "Microsoft.Office.Project.PWA.WebParts.TaskPart", "Microsoft.Office.Project.PWA.WebParts.TeamAssignmentsPart", "Microsoft.Office.Project.PWA.WebParts.TimesheetPart", "Microsoft.Office.Project.PWA.WebParts.WorkflowStatusPart"
		};

		// Token: 0x0400F4D7 RID: 62679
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
	}
}
