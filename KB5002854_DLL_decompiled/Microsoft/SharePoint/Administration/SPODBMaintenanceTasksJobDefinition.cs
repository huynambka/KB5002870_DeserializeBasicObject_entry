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

namespace Microsoft.SharePoint.Administration;

[Guid("93674cee-14c3-42fd-a081-d2300365f3b4")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPODBMaintenanceTasksJobDefinition : SPSiteQuerySitesJobDefinition
{
	internal const string DefaultName = "job-odb-maintenance-tasks";

	private const int c_refreshIntervalInDays = 90;

	private const string c_RunODBMaintenanceTasks = "RunODBMaintenanceTasks";

	private const string c_AutoBreakODBDocLibRoleInheritance = "AutoBreakODBDocLibRoleInheritance";

	public override string DisplayName => SPResource.GetString("TimerJobTitleODBMaintenanceTasks");

	public override string Description => SPResource.GetString("TimerJobDescriptionODBMaintenanceTasks");

	public override string JobName => "RunODBMaintenanceTasks";

	public override bool UseHighAvailabilityLock => true;

	public override int RefreshInternalInDays => 90;

	public override bool EnableBackup => true;

	public SPODBMaintenanceTasksJobDefinition()
	{
	}

	public SPODBMaintenanceTasksJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override bool ProcessSite(SPContentDatabase db, Guid siteId, SPJobState jobState)
	{
		if (!FlightEnabled(db))
		{
			return true;
		}
		try
		{
			using SPSite sPSite = new SPSite(siteId);
			if (sPSite == null || sPSite.RootWeb == null || !sPSite.RootWeb.Provisioned)
			{
				ULS.SendTraceTag(36546460u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Empty/Unprovisioned Site or RootWeb when processing ODB in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
				return true;
			}
			if (sPSite.RootWeb.WebTemplateId != 21)
			{
				ULS.SendTraceTag(36546461u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: RootWeb templateId [{2}] is NOT MySitePersonalWebTemplate when processing ODB in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString(), sPSite.RootWeb.WebTemplateId);
				return true;
			}
			SPList sPList = sPSite.RootWeb.DefaultDocumentLibrary();
			if (sPList == null)
			{
				ULS.SendTraceTag(36546462u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Empty DocLib when processing ODB in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
				return true;
			}
			if (sPList.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
			{
				ULS.SendTraceTag(36546463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: DocLib BaseTemplate [{2}] is NOT MySiteDocumentLibrary when processing ODB in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString(), sPSite.RootWeb.WebTemplateId);
				return true;
			}
			FindAndFix_RoleInheritance(db, sPSite, siteId, sPList);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36546464u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Ignoring error processing odbSite in content database: [{0}], SiteId: [{1}], Exception: [{2}]", db.Name, siteId.ToString(), ex);
		}
		return true;
	}

	public override void ModifySiteQuery(SPSiteQuery query)
	{
		query.TemplateId = 21;
	}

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
		Guid id = new Guid("0c3e21e5-ef2b-4a59-a759-4c0067a360e6");
		if (!SPKillSwitch.IsActivated(id, "4/16/2018", "odbMaintenanceJobKS"))
		{
			return true;
		}
		try
		{
			string databaseInformation = db.GetDatabaseInformation("RunODBMaintenanceTasks");
			if (string.IsNullOrEmpty(databaseInformation))
			{
				ULS.SendTraceTag(36546465u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Flag RunODBMaintenanceTasks not set in content database: [{0}], skipping", db.Name);
				return false;
			}
			bool flag = bool.Parse(databaseInformation);
			ULS.SendTraceTag(36546466u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Flag RunODBMaintenanceTasks set to [{1}] in content database: [{0}], returning", db.Name, flag);
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36546467u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Unable to get Flag RunODBMaintenanceTasks in content database: [{0}], exception [{1}] - skipping", db.Name, ex);
			return false;
		}
	}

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
		try
		{
			string databaseInformation = db.GetDatabaseInformation("AutoBreakODBDocLibRoleInheritance");
			if (string.IsNullOrEmpty(databaseInformation))
			{
				ULS.SendTraceTag(36546496u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Flag AutoBreakODBDocLibRoleInheritance not set in content database: [{0}], skipping", db.Name);
				return false;
			}
			bool flag = bool.Parse(databaseInformation);
			ULS.SendTraceTag(36546497u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Flag AutoBreakODBDocLibRoleInheritance set to [{1}] in content database: [{0}], returning", db.Name, flag);
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36546498u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBreakRoleInheritanceOnODBDocLib.ProcessSite: Unable to get Flag AutoBreakODBDocLibRoleInheritance in content database: [{0}], exception [{1}] - skipping", db.Name, ex);
			return false;
		}
	}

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
			ULS.SendTraceTag(36546499u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "FindAndFix_RoleInheritance: ODB DocLib already has unique role assignments, hence no-op for content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
			return false;
		}
		ULS.SendTraceTag(36546500u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: ODB DocLib does NOT have unique role assignments, hence MUST BREAK inheritance in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("database", db.Name.ToString());
		dictionary.Add("subscriptionId", odbSite.SiteSubscription.Id.Id.ToString());
		dictionary.Add("siteId", siteId.ToString());
		dictionary.Add("siteUrl", odbSite.Url);
		dictionary.Add("lastModified", odbSite.LastContentModifiedDate.ToString());
		dictionary.Add("created", odbSite.RootWeb.Created.ToString());
		dictionary.Add("webTemplate", odbSite.RootWeb.WebTemplate);
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(SPOperationId.SiteProvisioning_BreakRoleInheritance_AutoFind.ToString(), TaggingUtilities.ReserveTag(36546501u), TaggingUtilities.ReserveTag(36546502u), TaggingUtilities.ReserveTag(36546503u), SPComponentId.SiteProvisioning, SPFeatureId.SiteProvisioning_ODBMaintenance, SPOperationId.SiteProvisioning_BreakRoleInheritance_AutoFind))
		{
			sPReliabilityMonitor.Success(dictionary);
		}
		if (!ShouldFixRoleInheritance(db))
		{
			return false;
		}
		using (SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor(SPOperationId.SiteProvisioning_BreakRoleInheritance_AutoFind.ToString(), TaggingUtilities.ReserveTag(36546504u), TaggingUtilities.ReserveTag(36546505u), TaggingUtilities.ReserveTag(36546506u), SPComponentId.SiteProvisioning, SPFeatureId.SiteProvisioning_ODBMaintenance, SPOperationId.SiteProvisioning_BreakRoleInheritance_AutoBreak))
		{
			try
			{
				ULS.SendTraceTag(36546507u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FindAndFix_RoleInheritance: READY TO BREAK inheritance of ODBDocLib in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
				docLib.BreakRoleInheritance(copyRoleAssignments: false);
				ULS.SendTraceTag(36546508u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: SUCCESSFULLY BROKE inheritance of ODBDocLib in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
				ULS.SendTraceTag(36739087u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FindAndFix_RoleInheritance: READY TO REMOVE role assignments for ODBDocLib in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
				SPRoleAssignmentCollection roleAssignments = docLib.RoleAssignments;
				while (roleAssignments.Count > 0)
				{
					roleAssignments.Remove(0);
				}
				ULS.SendTraceTag(36739088u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: SUCCESSFULLY REMOVED role assignments for ODBDocLib in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
				SPUser sPUser = SPAllUserClaimProvider.EveryoneExceptExternalUsersClaim(odbSite.RootWeb);
				SPRoleAssignment sPRoleAssignment = ((sPUser == null) ? null : new SPRoleAssignment(sPUser));
				string text = "";
				if (sPUser != null && sPRoleAssignment != null)
				{
					SPRoleDefinition byType = odbSite.RootWeb.RoleDefinitions.GetByType(SPRoleType.Guest);
					sPRoleAssignment.RoleDefinitionBindings.AddInternal(byType);
					ULS.SendTraceTag(36546509u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FindAndFix_RoleInheritance: READY TO UPDATE role assignments of ODBDocLib in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
					docLib.RoleAssignments.AddToCurrentScopeOnlyWithGuest(sPRoleAssignment);
					ULS.SendTraceTag(36546510u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: SUCCESSFULLY UPDATED role assignments of ODBDocLib in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
				}
				else
				{
					text = $"FindAndFix_RoleInheritance: WARNING: SKIPPING EEEU guest assignment since userEEEU is NULL or raEEEU is NULL for of ODBDocLib in content database: [{db.Name}], SiteId: [{siteId.ToString()}]";
					ULS.SendTraceTag(36546511u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
				}
				ULS.SendTraceTag(36546512u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FindAndFix_RoleInheritance: READY TO UPDATE ODBDocLib in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
				docLib.Update();
				ULS.SendTraceTag(36546513u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: SUCCESSFULLY UPDATED ODBDocLib in content database: [{0}], SiteId: [{1}]", db.Name, siteId.ToString());
				if (sPUser == null || sPRoleAssignment == null)
				{
					sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(36546514u), text, dictionary);
				}
				else
				{
					sPReliabilityMonitor2.Success(dictionary);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36546515u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FindAndFix_RoleInheritance: Ignoring error processing odbSite in content database: [{0}], SiteId: [{1}], Exception: [{2}]", db.Name, siteId.ToString(), ex);
				sPReliabilityMonitor2.UnexpectedFailure(ex, dictionary);
			}
		}
		return true;
	}
}
