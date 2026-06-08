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

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x0200389A RID: 14490
	[Guid("fb49f3f6-1bd1-4869-a850-5935e747192b")]
	[AppManagementServiceApplication.AppManagementServiceApplicationBackupBehaviorAttribute]
	internal class AppManagementServiceApplication : SPScaleOutDatabaseServiceApplicationBase, ISPScaleOutDatabaseMapProvider, IAppManagementServiceApplication
	{
		// Token: 0x060218B1 RID: 137393 RVA: 0x00BB1D40 File Offset: 0x00BAFF40
		[EditorBrowsable(EditorBrowsableState.Never)]
		public AppManagementServiceApplication()
		{
		}

		// Token: 0x060218B2 RID: 137394 RVA: 0x00BB1D54 File Offset: 0x00BAFF54
		private AppManagementServiceApplication(string name, AppManagementService service, SPIisWebServiceApplicationPool applicationPool, AppManagementServiceDatabase database, SPPartitionOptions partitionOptions)
			: base(name, service, applicationPool)
		{
			if (database != null)
			{
				base.Properties["Microsoft.SharePoint.Utilities.SPPartitionOptions"] = partitionOptions;
				this.DatabaseList.Add(database);
			}
		}

		// Token: 0x1700A8C2 RID: 43202
		// (get) Token: 0x060218B3 RID: 137395 RVA: 0x00BB1DA3 File Offset: 0x00BAFFA3
		public IEnumerable<AppManagementServiceDatabase> Databases
		{
			get
			{
				return this.DatabaseList;
			}
		}

		// Token: 0x1700A8C3 RID: 43203
		// (get) Token: 0x060218B4 RID: 137396 RVA: 0x00BB1DAB File Offset: 0x00BAFFAB
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationTypeName", new object[0]);
			}
		}

		// Token: 0x1700A8C4 RID: 43204
		// (get) Token: 0x060218B5 RID: 137397 RVA: 0x00BB1DC2 File Offset: 0x00BAFFC2
		public override Guid ApplicationClassId
		{
			get
			{
				return new Guid("149836e0-c362-442f-810e-76e7c463ada9");
			}
		}

		// Token: 0x1700A8C5 RID: 43205
		// (get) Token: 0x060218B6 RID: 137398 RVA: 0x00BB1DCE File Offset: 0x00BAFFCE
		public override Version ApplicationVersion
		{
			get
			{
				return new Version("1.0.0.0");
			}
		}

		// Token: 0x1700A8C6 RID: 43206
		// (get) Token: 0x060218B7 RID: 137399 RVA: 0x00BB1DDC File Offset: 0x00BAFFDC
		public override SPAdministrationLink PropertiesLink
		{
			get
			{
				return new SPAdministrationLink("/_admin/NewAppMngServiceApp.aspx?id=" + base.Id.ToString());
			}
		}

		// Token: 0x1700A8C7 RID: 43207
		// (get) Token: 0x060218B8 RID: 137400 RVA: 0x00BB1E0C File Offset: 0x00BB000C
		private List<AppManagementServiceDatabase> DatabaseList
		{
			get
			{
				List<AppManagementServiceDatabase> list = this.databases;
				if (list == null)
				{
					list = new List<AppManagementServiceDatabase>();
					this.databases = list;
				}
				return list;
			}
		}

		// Token: 0x1700A8C8 RID: 43208
		// (get) Token: 0x060218B9 RID: 137401 RVA: 0x00BB1E31 File Offset: 0x00BB0031
		protected override string InstallPath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath("WebServices\\AppMng");
			}
		}

		// Token: 0x1700A8C9 RID: 43209
		// (get) Token: 0x060218BA RID: 137402 RVA: 0x00BB1E3D File Offset: 0x00BB003D
		protected override string VirtualPath
		{
			get
			{
				return "AppMng.svc";
			}
		}

		// Token: 0x1700A8CA RID: 43210
		// (get) Token: 0x060218BB RID: 137403 RVA: 0x00BB1E44 File Offset: 0x00BB0044
		protected int PartitionKeySize
		{
			get
			{
				if (AppManagementServiceApplication.partitionKeySize == -1)
				{
					using (AppManagementServiceApplication.schemaLock.AcquireWriterLock())
					{
						if (AppManagementServiceApplication.partitionKeySize == -1)
						{
							AppManagementServiceApplication.partitionKeySize = SPAppManagementSqlSchema.SchemaLatest.PartitionKeySize;
						}
					}
				}
				return AppManagementServiceApplication.partitionKeySize;
			}
		}

		// Token: 0x060218BC RID: 137404 RVA: 0x00BB1E9C File Offset: 0x00BB009C
		protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
		{
			base.OnProcessIdentityChanged(processSecurityIdentifier);
			foreach (AppManagementServiceDatabase appManagementServiceDatabase in this.Databases)
			{
				if (appManagementServiceDatabase != null && appManagementServiceDatabase.Status == SPObjectStatus.Online)
				{
					appManagementServiceDatabase.GrantAccess(processSecurityIdentifier, "SPDataAccess");
				}
			}
		}

		// Token: 0x060218BD RID: 137405 RVA: 0x00BB1F08 File Offset: 0x00BB0108
		protected override void OnDependentProcessIdentityChanged()
		{
			ULS.SendTraceTag(295372U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagementSerivceApplication.OnDependentProcessIdentityChanged(): {0}", new object[] { this.Name });
			base.OnDependentProcessIdentityChanged();
			foreach (AppManagementServiceDatabase appManagementServiceDatabase in this.Databases)
			{
				if (appManagementServiceDatabase != null && appManagementServiceDatabase.Status == SPObjectStatus.Online)
				{
					appManagementServiceDatabase.GrantServiceAndApplicationPoolAccess(this);
				}
			}
		}

		// Token: 0x060218BE RID: 137406 RVA: 0x00BB1F94 File Offset: 0x00BB0194
		public override void SetAccessControl(SPIisWebServiceApplicationSecurity security)
		{
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			base.SetAccessControl(security);
			foreach (SecurityIdentifier securityIdentifier in this.GetAccountsInServiceAcl(security))
			{
				this.EnsureApplicationPoolAccess(securityIdentifier);
			}
		}

		// Token: 0x060218BF RID: 137407 RVA: 0x00BB2000 File Offset: 0x00BB0200
		private void EnsureApplicationPoolAccess(SecurityIdentifier sid)
		{
			if (sid == null)
			{
				throw new ArgumentNullException("sid");
			}
			foreach (AppManagementServiceDatabase appManagementServiceDatabase in this.Databases)
			{
				if (appManagementServiceDatabase != null && appManagementServiceDatabase.Status == SPObjectStatus.Online)
				{
					appManagementServiceDatabase.EnsureApplicationPoolAccess(sid);
				}
			}
		}

		// Token: 0x060218C0 RID: 137408 RVA: 0x00BB2074 File Offset: 0x00BB0274
		private HashSet<SecurityIdentifier> GetAccountsInServiceAcl(SPIisWebServiceApplicationSecurity security)
		{
			HashSet<SecurityIdentifier> hashSet = new HashSet<SecurityIdentifier>();
			if (security == null)
			{
				return hashSet;
			}
			foreach (SPAclAccessRule<SPIisWebServiceApplicationRights> spaclAccessRule in security.GetAccessRules())
			{
				if (SPClaimProviderManager.IsEncodedClaim(spaclAccessRule.Name))
				{
					SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaim(spaclAccessRule.Name);
					if (spclaim != null && SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.UserLogonName) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, spclaim.OriginalIssuer))
					{
						SecurityIdentifier securityIdentifierFromClaim = SPActiveDirectoryClaimProvider.GetSecurityIdentifierFromClaim(spclaim);
						hashSet.Add(securityIdentifierFromClaim);
					}
				}
				else
				{
					NTAccount ntaccount = new NTAccount(spaclAccessRule.Name);
					SecurityIdentifier securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
					hashSet.Add(securityIdentifier);
				}
			}
			return hashSet;
		}

		// Token: 0x060218C1 RID: 137409 RVA: 0x00BB2154 File Offset: 0x00BB0354
		internal IEnumerable<SecurityIdentifier> GetDependentProcessAccounts()
		{
			HashSet<SecurityIdentifier> hashSet = new HashSet<SecurityIdentifier>();
			foreach (SecurityIdentifier securityIdentifier in this.GetDependentProcessIdentities())
			{
				hashSet.Add(securityIdentifier);
			}
			SPIisWebServiceApplicationSecurity accessControl = this.GetAccessControl();
			foreach (SecurityIdentifier securityIdentifier2 in this.GetAccountsInServiceAcl(accessControl))
			{
				hashSet.Add(securityIdentifier2);
			}
			hashSet.Add(this.ApplicationPool.GetSecurityIdentifier());
			return hashSet;
		}

		// Token: 0x060218C2 RID: 137410 RVA: 0x00BB220C File Offset: 0x00BB040C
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
			ULS.SendTraceTag(295373U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Entering AppManagementServiceApplication::Create()");
			AppManagementServiceDatabase appManagementServiceDatabase = null;
			if (!string.IsNullOrEmpty(databaseParameters.Database))
			{
				appManagementServiceDatabase = AppManagementServiceDatabase.Create(databaseParameters, true);
			}
			ULS.SendTraceTag(295375U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Creating service application");
			AppManagementServiceApplication appManagementServiceApplication = new AppManagementServiceApplication(name, service, applicationPool, appManagementServiceDatabase, partitionOptions);
			ULS.SendTraceTag(295376U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Updating service application");
			appManagementServiceApplication.Update(true);
			if (createServiceApplicationProxy)
			{
				ULS.SendTraceTag(295377U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Creating the service app proxy");
				AppManagementServiceProxy value = service.Farm.Services.GetValue<AppManagementServiceProxy>();
				if (null == value)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable", new object[0]));
				}
				AppManagementServiceApplicationProxy appManagementServiceApplicationProxy = new AppManagementServiceApplicationProxy(name, value, appManagementServiceApplication.Uri, partitionOptions);
				appManagementServiceApplicationProxy.Update(true);
				if (addToDefaultProxyGroup)
				{
					ULS.SendTraceTag(295378U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Add service app proxy to the default proxy group");
					SPServiceApplicationProxyGroup @default = SPServiceApplicationProxyGroup.Default;
					@default.Add(appManagementServiceApplicationProxy);
					@default.Update();
				}
			}
			ULS.SendTraceTag(295379U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Register end points");
			SPIisWebServiceEndpoint spiisWebServiceEndpoint = appManagementServiceApplication.AddServiceEndpoint("http", SPIisWebServiceBindingType.Http, string.Empty);
			appManagementServiceApplication.AddServiceEndpoint("https", SPIisWebServiceBindingType.Https, "secure");
			appManagementServiceApplication.DefaultEndpoint = spiisWebServiceEndpoint;
			appManagementServiceApplication.Update();
			return appManagementServiceApplication;
		}

		// Token: 0x060218C3 RID: 137411 RVA: 0x00BB23A0 File Offset: 0x00BB05A0
		public void Update(List<SPDatabaseParameters> parametersForDatabases, SPIisWebServiceApplicationPool applicationPool)
		{
			ULS.SendTraceTag(1329174U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Updating App Management Service Application with id {0}.", new object[] { base.Id }));
			bool flag = parametersForDatabases.Count == 1 && this.DatabaseList.Count <= 1;
			try
			{
				Dictionary<AppManagementServiceDatabase, SPDatabaseParameters> dictionary = new Dictionary<AppManagementServiceDatabase, SPDatabaseParameters>();
				foreach (SPDatabaseParameters spdatabaseParameters in parametersForDatabases)
				{
					bool flag2 = false;
					string text = null;
					foreach (AppManagementServiceDatabase appManagementServiceDatabase in this.Databases)
					{
						if (appManagementServiceDatabase.IsMatch(spdatabaseParameters))
						{
							dictionary.Add(appManagementServiceDatabase, spdatabaseParameters);
							flag2 = true;
							break;
						}
						if (appManagementServiceDatabase.Name == spdatabaseParameters.Database)
						{
							text = appManagementServiceDatabase.Name;
							break;
						}
					}
					if (!flag2)
					{
						if (text != null)
						{
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationUpdateDatabaseNameConflict", new object[] { text }));
						}
						AppManagementServiceDatabase appManagementServiceDatabase2 = AppManagementServiceDatabase.Create(spdatabaseParameters, flag);
						this.DatabaseList.Add(appManagementServiceDatabase2);
					}
				}
				foreach (KeyValuePair<AppManagementServiceDatabase, SPDatabaseParameters> keyValuePair in dictionary)
				{
					keyValuePair.Key.AddFailoverServiceInstance(keyValuePair.Value.FailoverPartner);
					keyValuePair.Key.Username = keyValuePair.Value.Username;
					keyValuePair.Key.Password = keyValuePair.Value.Password;
					keyValuePair.Key.Update();
				}
				List<AppManagementServiceDatabase> list = new List<AppManagementServiceDatabase>();
				foreach (AppManagementServiceDatabase appManagementServiceDatabase3 in this.Databases)
				{
					bool flag3 = false;
					foreach (SPDatabaseParameters spdatabaseParameters2 in parametersForDatabases)
					{
						if (appManagementServiceDatabase3.IsMatch(spdatabaseParameters2))
						{
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						list.Add(appManagementServiceDatabase3);
					}
				}
				foreach (AppManagementServiceDatabase appManagementServiceDatabase4 in list)
				{
					this.DatabaseList.Remove(appManagementServiceDatabase4);
				}
				this.ApplicationPool = applicationPool;
				this.Update();
				foreach (AppManagementServiceDatabase appManagementServiceDatabase5 in list)
				{
					appManagementServiceDatabase5.Delete();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1329175U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Error Occurred while updating App Management Service Application with id {0}. Details: {1}", new object[] { base.Id, ex.Message }));
				throw;
			}
		}

		// Token: 0x060218C4 RID: 137412 RVA: 0x00BB2774 File Offset: 0x00BB0974
		public override void Provision()
		{
			ULS.SendTraceTag(295380U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Entering AppManagementServiceApplication::Provision()");
			this.Status = SPObjectStatus.Provisioning;
			this.Update();
			try
			{
				foreach (AppManagementServiceDatabase appManagementServiceDatabase in this.Databases)
				{
					if (appManagementServiceDatabase != null)
					{
						try
						{
							appManagementServiceDatabase.Provision();
							appManagementServiceDatabase.GrantServiceAndApplicationPoolAccess(this);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(295381U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Database provision failed with the following error: {0}.", new object[] { ex });
							throw;
						}
					}
				}
				ULS.SendTraceTag(295382U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Finished provisioning databases.");
				base.Provision();
				ULS.SendTraceTag(295383U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Finished superclass provisioning.");
			}
			catch
			{
				this.Status = SPObjectStatus.Offline;
				this.Update();
				throw;
			}
			this.Status = SPObjectStatus.Online;
			this.Update();
			ULS.SendTraceTag(295384U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Exiting AppManagementServiceApplication::Provision()");
		}

		// Token: 0x060218C5 RID: 137413 RVA: 0x00BB289C File Offset: 0x00BB0A9C
		public override void Unprovision(bool deleteData)
		{
			ULS.SendTraceTag(295385U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Entering AppManagementServiceApplication::Unprovision()");
			this.Status = SPObjectStatus.Unprovisioning;
			this.Update();
			base.Unprovision(deleteData);
			if (deleteData)
			{
				foreach (AppManagementServiceDatabase appManagementServiceDatabase in this.Databases)
				{
					if (appManagementServiceDatabase != null)
					{
						appManagementServiceDatabase.Unprovision();
					}
				}
			}
			this.Status = SPObjectStatus.Disabled;
			this.Update();
			ULS.SendTraceTag(295386U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Exiting AppManagementServiceApplication::Unprovision()");
		}

		// Token: 0x060218C6 RID: 137414 RVA: 0x00BB2944 File Offset: 0x00BB0B44
		public override void Delete()
		{
			ULS.SendTraceTag(295387U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Deleting AppManagement application named : {0}", new object[] { this.Name });
			IEnumerable<AppManagementServiceDatabase> enumerable = this.Databases;
			this.databases = new List<AppManagementServiceDatabase>();
			base.Delete();
			foreach (AppManagementServiceDatabase appManagementServiceDatabase in enumerable)
			{
				if (appManagementServiceDatabase != null)
				{
					appManagementServiceDatabase.Delete();
				}
			}
			ULS.SendTraceTag(295388U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Application deleted");
		}

		// Token: 0x060218C7 RID: 137415 RVA: 0x00BB29EC File Offset: 0x00BB0BEC
		internal override ISPScaleOutDatabaseMapProvider GetMapProvider()
		{
			return this;
		}

		// Token: 0x060218C8 RID: 137416 RVA: 0x00BB29F0 File Offset: 0x00BB0BF0
		internal override SPScaleOutDatabase CreateAndProvisionDatabase(SPDatabaseParameters databaseParameters)
		{
			if (this.DoesDatabaseExist(databaseParameters.Server, databaseParameters.Database))
			{
				ULS.SendTraceTag(295389U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Database already exists {0}, {1}. Deleting the database object.", new object[] { databaseParameters.Database, databaseParameters.Server });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceDatabaseAlreadyExists", new object[] { databaseParameters.Database, databaseParameters.Server }));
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
			}
			catch (Exception)
			{
				appManagementServiceDatabase.Delete();
				throw;
			}
			return appManagementServiceDatabase;
		}

		// Token: 0x060218C9 RID: 137417 RVA: 0x00BB2AB4 File Offset: 0x00BB0CB4
		internal override void AttachDatabase(SPScaleOutDatabase database)
		{
			AppManagementServiceDatabase appManagementServiceDatabase = database as AppManagementServiceDatabase;
			appManagementServiceDatabase == null;
			this.DatabaseList.Add(appManagementServiceDatabase);
			this.Update();
		}

		// Token: 0x060218CA RID: 137418 RVA: 0x00BB2AE4 File Offset: 0x00BB0CE4
		internal override void DetachDatabase(SPScaleOutDatabase database)
		{
			AppManagementServiceDatabase appManagementServiceDatabase = null;
			foreach (AppManagementServiceDatabase appManagementServiceDatabase2 in this.DatabaseList)
			{
				if (appManagementServiceDatabase2.Id == database.Id)
				{
					appManagementServiceDatabase = appManagementServiceDatabase2;
					break;
				}
			}
			if (appManagementServiceDatabase != null)
			{
				this.DatabaseList.Remove(appManagementServiceDatabase);
				this.Update();
				return;
			}
			ULS.SendTraceTag(860615U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Database to detach does not exist in the service application. Database name: {0}, Server: {1}", new object[] { database.Name, database.NormalizedDataSource });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementDatabaseToDetachDoesNotExist", new object[0]));
		}

		// Token: 0x060218CB RID: 137419 RVA: 0x00BB2BB0 File Offset: 0x00BB0DB0
		internal override IList<SPScaleOutDatabase> GetScaleOutDatabases()
		{
			List<SPScaleOutDatabase> list = new List<SPScaleOutDatabase>();
			foreach (AppManagementServiceDatabase appManagementServiceDatabase in this.Databases)
			{
				if (appManagementServiceDatabase != null)
				{
					list.Add(appManagementServiceDatabase);
				}
			}
			return list;
		}

		// Token: 0x060218CC RID: 137420 RVA: 0x00BB2C10 File Offset: 0x00BB0E10
		internal override SPScaleOutDatabaseSqlSchema GetSchema()
		{
			return SPAppManagementSqlSchema.SchemaLatest;
		}

		// Token: 0x060218CD RID: 137421 RVA: 0x00BB2C18 File Offset: 0x00BB0E18
		internal override SqlPartitionKey GetTenantRangeSqlPartitionKey(Guid tenantId)
		{
			byte[] array = AppManagementServiceDatabase.GenerateMinCompositeKeyForTenant(tenantId);
			byte[] array2 = AppManagementServiceDatabase.GenerateMaxCompositeKeyForTenant(tenantId);
			return new SqlPartitionKey(array, array2)
			{
				PartitionType = SqlPartitionType.SiteSubscriptionId
			};
		}

		// Token: 0x060218CE RID: 137422 RVA: 0x00BB2C43 File Offset: 0x00BB0E43
		internal override int GetTenantPartitionDeleteChunkSize()
		{
			return 100;
		}

		// Token: 0x060218CF RID: 137423 RVA: 0x00BB2C47 File Offset: 0x00BB0E47
		internal override int GetTenantIdByteOffsetInPartitionKey()
		{
			return 0;
		}

		// Token: 0x060218D0 RID: 137424 RVA: 0x00BB2C4C File Offset: 0x00BB0E4C
		internal override Guid TransformTenantId(Guid tenantId)
		{
			Guid guid = Guid.Empty;
			if (tenantId == Guid.Empty)
			{
				guid = SPServiceApplicationUtilities.DefaultPartitionId;
			}
			else
			{
				guid = base.TransformTenantId(tenantId);
			}
			return guid;
		}

		// Token: 0x060218D1 RID: 137425 RVA: 0x00BB2D00 File Offset: 0x00BB0F00
		public Guid SetDeploymentId(Guid tenantId, Guid deploymentId)
		{
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(tenantId, AppManagementDataSetType.SiteSubscriptionInformation);
			Guid guid = Guid.Empty;
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_SetDeploymentId(array, new Guid?(deploymentId), out errorCodeParameter))
			{
				guid = (Guid)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = Guid.Empty;
						}
						else if (spsqlDataReader.Read())
						{
							obj = AppManagementServiceApplicationProxy.GetDeploymentIdFromSqlDataReader(spsqlDataReader);
						}
						else
						{
							obj = Guid.Empty;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			return guid;
		}

		// Token: 0x060218D2 RID: 137426 RVA: 0x00BB2EA4 File Offset: 0x00BB10A4
		internal static SPAppLicenseCollection AcquireEntitlementsForRenewal(Guid startingTenantId, Guid startingProductId, Guid startingLicenseId, Guid retrialMappingsTicket, out Guid mappingsTicket, AppManagementServiceApplication serviceApplication, SPContentDatabase contentDatabase)
		{
			SPAppLicenseCollection spappLicenseCollection;
			using (new SPMonitoredScope("AppManagementServiceApplication.AcquireEntitlementsForRenewal"))
			{
				AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState = null;
				byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(startingTenantId, AppManagementDataSetType.AppLicensing, startingProductId);
				byte[] array2 = AppManagementServiceDatabase.GenerateCompositeKey(AppManagementServiceApplicationProxy.MaxGuid, AppManagementDataSetType.AppLicensing, AppManagementServiceApplicationProxy.MaxGuid);
				SqlParameter sqlParameter = null;
				SqlParameter sqlParameter2 = null;
				List<SPScaleOutDataRange> list = new List<SPScaleOutDataRange>();
				using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_AcquireEntitlementsForRenewal(out sqlParameter, new Guid?(startingLicenseId), new int?(1000), out sqlParameter2))
				{
					executingOverMultipleDatabasesState = (AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabasesReportGaps(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
					{
						AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState2 = stateObject as AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState;
						int num;
						if (executingOverMultipleDatabasesState2 != null)
						{
							num = executingOverMultipleDatabasesState2.MaxItemCountToFetch;
						}
						else
						{
							num = 1000;
						}
						command.Parameters["@BatchSize"].Value = num;
						object obj;
						using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
						{
							if (spsqlDataReader == null)
							{
								ULS.SendTraceTag(8184028U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "The SQL Data Reader is null");
								throw new SPException("Error during SQL command.  Unable to read from app management database.");
							}
							List<SPAppLicense> list3 = new List<SPAppLicense>();
							while (spsqlDataReader.Read())
							{
								SPAppLicense spappLicense = AppManagementServiceApplicationProxy.CreateAppLicenseFromReader(spsqlDataReader, true);
								list3.Add(spappLicense);
							}
							obj = list3;
						}
						return obj;
					}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
					{
						continueOnNextDatabase = true;
						AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState3 = stateObject as AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState;
						if (executingOverMultipleDatabasesState3 == null)
						{
							executingOverMultipleDatabasesState3 = new AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState(1000);
							executingOverMultipleDatabasesState3.Result = new List<SPAppLicense>();
						}
						List<SPAppLicense> list4 = (List<SPAppLicense>)executingOverMultipleDatabasesState3.Result;
						List<SPAppLicense> list5 = (List<SPAppLicense>)recordsObj;
						list4.AddRange(list5);
						executingOverMultipleDatabasesState3.MaxItemCountToFetch -= list5.Count;
						if (executingOverMultipleDatabasesState3.MaxItemCountToFetch <= 0)
						{
							continueOnNextDatabase = false;
						}
						return executingOverMultipleDatabasesState3;
					}, serviceApplication, spsqlCommand, array, array2, (serviceApplication == null) ? 0 : serviceApplication.PartitionKeySize, list, false, retrialMappingsTicket, out mappingsTicket, contentDatabase);
				}
				if (list.Count == 0)
				{
					mappingsTicket = Guid.Empty;
				}
				List<SPAppLicense> list2 = (List<SPAppLicense>)executingOverMultipleDatabasesState.Result;
				spappLicenseCollection = new SPAppLicenseCollection(list2);
			}
			return spappLicenseCollection;
		}

		// Token: 0x060218D3 RID: 137427 RVA: 0x00BB3090 File Offset: 0x00BB1290
		internal static IEnumerable<KeyValuePair<SPAppLicenseKey, int>> BulkImportLicense(List<SPAppLicense> renewedEntitlements, List<SPAppLicenseKey> entitlementsToBeDeleted, List<SPAppLicenseKey> entitlementsToBePreserved, List<SPAppLicenseKey> entitlementsToBeRetried, Dictionary<Guid, Guid> deploymentIdTenantIdMap, Guid startingTenantId, Guid startingProductId, Guid endingTenantId, Guid endingProductId, Guid retrialMappingsTicket, out Guid mappingsTicket, AppManagementServiceApplication serviceApplication, SPContentDatabase contentDatabase)
		{
			IEnumerable<KeyValuePair<SPAppLicenseKey, int>> enumerable;
			using (new SPMonitoredScope("AppManagementServiceApplication.BulkImportLicense"))
			{
				List<KeyValuePair<SPAppLicenseKey, int>> list = null;
				SPStoredProceduresAppMng.tvpLicenseList tvpLicenseList = null;
				SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList tvpUniqueLicenseIdentifiersList = null;
				SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList tvpUniqueLicenseIdentifiersList2 = null;
				SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList tvpUniqueLicenseIdentifiersList3 = null;
				SqlParameter sqlParameter = null;
				SqlParameter sqlParameter2 = null;
				List<SPScaleOutDataRange> list2 = new List<SPScaleOutDataRange>();
				using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_BulkImportLicense(out tvpLicenseList, out tvpUniqueLicenseIdentifiersList, out tvpUniqueLicenseIdentifiersList2, out tvpUniqueLicenseIdentifiersList3, out sqlParameter, out sqlParameter2))
				{
					if (renewedEntitlements != null)
					{
						foreach (SPAppLicense spappLicense in renewedEntitlements)
						{
							SPStoredProceduresAppMng.tvpLicenseList tvpLicenseList2 = tvpLicenseList;
							byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(spappLicense.TenantId, AppManagementDataSetType.AppLicensing, spappLicense.ProductId);
							Guid licenseId = spappLicense.LicenseId;
							string purchaserIdentity = spappLicense.PurchaserIdentity;
							byte b = (byte)spappLicense.LicenseType;
							int? num = ((spappLicense.MaxUserCount == -1) ? null : new int?(spappLicense.MaxUserCount));
							DateTime? dateTime = ((spappLicense.ExpirationDate == DateTime.MaxValue) ? null : new DateTime?(spappLicense.ExpirationDate));
							string assetId = spappLicense.AssetId;
							Guid deploymentId = spappLicense.DeploymentId;
							DateTime licenseAcquisitionDate = spappLicense.LicenseAcquisitionDate;
							DateTime tokenExpiryDate = spappLicense.TokenExpiryDate;
							string contentMarket = spappLicense.ContentMarket;
							string billingMarket = spappLicense.BillingMarket;
							string rawXMLLicenseToken = spappLicense.RawXMLLicenseToken;
							tvpLicenseList2.Add(array, licenseId, b, (byte)spappLicense.OmexLicenseType, purchaserIdentity, num, dateTime, assetId, deploymentId, licenseAcquisitionDate, tokenExpiryDate, contentMarket, billingMarket, spappLicense.IsTestLicense, rawXMLLicenseToken);
						}
					}
					if (entitlementsToBeDeleted != null)
					{
						foreach (SPAppLicenseKey spappLicenseKey in entitlementsToBeDeleted)
						{
							tvpUniqueLicenseIdentifiersList.Add(AppManagementServiceDatabase.GenerateCompositeKey(deploymentIdTenantIdMap[spappLicenseKey.deploymentId], AppManagementDataSetType.AppLicensing, spappLicenseKey.productId), spappLicenseKey.purchaserId);
						}
					}
					if (entitlementsToBePreserved != null)
					{
						foreach (SPAppLicenseKey spappLicenseKey2 in entitlementsToBePreserved)
						{
							tvpUniqueLicenseIdentifiersList2.Add(AppManagementServiceDatabase.GenerateCompositeKey(deploymentIdTenantIdMap[spappLicenseKey2.deploymentId], AppManagementDataSetType.AppLicensing, spappLicenseKey2.productId), spappLicenseKey2.purchaserId);
						}
					}
					if (entitlementsToBeRetried != null)
					{
						foreach (SPAppLicenseKey spappLicenseKey3 in entitlementsToBeRetried)
						{
							tvpUniqueLicenseIdentifiersList3.Add(AppManagementServiceDatabase.GenerateCompositeKey(deploymentIdTenantIdMap[spappLicenseKey3.deploymentId], AppManagementDataSetType.AppLicensing, spappLicenseKey3.productId), spappLicenseKey3.purchaserId);
						}
					}
					KeyValuePair<SPAppLicenseKey, int> resultItem;
					list = (List<KeyValuePair<SPAppLicenseKey, int>>)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabasesReportGaps(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
					{
						List<KeyValuePair<SPAppLicenseKey, int>> list3 = new List<KeyValuePair<SPAppLicenseKey, int>>();
						object obj;
						using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
						{
							while (spsqlDataReader.Read())
							{
								resultItem = AppManagementServiceApplication.CreateAppLicenseKeyWithErrorCodeFromReader(spsqlDataReader);
								list3.Add(resultItem);
							}
							obj = list3;
						}
						return obj;
					}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
					{
						continueOnNextDatabase = true;
						List<KeyValuePair<SPAppLicenseKey, int>> list4 = stateObject as List<KeyValuePair<SPAppLicenseKey, int>>;
						List<KeyValuePair<SPAppLicenseKey, int>> list5 = recordsObj as List<KeyValuePair<SPAppLicenseKey, int>>;
						if (stateObject == null)
						{
							list4 = (stateObject = new List<KeyValuePair<SPAppLicenseKey, int>>());
						}
						list4 = new List<KeyValuePair<SPAppLicenseKey, int>>(list4.Concat<KeyValuePair<SPAppLicenseKey, int>>(list5));
						if (list4.Count >= renewedEntitlements.Count<SPAppLicense>())
						{
							continueOnNextDatabase = false;
						}
						return list4;
					}, serviceApplication, spsqlCommand, AppManagementServiceDatabase.GenerateCompositeKey(startingTenantId, AppManagementDataSetType.AppLicensing, startingProductId), AppManagementServiceDatabase.GenerateCompositeKey(endingTenantId, AppManagementDataSetType.AppLicensing, endingProductId), (serviceApplication == null) ? 0 : serviceApplication.PartitionKeySize, list2, false, retrialMappingsTicket, out mappingsTicket, contentDatabase);
				}
				if (list2.Count == 0)
				{
					mappingsTicket = Guid.Empty;
				}
				enumerable = list;
			}
			return enumerable;
		}

		// Token: 0x060218D4 RID: 137428 RVA: 0x00BB345C File Offset: 0x00BB165C
		private static string ReadString(SPSqlDataReader reader, int ordinal)
		{
			if (reader.IsDBNull(ordinal))
			{
				return null;
			}
			return reader.GetString(ordinal);
		}

		// Token: 0x060218D5 RID: 137429 RVA: 0x00BB3470 File Offset: 0x00BB1670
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
				num2 += reader.GetBytes(ordinal, (long)num3, array, num3, num);
				num3 += num;
			}
			return array;
		}

		// Token: 0x060218D6 RID: 137430 RVA: 0x00BB34C8 File Offset: 0x00BB16C8
		internal static KeyValuePair<SPAppLicenseKey, int> CreateAppLicenseKeyWithErrorCodeFromReader(SPSqlDataReader reader)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid guid = (((num = AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(reader, num, out empty, out empty2)) == 0) ? empty2 : empty2);
			string @string = reader.GetString(num++);
			return new KeyValuePair<SPAppLicenseKey, int>(new SPAppLicenseKey(guid, reader.GetGuid(num++), @string), reader.GetInt32(num++));
		}

		// Token: 0x060218D7 RID: 137431 RVA: 0x00BB3524 File Offset: 0x00BB1724
		private bool DoesDatabaseExist(string dataSource, string databaseName)
		{
			if (string.IsNullOrEmpty(dataSource) || string.IsNullOrEmpty(databaseName))
			{
				return false;
			}
			foreach (AppManagementServiceDatabase appManagementServiceDatabase in this.Databases)
			{
				if (appManagementServiceDatabase != null && string.Compare(appManagementServiceDatabase.NormalizedDataSource, dataSource, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(appManagementServiceDatabase.Name, databaseName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060218D8 RID: 137432 RVA: 0x00BB35AC File Offset: 0x00BB17AC
		public AppMngMapEntryData[] GetAppManagementDatabaseMap()
		{
			List<AppMngMapEntryData> list = new List<AppMngMapEntryData>();
			try
			{
				foreach (SPScaleOutDatabaseMapEntry spscaleOutDatabaseMapEntry in base.GetServiceApplicationScaleOutDatabaseMap())
				{
					list.Add(new AppMngMapEntryData
					{
						CompositeKeyStart = spscaleOutDatabaseMapEntry.CompositeKeyStart,
						CompositeKeyEnd = spscaleOutDatabaseMapEntry.CompositeKeyEnd,
						ConnectionString = spscaleOutDatabaseMapEntry.DatabaseConnectionInformation.ConnectionString,
						IsSqlAzure = spscaleOutDatabaseMapEntry.DatabaseConnectionInformation.IsSqlAzure
					});
				}
			}
			catch (SPException ex)
			{
				throw new AppManagementServiceException(ex.Message).GetFaultException();
			}
			return list.ToArray();
		}

		// Token: 0x060218D9 RID: 137433 RVA: 0x00BB366C File Offset: 0x00BB186C
		public IList<SPScaleOutDatabaseMapEntry> GetScaleOutDatabaseMap()
		{
			return base.GetServiceApplicationScaleOutDatabaseMap();
		}

		// Token: 0x060218DA RID: 137434 RVA: 0x00BB3680 File Offset: 0x00BB1880
		private void UpdateDatabase(string oldDataSource, string oldDatabaseName, AppManagementServiceDatabase newDatabase)
		{
			bool flag = false;
			this.DatabaseList.RemoveAll((AppManagementServiceDatabase db) => db == null);
			for (int i = 0; i < this.DatabaseList.Count; i++)
			{
				AppManagementServiceDatabase appManagementServiceDatabase = this.DatabaseList[i];
				if (string.Compare(appManagementServiceDatabase.NormalizedDataSource, oldDataSource, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(appManagementServiceDatabase.Name, oldDatabaseName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					this.DatabaseList[i] = newDatabase;
					break;
				}
			}
			if (!flag)
			{
				this.DatabaseList.Add(newDatabase);
			}
			if (newDatabase.Status == SPObjectStatus.Online)
			{
				newDatabase.GrantServiceAndApplicationPoolAccess(this);
			}
			this.Update();
		}

		// Token: 0x0401B082 RID: 110722
		internal const string ServiceNamespace = "http://schemas.microsoft.com/sharepoint/soap/";

		// Token: 0x0401B083 RID: 110723
		internal const string AppManagementApplicationClassId = "149836e0-c362-442f-810e-76e7c463ada9";

		// Token: 0x0401B084 RID: 110724
		internal const string AppManagementApplicationVersion = "1.0.0.0";

		// Token: 0x0401B085 RID: 110725
		internal const string ConfigurationNameHttp = "http";

		// Token: 0x0401B086 RID: 110726
		internal const string ConfigurationNameHttps = "https";

		// Token: 0x0401B087 RID: 110727
		internal const int TenantPartitionDeleteChunkSize = 100;

		// Token: 0x0401B088 RID: 110728
		private const string PartitionOptionsKey = "Microsoft.SharePoint.Utilities.SPPartitionOptions";

		// Token: 0x0401B089 RID: 110729
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private List<AppManagementServiceDatabase> databases = new List<AppManagementServiceDatabase>();

		// Token: 0x0401B08A RID: 110730
		private static SPReaderWriterLock schemaLock = new SPReaderWriterLock("AppManagementServiceProxySchema", ULSCat.msoulscat_WSS_AppManagement, 20000, LockRecursionPolicy.NoRecursion);

		// Token: 0x0401B08B RID: 110731
		private static int partitionKeySize = -1;

		// Token: 0x0200389B RID: 14491
		[AttributeUsage(AttributeTargets.Class)]
		private sealed class AppManagementServiceApplicationBackupBehaviorAttribute : IisWebServiceApplicationBackupBehaviorAttribute
		{
			// Token: 0x1700A8CB RID: 43211
			// (get) Token: 0x060218DF RID: 137439 RVA: 0x00BB3750 File Offset: 0x00BB1950
			private AppManagementServiceApplication AppManagementServiceApplication
			{
				get
				{
					return base.ServiceApplication as AppManagementServiceApplication;
				}
			}

			// Token: 0x060218E0 RID: 137440 RVA: 0x00BB3760 File Offset: 0x00BB1960
			public override void AddChildObjects(SPBackupRestoreObject self)
			{
				if (self == null)
				{
					throw new ArgumentNullException("self");
				}
				base.AddChildObjects(self);
				ULS.SendTraceTag(295390U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagementServiceApplicationBackupBehaviorAttribute: Storing type name and description for AppManagementServiceApplication.");
				self.Information.SetParameter("SPTypeName", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationTypeName", new object[0]));
				self.Information.SetParameter("SPDescription", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationDescription", new object[0]));
				ULS.SendTraceTag(295391U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagementServiceApplicationBackupBehaviorAttribute: Adding app management databases to the backup tree.");
				foreach (AppManagementServiceDatabase appManagementServiceDatabase in this.AppManagementServiceApplication.Databases)
				{
					appManagementServiceDatabase.AddBackupObjects(self);
					appManagementServiceDatabase.CanSelectForBackup = false;
					appManagementServiceDatabase.CanSelectForRestore = false;
				}
			}

			// Token: 0x060218E1 RID: 137441 RVA: 0x00BB384C File Offset: 0x00BB1A4C
			public override bool OnPostRestore(object sender, SPRestoreInformation args)
			{
				ULS.SendTraceTag(295392U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "AppManagementServiceApplicationBackupBehaviorAttribute.OnPostRestore begining");
				foreach (object obj in args.Children)
				{
					SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
					if (spbackupRestoreObject == null)
					{
						args.Log(SPBackupRestoreLogSeverity.Warning, string.Format(CultureInfo.CurrentCulture, "Skipping the null child when restoring object '{0}'.", new object[] { args.GetParameter("SPName") }));
					}
					else
					{
						AppManagementServiceDatabase appManagementServiceDatabase = spbackupRestoreObject.IBackupRestore as AppManagementServiceDatabase;
						if (appManagementServiceDatabase != null)
						{
							this.AppManagementServiceApplication.UpdateDatabase(spbackupRestoreObject.Information.GetParameter("SPServer"), spbackupRestoreObject.Information.GetParameter("SPName"), appManagementServiceDatabase);
						}
					}
				}
				ULS.SendTraceTag(295393U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagementServiceApplicationBackupBehaviorAttribute: Removing the range mapping entry from config db.");
				ULS.SendTraceTag(295394U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagementServiceApplicationBackupBehaviorAttribute: refreshing the range mapping entry in config db.");
				bool flag = base.OnPostRestore(sender, args);
				ULS.SendTraceTag(295395U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "AppManagementServiceApplicationBackupBehaviorAttribute.OnPostRestore end");
				return flag;
			}
		}
	}
}
