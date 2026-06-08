using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000662 RID: 1634
	internal static class AdminPageNames
	{
		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x00202431 File Offset: 0x00200631
		internal static string BlankImage
		{
			get
			{
				return SPUtility.ContextImagesRoot + "blank.gif";
			}
		}

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x06004011 RID: 16401 RVA: 0x00202442 File Offset: 0x00200642
		internal static string Error
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/error.aspx";
			}
		}

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06004012 RID: 16402 RVA: 0x00202458 File Offset: 0x00200658
		internal static string Success
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/success.aspx";
			}
		}

		// Token: 0x0400287B RID: 10363
		internal const string AdminDirectory = "/_admin";

		// Token: 0x0400287C RID: 10364
		internal const string AddContentDatabase = "/_admin/newcntdb.aspx";

		// Token: 0x0400287D RID: 10365
		internal const string AddIncomingUrl = "/_admin/AddIncomingUrl.aspx";

		// Token: 0x0400287E RID: 10366
		internal const string AlternateUrlCollections = "/_admin/AlternateUrlCollections.aspx";

		// Token: 0x0400287F RID: 10367
		internal const string ApplicationCreated = "/_admin/applicationcreated.aspx";

		// Token: 0x04002880 RID: 10368
		internal const string ApplicationManagement = "/applications.aspx";

		// Token: 0x04002881 RID: 10369
		internal const string Apps = "/apps.aspx";

		// Token: 0x04002882 RID: 10370
		internal const string AuthenticationProviders = "/_admin/authenticationproviders.aspx";

		// Token: 0x04002883 RID: 10371
		internal const string Backup = "/_admin/Backup.aspx";

		// Token: 0x04002884 RID: 10372
		internal const string Backups = "/backups.aspx";

		// Token: 0x04002885 RID: 10373
		internal const string BackupHistory = "/_admin/BackupHistory.aspx";

		// Token: 0x04002886 RID: 10374
		internal const string BackupStatus = "/_admin/BackupStatus.aspx";

		// Token: 0x04002887 RID: 10375
		internal const string ConfigAdminVs = "/_admin/configadminvs.aspx";

		// Token: 0x04002888 RID: 10376
		internal const string ConfigurationWizards = "/configurationwizards.aspx";

		// Token: 0x04002889 RID: 10377
		internal const string ContentDatabaseSettings = "/_admin/oldcntdb.aspx";

		// Token: 0x0400288A RID: 10378
		internal const string CreateExternalUrl = "/_admin/CreateExternalUrl.aspx";

		// Token: 0x0400288B RID: 10379
		internal const string CreateSite = "/_admin/CreateSite.aspx";

		// Token: 0x0400288C RID: 10380
		internal const string DeploySolution = "/_admin/DeploySolution.aspx";

		// Token: 0x0400288D RID: 10381
		internal const string Default = "/default.aspx";

		// Token: 0x0400288E RID: 10382
		internal const string DspSettings = "/_admin/dspsettings.aspx";

		// Token: 0x0400288F RID: 10383
		internal const string EditAccount = "/_admin/EditAccount.aspx";

		// Token: 0x04002890 RID: 10384
		internal const string EditOutboundUrls = "/_admin/EditOutboundUrls.aspx";

		// Token: 0x04002891 RID: 10385
		internal const string ExtendVs = "/_admin/extendvsoption.aspx";

		// Token: 0x04002892 RID: 10386
		internal const string FarmCredMgmt = "/_admin/FarmCredentialManagement.aspx";

		// Token: 0x04002893 RID: 10387
		internal const string FarmServers = "/_admin/FarmServers.aspx";

		// Token: 0x04002894 RID: 10388
		internal const string FarmServices = "/_admin/FarmServices.aspx";

		// Token: 0x04002895 RID: 10389
		internal const string GeneralApplicationSettings = "/generalapplicationsettings.aspx";

		// Token: 0x04002896 RID: 10390
		internal const string HomePage = "/default.aspx";

		// Token: 0x04002897 RID: 10391
		internal const string JobEdit = "/_admin/JobEdit.aspx";

		// Token: 0x04002898 RID: 10392
		internal const string LogUsage = "/_admin/LogUsage.aspx";

		// Token: 0x04002899 RID: 10393
		internal const string ManageContentDatabases = "/_admin/cntdbadm.aspx";

		// Token: 0x0400289A RID: 10394
		internal const string ManagedAccounts = "/_admin/ManagedAccounts.aspx";

		// Token: 0x0400289B RID: 10395
		internal const string ManageWebApplications = "/_admin/WebApplicationList.aspx";

		// Token: 0x0400289C RID: 10396
		internal const string Monitoring = "/monitoring.aspx";

		// Token: 0x0400289D RID: 10397
		internal const string Owners = "/_admin/owners.aspx";

		// Token: 0x0400289E RID: 10398
		internal const string OutboundEmail = "/_admin/globalemailconfig.aspx";

		// Token: 0x0400289F RID: 10399
		internal const string PasswordSettings = "/_admin/PasswordSettings.aspx";

		// Token: 0x040028A0 RID: 10400
		internal const string PatchStatus = "/_admin/PatchStatus.aspx";

		// Token: 0x040028A1 RID: 10401
		internal const string Policy = "/_admin/policy.aspx";

		// Token: 0x040028A2 RID: 10402
		internal const string PolicyAnonymous = "/_admin/policyanon.aspx";

		// Token: 0x040028A3 RID: 10403
		internal const string PolicyRole = "/_admin/policyrole.aspx";

		// Token: 0x040028A4 RID: 10404
		internal const string PolicyRoles = "/_admin/policyroles.aspx";

		// Token: 0x040028A5 RID: 10405
		internal const string PolicyUser = "/_admin/policyuser.aspx";

		// Token: 0x040028A6 RID: 10406
		internal const string RegisterAccount = "/_admin/registeraccount.aspx";

		// Token: 0x040028A7 RID: 10407
		internal const string RemoveAccount = "/_admin/removeaccount.aspx";

		// Token: 0x040028A8 RID: 10408
		internal const string Restore = "/_admin/Restore.aspx";

		// Token: 0x040028A9 RID: 10409
		internal const string RestoreStep3 = "/_admin/RestoreStep3.aspx";

		// Token: 0x040028AA RID: 10410
		internal const string RetractSolution = "/_admin/RetractSolution.aspx";

		// Token: 0x040028AB RID: 10411
		internal const string RoleConversion = "/_admin/RoleConversion.aspx";

		// Token: 0x040028AC RID: 10412
		internal const string Security = "/security.aspx";

		// Token: 0x040028AD RID: 10413
		internal const string SelectAlternateUrlCollection = "/_admin/SelectAlternateUrlCollection.aspx";

		// Token: 0x040028AE RID: 10414
		internal const string SelectJobDefinition = "/_admin/SelectJobDefinition.aspx";

		// Token: 0x040028AF RID: 10415
		internal const string SelectServer = "/_admin/SelectServer.aspx";

		// Token: 0x040028B0 RID: 10416
		internal const string SelectService = "/_admin/SelectService.aspx";

		// Token: 0x040028B1 RID: 10417
		internal const string SelectSite = "/_admin/SelectSite.aspx";

		// Token: 0x040028B2 RID: 10418
		internal const string SelectWeb = "/_admin/SelectWeb.aspx";

		// Token: 0x040028B3 RID: 10419
		internal const string SelectList = "/_admin/SelectList.aspx";

		// Token: 0x040028B4 RID: 10420
		internal const string SelectWebApplication = "/_admin/SelectWebApplication.aspx";

		// Token: 0x040028B5 RID: 10421
		internal const string Server = "/_admin/Server.aspx";

		// Token: 0x040028B6 RID: 10422
		internal const string ServiceApplications = "/_admin/ServiceApplications.aspx";

		// Token: 0x040028B7 RID: 10423
		internal const string ServiceApplicationConnect = "/_admin/ServiceApplicationConnect.aspx";

		// Token: 0x040028B8 RID: 10424
		internal const string ServiceApplicationConnectionDetails = "/_admin/ServiceApplicationConnectionDetails.aspx";

		// Token: 0x040028B9 RID: 10425
		internal const string ServiceApplicationConnectPopup = "/_admin/ServiceApplicationConnectPopup.aspx";

		// Token: 0x040028BA RID: 10426
		internal const string ServiceApplicationDelete = "/_admin/ServiceApplicationDelete.aspx";

		// Token: 0x040028BB RID: 10427
		internal const string ServiceApplicationPermissions = "/_admin/ServiceApplicationPermissions.aspx";

		// Token: 0x040028BC RID: 10428
		internal const string ServiceApplicationPublish = "/_admin/ServiceApplicationPublish.aspx";

		// Token: 0x040028BD RID: 10429
		internal const string ServiceApplicationSelectApplication = "/_admin/SelectApplication.aspx";

		// Token: 0x040028BE RID: 10430
		internal const string ServiceJobDefinitions = "/_admin/ServiceJobDefinitions.aspx";

		// Token: 0x040028BF RID: 10431
		internal const string ServiceRunningJobs = "/_admin/ServiceRunningJobs.aspx";

		// Token: 0x040028C0 RID: 10432
		internal const string SiteCreated = "/_admin/SiteCreated.aspx";

		// Token: 0x040028C1 RID: 10433
		internal const string Solutions = "/_admin/Solutions.aspx";

		// Token: 0x040028C2 RID: 10434
		internal const string SolutionStatus = "/_admin/SolutionStatus.aspx";

		// Token: 0x040028C3 RID: 10435
		internal const string StartBackup = "/_admin/StartBackup.aspx";

		// Token: 0x040028C4 RID: 10436
		internal const string SuccessPopup = "/_admin/SuccessPopup.aspx";

		// Token: 0x040028C5 RID: 10437
		internal const string SystemSettings = "/systemsettings.aspx";

		// Token: 0x040028C6 RID: 10438
		internal const string TargetWebApplication = "/_admin/TargetWebApplication.aspx";

		// Token: 0x040028C7 RID: 10439
		internal const string TimerJobHistory = "/_admin/TimerJobHistory.aspx";

		// Token: 0x040028C8 RID: 10440
		internal const string UnextendVs = "/_admin/unextendvs.aspx";

		// Token: 0x040028C9 RID: 10441
		internal const string UpgradeAndMigration = "/upgradeandmigration.aspx";

		// Token: 0x040028CA RID: 10442
		internal const string UpgradeStatus = "/_admin/UpgradeStatus.aspx";

		// Token: 0x040028CB RID: 10443
		internal const string VirtualServerGeneralSettings = "/_admin/vsgeneralsettings.aspx";

		// Token: 0x040028CC RID: 10444
		internal const string CloudConfiguration = "/_admin/cloudconfiguration.aspx";
	}
}
