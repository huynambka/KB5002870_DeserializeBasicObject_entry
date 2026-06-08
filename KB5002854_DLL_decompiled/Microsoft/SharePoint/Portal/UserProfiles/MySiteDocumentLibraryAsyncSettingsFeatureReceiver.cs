using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySiteDocumentLibraryAsyncSettingsFeatureReceiver : SPFeatureReceiver
{
	private const int MySiteWebTemplateID = 21;

	private static readonly string dependentSiteFeatureID = "E9C0FF81-D821-4771-8B4C-246AA7E5E9EB";

	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		try
		{
			ULS.SendTraceTag(19251789u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.FeatureActivated: Activating My Site Document Library Async Settings Feature");
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			SPWeb rootWeb = val.RootWeb;
			Guid guid = new Guid(dependentSiteFeatureID);
			if (val.Features[guid] == null)
			{
				throw new InvalidOperationException("Dependent Feature MySiteDocumentLibrary is Not Activated!!");
			}
			if (rootWeb == null)
			{
				throw new InvalidOperationException("Feature has no parent.");
			}
			if (rootWeb.WebTemplateId != 21)
			{
				throw new InvalidOperationException("Not a personal site.");
			}
			SPList mySiteDocumentLibrary = MySiteDocumentLibraryUtil.GetMySiteDocumentLibrary(rootWeb);
			if (mySiteDocumentLibrary == null)
			{
				throw new ArgumentNullException("myDocLib");
			}
			SetEveryoneExceptExternalUsersACL(rootWeb, mySiteDocumentLibrary);
			MySiteDocumentLibraryAsyncSettingsUpgrader.DoMySiteDocumentLibrary_EnsureOneNoteItemEventReceiver(rootWeb.Site, Log);
			MySiteDocumentLibrarySharingFeedEventReceiver.RegisterEventReceiver(rootWeb);
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MoveODBPostProvTaskToAsync);
			if (flag)
			{
				ULS.SendTraceTag(20522334u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "[MySiteDocumentLibraryAsyncSettingsFeatureReceiver]: Async PostProv Triggered!  MoveODBPostProvTaskToAsync = [{0}]!", flag);
				RunODBPostProvisioningTasks(val);
				ULS.SendTraceTag(20522335u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "[MySiteDocumentLibraryAsyncSettingsFeatureReceiver]: Async PostProv COMPLETE! ");
			}
			else
			{
				ULS.SendTraceTag(20522336u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "[MySiteDocumentLibraryAsyncSettingsFeatureReceiver]: Async PostProv NOT Triggered!  MoveODBPostProvTaskToAsync = [{0}]!", flag);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19251790u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.FeatureActivated:Exception", ex.ToString());
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(19251791u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.FeatureDeactivating: Deactivating My Site Document Library Async Settings Feature");
	}

	private void SetEveryoneExceptExternalUsersACL(SPWeb web, SPList myDocLib)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (myDocLib == null)
		{
			throw new ArgumentNullException("myDocLib");
		}
		Log.InfoTag(19251792u, "Begin SetEveryoneExceptExternalUsersACL [SPWeb Url=" + web.Url + "]");
		try
		{
			MySiteDocumentLibraryUtil.EnsureSharedWithEveryoneFolder(myDocLib);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.StopProvisioningSharedWithEveryoneFolder))
			{
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharedWithEveryoneFolderProvisioningDecision", TaggingUtilities.ReserveTag(19251793u), TaggingUtilities.ReserveTag(19251794u), TaggingUtilities.ReserveTag(19251795u), (SPLogType)0);
				try
				{
					SPSite site = web.Site;
					if (site != null && !SPCollaborationTypesHelper.GetProvisionSharedWithEveryoneFolderSetting(site.SiteSubscription))
					{
						using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("DoNotProvisionSharedWithEveryoneFolder", TaggingUtilities.ReserveTag(19251796u), TaggingUtilities.ReserveTag(19251797u), TaggingUtilities.ReserveTag(19251798u), (SPLogType)0);
						try
						{
							MySiteDocumentLibraryUtil.DeleteSharedWithEveryoneFolder(myDocLib);
							sPReliabilityMonitor2.Success();
						}
						catch (Exception ex)
						{
							sPReliabilityMonitor2.UnexpectedFailure(ex);
							throw;
						}
					}
					sPReliabilityMonitor.Success();
				}
				catch (Exception ex2)
				{
					sPReliabilityMonitor.UnexpectedFailure(ex2);
					throw;
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(19251799u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.SetEveryoneExceptExternalUsersACL:EnsureSharedWithEveryoneFolder:Exception", ex3.ToString());
			throw;
		}
		Log.InfoTag(19251800u, "End SetEveryoneExceptExternalUsersACL [SPWeb Url=" + web.Url + "]");
	}

	private static bool AllowMediaEventReceiver()
	{
		return !SPKillSwitch.IsActivated(new Guid("7937FF57-4DDF-4E5D-B4BF-8C807D6122DF"), "10/6/2016", "MySiteDocLibMediaEventReceiver");
	}

	private void RunODBPostProvisioningTasks(SPSite personalSite)
	{
		if (personalSite == null)
		{
			ULS.SendTraceTag(20522337u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.RunODBPostProvisioningTasks: PersonalSite param is NULL.  SKIPPING RunODBPostProvisioningTasks!");
			return;
		}
		try
		{
			ULS.SendTraceTag(20522338u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.RunODBPostProvisioningTasks: Starting ODBPostProvisioningTasks for Site ID [{0}]", personalSite.ID.ToString());
			UserProfile userProfile = GetUserProfile(personalSite);
			SPWeb rootWeb = personalSite.RootWeb;
			PersonalSiteConfiguration personalSiteConfiguration = MySiteInstantiationManager.InitPersonalSiteConfiguration(userProfile);
			string errMsg = string.Empty;
			if (!MySiteAsyncPostProvTasksPreCheck(personalSite, rootWeb, userProfile, out errMsg))
			{
				ULS.SendTraceTag(20522339u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.MySiteAsyncPostProvTasksPreCheck: {0}.  CANNOT PROCEED with ODBAsyncPostProvTasks.", errMsg);
				return;
			}
			AddAlternateMultiLogInToAdminRole(personalSite, rootWeb, userProfile);
			AddSecondaryAdmin(personalSite, rootWeb, userProfile);
			AddTenantAdminAsAdminToPersonalSite(personalSite, rootWeb, userProfile, onlyIfGuestUser: true);
			AddUsersToReaderRole(personalSite, rootWeb, userProfile, personalSiteConfiguration);
			AddRootWebProperties(personalSite, rootWeb, userProfile);
			UpdateFeedIdentifier(personalSite, rootWeb, userProfile);
			UpdateStorageQuota(personalSite, rootWeb, userProfile);
			SetDefaultDocLibToDeletedIfUserAccessIsBlocked(personalSite, rootWeb, userProfile);
			try
			{
				rootWeb.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20522368u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.RunODBPostProvisioningTasks: Failed to commit changes to the SPWeb object. Exception: [{0}]", ex.ToString());
			}
			DeleteNonAdminRolesFromPersonalDocLib(personalSite, rootWeb, userProfile);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(20522369u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.RunODBPostProvisioningTasks: Exception hit while executing RunODBPostProvisioningTasks!  Details [{0}]", ex2.ToString());
		}
		ULS.SendTraceTag(20522370u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.RunODBPostProvisioningTasks: COMPLETED ODBPostProvisioningTasks for Site ID [{0}]", personalSite.ID.ToString());
	}

	private UserProfile GetUserProfile(SPSite personalSite)
	{
		UserProfile result = null;
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(personalSite);
			UserProfileManager userProfileManager = new UserProfileManager(context);
			result = userProfileManager.GetUserProfile(personalSite.OwnerLoginName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20522371u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.GetUserProfile: Exception hit while getting the UserProfile for {0}  Details [{1}]", personalSite.OwnerLoginName, ex.ToString());
		}
		return result;
	}

	private bool MySiteAsyncPostProvTasksPreCheck(SPSite personalSite, SPWeb spRootWeb, UserProfile profile, out string errMsg)
	{
		bool flag = true;
		errMsg = string.Empty;
		if (personalSite == null)
		{
			flag = false;
			errMsg = "PersonalSite Param is NULL!";
		}
		else if (spRootWeb == null)
		{
			flag = false;
			errMsg = "spRootWeb Param is NULL!";
		}
		else if (profile == null)
		{
			flag = false;
			errMsg = "profile Param is NULL!";
		}
		if (flag)
		{
			ULS.SendTraceTag(20522372u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.MySiteAsyncPostProvTasksPreCheck: PASSED!");
		}
		else
		{
			ULS.SendTraceTag(20522373u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.MySiteAsyncPostProvTasksPreCheck: FAILED! Some critical parameters are NULL [{0}]", errMsg);
		}
		return flag;
	}

	private bool AddAlternateMultiLogInToAdminRole(SPSite personalSite, SPWeb spRootWeb, UserProfile profile)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		bool result = false;
		string errMsg = string.Empty;
		if (!CheckPostProvParams(personalSite, spRootWeb, profile, out errMsg))
		{
			ULS.SendTraceTag(20522374u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddAlternateMultiLogInToAdminRole: CANNOT START AddAlternateMultiLogInToAdminRole.  [{0}].", errMsg);
			return result;
		}
		ULS.SendTraceTag(20522375u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddAlternateMultiLogInToAdminRole: STARTED.");
		try
		{
			string text = spRootWeb.AllProperties["vti_associateownergroup"] as string;
			SPGroup val = null;
			if (!string.IsNullOrEmpty(text))
			{
				int num = int.Parse(text, CultureInfo.InvariantCulture);
				val = spRootWeb.SiteGroups.GetByID(num);
			}
			SPRoleDefinition byType = spRootWeb.RoleDefinitions.GetByType((SPRoleType)5);
			string[] multiloginAccounts = profile.MultiloginAccounts;
			if (multiloginAccounts != null)
			{
				string[] array = multiloginAccounts;
				foreach (string text2 in array)
				{
					try
					{
						if (val == null)
						{
							SPRoleAssignment val2 = new SPRoleAssignment(text2, (string)null, (string)null, (string)null);
							val2.RoleDefinitionBindings.Add(byType);
							((SPSecurableObject)spRootWeb).RoleAssignments.Add(val2);
						}
						else
						{
							val.AddUser(text2, (string)null, (string)null, (string)null);
						}
						ULS.SendTraceTag(20522376u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddAlternateMultiLogInToAdminRole: Added user [{0}] to Admin Role!", text2);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20522377u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.MySiteAsyncPostProvTasksPreCheck: Ignored one invalid user for the personal site owner ({0}): {1}.", text2, ex.ToString());
					}
				}
			}
			result = true;
			ULS.SendTraceTag(20522378u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.MySiteAsyncPostProvTasksPreCheck: COMPLETED for SiteId [{0}].", personalSite.ID);
		}
		catch (Exception ex2)
		{
			result = false;
			ULS.SendTraceTag(20522379u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.MySiteAsyncPostProvTasksPreCheck: FAILURE to add alternate multilogin users to the Administrators Role to SiteId [{0}].  Details: [{1}].", personalSite.ID, ex2.ToString());
		}
		return result;
	}

	private bool AddSecondaryAdmin(SPSite personalSite, SPWeb spRootWeb, UserProfile profile)
	{
		bool result = false;
		string errMsg = string.Empty;
		if (!CheckPostProvParams(personalSite, spRootWeb, profile, out errMsg))
		{
			ULS.SendTraceTag(20522380u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddSecondaryAdmin: CANNOT START AddSecondaryAdmin.  [{0}].", errMsg);
			return result;
		}
		ULS.SendTraceTag(20522381u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddSecondaryAdmin: STARTED.");
		bool flag = false;
		string empty = string.Empty;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MySiteSecondaryAdmin))
		{
			try
			{
				UserProfileManager userProfileManager = profile.UserProfileManager;
				flag = userProfileManager.UserProfileApplicationProxy.GetSecondaryMySiteAdminEnabled(userProfileManager.PartitionID);
				empty = userProfileManager.UserProfileApplicationProxy.GetSecondaryMySiteAdmin(userProfileManager.PartitionID);
				if (flag && !string.IsNullOrEmpty(empty))
				{
					SPUser val = spRootWeb.EnsureUser(empty);
					if (val != null)
					{
						val.IsSiteAdmin = true;
						val.Update();
					}
				}
				result = true;
				ULS.SendTraceTag(20522382u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddSecondaryAdmin: COMPLETED: Added to add Secondary Admin to SiteId [{0}].", personalSite.ID);
			}
			catch (Exception ex)
			{
				result = false;
				ULS.SendTraceTag(20522383u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddSecondaryAdmin: Failed to add Secondary Admin to SiteId [{0}].  Details: [{1}].", personalSite.ID, ex.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(20522384u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddSecondaryAdmin:ExpFeatureId.MySiteSecondaryAdmin is NOT ENABLED.  Skipping.", personalSite.ID);
		}
		return result;
	}

	private bool AddTenantAdminAsAdminToPersonalSite(SPSite site, SPWeb spRootWeb, UserProfile profile, bool onlyIfGuestUser)
	{
		bool result = false;
		string errMsg = string.Empty;
		if (!CheckPostProvParams(site, spRootWeb, profile, out errMsg))
		{
			ULS.SendTraceTag(20522385u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddTenantAdminAsAdminToPersonalSite: CANNOT START AddTenantAdminAsAdminToPersonalSite.  [{0}].", errMsg);
			return result;
		}
		ULS.SendTraceTag(20522386u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddTenantAdminAsAdminToPersonalSite: STARTED.");
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOneDriveForGuestUsers))
		{
			try
			{
				SPUser val = site.RootWeb.EnsureUser(profile.AccountName);
				if (!onlyIfGuestUser || val.IsShareByEmailGuestUser)
				{
					string tenantAdminLoginName = GetTenantAdminLoginName(site);
					SPUser val2 = site.RootWeb.EnsureUser(tenantAdminLoginName);
					if (val2 == null)
					{
						throw new Exception("Failed to get SPUser object for TenantAdmin");
					}
					if (!val2.IsSiteAdmin)
					{
						val2.IsSiteAdmin = true;
						val2.Update();
						ULS.SendTraceTag(20522387u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddTenantAdminAsAdminToPersonalSite: Added tenant admin as site admin to onedrive site: {0}", site.Url);
					}
					else
					{
						ULS.SendTraceTag(20522388u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddTenantAdminAsAdminToPersonalSite: Tenant admin is already site admin to onedrive site: {0}", site.Url);
					}
				}
				result = true;
				ULS.SendTraceTag(20522389u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddTenantAdminAsAdminToPersonalSite: COMPLETED for onedrive site: {0}.", site.Url);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20522390u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Unexpected, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddTenantAdminAsAdminToPersonalSite: Failed to add Tenant Admin to Site [{0}].  Details: [{1}].", site.Url, ex.ToString());
			}
		}
		else
		{
			result = false;
			ULS.SendTraceTag(20522391u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddTenantAdminAsAdminToPersonalSite: AuthZenOneDriveForGuestUsers is OFF.  NOT proceeding with adding the TenantAdmin as an Admin to Personal Site with site=[{0}]", site.Url);
		}
		return result;
	}

	private bool AddUsersToReaderRole(SPSite personalSite, SPWeb spRootWeb, UserProfile profile, PersonalSiteConfiguration personalSiteConfiguration)
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		bool result = false;
		string errMsg = string.Empty;
		bool flag = CheckPostProvParams(personalSite, spRootWeb, profile, out errMsg);
		if (personalSiteConfiguration == null)
		{
			flag = false;
			errMsg = "PersonalSiteConfiguration Param is NULL!";
		}
		if (!flag)
		{
			ULS.SendTraceTag(20522392u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddUsersToReaderRole: CANNOT START AddUsersToReaderRole.  [{0}].", errMsg);
			return result;
		}
		ULS.SendTraceTag(20522393u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddUsersToReaderRole: STARTED.");
		try
		{
			string text = spRootWeb.AllProperties["vti_associatevisitorgroup"] as string;
			SPGroup val = null;
			if (!string.IsNullOrEmpty(text))
			{
				int num = int.Parse(text, CultureInfo.InvariantCulture);
				val = spRootWeb.SiteGroups.GetByID(num);
			}
			SPRoleDefinition byType = spRootWeb.RoleDefinitions.GetByType((SPRoleType)2);
			bool flag2 = !spRootWeb.Site.WebApplication.UseClaimsAuthentication;
			string[] array = personalSiteConfiguration.PersonalSiteReaders.Split(DS.GetAccountDelimiters(), StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				try
				{
					string text3 = text2;
					if (flag2 && SPClaimProviderManager.IsEncodedClaim(text3))
					{
						try
						{
							text3 = SPClaimProviderManager.Local.ConvertClaimToIdentifier(text3);
						}
						catch (ArgumentException)
						{
							ULS.SendTraceTag(20522394u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings: MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddUsersToReaderRole: Ignored one non-Windows identity claim user '{0}' for the personal site reader.", text3);
							goto end_IL_00e7;
						}
					}
					if (val == null)
					{
						SPRoleAssignment val2 = new SPRoleAssignment(text3, (string)null, (string)null, (string)null);
						val2.RoleDefinitionBindings.Add(byType);
						((SPSecurableObject)spRootWeb).RoleAssignments.Add(val2);
					}
					else
					{
						val.AddUser(text3, (string)null, (string)null, (string)null);
					}
					end_IL_00e7:;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20522395u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddUsersToReaderRole: Ignored one invalid user for the personal site reader ({0}): {1}.", text2, ex2.ToString());
				}
			}
			result = true;
			ULS.SendTraceTag(20522396u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddUsersToReaderRole: COMPLETED.");
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(20522397u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddUsersToReaderRole: Failed to add default users to the Reader Role. Exception: {0}", ex3.ToString());
		}
		return result;
	}

	private bool DeleteNonAdminRolesFromPersonalDocLib(SPSite personalSite, SPWeb spRootWeb, UserProfile profile)
	{
		bool result = false;
		string errMsg = string.Empty;
		if (!CheckPostProvParams(personalSite, spRootWeb, profile, out errMsg))
		{
			ULS.SendTraceTag(20522398u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.DeleteNonAdminRolesFromPersonalDocLib: CANNOT START DeleteNonAdminRolesFromPersonalDocLib.  [{0}].", errMsg);
			return result;
		}
		ULS.SendTraceTag(20522399u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.DeleteNonAdminRolesFromPersonalDocLib: STARTED.");
		try
		{
			SPList mySiteDocumentLibrary = MySiteDocumentLibraryUtil.GetMySiteDocumentLibrary(spRootWeb);
			if (mySiteDocumentLibrary != null)
			{
				ULS.SendTraceTag(20817814u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.DeleteNonAdminRolesFromPersonalDocLib: Found the MySite Document List.   Ready to break inheritance.");
				RemovePermissionsFromList(mySiteDocumentLibrary);
			}
			else
			{
				ULS.SendTraceTag(20817815u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.High, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.DeleteNonAdminRolesFromPersonalDocLib:  DID NOT FIND the MySite Document List.   Skipping to break inheritance.");
			}
			result = true;
			ULS.SendTraceTag(20522400u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.DeleteNonAdminRolesFromPersonalDocLib: COMPLETED deleting non-admin users from Personal Documents Library.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20522401u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.DeleteNonAdminRolesFromPersonalDocLib: Failed to delete Non-Admin roles from Personal Documents Library. Exception: {0}", ex.ToString());
		}
		return result;
	}

	private void SetDefaultDocLibToDeletedIfUserAccessIsBlocked(SPSite personalSite, SPWeb spRootWeb, UserProfile profile)
	{
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.BlockOdbAccessSetting))
		{
			return;
		}
		if (spRootWeb == null)
		{
			ULS.SendTraceTag(33629261u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.UpdateHiddenAndReadOnlyUIProperty: CANNOT START AddRootWebProperties.  [spRootWeb is null].");
			return;
		}
		if (profile == null)
		{
			ULS.SendTraceTag(33629262u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.UpdateHiddenAndReadOnlyUIProperty: CANNOT START AddRootWebProperties.  [profile is null].");
			return;
		}
		try
		{
			SPList mySiteDocumentLibrary = MySiteDocumentLibraryUtil.GetMySiteDocumentLibrary(spRootWeb);
			if (mySiteDocumentLibrary == null)
			{
				ULS.SendTraceTag(33629263u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.UpdateHiddenAndReadOnlyUIProperty: CANNOT START AddRootWebProperties.  [myDocLib is null].");
			}
			else
			{
				MySiteDocumentLibraryUtil.SetMySiteDocumentLibraryToDeletedIfNeeded(mySiteDocumentLibrary, profile);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33629264u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.UpdateHiddenAndReadOnlyUIProperty: FAILed for site [{0}]. Exception: [{1}]", personalSite.ID, ex.ToString());
		}
	}

	private bool AddRootWebProperties(SPSite personalSite, SPWeb spRootWeb, UserProfile profile)
	{
		bool result = false;
		string errMsg = string.Empty;
		if (!CheckPostProvParams(personalSite, spRootWeb, profile, out errMsg))
		{
			ULS.SendTraceTag(20522402u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddRootWebProperties: CANNOT START AddRootWebProperties.  [{0}].", errMsg);
			return result;
		}
		ULS.SendTraceTag(20522403u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddRootWebProperties: STARTED.");
		try
		{
			((StringDictionary)(object)spRootWeb.Properties)["noindex"] = "enumerate";
			((StringDictionary)(object)spRootWeb.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:UserProfile_GUID"] = profile.m_Guid.ToString();
			spRootWeb.Properties.Update();
			result = true;
			ULS.SendTraceTag(20522432u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddRootWebProperties: COMPLETED for site [{0}].", personalSite.ID);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20522433u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.AddRootWebProperties: FAILed for site [{0}]. Exception: [{1}]", personalSite.ID, ex.ToString());
		}
		return result;
	}

	private bool UpdateFeedIdentifier(SPSite personalSite, SPWeb spRootWeb, UserProfile profile)
	{
		bool result = false;
		string errMsg = string.Empty;
		if (!CheckPostProvParams(personalSite, spRootWeb, profile, out errMsg))
		{
			ULS.SendTraceTag(20522434u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.UpdateFeedIdentifier: CANNOT START UpdateFeedIdentifier.  [{0}].", errMsg);
			return result;
		}
		ULS.SendTraceTag(20522435u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.UpdateFeedIdentifier: STARTED.");
		try
		{
			if (personalSite.Features[FeatureIds.MySiteSocialDeployment] != null)
			{
				profile.UpdateFeedIdentifier(spRootWeb);
			}
			result = true;
			ULS.SendTraceTag(20522436u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.UpdateFeedIdentifier: COMPLETED for site [{0}].", personalSite.ID);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20522437u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.UpdateFeedIdentifier: FAILed for site [{0}]. Exception: [{1}]", personalSite.ID, ex.ToString());
		}
		return result;
	}

	private bool UpdateStorageQuota(SPSite personalSite, SPWeb spRootWeb, UserProfile profile)
	{
		bool result = false;
		string errMsg = string.Empty;
		if (!CheckPostProvParams(personalSite, spRootWeb, profile, out errMsg))
		{
			ULS.SendTraceTag(20795471u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.UpdateStorageQuota: CANNOT START UpdateStorageQuota.  [{0}].", errMsg);
			return result;
		}
		ULS.SendTraceTag(20795472u, ULSCat.msoulscat_SiteProvisioning, ULSTraceLevel.Medium, "MySiteDocLibAsyncSettings:MySiteDocumentLibraryAsyncSettingsFeatureReceiver.UpdateStorageQuota: STARTED.");
		return result;
	}

	private bool CheckPostProvParams(SPSite personalSite, SPWeb spRootWeb, UserProfile profile, out string errMsg)
	{
		bool result = true;
		errMsg = string.Empty;
		if (personalSite == null)
		{
			result = false;
			errMsg = "PersonalSite Param is NULL!";
		}
		else if (spRootWeb == null)
		{
			result = false;
			errMsg = "spRootWeb Param is NULL!";
		}
		else if (profile == null)
		{
			result = false;
			errMsg = "profile Param is NULL!";
		}
		return result;
	}

	private void RemovePermissionsFromList(SPList list)
	{
		if (list == null)
		{
			return;
		}
		try
		{
			((SPSecurableObject)list).BreakRoleInheritance(false);
			ULS.SendTraceTag(20817816u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.High, "[MySiteDocumentLibraryAsyncSettingsFeatureReceiver]::RemovePermissionsFromList: SUCCESSFUL to break role inheritance for list [{0}].", list.Title);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20817817u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.High, "[MySiteDocumentLibraryAsyncSettingsFeatureReceiver]::RemovePermissionsFromList: FAILED to break role inheritance for list [{0}]. Exception: [{1}]", list.Title, ex.ToString());
			throw;
		}
		try
		{
			SPRoleAssignmentCollection roleAssignments = ((SPSecurableObject)list).RoleAssignments;
			while (((SPBaseCollection)roleAssignments).Count > 0)
			{
				roleAssignments.Remove(0);
			}
			list.Update();
			ULS.SendTraceTag(20817818u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.High, "[MySiteDocumentLibraryAsyncSettingsFeatureReceiver]::RemovePermissionsFromList: SUCCESSFUL to remove role assignments for list [{0}].", list.Title);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(20817819u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.High, "[MySiteDocumentLibraryAsyncSettingsFeatureReceiver]::RemovePermissionsFromList: FAILED to remove role assignments for list [{0}]. Exception: [{1}]", list.Title, ex2.ToString());
			throw;
		}
	}

	private string GetTenantAdminLoginName(SPSite rootSite)
	{
		if (rootSite.SiteSubscription == null)
		{
			throw new NotSupportedException("This method is not supported at this time.");
		}
		throw new NotSupportedException("This method is not supported at this time.");
	}
}
