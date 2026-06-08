using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class AdminPageNames
{
	internal const string AdminDirectory = "/_admin";

	internal const string AddContentDatabase = "/_admin/newcntdb.aspx";

	internal const string AddIncomingUrl = "/_admin/AddIncomingUrl.aspx";

	internal const string AlternateUrlCollections = "/_admin/AlternateUrlCollections.aspx";

	internal const string ApplicationCreated = "/_admin/applicationcreated.aspx";

	internal const string ApplicationManagement = "/applications.aspx";

	internal const string Apps = "/apps.aspx";

	internal const string AuthenticationProviders = "/_admin/authenticationproviders.aspx";

	internal const string Backup = "/_admin/Backup.aspx";

	internal const string Backups = "/backups.aspx";

	internal const string BackupHistory = "/_admin/BackupHistory.aspx";

	internal const string BackupStatus = "/_admin/BackupStatus.aspx";

	internal const string ConfigAdminVs = "/_admin/configadminvs.aspx";

	internal const string ConfigurationWizards = "/configurationwizards.aspx";

	internal const string ContentDatabaseSettings = "/_admin/oldcntdb.aspx";

	internal const string CreateExternalUrl = "/_admin/CreateExternalUrl.aspx";

	internal const string CreateSite = "/_admin/CreateSite.aspx";

	internal const string DeploySolution = "/_admin/DeploySolution.aspx";

	internal const string Default = "/default.aspx";

	internal const string DspSettings = "/_admin/dspsettings.aspx";

	internal const string EditAccount = "/_admin/EditAccount.aspx";

	internal const string EditOutboundUrls = "/_admin/EditOutboundUrls.aspx";

	internal const string ExtendVs = "/_admin/extendvsoption.aspx";

	internal const string FarmCredMgmt = "/_admin/FarmCredentialManagement.aspx";

	internal const string FarmServers = "/_admin/FarmServers.aspx";

	internal const string FarmServices = "/_admin/FarmServices.aspx";

	internal const string GeneralApplicationSettings = "/generalapplicationsettings.aspx";

	internal const string HomePage = "/default.aspx";

	internal const string JobEdit = "/_admin/JobEdit.aspx";

	internal const string LogUsage = "/_admin/LogUsage.aspx";

	internal const string ManageContentDatabases = "/_admin/cntdbadm.aspx";

	internal const string ManagedAccounts = "/_admin/ManagedAccounts.aspx";

	internal const string ManageWebApplications = "/_admin/WebApplicationList.aspx";

	internal const string Monitoring = "/monitoring.aspx";

	internal const string Owners = "/_admin/owners.aspx";

	internal const string OutboundEmail = "/_admin/globalemailconfig.aspx";

	internal const string PasswordSettings = "/_admin/PasswordSettings.aspx";

	internal const string PatchStatus = "/_admin/PatchStatus.aspx";

	internal const string Policy = "/_admin/policy.aspx";

	internal const string PolicyAnonymous = "/_admin/policyanon.aspx";

	internal const string PolicyRole = "/_admin/policyrole.aspx";

	internal const string PolicyRoles = "/_admin/policyroles.aspx";

	internal const string PolicyUser = "/_admin/policyuser.aspx";

	internal const string RegisterAccount = "/_admin/registeraccount.aspx";

	internal const string RemoveAccount = "/_admin/removeaccount.aspx";

	internal const string Restore = "/_admin/Restore.aspx";

	internal const string RestoreStep3 = "/_admin/RestoreStep3.aspx";

	internal const string RetractSolution = "/_admin/RetractSolution.aspx";

	internal const string RoleConversion = "/_admin/RoleConversion.aspx";

	internal const string Security = "/security.aspx";

	internal const string SelectAlternateUrlCollection = "/_admin/SelectAlternateUrlCollection.aspx";

	internal const string SelectJobDefinition = "/_admin/SelectJobDefinition.aspx";

	internal const string SelectServer = "/_admin/SelectServer.aspx";

	internal const string SelectService = "/_admin/SelectService.aspx";

	internal const string SelectSite = "/_admin/SelectSite.aspx";

	internal const string SelectWeb = "/_admin/SelectWeb.aspx";

	internal const string SelectList = "/_admin/SelectList.aspx";

	internal const string SelectWebApplication = "/_admin/SelectWebApplication.aspx";

	internal const string Server = "/_admin/Server.aspx";

	internal const string ServiceApplications = "/_admin/ServiceApplications.aspx";

	internal const string ServiceApplicationConnect = "/_admin/ServiceApplicationConnect.aspx";

	internal const string ServiceApplicationConnectionDetails = "/_admin/ServiceApplicationConnectionDetails.aspx";

	internal const string ServiceApplicationConnectPopup = "/_admin/ServiceApplicationConnectPopup.aspx";

	internal const string ServiceApplicationDelete = "/_admin/ServiceApplicationDelete.aspx";

	internal const string ServiceApplicationPermissions = "/_admin/ServiceApplicationPermissions.aspx";

	internal const string ServiceApplicationPublish = "/_admin/ServiceApplicationPublish.aspx";

	internal const string ServiceApplicationSelectApplication = "/_admin/SelectApplication.aspx";

	internal const string ServiceJobDefinitions = "/_admin/ServiceJobDefinitions.aspx";

	internal const string ServiceRunningJobs = "/_admin/ServiceRunningJobs.aspx";

	internal const string SiteCreated = "/_admin/SiteCreated.aspx";

	internal const string Solutions = "/_admin/Solutions.aspx";

	internal const string SolutionStatus = "/_admin/SolutionStatus.aspx";

	internal const string StartBackup = "/_admin/StartBackup.aspx";

	internal const string SuccessPopup = "/_admin/SuccessPopup.aspx";

	internal const string SystemSettings = "/systemsettings.aspx";

	internal const string TargetWebApplication = "/_admin/TargetWebApplication.aspx";

	internal const string TimerJobHistory = "/_admin/TimerJobHistory.aspx";

	internal const string UnextendVs = "/_admin/unextendvs.aspx";

	internal const string UpgradeAndMigration = "/upgradeandmigration.aspx";

	internal const string UpgradeStatus = "/_admin/UpgradeStatus.aspx";

	internal const string VirtualServerGeneralSettings = "/_admin/vsgeneralsettings.aspx";

	internal const string CloudConfiguration = "/_admin/cloudconfiguration.aspx";

	internal static string BlankImage => SPUtility.ContextImagesRoot + "blank.gif";

	internal static string Error => "/" + SPUtility.ContextLayoutsFolder + "/error.aspx";

	internal static string Success => "/" + SPUtility.ContextLayoutsFolder + "/success.aspx";
}
