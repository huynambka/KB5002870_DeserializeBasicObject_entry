using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.AppManagement;

[AppManagementServiceApplicationBackupBehavior]
[Guid("fb49f3f6-1bd1-4869-a850-5935e747192b")]
internal class AppManagementServiceApplication : SPScaleOutDatabaseServiceApplicationBase, ISPScaleOutDatabaseMapProvider, IAppManagementServiceApplication
{
	[AttributeUsage(AttributeTargets.Class)]
	private sealed class AppManagementServiceApplicationBackupBehaviorAttribute : IisWebServiceApplicationBackupBehaviorAttribute
	{
		private AppManagementServiceApplication AppManagementServiceApplication => base.ServiceApplication as AppManagementServiceApplication;

		public override void AddChildObjects(SPBackupRestoreObject self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			base.AddChildObjects(self);
			ULS.SendTraceTag(295390u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagementServiceApplicationBackupBehaviorAttribute: Storing type name and description for AppManagementServiceApplication.");
			self.Information.SetParameter("SPTypeName", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationTypeName"));
			self.Information.SetParameter("SPDescription", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationDescription"));
			ULS.SendTraceTag(295391u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagementServiceApplicationBackupBehaviorAttribute: Adding app management databases to the backup tree.");
			foreach (AppManagementServiceDatabase database in AppManagementServiceApplication.Databases)
			{
				database.AddBackupObjects(self);
				database.CanSelectForBackup = false;
				database.CanSelectForRestore = false;
			}
		}

		public override bool OnPostRestore(object sender, SPRestoreInformation args)
		{
			ULS.SendTraceTag(295392u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "AppManagementServiceApplicationBackupBehaviorAttribute.OnPostRestore begining");
			foreach (SPBackupRestoreObject child in args.Children)
			{
				if (child == null)
				{
					args.Log(SPBackupRestoreLogSeverity.Warning, string.Format(CultureInfo.CurrentCulture, "Skipping the null child when restoring object '{0}'.", new object[1] { args.GetParameter("SPName") }));
					continue;
				}
				AppManagementServiceDatabase appManagementServiceDatabase = child.IBackupRestore as AppManagementServiceDatabase;
				if (appManagementServiceDatabase != null)
				{
					AppManagementServiceApplication.UpdateDatabase(child.Information.GetParameter("SPServer"), child.Information.GetParameter("SPName"), appManagementServiceDatabase);
				}
			}
			ULS.SendTraceTag(295393u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagementServiceApplicationBackupBehaviorAttribute: Removing the range mapping entry from config db.");
			ULS.SendTraceTag(295394u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagementServiceApplicationBackupBehaviorAttribute: refreshing the range mapping entry in config db.");
			bool result = base.OnPostRestore(sender, args);
			ULS.SendTraceTag(295395u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "AppManagementServiceApplicationBackupBehaviorAttribute.OnPostRestore end");
			return result;
		}
	}

	internal const string ServiceNamespace = "http://schemas.microsoft.com/sharepoint/soap/";

	internal const string AppManagementApplicationClassId = "149836e0-c362-442f-810e-76e7c463ada9";

	internal const string AppManagementApplicationVersion = "1.0.0.0";

	internal const string ConfigurationNameHttp = "http";

	internal const string ConfigurationNameHttps = "https";

	internal const int TenantPartitionDeleteChunkSize = 100;

	private const string PartitionOptionsKey = "Microsoft.SharePoint.Utilities.SPPartitionOptions";

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private List<AppManagementServiceDatabase> databases = new List<AppManagementServiceDatabase>();

	private static SPReaderWriterLock schemaLock = new SPReaderWriterLock("AppManagementServiceProxySchema", ULSCat.msoulscat_WSS_AppManagement, 20000, LockRecursionPolicy.NoRecursion);

	private static int partitionKeySize = -1;

	public IEnumerable<AppManagementServiceDatabase> Databases => DatabaseList;

	public override string TypeName => SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationTypeName");

	public override Guid ApplicationClassId => new Guid("149836e0-c362-442f-810e-76e7c463ada9");

	public override Version ApplicationVersion => new Version("1.0.0.0");

	public override SPAdministrationLink PropertiesLink => new SPAdministrationLink("/_admin/NewAppMngServiceApp.aspx?id=" + base.Id.ToString());

	private List<AppManagementServiceDatabase> DatabaseList
	{
		get
		{
			List<AppManagementServiceDatabase> list = databases;
			if (list == null)
			{
				list = (databases = new List<AppManagementServiceDatabase>());
			}
			return list;
		}
	}

	protected override string InstallPath => SPUtility.GetCurrentGenericSetupPath("WebServices\\AppMng");

	protected override string VirtualPath => "AppMng.svc";

	protected int PartitionKeySize
	{
		get
		{
			if (partitionKeySize == -1)
			{
				using (schemaLock.AcquireWriterLock())
				{
					if (partitionKeySize == -1)
					{
						partitionKeySize = SPAppManagementSqlSchema.SchemaLatest.PartitionKeySize;
					}
				}
			}
			return partitionKeySize;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppManagementServiceApplication()
	{
	}

	private AppManagementServiceApplication(string name, AppManagementService service, SPIisWebServiceApplicationPool applicationPool, AppManagementServiceDatabase database, SPPartitionOptions partitionOptions)
		: base(name, service, applicationPool)
	{
		if (database != null)
		{
			base.Properties["Microsoft.SharePoint.Utilities.SPPartitionOptions"] = partitionOptions;
			DatabaseList.Add(database);
		}
	}

	protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
	{
		base.OnProcessIdentityChanged(processSecurityIdentifier);
		foreach (AppManagementServiceDatabase database in Databases)
		{
			if (database != null && database.Status == SPObjectStatus.Online)
			{
				database.GrantAccess(processSecurityIdentifier, "SPDataAccess");
			}
		}
	}

	protected override void OnDependentProcessIdentityChanged()
	{
		ULS.SendTraceTag(295372u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagementSerivceApplication.OnDependentProcessIdentityChanged(): {0}", Name);
		base.OnDependentProcessIdentityChanged();
		foreach (AppManagementServiceDatabase database in Databases)
		{
			if (database != null && database.Status == SPObjectStatus.Online)
			{
				database.GrantServiceAndApplicationPoolAccess(this);
			}
		}
	}

	public override void SetAccessControl(SPIisWebServiceApplicationSecurity security)
	{
		if (security == null)
		{
			throw new ArgumentNullException("security");
		}
		base.SetAccessControl(security);
		foreach (SecurityIdentifier item in GetAccountsInServiceAcl(security))
		{
			EnsureApplicationPoolAccess(item);
		}
	}

	private void EnsureApplicationPoolAccess(SecurityIdentifier sid)
	{
		if (sid == null)
		{
			throw new ArgumentNullException("sid");
		}
		foreach (AppManagementServiceDatabase database in Databases)
		{
			if (database != null && database.Status == SPObjectStatus.Online)
			{
				database.EnsureApplicationPoolAccess(sid);
			}
		}
	}

	private HashSet<SecurityIdentifier> GetAccountsInServiceAcl(SPIisWebServiceApplicationSecurity security)
	{
		HashSet<SecurityIdentifier> hashSet = new HashSet<SecurityIdentifier>();
		if (security == null)
		{
			return hashSet;
		}
		foreach (SPAclAccessRule<SPIisWebServiceApplicationRights> accessRule in security.GetAccessRules())
		{
			if (SPClaimProviderManager.IsEncodedClaim(accessRule.Name))
			{
				SPClaim sPClaim = SPClaimProviderManager.Local.DecodeClaim(accessRule.Name);
				if (sPClaim != null && SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.UserLogonName) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, sPClaim.OriginalIssuer))
				{
					SecurityIdentifier securityIdentifierFromClaim = SPActiveDirectoryClaimProvider.GetSecurityIdentifierFromClaim(sPClaim);
					hashSet.Add(securityIdentifierFromClaim);
				}
			}
			else
			{
				NTAccount nTAccount = new NTAccount(accessRule.Name);
				SecurityIdentifier item = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	internal IEnumerable<SecurityIdentifier> GetDependentProcessAccounts()
	{
		HashSet<SecurityIdentifier> hashSet = new HashSet<SecurityIdentifier>();
		foreach (SecurityIdentifier dependentProcessIdentity in GetDependentProcessIdentities())
		{
			hashSet.Add(dependentProcessIdentity);
		}
		SPIisWebServiceApplicationSecurity accessControl = GetAccessControl();
		foreach (SecurityIdentifier item in GetAccountsInServiceAcl(accessControl))
		{
			hashSet.Add(item);
		}
		hashSet.Add(ApplicationPool.GetSecurityIdentifier());
		return hashSet;
	}

	internal static AppManagementServiceApplication Create(string name, AppManagementService service, SPIisWebServiceApplicationPool applicationPool, SPDatabaseParameters databaseParameters, bool createServiceApplicationProxy, bool addToDefaultProxyGroup, SPPartitionOptions partitionOptions)
	{
		if (null == service)
		{
			throw new ArgumentNullException("service");
		}
		if (databaseParameters == null)
		{
			throw new ArgumentNullException("databaseParameters");
		}
		if (null == applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		ULS.SendTraceTag(295373u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Entering AppManagementServiceApplication::Create()");
		AppManagementServiceDatabase database = null;
		if (!string.IsNullOrEmpty(databaseParameters.Database))
		{
			database = AppManagementServiceDatabase.Create(databaseParameters, needsWholeDataRange: true);
		}
		ULS.SendTraceTag(295375u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Creating service application");
		AppManagementServiceApplication appManagementServiceApplication = new AppManagementServiceApplication(name, service, applicationPool, database, partitionOptions);
		ULS.SendTraceTag(295376u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Updating service application");
		appManagementServiceApplication.Update(ensure: true);
		if (createServiceApplicationProxy)
		{
			ULS.SendTraceTag(295377u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Creating the service app proxy");
			AppManagementServiceProxy value = service.Farm.Services.GetValue<AppManagementServiceProxy>();
			if (null == value)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable"));
			}
			AppManagementServiceApplicationProxy appManagementServiceApplicationProxy = new AppManagementServiceApplicationProxy(name, value, appManagementServiceApplication.Uri, partitionOptions);
			appManagementServiceApplicationProxy.Update(ensure: true);
			if (addToDefaultProxyGroup)
			{
				ULS.SendTraceTag(295378u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Add service app proxy to the default proxy group");
				SPServiceApplicationProxyGroup sPServiceApplicationProxyGroup = SPServiceApplicationProxyGroup.Default;
				sPServiceApplicationProxyGroup.Add(appManagementServiceApplicationProxy);
				sPServiceApplicationProxyGroup.Update();
			}
		}
		ULS.SendTraceTag(295379u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Register end points");
		SPIisWebServiceEndpoint defaultEndpoint = appManagementServiceApplication.AddServiceEndpoint("http", SPIisWebServiceBindingType.Http, string.Empty);
		appManagementServiceApplication.AddServiceEndpoint("https", SPIisWebServiceBindingType.Https, "secure");
		appManagementServiceApplication.DefaultEndpoint = defaultEndpoint;
		appManagementServiceApplication.Update();
		return appManagementServiceApplication;
	}

	public void Update(List<SPDatabaseParameters> parametersForDatabases, SPIisWebServiceApplicationPool applicationPool)
	{
		ULS.SendTraceTag(1329174u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Updating App Management Service Application with id {0}.", new object[1] { base.Id }));
		bool needsWholeDataRange = parametersForDatabases.Count == 1 && DatabaseList.Count <= 1;
		try
		{
			Dictionary<AppManagementServiceDatabase, SPDatabaseParameters> dictionary = new Dictionary<AppManagementServiceDatabase, SPDatabaseParameters>();
			foreach (SPDatabaseParameters parametersForDatabase in parametersForDatabases)
			{
				bool flag = false;
				string text = null;
				foreach (AppManagementServiceDatabase database in Databases)
				{
					if (database.IsMatch(parametersForDatabase))
					{
						dictionary.Add(database, parametersForDatabase);
						flag = true;
						break;
					}
					if (database.Name == parametersForDatabase.Database)
					{
						text = database.Name;
						break;
					}
				}
				if (!flag)
				{
					if (text != null)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationUpdateDatabaseNameConflict", text));
					}
					AppManagementServiceDatabase item = AppManagementServiceDatabase.Create(parametersForDatabase, needsWholeDataRange);
					DatabaseList.Add(item);
				}
			}
			foreach (KeyValuePair<AppManagementServiceDatabase, SPDatabaseParameters> item2 in dictionary)
			{
				item2.Key.AddFailoverServiceInstance(item2.Value.FailoverPartner);
				item2.Key.Username = item2.Value.Username;
				item2.Key.Password = item2.Value.Password;
				item2.Key.Update();
			}
			List<AppManagementServiceDatabase> list = new List<AppManagementServiceDatabase>();
			foreach (AppManagementServiceDatabase database2 in Databases)
			{
				bool flag2 = false;
				foreach (SPDatabaseParameters parametersForDatabase2 in parametersForDatabases)
				{
					if (database2.IsMatch(parametersForDatabase2))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					list.Add(database2);
				}
			}
			foreach (AppManagementServiceDatabase item3 in list)
			{
				DatabaseList.Remove(item3);
			}
			ApplicationPool = applicationPool;
			Update();
			foreach (AppManagementServiceDatabase item4 in list)
			{
				item4.Delete();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1329175u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Error Occurred while updating App Management Service Application with id {0}. Details: {1}", new object[2] { base.Id, ex.Message }));
			throw;
		}
	}

	public override void Provision()
	{
		ULS.SendTraceTag(295380u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Entering AppManagementServiceApplication::Provision()");
		Status = SPObjectStatus.Provisioning;
		Update();
		try
		{
			foreach (AppManagementServiceDatabase database in Databases)
			{
				if (database != null)
				{
					try
					{
						database.Provision();
						database.GrantServiceAndApplicationPoolAccess(this);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(295381u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Database provision failed with the following error: {0}.", ex);
						throw;
					}
				}
			}
			ULS.SendTraceTag(295382u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Finished provisioning databases.");
			base.Provision();
			ULS.SendTraceTag(295383u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Finished superclass provisioning.");
		}
		catch
		{
			Status = SPObjectStatus.Offline;
			Update();
			throw;
		}
		Status = SPObjectStatus.Online;
		Update();
		ULS.SendTraceTag(295384u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Exiting AppManagementServiceApplication::Provision()");
	}

	public override void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(295385u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Entering AppManagementServiceApplication::Unprovision()");
		Status = SPObjectStatus.Unprovisioning;
		Update();
		base.Unprovision(deleteData);
		if (deleteData)
		{
			foreach (AppManagementServiceDatabase database in Databases)
			{
				if (database != null)
				{
					database.Unprovision();
				}
			}
		}
		Status = SPObjectStatus.Disabled;
		Update();
		ULS.SendTraceTag(295386u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Exiting AppManagementServiceApplication::Unprovision()");
	}

	public override void Delete()
	{
		ULS.SendTraceTag(295387u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Deleting AppManagement application named : {0}", Name);
		IEnumerable<AppManagementServiceDatabase> enumerable = Databases;
		databases = new List<AppManagementServiceDatabase>();
		base.Delete();
		foreach (AppManagementServiceDatabase item in enumerable)
		{
			if (item != null)
			{
				item.Delete();
			}
		}
		ULS.SendTraceTag(295388u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Application deleted");
	}

	internal override ISPScaleOutDatabaseMapProvider GetMapProvider()
	{
		return this;
	}

	internal override SPScaleOutDatabase CreateAndProvisionDatabase(SPDatabaseParameters databaseParameters)
	{
		if (DoesDatabaseExist(databaseParameters.Server, databaseParameters.Database))
		{
			ULS.SendTraceTag(295389u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Database already exists {0}, {1}. Deleting the database object.", databaseParameters.Database, databaseParameters.Server);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceDatabaseAlreadyExists", databaseParameters.Database, databaseParameters.Server));
		}
		AppManagementServiceDatabase appManagementServiceDatabase = AppManagementServiceDatabase.Create(databaseParameters);
		try
		{
			if (base.DeferUpgradeActions)
			{
				appManagementServiceDatabase.ShouldDeferUpgradeActions = base.DeferUpgradeActions;
			}
			appManagementServiceDatabase.Provision();
			appManagementServiceDatabase.GrantServiceAndApplicationPoolAccess(this);
			return appManagementServiceDatabase;
		}
		catch (Exception)
		{
			appManagementServiceDatabase.Delete();
			throw;
		}
	}

	internal override void AttachDatabase(SPScaleOutDatabase database)
	{
		AppManagementServiceDatabase appManagementServiceDatabase = database as AppManagementServiceDatabase;
		_ = appManagementServiceDatabase == null;
		DatabaseList.Add(appManagementServiceDatabase);
		Update();
	}

	internal override void DetachDatabase(SPScaleOutDatabase database)
	{
		AppManagementServiceDatabase appManagementServiceDatabase = null;
		foreach (AppManagementServiceDatabase database2 in DatabaseList)
		{
			if (database2.Id == database.Id)
			{
				appManagementServiceDatabase = database2;
				break;
			}
		}
		if (appManagementServiceDatabase != null)
		{
			DatabaseList.Remove(appManagementServiceDatabase);
			Update();
			return;
		}
		ULS.SendTraceTag(860615u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Database to detach does not exist in the service application. Database name: {0}, Server: {1}", database.Name, database.NormalizedDataSource);
		throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementDatabaseToDetachDoesNotExist"));
	}

	internal override IList<SPScaleOutDatabase> GetScaleOutDatabases()
	{
		List<SPScaleOutDatabase> list = new List<SPScaleOutDatabase>();
		foreach (AppManagementServiceDatabase database in Databases)
		{
			if (database != null)
			{
				list.Add(database);
			}
		}
		return list;
	}

	internal override SPScaleOutDatabaseSqlSchema GetSchema()
	{
		return SPAppManagementSqlSchema.SchemaLatest;
	}

	internal override SqlPartitionKey GetTenantRangeSqlPartitionKey(Guid tenantId)
	{
		byte[] startId = AppManagementServiceDatabase.GenerateMinCompositeKeyForTenant(tenantId);
		byte[] endId = AppManagementServiceDatabase.GenerateMaxCompositeKeyForTenant(tenantId);
		SqlPartitionKey sqlPartitionKey = new SqlPartitionKey(startId, endId);
		sqlPartitionKey.PartitionType = SqlPartitionType.SiteSubscriptionId;
		return sqlPartitionKey;
	}

	internal override int GetTenantPartitionDeleteChunkSize()
	{
		return 100;
	}

	internal override int GetTenantIdByteOffsetInPartitionKey()
	{
		return 0;
	}

	internal override Guid TransformTenantId(Guid tenantId)
	{
		Guid empty = Guid.Empty;
		if (tenantId == Guid.Empty)
		{
			return SPServiceApplicationUtilities.DefaultPartitionId;
		}
		return base.TransformTenantId(tenantId);
	}

	public Guid SetDeploymentId(Guid tenantId, Guid deploymentId)
	{
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(tenantId, AppManagementDataSetType.SiteSubscriptionInformation);
		Guid empty = Guid.Empty;
		SqlParameter errorCodeParameter = null;
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_SetDeploymentId(array, deploymentId, out errorCodeParameter);
		return (Guid)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
			errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
			if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
			{
				return Guid.Empty;
			}
			if (sPSqlDataReader.Read())
			{
				return AppManagementServiceApplicationProxy.GetDeploymentIdFromSqlDataReader(sPSqlDataReader);
			}
			return Guid.Empty;
		}, this, command, array);
	}

	internal static SPAppLicenseCollection AcquireEntitlementsForRenewal(Guid startingTenantId, Guid startingProductId, Guid startingLicenseId, Guid retrialMappingsTicket, out Guid mappingsTicket, AppManagementServiceApplication serviceApplication, SPContentDatabase contentDatabase)
	{
		using (new SPMonitoredScope("AppManagementServiceApplication.AcquireEntitlementsForRenewal"))
		{
			AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState = null;
			byte[] compositeKeyStart = AppManagementServiceDatabase.GenerateCompositeKey(startingTenantId, AppManagementDataSetType.AppLicensing, startingProductId);
			byte[] compositeKeyEnd = AppManagementServiceDatabase.GenerateCompositeKey(AppManagementServiceApplicationProxy.MaxGuid, AppManagementDataSetType.AppLicensing, AppManagementServiceApplicationProxy.MaxGuid);
			SqlParameter RangeStart = null;
			SqlParameter RangeEnd = null;
			List<SPScaleOutDataRange> list = new List<SPScaleOutDataRange>();
			using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_AcquireEntitlementsForRenewal(out RangeStart, startingLicenseId, 1000, out RangeEnd))
			{
				executingOverMultipleDatabasesState = (AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabasesReportGaps(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, object stateObject)
				{
					AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState2 = stateObject as AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState;
					int num = 0;
					num = executingOverMultipleDatabasesState2?.MaxItemCountToFetch ?? 1000;
					sPSqlCommand.Parameters["@BatchSize"].Value = num;
					using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
					if (sPSqlDataReader == null)
					{
						ULS.SendTraceTag(8184028u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "The SQL Data Reader is null");
						throw new SPException("Error during SQL command.  Unable to read from app management database.");
					}
					List<SPAppLicense> list2 = new List<SPAppLicense>();
					while (sPSqlDataReader.Read())
					{
						SPAppLicense item = AppManagementServiceApplicationProxy.CreateAppLicenseFromReader(sPSqlDataReader, skipTokenValidation: true);
						list2.Add(item);
					}
					return list2;
				}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
				{
					continueOnNextDatabase = true;
					AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState2 = stateObject as AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState;
					if (executingOverMultipleDatabasesState2 == null)
					{
						executingOverMultipleDatabasesState2 = new AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState(1000)
						{
							Result = new List<SPAppLicense>()
						};
					}
					List<SPAppLicense> list2 = (List<SPAppLicense>)executingOverMultipleDatabasesState2.Result;
					List<SPAppLicense> list3 = (List<SPAppLicense>)recordsObj;
					list2.AddRange(list3);
					executingOverMultipleDatabasesState2.MaxItemCountToFetch -= list3.Count;
					if (executingOverMultipleDatabasesState2.MaxItemCountToFetch <= 0)
					{
						continueOnNextDatabase = false;
					}
					return executingOverMultipleDatabasesState2;
				}, serviceApplication, command, compositeKeyStart, compositeKeyEnd, (!(serviceApplication == null)) ? serviceApplication.PartitionKeySize : 0, list, isGapRetrial: false, retrialMappingsTicket, out mappingsTicket, contentDatabase);
			}
			if (list.Count == 0)
			{
				mappingsTicket = Guid.Empty;
			}
			List<SPAppLicense> appLicenses = (List<SPAppLicense>)executingOverMultipleDatabasesState.Result;
			return new SPAppLicenseCollection(appLicenses);
		}
	}

	internal static IEnumerable<KeyValuePair<SPAppLicenseKey, int>> BulkImportLicense(List<SPAppLicense> renewedEntitlements, List<SPAppLicenseKey> entitlementsToBeDeleted, List<SPAppLicenseKey> entitlementsToBePreserved, List<SPAppLicenseKey> entitlementsToBeRetried, Dictionary<Guid, Guid> deploymentIdTenantIdMap, Guid startingTenantId, Guid startingProductId, Guid endingTenantId, Guid endingProductId, Guid retrialMappingsTicket, out Guid mappingsTicket, AppManagementServiceApplication serviceApplication, SPContentDatabase contentDatabase)
	{
		using (new SPMonitoredScope("AppManagementServiceApplication.BulkImportLicense"))
		{
			List<KeyValuePair<SPAppLicenseKey, int>> result = null;
			SPStoredProceduresAppMng.tvpLicenseList RenewedEntitlements = null;
			SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList EntitlementsToBeDeleted = null;
			SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList EntitlementsToBePreserved = null;
			SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList EntitlementsToBeRetried = null;
			SqlParameter RangeStart = null;
			SqlParameter RangeEnd = null;
			List<SPScaleOutDataRange> list = new List<SPScaleOutDataRange>();
			using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_BulkImportLicense(out RenewedEntitlements, out EntitlementsToBeDeleted, out EntitlementsToBePreserved, out EntitlementsToBeRetried, out RangeStart, out RangeEnd))
			{
				if (renewedEntitlements != null)
				{
					foreach (SPAppLicense renewedEntitlement in renewedEntitlements)
					{
						RenewedEntitlements.Add(AppManagementServiceDatabase.GenerateCompositeKey(renewedEntitlement.TenantId, AppManagementDataSetType.AppLicensing, renewedEntitlement.ProductId), renewedEntitlement.LicenseId, PurchaserIdentity: renewedEntitlement.PurchaserIdentity, LicenseType: (byte)renewedEntitlement.LicenseType, MaxUserCount: (renewedEntitlement.MaxUserCount == -1) ? ((int?)null) : new int?(renewedEntitlement.MaxUserCount), ExpirationDate: (renewedEntitlement.ExpirationDate == DateTime.MaxValue) ? ((DateTime?)null) : new DateTime?(renewedEntitlement.ExpirationDate), AssetId: renewedEntitlement.AssetId, DeploymentId: renewedEntitlement.DeploymentId, LicenseAcquisitionDate: renewedEntitlement.LicenseAcquisitionDate, TokenExpiryDate: renewedEntitlement.TokenExpiryDate, ContentMarket: renewedEntitlement.ContentMarket, BillingMarket: renewedEntitlement.BillingMarket, RawXMLEntitlementToken: renewedEntitlement.RawXMLLicenseToken, OmexLicenseType: (byte)renewedEntitlement.OmexLicenseType, IsTestLicense: renewedEntitlement.IsTestLicense);
					}
				}
				if (entitlementsToBeDeleted != null)
				{
					foreach (SPAppLicenseKey item in entitlementsToBeDeleted)
					{
						EntitlementsToBeDeleted.Add(AppManagementServiceDatabase.GenerateCompositeKey(deploymentIdTenantIdMap[item.deploymentId], AppManagementDataSetType.AppLicensing, item.productId), item.purchaserId);
					}
				}
				if (entitlementsToBePreserved != null)
				{
					foreach (SPAppLicenseKey item2 in entitlementsToBePreserved)
					{
						EntitlementsToBePreserved.Add(AppManagementServiceDatabase.GenerateCompositeKey(deploymentIdTenantIdMap[item2.deploymentId], AppManagementDataSetType.AppLicensing, item2.productId), item2.purchaserId);
					}
				}
				if (entitlementsToBeRetried != null)
				{
					foreach (SPAppLicenseKey item3 in entitlementsToBeRetried)
					{
						EntitlementsToBeRetried.Add(AppManagementServiceDatabase.GenerateCompositeKey(deploymentIdTenantIdMap[item3.deploymentId], AppManagementDataSetType.AppLicensing, item3.productId), item3.purchaserId);
					}
				}
				KeyValuePair<SPAppLicenseKey, int> resultItem;
				result = (List<KeyValuePair<SPAppLicenseKey, int>>)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabasesReportGaps(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, object stateObject)
				{
					List<KeyValuePair<SPAppLicenseKey, int>> list2 = new List<KeyValuePair<SPAppLicenseKey, int>>();
					using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
					while (sPSqlDataReader.Read())
					{
						resultItem = CreateAppLicenseKeyWithErrorCodeFromReader(sPSqlDataReader);
						list2.Add(resultItem);
					}
					return list2;
				}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
				{
					continueOnNextDatabase = true;
					List<KeyValuePair<SPAppLicenseKey, int>> first = stateObject as List<KeyValuePair<SPAppLicenseKey, int>>;
					List<KeyValuePair<SPAppLicenseKey, int>> second = recordsObj as List<KeyValuePair<SPAppLicenseKey, int>>;
					if (stateObject == null)
					{
						stateObject = (first = new List<KeyValuePair<SPAppLicenseKey, int>>());
					}
					first = new List<KeyValuePair<SPAppLicenseKey, int>>(first.Concat(second));
					if (first.Count >= renewedEntitlements.Count())
					{
						continueOnNextDatabase = false;
					}
					return first;
				}, serviceApplication, command, AppManagementServiceDatabase.GenerateCompositeKey(startingTenantId, AppManagementDataSetType.AppLicensing, startingProductId), AppManagementServiceDatabase.GenerateCompositeKey(endingTenantId, AppManagementDataSetType.AppLicensing, endingProductId), (!(serviceApplication == null)) ? serviceApplication.PartitionKeySize : 0, list, isGapRetrial: false, retrialMappingsTicket, out mappingsTicket, contentDatabase);
			}
			if (list.Count == 0)
			{
				mappingsTicket = Guid.Empty;
			}
			return result;
		}
	}

	private static string ReadString(SPSqlDataReader reader, int ordinal)
	{
		if (reader.IsDBNull(ordinal))
		{
			return null;
		}
		return reader.GetString(ordinal);
	}

	internal static byte[] ReadBytes(SPSqlDataReader reader, int ordinal)
	{
		if (reader.IsDBNull(ordinal))
		{
			return null;
		}
		long bytes = reader.GetBytes(ordinal, 0L, null, 0, 0);
		byte[] array = new byte[bytes];
		int num = 1024;
		long num2 = 0L;
		int num3 = 0;
		while (num2 < bytes)
		{
			num2 += reader.GetBytes(ordinal, num3, array, num3, num);
			num3 += num;
		}
		return array;
	}

	internal static KeyValuePair<SPAppLicenseKey, int> CreateAppLicenseKeyWithErrorCodeFromReader(SPSqlDataReader reader)
	{
		int index = 0;
		Guid tenantId = Guid.Empty;
		Guid productId = Guid.Empty;
		return new KeyValuePair<SPAppLicenseKey, int>(new SPAppLicenseKey(((index = AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(reader, index, out tenantId, out productId)) == 0) ? productId : productId, purchaserId: reader.GetString(index++), deploymentId: reader.GetGuid(index++)), reader.GetInt32(index++));
	}

	private bool DoesDatabaseExist(string dataSource, string databaseName)
	{
		if (string.IsNullOrEmpty(dataSource) || string.IsNullOrEmpty(databaseName))
		{
			return false;
		}
		foreach (AppManagementServiceDatabase database in Databases)
		{
			if (database != null && string.Compare(database.NormalizedDataSource, dataSource, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(database.Name, databaseName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public AppMngMapEntryData[] GetAppManagementDatabaseMap()
	{
		List<AppMngMapEntryData> list = new List<AppMngMapEntryData>();
		try
		{
			foreach (SPScaleOutDatabaseMapEntry item in GetServiceApplicationScaleOutDatabaseMap())
			{
				AppMngMapEntryData appMngMapEntryData = new AppMngMapEntryData();
				appMngMapEntryData.CompositeKeyStart = item.CompositeKeyStart;
				appMngMapEntryData.CompositeKeyEnd = item.CompositeKeyEnd;
				appMngMapEntryData.ConnectionString = item.DatabaseConnectionInformation.ConnectionString;
				appMngMapEntryData.IsSqlAzure = item.DatabaseConnectionInformation.IsSqlAzure;
				list.Add(appMngMapEntryData);
			}
		}
		catch (SPException ex)
		{
			throw new AppManagementServiceException(ex.Message).GetFaultException();
		}
		return list.ToArray();
	}

	public IList<SPScaleOutDatabaseMapEntry> GetScaleOutDatabaseMap()
	{
		return GetServiceApplicationScaleOutDatabaseMap();
	}

	private void UpdateDatabase(string oldDataSource, string oldDatabaseName, AppManagementServiceDatabase newDatabase)
	{
		bool flag = false;
		DatabaseList.RemoveAll((AppManagementServiceDatabase db) => db == null);
		for (int num = 0; num < DatabaseList.Count; num++)
		{
			AppManagementServiceDatabase appManagementServiceDatabase = DatabaseList[num];
			if (string.Compare(appManagementServiceDatabase.NormalizedDataSource, oldDataSource, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(appManagementServiceDatabase.Name, oldDatabaseName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				flag = true;
				DatabaseList[num] = newDatabase;
				break;
			}
		}
		if (!flag)
		{
			DatabaseList.Add(newDatabase);
		}
		if (newDatabase.Status == SPObjectStatus.Online)
		{
			newDatabase.GrantServiceAndApplicationPoolAccess(this);
		}
		Update();
	}
}
