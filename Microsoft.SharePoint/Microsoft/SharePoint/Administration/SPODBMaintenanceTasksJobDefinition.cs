using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000958 RID: 2392
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("93674cee-14c3-42fd-a081-d2300365f3b4")]
	internal class SPODBMaintenanceTasksJobDefinition : SPSiteQuerySitesJobDefinition
	{
		// Token: 0x06006332 RID: 25394 RVA: 0x002EA9CB File Offset: 0x002E8BCB
		public SPODBMaintenanceTasksJobDefinition()
		{
		}

		// Token: 0x06006333 RID: 25395 RVA: 0x002EA9D3 File Offset: 0x002E8BD3
		public SPODBMaintenanceTasksJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17001C0A RID: 7178
		// (get) Token: 0x06006334 RID: 25396 RVA: 0x002EA9DD File Offset: 0x002E8BDD
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleODBMaintenanceTasks", new object[0]);
			}
		}

		// Token: 0x17001C0B RID: 7179
		// (get) Token: 0x06006335 RID: 25397 RVA: 0x002EA9EF File Offset: 0x002E8BEF
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionODBMaintenanceTasks", new object[0]);
			}
		}

		// Token: 0x06006336 RID: 25398 RVA: 0x002EAA04 File Offset: 0x002E8C04
		public override bool ProcessSite(SPContentDatabase db, Guid siteId, SPJobState jobState)
		{
			if (!this.FlightEnabled(db))
			{
				return true;
			}
			try
			{
				using (SPSite spsite = new SPSite(siteId))
				{
					if (spsite == null || spsite.RootWeb == null || !spsite.RootWeb.Provisioned)
					{
						ULS.SendTraceTag(36546460U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Empty/Unprovisioned Site or RootWeb when processing ODB in content database: [{0}], SiteId: [{1}]", new object[]
						{
							db.Name,
							siteId.ToString()
						});
						return true;
					}
					if (spsite.RootWeb.WebTemplateId != 21)
					{
						ULS.SendTraceTag(36546461U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: RootWeb templateId [{2}] is NOT MySitePersonalWebTemplate when processing ODB in content database: [{0}], SiteId: [{1}]", new object[]
						{
							db.Name,
							siteId.ToString(),
							spsite.RootWeb.WebTemplateId
						});
						return true;
					}
					SPList splist = spsite.RootWeb.DefaultDocumentLibrary();
					if (splist == null)
					{
						ULS.SendTraceTag(36546462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Empty DocLib when processing ODB in content database: [{0}], SiteId: [{1}]", new object[]
						{
							db.Name,
							siteId.ToString()
						});
						return true;
					}
					if (splist.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
					{
						ULS.SendTraceTag(36546463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: DocLib BaseTemplate [{2}] is NOT MySiteDocumentLibrary when processing ODB in content database: [{0}], SiteId: [{1}]", new object[]
						{
							db.Name,
							siteId.ToString(),
							spsite.RootWeb.WebTemplateId
						});
						return true;
					}
					this.FindAndFix_RoleInheritance(db, spsite, siteId, splist);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36546464U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Ignoring error processing odbSite in content database: [{0}], SiteId: [{1}], Exception: [{2}]", new object[]
				{
					db.Name,
					siteId.ToString(),
					ex
				});
			}
			return true;
		}

		// Token: 0x06006337 RID: 25399 RVA: 0x002EAC28 File Offset: 0x002E8E28
		public override void ModifySiteQuery(SPSiteQuery query)
		{
			query.TemplateId = new int?(21);
		}

		// Token: 0x17001C0C RID: 7180
		// (get) Token: 0x06006338 RID: 25400 RVA: 0x002EAC37 File Offset: 0x002E8E37
		public override string JobName
		{
			get
			{
				return "RunODBMaintenanceTasks";
			}
		}

		// Token: 0x06006339 RID: 25401 RVA: 0x002EAC40 File Offset: 0x002E8E40
		public override bool FlightEnabled(SPContentDatabase db)
		{
			if (!SPGlobal.IsSPO || db == null)
			{
				return false;
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.RunODBMaintenanceTasks))
			{
				return false;
			}
			Guid guid = new Guid("0c3e21e5-ef2b-4a59-a759-4c0067a360e6");
			if (!SPKillSwitch.IsActivated(guid, "4/16/2018", "odbMaintenanceJobKS"))
			{
				return true;
			}
			bool flag;
			try
			{
				string databaseInformation = db.GetDatabaseInformation("RunODBMaintenanceTasks");
				if (string.IsNullOrEmpty(databaseInformation))
				{
					ULS.SendTraceTag(36546465U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Flag RunODBMaintenanceTasks not set in content database: [{0}], skipping", new object[] { db.Name });
					flag = false;
				}
				else
				{
					bool flag2 = bool.Parse(databaseInformation);
					ULS.SendTraceTag(36546466U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Flag RunODBMaintenanceTasks set to [{1}] in content database: [{0}], returning", new object[] { db.Name, flag2 });
					flag = flag2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36546467U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Unable to get Flag RunODBMaintenanceTasks in content database: [{0}], exception [{1}] - skipping", new object[] { db.Name, ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x17001C0D RID: 7181
		// (get) Token: 0x0600633A RID: 25402 RVA: 0x002EAD5C File Offset: 0x002E8F5C
		public override bool UseHighAvailabilityLock
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001C0E RID: 7182
		// (get) Token: 0x0600633B RID: 25403 RVA: 0x002EAD5F File Offset: 0x002E8F5F
		public override int RefreshInternalInDays
		{
			get
			{
				return 90;
			}
		}

		// Token: 0x17001C0F RID: 7183
		// (get) Token: 0x0600633C RID: 25404 RVA: 0x002EAD63 File Offset: 0x002E8F63
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600633D RID: 25405 RVA: 0x002EAD68 File Offset: 0x002E8F68
		private bool ShouldFixRoleInheritance(SPContentDatabase db)
		{
			if (!SPGlobal.IsSPO || db == null)
			{
				return false;
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AutoBreakODBDocLibRoleInheritance))
			{
				return false;
			}
			bool flag;
			try
			{
				string databaseInformation = db.GetDatabaseInformation("AutoBreakODBDocLibRoleInheritance");
				if (string.IsNullOrEmpty(databaseInformation))
				{
					ULS.SendTraceTag(36546496U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Flag AutoBreakODBDocLibRoleInheritance not set in content database: [{0}], skipping", new object[] { db.Name });
					flag = false;
				}
				else
				{
					bool flag2 = bool.Parse(databaseInformation);
					ULS.SendTraceTag(36546497U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Flag AutoBreakODBDocLibRoleInheritance set to [{1}] in content database: [{0}], returning", new object[] { db.Name, flag2 });
					flag = flag2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36546498U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Unable to get Flag AutoBreakODBDocLibRoleInheritance in content database: [{0}], exception [{1}] - skipping", new object[] { db.Name, ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600633E RID: 25406 RVA: 0x002EAE60 File Offset: 0x002E9060
		private bool FindAndFix_RoleInheritance(SPContentDatabase db, SPSite odbSite, Guid siteId, SPList docLib)
		{
			if (db == null)
			{
				throw new ArgumentNullException("db");
			}
			if (odbSite == null)
			{
				throw new ArgumentNullException("odbSite");
			}
			if (docLib == null)
			{
				throw new ArgumentNullException("docLib");
			}
			if (docLib.HasUniqueRoleAssignments)
			{
				ULS.SendTraceTag(36546499U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "FindAndFix_RoleInheritance: ODB DocLib already has unique role assignments, hence no-op for content database: [{0}], SiteId: [{1}]", new object[]
				{
					db.Name,
					siteId.ToString()
				});
				return false;
			}
			ULS.SendTraceTag(36546500U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: ODB DocLib does NOT have unique role assignments, hence MUST BREAK inheritance in content database: [{0}], SiteId: [{1}]", new object[]
			{
				db.Name,
				siteId.ToString()
			});
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("database", db.Name.ToString());
			dictionary.Add("subscriptionId", odbSite.SiteSubscription.Id.Id.ToString());
			dictionary.Add("siteId", siteId.ToString());
			dictionary.Add("siteUrl", odbSite.Url);
			dictionary.Add("lastModified", odbSite.LastContentModifiedDate.ToString());
			dictionary.Add("created", odbSite.RootWeb.Created.ToString());
			dictionary.Add("webTemplate", odbSite.RootWeb.WebTemplate);
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor(SPOperationId.SiteProvisioning_BreakRoleInheritance_AutoFind.ToString(), TaggingUtilities.ReserveTag(36546501U), TaggingUtilities.ReserveTag(36546502U), TaggingUtilities.ReserveTag(36546503U), SPComponentId.SiteProvisioning, SPFeatureId.SiteProvisioning_ODBMaintenance, SPOperationId.SiteProvisioning_BreakRoleInheritance_AutoFind, SPLogType.Engagement, null))
			{
				spreliabilityMonitor.Success(dictionary);
			}
			if (!this.ShouldFixRoleInheritance(db))
			{
				return false;
			}
			using (SPReliabilityMonitor spreliabilityMonitor2 = new SPReliabilityMonitor(SPOperationId.SiteProvisioning_BreakRoleInheritance_AutoFind.ToString(), TaggingUtilities.ReserveTag(36546504U), TaggingUtilities.ReserveTag(36546505U), TaggingUtilities.ReserveTag(36546506U), SPComponentId.SiteProvisioning, SPFeatureId.SiteProvisioning_ODBMaintenance, SPOperationId.SiteProvisioning_BreakRoleInheritance_AutoBreak, SPLogType.Engagement, null))
			{
				try
				{
					ULS.SendTraceTag(36546507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FindAndFix_RoleInheritance: READY TO BREAK inheritance of ODBDocLib in content database: [{0}], SiteId: [{1}]", new object[]
					{
						db.Name,
						siteId.ToString()
					});
					docLib.BreakRoleInheritance(false);
					ULS.SendTraceTag(36546508U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: SUCCESSFULLY BROKE inheritance of ODBDocLib in content database: [{0}], SiteId: [{1}]", new object[]
					{
						db.Name,
						siteId.ToString()
					});
					ULS.SendTraceTag(36739087U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FindAndFix_RoleInheritance: READY TO REMOVE role assignments for ODBDocLib in content database: [{0}], SiteId: [{1}]", new object[]
					{
						db.Name,
						siteId.ToString()
					});
					SPRoleAssignmentCollection roleAssignments = docLib.RoleAssignments;
					while (roleAssignments.Count > 0)
					{
						roleAssignments.Remove(0);
					}
					ULS.SendTraceTag(36739088U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: SUCCESSFULLY REMOVED role assignments for ODBDocLib in content database: [{0}], SiteId: [{1}]", new object[]
					{
						db.Name,
						siteId.ToString()
					});
					SPUser spuser = SPAllUserClaimProvider.EveryoneExceptExternalUsersClaim(odbSite.RootWeb);
					SPRoleAssignment sproleAssignment = ((spuser == null) ? null : new SPRoleAssignment(spuser));
					string text = "";
					if (spuser != null && sproleAssignment != null)
					{
						SPRoleDefinition byType = odbSite.RootWeb.RoleDefinitions.GetByType(SPRoleType.Guest);
						sproleAssignment.RoleDefinitionBindings.AddInternal(byType);
						ULS.SendTraceTag(36546509U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FindAndFix_RoleInheritance: READY TO UPDATE role assignments of ODBDocLib in content database: [{0}], SiteId: [{1}]", new object[]
						{
							db.Name,
							siteId.ToString()
						});
						docLib.RoleAssignments.AddToCurrentScopeOnlyWithGuest(sproleAssignment);
						ULS.SendTraceTag(36546510U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: SUCCESSFULLY UPDATED role assignments of ODBDocLib in content database: [{0}], SiteId: [{1}]", new object[]
						{
							db.Name,
							siteId.ToString()
						});
					}
					else
					{
						text = string.Format("FindAndFix_RoleInheritance: WARNING: SKIPPING EEEU guest assignment since userEEEU is NULL or raEEEU is NULL for of ODBDocLib in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
						ULS.SendTraceTag(36546511U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
					}
					ULS.SendTraceTag(36546512U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FindAndFix_RoleInheritance: READY TO UPDATE ODBDocLib in content database: [{0}], SiteId: [{1}]", new object[]
					{
						db.Name,
						siteId.ToString()
					});
					docLib.Update();
					ULS.SendTraceTag(36546513U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: SUCCESSFULLY UPDATED ODBDocLib in content database: [{0}], SiteId: [{1}]", new object[]
					{
						db.Name,
						siteId.ToString()
					});
					if (spuser == null || sproleAssignment == null)
					{
						spreliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(36546514U), text, dictionary);
					}
					else
					{
						spreliabilityMonitor2.Success(dictionary);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36546515U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: Ignoring error processing odbSite in content database: [{0}], SiteId: [{1}], Exception: [{2}]", new object[]
					{
						db.Name,
						siteId.ToString(),
						ex
					});
					spreliabilityMonitor2.UnexpectedFailure(ex, dictionary);
				}
			}
			return true;
		}

		// Token: 0x04003B54 RID: 15188
		internal const string DefaultName = "job-odb-maintenance-tasks";

		// Token: 0x04003B55 RID: 15189
		private const int c_refreshIntervalInDays = 90;

		// Token: 0x04003B56 RID: 15190
		private const string c_RunODBMaintenanceTasks = "RunODBMaintenanceTasks";

		// Token: 0x04003B57 RID: 15191
		private const string c_AutoBreakODBDocLibRoleInheritance = "AutoBreakODBDocLibRoleInheritance";
	}
}
