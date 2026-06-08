using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Administration.DatabaseProvider;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal class SPDatabaseDeploymentGroup : SPCopyUpgradeAppDeploymentGroup, IConnectionStringSource
{
	private IDatabaseProvider databaseProvider;

	private SPAppSource appSource;

	private SPAppInstance appInstance;

	internal IDatabaseProvider DatabaseProvider
	{
		get
		{
			if (databaseProvider == null)
			{
				PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Setup");
				object[] args = null;
				if (IsPublicAzureAutohostingEnabled)
				{
					args = GetPublicAzureDatabaseProviderArgs();
				}
				databaseProvider = DatabaseProviderFactory.Create(args);
				PopErrorFromContext();
			}
			return databaseProvider;
		}
	}

	private SPAppSource PackageSource
	{
		get
		{
			if (appSource == SPAppSource.InvalidSource)
			{
				appSource = AppInstance.App.Source;
			}
			return appSource;
		}
	}

	private int InstallationLocaleId => AppInstance.InstallationLocaleSettings.LocaleId;

	private SPAppInstance AppInstance
	{
		get
		{
			if (appInstance == null)
			{
				SqlSession session = TaskContext.Current.Session;
				PushContentDBErrorToContext();
				appInstance = SprocWrappers.GetAppInstanceById(session, base.SiteId, base.WebId, base.AppInstanceId, Thread.CurrentThread.CurrentUICulture.LCID);
				PopErrorFromContext();
			}
			return appInstance;
		}
	}

	protected override ITaskData TaskState
	{
		get
		{
			return taskState;
		}
		set
		{
			SPDatabaseDeploymentGroupTaskData sPDatabaseDeploymentGroupTaskData = value as SPDatabaseDeploymentGroupTaskData;
			taskState = sPDatabaseDeploymentGroupTaskData;
		}
	}

	internal override Guid DeploymentId => new Guid("{5BBD7167-D324-4E54-99E4-4E84F5FCD029}");

	internal bool IsPublicAzureAutohostingEnabled
	{
		get
		{
			if (Convert.ToBoolean(GetAppInstallationProperty(DatabaseDeploymentConstants.DbServerPublicHost)) && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps))
			{
				return !IsAccessApp();
			}
			return false;
		}
	}

	public SPDatabaseDeploymentGroup()
	{
	}

	internal SPDatabaseDeploymentGroup(IEnumerable<SPAppPart> appParts)
		: base(appParts, new SPDatabaseDeploymentGroupTaskData())
	{
		if (appParts.Count() != 1)
		{
			throw new ArgumentOutOfRangeException("appParts");
		}
	}

	internal object[] GetPublicAzureDatabaseProviderArgs()
	{
		using SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		AzureDeploymentManager azureDeploymentManager = new AzureDeploymentManager(sPSite);
		RemoteWebSiteAccount azureAccount = azureDeploymentManager.GetAzureAccount();
		azureAccount.Initialize();
		Uri databaseManagementEndpoint = azureAccount.DatabaseManagementEndpoint;
		X509Certificate2 certificate = azureAccount.Certificate;
		string subscriptionId = azureAccount.SubscriptionId;
		string webSpaceRegion = azureAccount.WebSpaceRegion;
		IEnumerable<IPAddressRange> databaseFirewallIpAddressRanges = azureAccount.DatabaseFirewallIpAddressRanges;
		ULS.SendTraceTag(4995080u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: constructing public SQL Azure database provider with parameters [ siteId = {0}, subscriptionId = {1}, webSpaceRegion = {2}]", sPSite.ID, subscriptionId, webSpaceRegion);
		return new object[6] { sPSite, databaseManagementEndpoint, certificate, subscriptionId, webSpaceRegion, databaseFirewallIpAddressRanges };
	}

	internal void SetTaskState(string packageType)
	{
		if (string.IsNullOrEmpty(packageType))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "packageType"), "packageType");
		}
		SetSqlAuthMode();
		((SPDatabaseDeploymentGroupTaskData)TaskState).PackageType = packageType;
		SPDatabaseAppPart sPDatabaseAppPart = base.AppParts.First() as SPDatabaseAppPart;
		ULS.SendTraceTag(2156641u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: SetTaskState: collation is '{0}'.", sPDatabaseAppPart.CollationSetting);
		((SPDatabaseDeploymentGroupTaskData)TaskState).Collation = sPDatabaseAppPart.CollationSetting;
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 30;
	}

	public override TaskSuccess Deploy()
	{
		ULS.SendTraceTag(1642768u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup : Deploy: Started. {0}", TaskContext.Current.ToString());
		Uri appPartUri = GetAppPartUri();
		using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
		SPAppPart part = sPAppPackage.GetPart(appPartUri);
		SPDatabaseAppPart sPDatabaseAppPart = part as SPDatabaseAppPart;
		SPAppManifest appManifest = sPAppPackage.AppManifest;
		TaskSuccess result = DeployInternal(sPDatabaseAppPart.DacFileStream, sPDatabaseAppPart.DataPopulationScriptStream, sPDatabaseAppPart.AppProperties, appManifest.ProductID, appManifest.Version, appManifest.Title, part.AppPartId);
		ULS.SendTraceTag(1642769u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup : Deploy: Finished. {0}", TaskContext.Current.ToString());
		return result;
	}

	public override TaskSuccess Rollback()
	{
		ULS.SendTraceTag(1642770u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Rollback: Started. {0}", TaskContext.Current.ToString());
		VerifyAutoProvisionEnabled();
		string appInstallationProperty = GetAppInstallationProperty(DatabaseDeploymentConstants.DbName);
		string appInstallationProperty2 = GetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId);
		if (string.IsNullOrEmpty(appInstallationProperty) || string.IsNullOrEmpty(appInstallationProperty2))
		{
			ULS.SendTraceTag(1353410u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Rollback: Finished. DatabaseName or ServerReferenceId was not stored, so assuming that nothing needs to be unprovisioned. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", appInstallationProperty, appInstallationProperty2, TaskContext.Current.ToString());
			return new BooleanTaskSuccess(s: true);
		}
		DatabaseContext databaseContext = CreateDatabaseContext(new Guid(appInstallationProperty2), appInstallationProperty, PackageSource, GetPackageType(), GetCollation(), InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, null);
		ULS.SendTraceTag(1353411u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Rollback: Calling unprovision database. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", appInstallationProperty, appInstallationProperty2, TaskContext.Current.ToString());
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		DatabaseProvider.UnprovisionDatabase(databaseContext, dropLogin: true, null);
		PopErrorFromContext();
		string appInstallationProperty3 = GetAppInstallationProperty(DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId);
		if (!string.IsNullOrEmpty(appInstallationProperty3))
		{
			ULS.SendTraceTag(1353412u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Rollback: Deleting SSS Target Application. TargetAppId='{0}', DatabaseName='{1}', ServerReferenceId='{2}'. {3}", appInstallationProperty3, appInstallationProperty, appInstallationProperty2, TaskContext.Current.ToString());
			PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Credentials");
			SPAppDeploymentUtility.DeleteSecureStoreTargetApplication(appInstallationProperty3, SPServiceContext.Current);
			PopErrorFromContext();
		}
		DeleteAppDatabaseColdStorageWorkItem();
		DeleteAccessOrphanDetectionWorkItem();
		ULS.SendTraceTag(1353413u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Rollback: Finished. {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Recycle()
	{
		ULS.SendTraceTag(4216010u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Recycle: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess result = RecycleOrRestoreDatabase(doRecycle: true);
		ULS.SendTraceTag(4216011u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Recycle: Finished. {0}", TaskContext.Current.ToString());
		return result;
	}

	public override TaskSuccess RestoreFromRecycleBin()
	{
		ULS.SendTraceTag(4216012u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Restore: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess result = RecycleOrRestoreDatabase(doRecycle: false);
		ULS.SendTraceTag(4216013u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Restore: Finished. {0}", TaskContext.Current.ToString());
		return result;
	}

	internal TaskSuccess RecycleOrRestoreDatabase(bool doRecycle)
	{
		VerifyAutoProvisionEnabled();
		string appInstallationProperty = GetAppInstallationProperty(DatabaseDeploymentConstants.DbName);
		string appInstallationProperty2 = GetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId);
		if (string.IsNullOrEmpty(appInstallationProperty) || string.IsNullOrEmpty(appInstallationProperty2))
		{
			ULS.SendTraceTag(4216014u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Recycle/Restore: Finished. DatabaseName or ServerReferenceId was not stored, so assuming that nothing needs to be recycled. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", appInstallationProperty, appInstallationProperty2, TaskContext.Current.ToString());
			return new BooleanTaskSuccess(s: true);
		}
		DatabaseContext databaseContext = CreateDatabaseContext(new Guid(appInstallationProperty2), appInstallationProperty, PackageSource, GetPackageType(), GetCollation(), InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, null);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		if (doRecycle)
		{
			ULS.SendTraceTag(4216015u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Recycle: Calling recycle on database. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", appInstallationProperty, appInstallationProperty2, TaskContext.Current.ToString());
			DatabaseProvider.RecycleDatabase(databaseContext);
		}
		else
		{
			ULS.SendTraceTag(4216016u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Restore: Calling restore on database. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", appInstallationProperty, appInstallationProperty2, TaskContext.Current.ToString());
			DatabaseProvider.RestoreDatabase(databaseContext);
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess SetReadOnly()
	{
		ULS.SendTraceTag(1642771u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: SetReadonly: Started. {0}", TaskContext.Current.ToString());
		DatabaseContext databaseContext = RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		SetReadWrite(databaseContext, DatabaseReadWriteState.Read);
		PopErrorFromContext();
		ULS.SendTraceTag(1642772u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: SetReadonly: Finished. {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UnSetReadOnly()
	{
		ULS.SendTraceTag(1642773u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UnSetReadOnly: Started. {0}", TaskContext.Current.ToString());
		DatabaseContext databaseContext = RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		SetReadWrite(databaseContext, DatabaseReadWriteState.ReadWrite);
		PopErrorFromContext();
		ULS.SendTraceTag(1642774u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UnSetReadOnly: Finished. {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess CreateCopy()
	{
		ULS.SendTraceTag(1642775u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: CreateCopy: Started. {0}", TaskContext.Current.ToString());
		VerifyAutoProvisionEnabled();
		DatabaseContext databaseContext = RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
		string text = GenerateUpgradeDatabaseName(base.AppInstanceId);
		SetAppInstallationProperty(DatabaseDeploymentConstants.UpgradeDatabaseName, text);
		ULS.SendTraceTag(1642776u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: CreateCopy: Making a copy of database '{0}' with name '{1}'. {2}", databaseContext.DatabaseName, text, TaskContext.Current.ToString());
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		ProvisionedDatabaseContext provisionedDatabaseContext = DatabaseProvider.CopyDatabase(databaseContext, text);
		PopErrorFromContext();
		ValidateProvisionedDatabaseContext(provisionedDatabaseContext, validateCredentials: false);
		bool? flag = null;
		while (!flag.HasValue)
		{
			PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			byte b = DatabaseProvider.CheckCopyStatus(databaseContext, provisionedDatabaseContext.DatabaseContext);
			PopErrorFromContext();
			if (b >= 0 && b <= 99)
			{
				ULS.SendTraceTag(1353415u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: CopyDatabase is still pending with status '{0}'.  {1}.", b, TaskContext.Current.ToString());
				Thread.Sleep(DatabaseDeploymentConstants.CreateCopySleepTime);
				continue;
			}
			if (b == 100)
			{
				ULS.SendTraceTag(1353416u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: CopyDatabase successful with status '{0}'.  {1}.", b, TaskContext.Current.ToString());
				flag = true;
				break;
			}
			PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Copy");
			ULS.SendTraceTag(1353417u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPDatabaseDeploymentGroup: CopyDatabase returned unknown status '{0}'.  {1}.", b, TaskContext.Current.ToString());
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedValue", "status", b));
		}
		AddAppDatabaseColdStorageWorkItem();
		ULS.SendTraceTag(1642777u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: CreateCopy: Finished. {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(flag.Value);
	}

	internal static void ValidateProvisionedDatabaseContext(ProvisionedDatabaseContext provisionedDatabaseContext, bool validateCredentials)
	{
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPDatabaseDeploymentGroup), "AppLifecycleError_Database_Validation");
		if (provisionedDatabaseContext == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "ProvisionedDatabaseContext"));
		}
		if (provisionedDatabaseContext.DatabaseContext == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "DatabaseContext"));
		}
		if (string.IsNullOrEmpty(provisionedDatabaseContext.DatabaseContext.DatabaseName))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "DatabaseName"));
		}
		if (provisionedDatabaseContext.DatabaseContext.Server == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "Server"));
		}
		if (provisionedDatabaseContext.DatabaseContext.Server.ServerReferenceId == Guid.Empty)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "ServerReferenceId"));
		}
		if (validateCredentials)
		{
			if (provisionedDatabaseContext.DboCredential == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "DboCredential"));
			}
			if (string.IsNullOrEmpty(provisionedDatabaseContext.DboCredential.UserName))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "DboUserName"));
			}
			if (provisionedDatabaseContext.DboCredential.SecurePassword == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "DboSecurePassword"));
			}
			if (provisionedDatabaseContext.LoginCredential != null)
			{
				if (string.IsNullOrEmpty(provisionedDatabaseContext.LoginCredential.UserName))
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "LoginUserName"));
				}
				if (provisionedDatabaseContext.LoginCredential.SecurePassword == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "LoginSecurePassword"));
				}
			}
		}
		SPAppInstanceErrorTracker.PopErrorContext();
	}

	public override TaskSuccess UpgradeCopy()
	{
		ULS.SendTraceTag(1642778u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopy: Started. {0}", TaskContext.Current.ToString());
		Uri appPartUri = GetAppPartUri();
		using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
		SPAppPart part = sPAppPackage.GetPart(appPartUri);
		SPDatabaseAppPart sPDatabaseAppPart = part as SPDatabaseAppPart;
		string userName = null;
		SecureString password = null;
		string appInstallationProperty = GetAppInstallationProperty(DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId);
		if (!string.IsNullOrEmpty(appInstallationProperty))
		{
			GetCredentialsFromSecureStore(appInstallationProperty, base.SiteId, out userName, out password);
		}
		SPAppManifest appManifest = sPAppPackage.AppManifest;
		TaskSuccess result = UpgradeCopyInternal(sPDatabaseAppPart.DacFileStream, userName, sPDatabaseAppPart.DataPopulationScriptStream, appManifest.ProductID, appManifest.Version, appManifest.Title, part.AppPartId);
		ULS.SendTraceTag(1642779u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopy: Finished. {0}", TaskContext.Current.ToString());
		return result;
	}

	public override TaskSuccess RollbackCreateOrUpgradeCopy()
	{
		ULS.SendTraceTag(1642780u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: RollbackCreateOrUpgradeCopy: Started. {0}", TaskContext.Current.ToString());
		string appInstallationProperty = GetAppInstallationProperty(DatabaseDeploymentConstants.UpgradeDatabaseName);
		string appInstallationProperty2 = GetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId);
		if (string.IsNullOrEmpty(appInstallationProperty))
		{
			ULS.SendTraceTag(1353420u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: RollbackCreateOrUpgradeCopy: DatabaseName was not stored, so assuming that nothing needs to be unprovisioned. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", appInstallationProperty, appInstallationProperty2, TaskContext.Current.ToString());
			return new BooleanTaskSuccess(s: true);
		}
		DatabaseContext databaseContext = CreateDatabaseContext(new Guid(appInstallationProperty2), appInstallationProperty, PackageSource, GetPackageType(), null, InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, null);
		ULS.SendTraceTag(1642781u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: RollbackCreateOrUpgradeCopy: calling unprovision database on '{0}'. {1}", databaseContext.DatabaseName, TaskContext.Current.ToString());
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		DatabaseProvider.UnprovisionDatabase(databaseContext, dropLogin: false, null);
		PopErrorFromContext();
		ULS.SendTraceTag(1642782u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: RollbackCreateOrUpgradeCopy: Finished. {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Swap()
	{
		ULS.SendTraceTag(1642783u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: Started. {0}", TaskContext.Current.ToString());
		DatabaseContext databaseContext = RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
		DatabaseContext databaseContext2 = RetrieveDatabaseContext(DatabaseDeploymentConstants.UpgradeDatabaseName);
		string text = GenerateTempDatabaseName(base.AppInstanceId);
		SetAppInstallationProperty(DatabaseDeploymentConstants.TempDatabaseName, text);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		ULS.SendTraceTag(1642784u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: setting database '{0}' to read/write. {1}", databaseContext.DatabaseName, TaskContext.Current.ToString());
		SetReadWrite(databaseContext, DatabaseReadWriteState.ReadWrite);
		ULS.SendTraceTag(1642785u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: setting database '{0}' to read/write. {1}", databaseContext2.DatabaseName, TaskContext.Current.ToString());
		SetReadWrite(databaseContext2, DatabaseReadWriteState.ReadWrite);
		PopErrorFromContext();
		ULS.SendTraceTag(1642786u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: renaming database '{0}' to '{1}'. {2}", databaseContext.DatabaseName, text, TaskContext.Current.ToString());
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		DatabaseProvider.RenameDatabase(databaseContext, text);
		ULS.SendTraceTag(1642787u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: renaming database '{0}' to '{1}'. {2}", databaseContext2.DatabaseName, databaseContext.DatabaseName, TaskContext.Current.ToString());
		DatabaseProvider.RenameDatabase(databaseContext2, databaseContext.DatabaseName);
		PopErrorFromContext();
		ULS.SendTraceTag(1642816u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: Finished. {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RollbackSwap()
	{
		ULS.SendTraceTag(1642817u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: RollbackSwap: Started. {0}", TaskContext.Current.ToString());
		DatabaseContext databaseContext = RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
		DatabaseContext databaseContext2 = RetrieveDatabaseContext(DatabaseDeploymentConstants.UpgradeDatabaseName);
		string appInstallationProperty = GetAppInstallationProperty(DatabaseDeploymentConstants.TempDatabaseName);
		DatabaseContext databaseContext3 = CreateDatabaseContext(databaseContext.Server.ServerReferenceId, appInstallationProperty, PackageSource, GetPackageType(), null, InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, null);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		bool flag = DatabaseProvider.DatabaseExists(databaseContext);
		bool flag2 = DatabaseProvider.DatabaseExists(databaseContext2);
		bool flag3 = DatabaseProvider.DatabaseExists(databaseContext3);
		PopErrorFromContext();
		bool s = false;
		if (flag && flag2 && !flag3)
		{
			ULS.SendTraceTag(1353421u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup RollbackSwap: Database state is good. Nothing to do. currentDbExists='{0}', upgradeDbExists='{1}', tempDbExists='{2}'. {3}", flag, flag2, flag3, TaskContext.Current.ToString());
			s = true;
		}
		else if (flag3 && flag2 && !flag)
		{
			ULS.SendTraceTag(1353422u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup RollbackSwap: Swapping tempDb to oldDb. currentDbExists='{0}', upgradeDbExists='{1}', tempDbExists='{2}'. {3}", flag, flag2, flag3, TaskContext.Current.ToString());
			PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			DatabaseProvider.RenameDatabase(databaseContext3, databaseContext.DatabaseName);
			PopErrorFromContext();
			s = true;
		}
		else if (flag3 && flag && !flag2)
		{
			ULS.SendTraceTag(1353423u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup RollbackSwap: Swapping oldDb to newDb and tempDb to oldDb. currentDbExists='{0}', upgradeDbExists='{1}', tempDbExists='{2}'. {3}", flag, flag2, flag3, TaskContext.Current.ToString());
			PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			DatabaseProvider.RenameDatabase(databaseContext, databaseContext2.DatabaseName);
			DatabaseProvider.RenameDatabase(databaseContext3, databaseContext.DatabaseName);
			PopErrorFromContext();
			s = true;
		}
		else
		{
			ULS.ShipAssertTag(1353424u, ULSCat.msoulscat_WSS_AppDeployment, false, "SPDatabaseDeploymentGroup: Swap is in a state that it does not recognize. currentDbExists='{0}', upgradeDbExists='{1}', tempDbExists='{2}'. {3}", flag, flag2, flag3, TaskContext.Current.ToString());
			ULS.SendTraceTag(1353425u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPDatabaseDeploymentGroup RollbackSwap: Current Database state is not recognized. currentDbExists='{0}', upgradeDbExists='{1}', tempDbExists='{2}'. {3}", flag, flag2, flag3, TaskContext.Current.ToString());
		}
		ULS.SendTraceTag(1642818u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: RollbackSwap: Finished. {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s);
	}

	public override TaskSuccess Restore()
	{
		ULS.SendTraceTag(1401555u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Started {0}", TaskContext.Current.ToString());
		DatabaseContext databaseContext = RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
		DatabaseProvider.SetEnableDisableDatabase(databaseContext, DatabaseEnableDisableState.Enable);
		ULS.SendTraceTag(2242694u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Complete {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RollbackRestore()
	{
		ULS.SendTraceTag(1401556u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "RollbackRestore Started {0}", TaskContext.Current.ToString());
		DatabaseContext databaseContext = RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
		DatabaseProvider.SetEnableDisableDatabase(databaseContext, DatabaseEnableDisableState.Disable);
		ULS.SendTraceTag(2242695u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "RollbackRestore Complete {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess DeprovisionOriginal()
	{
		ULS.SendTraceTag(1642819u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeprovisionOriginal: Started. {0}", TaskContext.Current.ToString());
		DatabaseContext databaseContext = RetrieveDatabaseContext(DatabaseDeploymentConstants.TempDatabaseName);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		DatabaseProvider.UnprovisionDatabase(databaseContext, dropLogin: false, null);
		PopErrorFromContext();
		SetAppInstallationProperty(DatabaseDeploymentConstants.UpgradeDatabaseName, null);
		SetAppInstallationProperty(DatabaseDeploymentConstants.TempDatabaseName, null);
		ULS.SendTraceTag(1642820u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeprovisionOriginal: Finished. {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	internal TaskSuccess DeployInternal(Stream dacFileStream, Stream dataPopulationScriptStream, Dictionary<string, string> appProperties, Guid productId, Version version, string appTitle, Guid dacId)
	{
		VerifyAutoProvisionEnabled();
		string text = GenerateDatabaseName(base.AppInstanceId);
		bool reserved = false;
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps) && !IsAccessApp())
		{
			SetAppInstallationProperty(DatabaseDeploymentConstants.DbServerPublicHost, "True");
		}
		else
		{
			SetAppInstallationProperty(DatabaseDeploymentConstants.DbServerPublicHost, "False");
		}
		SqlAuthenticationMode requiredSqlAuthMode = ((SPDatabaseDeploymentGroupTaskData)TaskState).RequiredSqlAuthMode;
		ULS.SendTraceTag(1353376u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Calling GetAvailableServer and requesting auth mode '{0}', {1}", requiredSqlAuthMode, TaskContext.Current.ToString());
		ServerContext serverContext;
		if (IsFeatureFlighted(ExpFeatureId.AccessDatabasePreCreation) && IsAccessApp() && (dacFileStream == null || dacFileStream.Length == 0))
		{
			ULS.SendTraceTag(7889758u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Retrieving an available reserved database");
			try
			{
				DatabaseContext reservedDatabase = DatabaseProvider.GetReservedDatabase(requiredSqlAuthMode, DatabaseProviderUtils.PackageSourceFromSPAppSource(PackageSource));
				text = reservedDatabase.DatabaseName;
				serverContext = reservedDatabase.Server;
				reserved = true;
			}
			catch
			{
				ULS.SendTraceTag(7889759u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: DeployInternal: Could not retrieve a reserved database. Falling back to creating a new database");
				serverContext = DatabaseProvider.GetAvailableServer(requiredSqlAuthMode, DatabaseProviderUtils.PackageSourceFromSPAppSource(PackageSource));
			}
		}
		else
		{
			serverContext = DatabaseProvider.GetAvailableServer(requiredSqlAuthMode, DatabaseProviderUtils.PackageSourceFromSPAppSource(PackageSource));
		}
		if (serverContext == null)
		{
			PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_NotAvailable");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "serverContext"));
		}
		ULS.SendTraceTag(1353377u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Received ServerContext with Id '{0}'. {1}", serverContext.ServerReferenceId, TaskContext.Current.ToString());
		SetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId, serverContext.ServerReferenceId.ToString());
		SetAppInstallationProperty(DatabaseDeploymentConstants.DbName, text);
		DatabaseContext databaseContext = CreateDatabaseContext(serverContext.ServerReferenceId, text, PackageSource, GetPackageType(), GetCollation(), InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, GetTimeZoneInformation(), productId, version, appTitle, dacId, appProperties, reserved);
		ULS.SendTraceTag(1353378u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Calling ProvisionDatabase on serverRefId '{0}', databaseName '{1}', source '{2}', type '{3}', productId {4}, dacId {5}. {6}", databaseContext.Server.ServerReferenceId, databaseContext.DatabaseName, databaseContext.PackageSource, databaseContext.PackageType, databaseContext.ProductId, databaseContext.DacId, TaskContext.Current.ToString());
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		ProvisionedDatabaseContext provisionedDatabaseContext = DatabaseProvider.ProvisionDatabase(databaseContext, dacFileStream);
		PopErrorFromContext();
		ValidateProvisionedDatabaseContext(provisionedDatabaseContext, requiredSqlAuthMode == SqlAuthenticationMode.SqlServerAuth);
		VerifyContextMatch(databaseContext, provisionedDatabaseContext);
		ULS.SendTraceTag(1353379u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Done calling ProvisionDatabase with accessAccount '{0}', dboCredentials '{1}'. {2}", provisionedDatabaseContext.AccessAccount, (provisionedDatabaseContext.DboCredential == null) ? "null" : "notnull", TaskContext.Current.ToString());
		string serverName = DatabaseProvider.GetServerName(provisionedDatabaseContext.DatabaseContext.Server.ServerReferenceId);
		if (string.IsNullOrEmpty(serverName))
		{
			PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Validation");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "serverName"));
		}
		if (dataPopulationScriptStream != null)
		{
			PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_Database_Script");
			ExecuteScriptOnDatabase(dataPopulationScriptStream, text, provisionedDatabaseContext.DboCredential.UserName, provisionedDatabaseContext.DboCredential.SecurePassword, serverName);
			PopErrorFromContext();
		}
		else
		{
			ULS.SendTraceTag(1353408u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Deploy: Skipping execution of data population script");
		}
		string text2 = null;
		if (provisionedDatabaseContext.DboCredential != null)
		{
			text2 = GenerateSSSTargetAppId(base.AppInstanceId);
			SetAppInstallationProperty(DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId, text2);
			CreateTargetAppAndStoreCredentials(text2, provisionedDatabaseContext.DboCredential, provisionedDatabaseContext.LoginCredential, provisionedDatabaseContext.AccessAccount);
		}
		else
		{
			ULS.SendTraceTag(1353409u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: No DboCredentials were received from the IDatabaseProvider, skipping target app creation.");
		}
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			PushContentDBErrorToContext();
			SprocWrappers.SetAppDatabaseMetadata(sPSite.SqlSession, base.AppInstanceId, text, provisionedDatabaseContext.DatabaseContext.Server.ServerReferenceId, text2, base.SiteId, PackageSource);
			PopErrorFromContext();
		}
		AddAppDatabaseColdStorageWorkItem();
		AddAccessOrphanDetectionWorkItem();
		return new BooleanTaskSuccess(s: true);
	}

	private void SetReadWrite(DatabaseContext databaseContext, DatabaseReadWriteState readWriteState)
	{
		try
		{
			DatabaseProvider.SetReadWrite(databaseContext, readWriteState);
		}
		catch (DatabaseProviderException ex)
		{
			if (ex.Error == DatabaseProviderError.NotSupported)
			{
				ULS.SendTraceTag(1353414u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: DatabaseProviderError.NotSupported Caught when trying to set readwrite state to '{0}' using Provider '{1}'. Exception: {2}. TaskContext: {3}.", readWriteState, DatabaseProvider.GetType().AssemblyQualifiedName, ex.ToString(), TaskContext.Current.ToString());
				return;
			}
			ULS.SendTraceTag(1704669u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: Exception Caught when trying to set readwrite state to '{0}' using Provider '{1}'. Exception: {2}. TaskContext: {3}.", readWriteState, DatabaseProvider.GetType().AssemblyQualifiedName, ex.ToString(), TaskContext.Current.ToString());
			throw;
		}
	}

	private TaskSuccess UpgradeCopyInternal(Stream dacFileStream, string loginName, Stream dataPopulationScriptStream, Guid productId, Version version, string appTitle, Guid dacId)
	{
		DatabaseContext databaseContext = RetrieveDatabaseContext(DatabaseDeploymentConstants.UpgradeDatabaseName, productId, version, appTitle, dacId);
		ULS.SendTraceTag(1642821u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: setting database '{0}' to read/write to perform upgrade. {1}", databaseContext.DatabaseName, TaskContext.Current.ToString());
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		SetReadWrite(databaseContext, DatabaseReadWriteState.ReadWrite);
		PopErrorFromContext();
		ULS.SendTraceTag(1642822u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: executing DAC incremental upgrade on database '{0}' with login '{1}'. {2}", databaseContext.DatabaseName, loginName, TaskContext.Current.ToString());
		PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_Database_DAC");
		DatabaseProvider.ExecuteDacIncrementalUpgrade(databaseContext, loginName, dacFileStream);
		PopErrorFromContext();
		if (dataPopulationScriptStream != null)
		{
			ULS.SendTraceTag(1642823u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: dataPopulationScriptStream is not null, running script on database '{0}'. {1}", databaseContext.DatabaseName, TaskContext.Current.ToString());
			string serverName = DatabaseProvider.GetServerName(databaseContext.Server.ServerReferenceId);
			if (string.IsNullOrEmpty(serverName))
			{
				ULS.SendTraceTag(1642824u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: database provider returned unexpected null when trying to resolve reference Id '{0}' for database '{1}'. {2}", databaseContext.Server.ServerReferenceId, databaseContext.DatabaseName, TaskContext.Current.ToString());
				PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Validation");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "serverFQDN"));
			}
			string appInstallationProperty = GetAppInstallationProperty(DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId);
			ULS.SendTraceTag(1642825u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: retrieving credentials from secure store for database '{0}'. {1}", databaseContext.DatabaseName, TaskContext.Current.ToString());
			GetCredentialsFromSecureStore(appInstallationProperty, base.SiteId, out var userName, out var password);
			ULS.SendTraceTag(1642826u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: executing script on database '{0}'. {1}", databaseContext.DatabaseName, TaskContext.Current.ToString());
			PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_Database_Script");
			ExecuteScriptOnDatabase(dataPopulationScriptStream, databaseContext.DatabaseName, userName, password, serverName);
			PopErrorFromContext();
		}
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
		SetReadWrite(databaseContext, DatabaseReadWriteState.Read);
		PopErrorFromContext();
		AddAppDatabaseColdStorageWorkItem();
		return new BooleanTaskSuccess(s: true);
	}

	private void CreateTargetAppAndStoreCredentials(string dbConnStringSsoApplicationId, NetworkCredential dboCredential, NetworkCredential loginCredential, string groupAccount)
	{
		ULS.SendTraceTag(1353430u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup - Creating Target Application and storing credentials. Target Application Id='{0}', DboCredential='{1}', LoginCredential='{2}'. {3}", dbConnStringSsoApplicationId, (dboCredential == null) ? "null" : "not null", (loginCredential == null) ? "null" : "not null", TaskContext.Current.ToString());
		using SPSite site = new SPSite(base.SiteId);
		PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Credentials");
		SPAppDeploymentUtility.WriteConnectionStringPartsToSecureStore(dbConnStringSsoApplicationId, base.AppInstanceId, site, dboCredential, loginCredential, groupAccount);
		PopErrorFromContext();
	}

	internal static string GetConnectionStringForApp(string sssTargetAppId, Guid siteId, string databaseName, Guid serverReferenceId)
	{
		if (string.IsNullOrEmpty(sssTargetAppId))
		{
			throw new ArgumentNullException("sssTargetAppId");
		}
		if (siteId == Guid.Empty)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "GuidCannotBeEmpty", "siteId"), "siteId");
		}
		if (string.IsNullOrEmpty(databaseName))
		{
			throw new ArgumentNullException("databaseName");
		}
		if (serverReferenceId == Guid.Empty)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "GuidCannotBeEmpty", "serverReferenceId"), "serverReferenceId");
		}
		string userName = null;
		SecureString password = null;
		GetCredentialsFromSecureStore(sssTargetAppId, siteId, out userName, out password);
		object[] args = null;
		IDatabaseProvider databaseProvider = DatabaseProviderFactory.Create(args);
		string serverName = databaseProvider.GetServerName(serverReferenceId);
		if (string.IsNullOrEmpty(serverName))
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPDatabaseDeploymentGroup), "AppLifecycleError_Database_NotAvailable");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", "serverName"));
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = serverName;
		sqlConnectionStringBuilder.InitialCatalog = databaseName;
		sqlConnectionStringBuilder.UserID = userName;
		sqlConnectionStringBuilder.Password = SPSecureString.ToString(password);
		return sqlConnectionStringBuilder.ToString();
	}

	private static void GetCredentialsFromSecureStore(string targetAppId, Guid siteId, out string userName, out SecureString password)
	{
		using SPSite site = new SPSite(siteId);
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPDatabaseDeploymentGroup), "AppLifecycleError_Database_Credentials");
		SPAppDeploymentUtility.GetConnectionStringPartsFromSecureStore(targetAppId, site, out userName, out password);
		SPAppInstanceErrorTracker.PopErrorContext();
	}

	private static string GenerateDatabaseName(Guid appInstanceId)
	{
		return "db_" + appInstanceId.ToString("D", CultureInfo.InvariantCulture).Replace('-', '_');
	}

	private static string GenerateUpgradeDatabaseName(Guid appInstanceId)
	{
		return "dbu_" + appInstanceId.ToString("D", CultureInfo.InvariantCulture).Replace('-', '_');
	}

	private static string GenerateTempDatabaseName(Guid appInstanceId)
	{
		return "dbt_" + appInstanceId.ToString("D", CultureInfo.InvariantCulture).Replace('-', '_');
	}

	private static string GenerateSSSTargetAppId(Guid appInstanceId)
	{
		return "AppDBCredentials_" + appInstanceId.ToString("D", CultureInfo.InvariantCulture).Replace('-', '_');
	}

	private void SetSqlAuthMode()
	{
		SqlAuthenticationMode requiredSqlAuthMode = SqlAuthenticationMode.SqlServerAuthOrWindowsAuth;
		foreach (SPAppPart appPart in base.AppParts)
		{
			foreach (Tuple<Uri, string> incomingDependency in appPart.IncomingDependencies)
			{
				if (string.Compare(incomingDependency.Item2, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/connectionstring", StringComparison.Ordinal) == 0)
				{
					requiredSqlAuthMode = SqlAuthenticationMode.SqlServerAuth;
				}
			}
		}
		((SPDatabaseDeploymentGroupTaskData)TaskState).RequiredSqlAuthMode = requiredSqlAuthMode;
	}

	private static DatabaseContext CreateDatabaseContext(Guid serverReferenceId, string databaseName, SPAppSource packageSource, string packageType, string collation, int installationLocaleId, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId, Guid productId, Version version, string appTitle, Guid dacId, Dictionary<string, string> appProperties = null, bool reserved = false)
	{
		ServerContext serverContext = new ServerContext(serverReferenceId);
		DatabaseContext databaseContext = new DatabaseContext(serverContext, databaseName, DatabaseProviderUtils.PackageSourceFromSPAppSource(packageSource), packageType, collation, installationLocaleId, siteId, siteSubscriptionId, appInstanceId, timeZoneId, null, productId, version, appTitle, dacId, reserved);
		if (appProperties != null)
		{
			databaseContext.AddProperties(appProperties);
		}
		return databaseContext;
	}

	private static DatabaseContext CreateDatabaseContext(Guid serverReferenceId, string databaseName, SPAppSource packageSource, string packageType, string collation, int installationLocaleId, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId, Guid productId, Version version, string appTitle, Guid dacId)
	{
		ServerContext serverContext = new ServerContext(serverReferenceId);
		return new DatabaseContext(serverContext, databaseName, DatabaseProviderUtils.PackageSourceFromSPAppSource(packageSource), packageType, collation, installationLocaleId, siteId, siteSubscriptionId, appInstanceId, timeZoneId, null, productId, version, appTitle, dacId, reserved: false);
	}

	private static DatabaseContext CreateDatabaseContext(Guid serverReferenceId, string databaseName, SPAppSource packageSource, string packageType, string collation, int installationLocaleId, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId)
	{
		ServerContext serverContext = new ServerContext(serverReferenceId);
		return new DatabaseContext(serverContext, databaseName, DatabaseProviderUtils.PackageSourceFromSPAppSource(packageSource), packageType, collation, installationLocaleId, siteId, siteSubscriptionId, appInstanceId, timeZoneId, null);
	}

	private string GetPackageType()
	{
		return ((SPDatabaseDeploymentGroupTaskData)TaskState).PackageType;
	}

	private string GetCollation()
	{
		return ((SPDatabaseDeploymentGroupTaskData)TaskState).Collation;
	}

	private string GetTimeZoneInformation()
	{
		using SPSite sPSite = new SPSite(base.SiteId);
		using SPWeb sPWeb = sPSite.OpenWeb(base.WebId);
		SPTimeZone timeZone = sPWeb.RegionalSettings.TimeZone;
		return timeZone.KeyName;
	}

	private DatabaseContext RetrieveDatabaseContext(string databaseNameKey)
	{
		return RetrieveDatabaseContext(databaseNameKey, Guid.NewGuid(), new Version(1, 0, 0, 0), string.Empty, Guid.NewGuid());
	}

	private DatabaseContext RetrieveDatabaseContext(string databaseNameKey, Guid productId, Version version, string appTitle, Guid dacId)
	{
		string appInstallationProperty = GetAppInstallationProperty(databaseNameKey);
		string appInstallationProperty2 = GetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId);
		return CreateDatabaseContext(new Guid(appInstallationProperty2), appInstallationProperty, PackageSource, GetPackageType(), GetCollation(), InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, GetTimeZoneInformation(), productId, version, appTitle, dacId);
	}

	private Uri GetAppPartUri()
	{
		SPDatabaseDeploymentGroupTaskData sPDatabaseDeploymentGroupTaskData = taskState as SPDatabaseDeploymentGroupTaskData;
		return sPDatabaseDeploymentGroupTaskData.AppParts.Keys.First();
	}

	private void ExecuteScriptOnDatabase(Stream dataPopulationScriptStream, string databaseName, string dboName, SecureString dboPass, string serverName)
	{
		SqlAzureExecuteScriptStreamCommand sqlAzureExecuteScriptStreamCommand = new SqlAzureExecuteScriptStreamCommand();
		sqlAzureExecuteScriptStreamCommand.DbAdminName = dboName;
		sqlAzureExecuteScriptStreamCommand.DbAdminPassword = SPSecureString.ToString(dboPass);
		sqlAzureExecuteScriptStreamCommand.DbName = databaseName;
		sqlAzureExecuteScriptStreamCommand.ServerName = serverName;
		sqlAzureExecuteScriptStreamCommand.ScriptStream = dataPopulationScriptStream;
		ULS.SendTraceTag(1353440u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup - Executing Data Population Script, cmd='{0}'. {1}", sqlAzureExecuteScriptStreamCommand.ToString(), TaskContext.Current.ToString());
		sqlAzureExecuteScriptStreamCommand.Run();
	}

	private void VerifyContextMatch(DatabaseContext dbContext, ProvisionedDatabaseContext provisionedDatabaseContext)
	{
	}

	public void GetConnectionStringParts(out string sssTargetAppId, out string databaseName, out Guid serverReferenceId)
	{
		sssTargetAppId = GetAppInstallationProperty(DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId);
		databaseName = GetAppInstallationProperty(DatabaseDeploymentConstants.DbName);
		serverReferenceId = Guid.Parse(GetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId));
	}

	private void VerifyAutoProvisionEnabled()
	{
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		PopErrorFromContext();
		if (sPSite == null)
		{
			ULS.SendTraceTag(2429332u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: VerifyAutoProvisionEnabled: Failed to get SPSite, continuing.");
			return;
		}
		bool flag;
		using (sPSite)
		{
			flag = SPAppDeploymentUtility.IsDatabaseProviderEnabled(sPSite);
		}
		if (flag)
		{
			return;
		}
		PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Disabled");
		ULS.SendTraceTag(2429333u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Attempted app deployment when it was disabled. Preview Features Enabled: {0} . {1}", flag.ToString(), TaskContext.Current.ToString());
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AutoProvisioningDisabled"));
	}

	internal bool IsAccessApp()
	{
		using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
		SPAppManifest appManifest = sPAppPackage.AppManifest;
		return appManifest.WebTemplateId == "ACCSVC#1";
	}

	private static bool IsFeatureFlighted(ExpFeatureId featureId)
	{
		return DarkDeploymentUtility.IsFeatureEnabled(featureId);
	}

	private void AddAppWorkItem(DateTime deliveryTime, Guid subType)
	{
		try
		{
			using (SPSite sPSite = new SPSite(base.SiteId))
			{
				using SPWeb sPWeb = sPSite.OpenWeb(base.WebId);
				SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(sPSite, sPWeb, null, subType, Guid.Empty);
				sPWorkItemCollection.Add(deliveryTime, Guid.NewGuid(), subType, 1, Guid.NewGuid(), base.AppInstanceId, rememberWebId: true, (base.User == null) ? sPWeb.CurrentUser.ID : base.User.ID, null, null, inProgress: false);
			}
			ULS.SendTraceTag(6100117u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: AddAppWorkItem: AppInstanceId='{0}'; DeliveryTime='{1}'; WorkItemSubType='{2}'. Successful.", base.AppInstanceId, deliveryTime, subType);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6100118u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: AddAppWorkItem: AppInstanceId='{0}'; DeliveryTime='{1}'; WorkItemSubType='{2}'. Failed with exception: {3}", base.AppInstanceId, deliveryTime, subType, ex);
		}
	}

	private void AddAppDatabaseColdStorageWorkItem()
	{
		if (IsFeatureFlighted(ExpFeatureId.AccessOrphanDetection))
		{
			AddAppWorkItem(DateTime.UtcNow.AddHours(1.0), DatabaseDeploymentConstants.DatabaseColdStorageWorkItemType);
			return;
		}
		try
		{
			using (SPSite sPSite = new SPSite(base.SiteId))
			{
				using SPWeb sPWeb = sPSite.OpenWeb(base.WebId);
				SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(sPSite, sPWeb, null, DatabaseDeploymentConstants.DatabaseColdStorageWorkItemType, Guid.Empty);
				sPWorkItemCollection.Add(DateTime.UtcNow.AddHours(1.0), base.AppInstanceId, DatabaseDeploymentConstants.DatabaseColdStorageWorkItemType, 1, Guid.NewGuid(), base.AppInstanceId, rememberWebId: true, (base.User == null) ? sPWeb.CurrentUser.ID : base.User.ID, null, null, inProgress: false);
			}
			ULS.SendTraceTag(4325955u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: AddAppDatabaseColdStorageWorkItem: AppInstanceId='{0}'. Successful.", base.AppInstanceId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4325956u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: AddAppDatabaseColdStorageWorkItem: AppInstanceId='{0}'. Failed with exception: {1}", base.AppInstanceId, ex);
		}
	}

	private void AddAccessOrphanDetectionWorkItem()
	{
		if (IsFeatureFlighted(ExpFeatureId.AccessOrphanDetection))
		{
			AddAppWorkItem(DateTime.UtcNow.AddDays(1.0), DatabaseDeploymentConstants.AccessOrphanAppDetectionWorkItemType);
		}
	}

	private void DeleteAppWorkItem(Guid subType)
	{
		try
		{
			using SPSite sPSite = new SPSite(base.SiteId);
			using SPWeb parentWeb = sPSite.OpenWeb(base.WebId);
			SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(sPSite, parentWeb, null, subType, Guid.Empty);
			sPWorkItemCollection.MustGetAllWorkItems = true;
			sPSite.GetWorkItems(sPWorkItemCollection, out var _, out var _, out var _);
			ULS.SendTraceTag(6100119u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeleteAppWorkItem: Get a list of workitems matching the timerjob type. WorkItemSubType='{0}'; Count = '{1}'. ", subType, sPWorkItemCollection.Count);
			foreach (SPWorkItem item in sPWorkItemCollection)
			{
				if (item.ItemGuid.Equals(base.AppInstanceId))
				{
					sPWorkItemCollection.DeleteWorkItem(item.Id);
					ULS.SendTraceTag(6100120u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeleteAppWorkItem: AppInstanceId='{0}'; WorkItemId='{1}'; WorkItemSubType='{2}'; InternalState='{3}'. Successful.", base.AppInstanceId, item.Id, item.SubType, item.InternalState);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6100121u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: DeleteAppWorkItem: AppInstanceId='{0}'. Failed with exception: {1}", base.AppInstanceId, ex);
		}
	}

	private void DeleteAppDatabaseColdStorageWorkItem()
	{
		ULS.SendTraceTag(6100122u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeleteAppDatabaseColdStorageWorkItem: Delete work item for app. AppInstanceId='{0}'.", base.AppInstanceId);
		if (IsFeatureFlighted(ExpFeatureId.AccessOrphanDetection))
		{
			DeleteAppWorkItem(DatabaseDeploymentConstants.DatabaseColdStorageWorkItemType);
			return;
		}
		try
		{
			using (SPSite sPSite = new SPSite(base.SiteId))
			{
				using SPWeb parentWeb = sPSite.OpenWeb(base.WebId);
				SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(sPSite, parentWeb, null, DatabaseDeploymentConstants.DatabaseColdStorageWorkItemType, Guid.Empty);
				sPWorkItemCollection.DeleteWorkItem(base.AppInstanceId);
			}
			ULS.SendTraceTag(4325957u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeleteAppDatabaseColdStorageWorkItem: AppInstanceId='{0}'. Successful.", base.AppInstanceId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4325958u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: DeleteAppDatabaseColdStorageWorkItem: AppInstanceId='{0}'. Failed with exception: {1}", base.AppInstanceId, ex);
		}
	}

	private void DeleteAccessOrphanDetectionWorkItem()
	{
		if (IsFeatureFlighted(ExpFeatureId.AccessOrphanDetection))
		{
			DeleteAppWorkItem(DatabaseDeploymentConstants.AccessOrphanAppDetectionWorkItemType);
		}
	}
}
