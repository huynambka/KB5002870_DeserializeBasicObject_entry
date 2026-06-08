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

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D96 RID: 7574
	internal class SPDatabaseDeploymentGroup : SPCopyUpgradeAppDeploymentGroup, IConnectionStringSource
	{
		// Token: 0x06012B36 RID: 76598 RVA: 0x007281F5 File Offset: 0x007263F5
		public SPDatabaseDeploymentGroup()
		{
		}

		// Token: 0x06012B37 RID: 76599 RVA: 0x007281FD File Offset: 0x007263FD
		internal SPDatabaseDeploymentGroup(IEnumerable<SPAppPart> appParts)
			: base(appParts, new SPDatabaseDeploymentGroupTaskData())
		{
			if (appParts.Count<SPAppPart>() != 1)
			{
				throw new ArgumentOutOfRangeException("appParts");
			}
		}

		// Token: 0x17005AAB RID: 23211
		// (get) Token: 0x06012B38 RID: 76600 RVA: 0x00728220 File Offset: 0x00726420
		internal IDatabaseProvider DatabaseProvider
		{
			get
			{
				if (this.databaseProvider == null)
				{
					base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Setup");
					object[] array = null;
					if (this.IsPublicAzureAutohostingEnabled)
					{
						array = this.GetPublicAzureDatabaseProviderArgs();
					}
					this.databaseProvider = DatabaseProviderFactory.Create(array);
					base.PopErrorFromContext();
				}
				return this.databaseProvider;
			}
		}

		// Token: 0x06012B39 RID: 76601 RVA: 0x0072826C File Offset: 0x0072646C
		internal object[] GetPublicAzureDatabaseProviderArgs()
		{
			object[] array;
			using (SPSite spsite = SPSite.TryGetSiteById(base.SiteId))
			{
				AzureDeploymentManager azureDeploymentManager = new AzureDeploymentManager(spsite);
				RemoteWebSiteAccount azureAccount = azureDeploymentManager.GetAzureAccount();
				azureAccount.Initialize();
				Uri databaseManagementEndpoint = azureAccount.DatabaseManagementEndpoint;
				X509Certificate2 certificate = azureAccount.Certificate;
				string subscriptionId = azureAccount.SubscriptionId;
				string webSpaceRegion = azureAccount.WebSpaceRegion;
				IEnumerable<IPAddressRange> databaseFirewallIpAddressRanges = azureAccount.DatabaseFirewallIpAddressRanges;
				ULS.SendTraceTag(4995080U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: constructing public SQL Azure database provider with parameters [ siteId = {0}, subscriptionId = {1}, webSpaceRegion = {2}]", new object[] { spsite.ID, subscriptionId, webSpaceRegion });
				array = new object[] { spsite, databaseManagementEndpoint, certificate, subscriptionId, webSpaceRegion, databaseFirewallIpAddressRanges };
			}
			return array;
		}

		// Token: 0x06012B3A RID: 76602 RVA: 0x00728348 File Offset: 0x00726548
		internal void SetTaskState(string packageType)
		{
			if (string.IsNullOrEmpty(packageType))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "packageType" }), "packageType");
			}
			this.SetSqlAuthMode();
			((SPDatabaseDeploymentGroupTaskData)this.TaskState).PackageType = packageType;
			SPDatabaseAppPart spdatabaseAppPart = base.AppParts.First<SPAppPart>() as SPDatabaseAppPart;
			ULS.SendTraceTag(2156641U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: SetTaskState: collation is '{0}'.", new object[] { spdatabaseAppPart.CollationSetting });
			((SPDatabaseDeploymentGroupTaskData)this.TaskState).Collation = spdatabaseAppPart.CollationSetting;
		}

		// Token: 0x06012B3B RID: 76603 RVA: 0x007283EC File Offset: 0x007265EC
		public override int GetEstimatedDurationMinutes()
		{
			return 30;
		}

		// Token: 0x06012B3C RID: 76604 RVA: 0x007283F0 File Offset: 0x007265F0
		public override TaskSuccess Deploy()
		{
			ULS.SendTraceTag(1642768U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup : Deploy: Started. {0}", new object[] { TaskContext.Current.ToString() });
			Uri appPartUri = this.GetAppPartUri();
			TaskSuccess taskSuccess2;
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				SPAppPart part = spappPackage.GetPart(appPartUri);
				SPDatabaseAppPart spdatabaseAppPart = part as SPDatabaseAppPart;
				SPAppManifest appManifest = spappPackage.AppManifest;
				TaskSuccess taskSuccess = this.DeployInternal(spdatabaseAppPart.DacFileStream, spdatabaseAppPart.DataPopulationScriptStream, spdatabaseAppPart.AppProperties, appManifest.ProductID, appManifest.Version, appManifest.Title, part.AppPartId);
				ULS.SendTraceTag(1642769U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup : Deploy: Finished. {0}", new object[] { TaskContext.Current.ToString() });
				taskSuccess2 = taskSuccess;
			}
			return taskSuccess2;
		}

		// Token: 0x06012B3D RID: 76605 RVA: 0x007284E0 File Offset: 0x007266E0
		public override TaskSuccess Rollback()
		{
			ULS.SendTraceTag(1642770U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Rollback: Started. {0}", new object[] { TaskContext.Current.ToString() });
			this.VerifyAutoProvisionEnabled();
			string appInstallationProperty = base.GetAppInstallationProperty(DatabaseDeploymentConstants.DbName);
			string appInstallationProperty2 = base.GetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId);
			if (string.IsNullOrEmpty(appInstallationProperty) || string.IsNullOrEmpty(appInstallationProperty2))
			{
				ULS.SendTraceTag(1353410U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Rollback: Finished. DatabaseName or ServerReferenceId was not stored, so assuming that nothing needs to be unprovisioned. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", new object[]
				{
					appInstallationProperty,
					appInstallationProperty2,
					TaskContext.Current.ToString()
				});
				return new BooleanTaskSuccess(true);
			}
			DatabaseContext databaseContext = SPDatabaseDeploymentGroup.CreateDatabaseContext(new Guid(appInstallationProperty2), appInstallationProperty, this.PackageSource, this.GetPackageType(), this.GetCollation(), this.InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, null);
			ULS.SendTraceTag(1353411U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Rollback: Calling unprovision database. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", new object[]
			{
				appInstallationProperty,
				appInstallationProperty2,
				TaskContext.Current.ToString()
			});
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			this.DatabaseProvider.UnprovisionDatabase(databaseContext, true, null);
			base.PopErrorFromContext();
			string appInstallationProperty3 = base.GetAppInstallationProperty(DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId);
			if (!string.IsNullOrEmpty(appInstallationProperty3))
			{
				ULS.SendTraceTag(1353412U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Rollback: Deleting SSS Target Application. TargetAppId='{0}', DatabaseName='{1}', ServerReferenceId='{2}'. {3}", new object[]
				{
					appInstallationProperty3,
					appInstallationProperty,
					appInstallationProperty2,
					TaskContext.Current.ToString()
				});
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Credentials");
				SPAppDeploymentUtility.DeleteSecureStoreTargetApplication(appInstallationProperty3, SPServiceContext.Current);
				base.PopErrorFromContext();
			}
			this.DeleteAppDatabaseColdStorageWorkItem();
			this.DeleteAccessOrphanDetectionWorkItem();
			ULS.SendTraceTag(1353413U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Rollback: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B3E RID: 76606 RVA: 0x007286D0 File Offset: 0x007268D0
		public override TaskSuccess Recycle()
		{
			ULS.SendTraceTag(4216010U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Recycle: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess = this.RecycleOrRestoreDatabase(true);
			ULS.SendTraceTag(4216011U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Recycle: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return taskSuccess;
		}

		// Token: 0x06012B3F RID: 76607 RVA: 0x0072873C File Offset: 0x0072693C
		public override TaskSuccess RestoreFromRecycleBin()
		{
			ULS.SendTraceTag(4216012U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Restore: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess = this.RecycleOrRestoreDatabase(false);
			ULS.SendTraceTag(4216013U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Restore: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return taskSuccess;
		}

		// Token: 0x06012B40 RID: 76608 RVA: 0x007287A8 File Offset: 0x007269A8
		internal TaskSuccess RecycleOrRestoreDatabase(bool doRecycle)
		{
			this.VerifyAutoProvisionEnabled();
			string appInstallationProperty = base.GetAppInstallationProperty(DatabaseDeploymentConstants.DbName);
			string appInstallationProperty2 = base.GetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId);
			if (string.IsNullOrEmpty(appInstallationProperty) || string.IsNullOrEmpty(appInstallationProperty2))
			{
				ULS.SendTraceTag(4216014U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Recycle/Restore: Finished. DatabaseName or ServerReferenceId was not stored, so assuming that nothing needs to be recycled. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", new object[]
				{
					appInstallationProperty,
					appInstallationProperty2,
					TaskContext.Current.ToString()
				});
				return new BooleanTaskSuccess(true);
			}
			DatabaseContext databaseContext = SPDatabaseDeploymentGroup.CreateDatabaseContext(new Guid(appInstallationProperty2), appInstallationProperty, this.PackageSource, this.GetPackageType(), this.GetCollation(), this.InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, null);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			if (doRecycle)
			{
				ULS.SendTraceTag(4216015U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Recycle: Calling recycle on database. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", new object[]
				{
					appInstallationProperty,
					appInstallationProperty2,
					TaskContext.Current.ToString()
				});
				this.DatabaseProvider.RecycleDatabase(databaseContext);
			}
			else
			{
				ULS.SendTraceTag(4216016U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Restore: Calling restore on database. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", new object[]
				{
					appInstallationProperty,
					appInstallationProperty2,
					TaskContext.Current.ToString()
				});
				this.DatabaseProvider.RestoreDatabase(databaseContext);
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B41 RID: 76609 RVA: 0x007288FC File Offset: 0x00726AFC
		public override TaskSuccess SetReadOnly()
		{
			ULS.SendTraceTag(1642771U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: SetReadonly: Started. {0}", new object[] { TaskContext.Current.ToString() });
			DatabaseContext databaseContext = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			this.SetReadWrite(databaseContext, DatabaseReadWriteState.Read);
			base.PopErrorFromContext();
			ULS.SendTraceTag(1642772U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: SetReadonly: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B42 RID: 76610 RVA: 0x0072898C File Offset: 0x00726B8C
		public override TaskSuccess UnSetReadOnly()
		{
			ULS.SendTraceTag(1642773U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UnSetReadOnly: Started. {0}", new object[] { TaskContext.Current.ToString() });
			DatabaseContext databaseContext = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			this.SetReadWrite(databaseContext, DatabaseReadWriteState.ReadWrite);
			base.PopErrorFromContext();
			ULS.SendTraceTag(1642774U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UnSetReadOnly: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B43 RID: 76611 RVA: 0x00728A1C File Offset: 0x00726C1C
		public override TaskSuccess CreateCopy()
		{
			ULS.SendTraceTag(1642775U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: CreateCopy: Started. {0}", new object[] { TaskContext.Current.ToString() });
			this.VerifyAutoProvisionEnabled();
			DatabaseContext databaseContext = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
			string text = SPDatabaseDeploymentGroup.GenerateUpgradeDatabaseName(base.AppInstanceId);
			base.SetAppInstallationProperty(DatabaseDeploymentConstants.UpgradeDatabaseName, text);
			ULS.SendTraceTag(1642776U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: CreateCopy: Making a copy of database '{0}' with name '{1}'. {2}", new object[]
			{
				databaseContext.DatabaseName,
				text,
				TaskContext.Current.ToString()
			});
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			ProvisionedDatabaseContext provisionedDatabaseContext = this.DatabaseProvider.CopyDatabase(databaseContext, text);
			base.PopErrorFromContext();
			SPDatabaseDeploymentGroup.ValidateProvisionedDatabaseContext(provisionedDatabaseContext, false);
			bool? flag = null;
			while (flag == null)
			{
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
				byte b = this.DatabaseProvider.CheckCopyStatus(databaseContext, provisionedDatabaseContext.DatabaseContext);
				base.PopErrorFromContext();
				if (b >= 0 && b <= 99)
				{
					ULS.SendTraceTag(1353415U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: CopyDatabase is still pending with status '{0}'.  {1}.", new object[]
					{
						b,
						TaskContext.Current.ToString()
					});
					Thread.Sleep(DatabaseDeploymentConstants.CreateCopySleepTime);
				}
				else
				{
					if (b == 100)
					{
						ULS.SendTraceTag(1353416U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: CopyDatabase successful with status '{0}'.  {1}.", new object[]
						{
							b,
							TaskContext.Current.ToString()
						});
						flag = new bool?(true);
						break;
					}
					base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Copy");
					ULS.SendTraceTag(1353417U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPDatabaseDeploymentGroup: CopyDatabase returned unknown status '{0}'.  {1}.", new object[]
					{
						b,
						TaskContext.Current.ToString()
					});
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedValue", new object[] { "status", b }));
				}
			}
			this.AddAppDatabaseColdStorageWorkItem();
			ULS.SendTraceTag(1642777U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: CreateCopy: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(flag.Value);
		}

		// Token: 0x06012B44 RID: 76612 RVA: 0x00728C7C File Offset: 0x00726E7C
		internal static void ValidateProvisionedDatabaseContext(ProvisionedDatabaseContext provisionedDatabaseContext, bool validateCredentials)
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPDatabaseDeploymentGroup), "AppLifecycleError_Database_Validation");
			if (provisionedDatabaseContext == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "ProvisionedDatabaseContext" }));
			}
			if (provisionedDatabaseContext.DatabaseContext == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "DatabaseContext" }));
			}
			if (string.IsNullOrEmpty(provisionedDatabaseContext.DatabaseContext.DatabaseName))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "DatabaseName" }));
			}
			if (provisionedDatabaseContext.DatabaseContext.Server == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "Server" }));
			}
			if (provisionedDatabaseContext.DatabaseContext.Server.ServerReferenceId == Guid.Empty)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "ServerReferenceId" }));
			}
			if (validateCredentials)
			{
				if (provisionedDatabaseContext.DboCredential == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "DboCredential" }));
				}
				if (string.IsNullOrEmpty(provisionedDatabaseContext.DboCredential.UserName))
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "DboUserName" }));
				}
				if (provisionedDatabaseContext.DboCredential.SecurePassword == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "DboSecurePassword" }));
				}
				if (provisionedDatabaseContext.LoginCredential != null)
				{
					if (string.IsNullOrEmpty(provisionedDatabaseContext.LoginCredential.UserName))
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "LoginUserName" }));
					}
					if (provisionedDatabaseContext.LoginCredential.SecurePassword == null)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "LoginSecurePassword" }));
					}
				}
			}
			SPAppInstanceErrorTracker.PopErrorContext();
		}

		// Token: 0x06012B45 RID: 76613 RVA: 0x00728EC4 File Offset: 0x007270C4
		public override TaskSuccess UpgradeCopy()
		{
			ULS.SendTraceTag(1642778U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopy: Started. {0}", new object[] { TaskContext.Current.ToString() });
			Uri appPartUri = this.GetAppPartUri();
			TaskSuccess taskSuccess2;
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				SPAppPart part = spappPackage.GetPart(appPartUri);
				SPDatabaseAppPart spdatabaseAppPart = part as SPDatabaseAppPart;
				string text = null;
				SecureString secureString = null;
				string appInstallationProperty = base.GetAppInstallationProperty(DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId);
				if (!string.IsNullOrEmpty(appInstallationProperty))
				{
					SPDatabaseDeploymentGroup.GetCredentialsFromSecureStore(appInstallationProperty, base.SiteId, out text, out secureString);
				}
				SPAppManifest appManifest = spappPackage.AppManifest;
				TaskSuccess taskSuccess = this.UpgradeCopyInternal(spdatabaseAppPart.DacFileStream, text, spdatabaseAppPart.DataPopulationScriptStream, appManifest.ProductID, appManifest.Version, appManifest.Title, part.AppPartId);
				ULS.SendTraceTag(1642779U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopy: Finished. {0}", new object[] { TaskContext.Current.ToString() });
				taskSuccess2 = taskSuccess;
			}
			return taskSuccess2;
		}

		// Token: 0x06012B46 RID: 76614 RVA: 0x00728FDC File Offset: 0x007271DC
		public override TaskSuccess RollbackCreateOrUpgradeCopy()
		{
			ULS.SendTraceTag(1642780U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: RollbackCreateOrUpgradeCopy: Started. {0}", new object[] { TaskContext.Current.ToString() });
			string appInstallationProperty = base.GetAppInstallationProperty(DatabaseDeploymentConstants.UpgradeDatabaseName);
			string appInstallationProperty2 = base.GetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId);
			if (string.IsNullOrEmpty(appInstallationProperty))
			{
				ULS.SendTraceTag(1353420U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: RollbackCreateOrUpgradeCopy: DatabaseName was not stored, so assuming that nothing needs to be unprovisioned. DatabaseName='{0}', ServerReferenceId='{1}'. {2}", new object[]
				{
					appInstallationProperty,
					appInstallationProperty2,
					TaskContext.Current.ToString()
				});
				return new BooleanTaskSuccess(true);
			}
			DatabaseContext databaseContext = SPDatabaseDeploymentGroup.CreateDatabaseContext(new Guid(appInstallationProperty2), appInstallationProperty, this.PackageSource, this.GetPackageType(), null, this.InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, null);
			ULS.SendTraceTag(1642781U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: RollbackCreateOrUpgradeCopy: calling unprovision database on '{0}'. {1}", new object[]
			{
				databaseContext.DatabaseName,
				TaskContext.Current.ToString()
			});
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			this.DatabaseProvider.UnprovisionDatabase(databaseContext, false, null);
			base.PopErrorFromContext();
			ULS.SendTraceTag(1642782U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: RollbackCreateOrUpgradeCopy: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B47 RID: 76615 RVA: 0x0072913C File Offset: 0x0072733C
		public override TaskSuccess Swap()
		{
			ULS.SendTraceTag(1642783U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: Started. {0}", new object[] { TaskContext.Current.ToString() });
			DatabaseContext databaseContext = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
			DatabaseContext databaseContext2 = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.UpgradeDatabaseName);
			string text = SPDatabaseDeploymentGroup.GenerateTempDatabaseName(base.AppInstanceId);
			base.SetAppInstallationProperty(DatabaseDeploymentConstants.TempDatabaseName, text);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			ULS.SendTraceTag(1642784U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: setting database '{0}' to read/write. {1}", new object[]
			{
				databaseContext.DatabaseName,
				TaskContext.Current.ToString()
			});
			this.SetReadWrite(databaseContext, DatabaseReadWriteState.ReadWrite);
			ULS.SendTraceTag(1642785U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: setting database '{0}' to read/write. {1}", new object[]
			{
				databaseContext2.DatabaseName,
				TaskContext.Current.ToString()
			});
			this.SetReadWrite(databaseContext2, DatabaseReadWriteState.ReadWrite);
			base.PopErrorFromContext();
			ULS.SendTraceTag(1642786U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: renaming database '{0}' to '{1}'. {2}", new object[]
			{
				databaseContext.DatabaseName,
				text,
				TaskContext.Current.ToString()
			});
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			this.DatabaseProvider.RenameDatabase(databaseContext, text);
			ULS.SendTraceTag(1642787U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: renaming database '{0}' to '{1}'. {2}", new object[]
			{
				databaseContext2.DatabaseName,
				databaseContext.DatabaseName,
				TaskContext.Current.ToString()
			});
			this.DatabaseProvider.RenameDatabase(databaseContext2, databaseContext.DatabaseName);
			base.PopErrorFromContext();
			ULS.SendTraceTag(1642816U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Swap: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B48 RID: 76616 RVA: 0x0072931C File Offset: 0x0072751C
		public override TaskSuccess RollbackSwap()
		{
			ULS.SendTraceTag(1642817U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: RollbackSwap: Started. {0}", new object[] { TaskContext.Current.ToString() });
			DatabaseContext databaseContext = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
			DatabaseContext databaseContext2 = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.UpgradeDatabaseName);
			string appInstallationProperty = base.GetAppInstallationProperty(DatabaseDeploymentConstants.TempDatabaseName);
			DatabaseContext databaseContext3 = SPDatabaseDeploymentGroup.CreateDatabaseContext(databaseContext.Server.ServerReferenceId, appInstallationProperty, this.PackageSource, this.GetPackageType(), null, this.InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, null);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			bool flag = this.DatabaseProvider.DatabaseExists(databaseContext);
			bool flag2 = this.DatabaseProvider.DatabaseExists(databaseContext2);
			bool flag3 = this.DatabaseProvider.DatabaseExists(databaseContext3);
			base.PopErrorFromContext();
			bool flag4 = false;
			if (flag && flag2 && !flag3)
			{
				ULS.SendTraceTag(1353421U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup RollbackSwap: Database state is good. Nothing to do. currentDbExists='{0}', upgradeDbExists='{1}', tempDbExists='{2}'. {3}", new object[]
				{
					flag,
					flag2,
					flag3,
					TaskContext.Current.ToString()
				});
				flag4 = true;
			}
			else if (flag3 && flag2 && !flag)
			{
				ULS.SendTraceTag(1353422U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup RollbackSwap: Swapping tempDb to oldDb. currentDbExists='{0}', upgradeDbExists='{1}', tempDbExists='{2}'. {3}", new object[]
				{
					flag,
					flag2,
					flag3,
					TaskContext.Current.ToString()
				});
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
				this.DatabaseProvider.RenameDatabase(databaseContext3, databaseContext.DatabaseName);
				base.PopErrorFromContext();
				flag4 = true;
			}
			else if (flag3 && flag && !flag2)
			{
				ULS.SendTraceTag(1353423U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup RollbackSwap: Swapping oldDb to newDb and tempDb to oldDb. currentDbExists='{0}', upgradeDbExists='{1}', tempDbExists='{2}'. {3}", new object[]
				{
					flag,
					flag2,
					flag3,
					TaskContext.Current.ToString()
				});
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
				this.DatabaseProvider.RenameDatabase(databaseContext, databaseContext2.DatabaseName);
				this.DatabaseProvider.RenameDatabase(databaseContext3, databaseContext.DatabaseName);
				base.PopErrorFromContext();
				flag4 = true;
			}
			else
			{
				ULS.ShipAssertTag(1353424U, ULSCat.msoulscat_WSS_AppDeployment, false, "SPDatabaseDeploymentGroup: Swap is in a state that it does not recognize. currentDbExists='{0}', upgradeDbExists='{1}', tempDbExists='{2}'. {3}", new object[]
				{
					flag,
					flag2,
					flag3,
					TaskContext.Current.ToString()
				});
				ULS.SendTraceTag(1353425U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPDatabaseDeploymentGroup RollbackSwap: Current Database state is not recognized. currentDbExists='{0}', upgradeDbExists='{1}', tempDbExists='{2}'. {3}", new object[]
				{
					flag,
					flag2,
					flag3,
					TaskContext.Current.ToString()
				});
			}
			ULS.SendTraceTag(1642818U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: RollbackSwap: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(flag4);
		}

		// Token: 0x06012B49 RID: 76617 RVA: 0x00729654 File Offset: 0x00727854
		public override TaskSuccess Restore()
		{
			ULS.SendTraceTag(1401555U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Started {0}", new object[] { TaskContext.Current.ToString() });
			DatabaseContext databaseContext = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
			this.DatabaseProvider.SetEnableDisableDatabase(databaseContext, DatabaseEnableDisableState.Enable);
			ULS.SendTraceTag(2242694U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Complete {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B4A RID: 76618 RVA: 0x007296D8 File Offset: 0x007278D8
		public override TaskSuccess RollbackRestore()
		{
			ULS.SendTraceTag(1401556U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "RollbackRestore Started {0}", new object[] { TaskContext.Current.ToString() });
			DatabaseContext databaseContext = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.DbName);
			this.DatabaseProvider.SetEnableDisableDatabase(databaseContext, DatabaseEnableDisableState.Disable);
			ULS.SendTraceTag(2242695U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "RollbackRestore Complete {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B4B RID: 76619 RVA: 0x0072975C File Offset: 0x0072795C
		public override TaskSuccess DeprovisionOriginal()
		{
			ULS.SendTraceTag(1642819U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeprovisionOriginal: Started. {0}", new object[] { TaskContext.Current.ToString() });
			DatabaseContext databaseContext = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.TempDatabaseName);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			this.DatabaseProvider.UnprovisionDatabase(databaseContext, false, null);
			base.PopErrorFromContext();
			base.SetAppInstallationProperty(DatabaseDeploymentConstants.UpgradeDatabaseName, null);
			base.SetAppInstallationProperty(DatabaseDeploymentConstants.TempDatabaseName, null);
			ULS.SendTraceTag(1642820U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeprovisionOriginal: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B4C RID: 76620 RVA: 0x00729814 File Offset: 0x00727A14
		internal TaskSuccess DeployInternal(Stream dacFileStream, Stream dataPopulationScriptStream, Dictionary<string, string> appProperties, Guid productId, Version version, string appTitle, Guid dacId)
		{
			this.VerifyAutoProvisionEnabled();
			string text = SPDatabaseDeploymentGroup.GenerateDatabaseName(base.AppInstanceId);
			bool flag = false;
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps, null) && !this.IsAccessApp())
			{
				base.SetAppInstallationProperty(DatabaseDeploymentConstants.DbServerPublicHost, "True");
			}
			else
			{
				base.SetAppInstallationProperty(DatabaseDeploymentConstants.DbServerPublicHost, "False");
			}
			SqlAuthenticationMode requiredSqlAuthMode = ((SPDatabaseDeploymentGroupTaskData)this.TaskState).RequiredSqlAuthMode;
			ULS.SendTraceTag(1353376U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Calling GetAvailableServer and requesting auth mode '{0}', {1}", new object[]
			{
				requiredSqlAuthMode,
				TaskContext.Current.ToString()
			});
			ServerContext serverContext;
			if (SPDatabaseDeploymentGroup.IsFeatureFlighted(ExpFeatureId.AccessDatabasePreCreation) && this.IsAccessApp() && (dacFileStream == null || dacFileStream.Length == 0L))
			{
				ULS.SendTraceTag(7889758U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Retrieving an available reserved database");
				try
				{
					DatabaseContext reservedDatabase = this.DatabaseProvider.GetReservedDatabase(requiredSqlAuthMode, DatabaseProviderUtils.PackageSourceFromSPAppSource(this.PackageSource));
					text = reservedDatabase.DatabaseName;
					serverContext = reservedDatabase.Server;
					flag = true;
					goto IL_0144;
				}
				catch
				{
					ULS.SendTraceTag(7889759U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: DeployInternal: Could not retrieve a reserved database. Falling back to creating a new database");
					serverContext = this.DatabaseProvider.GetAvailableServer(requiredSqlAuthMode, DatabaseProviderUtils.PackageSourceFromSPAppSource(this.PackageSource));
					goto IL_0144;
				}
			}
			serverContext = this.DatabaseProvider.GetAvailableServer(requiredSqlAuthMode, DatabaseProviderUtils.PackageSourceFromSPAppSource(this.PackageSource));
			IL_0144:
			if (serverContext == null)
			{
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_NotAvailable");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "serverContext" }));
			}
			ULS.SendTraceTag(1353377U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Received ServerContext with Id '{0}'. {1}", new object[]
			{
				serverContext.ServerReferenceId,
				TaskContext.Current.ToString()
			});
			base.SetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId, serverContext.ServerReferenceId.ToString());
			base.SetAppInstallationProperty(DatabaseDeploymentConstants.DbName, text);
			DatabaseContext databaseContext = SPDatabaseDeploymentGroup.CreateDatabaseContext(serverContext.ServerReferenceId, text, this.PackageSource, this.GetPackageType(), this.GetCollation(), this.InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, this.GetTimeZoneInformation(), productId, version, appTitle, dacId, appProperties, flag);
			ULS.SendTraceTag(1353378U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Calling ProvisionDatabase on serverRefId '{0}', databaseName '{1}', source '{2}', type '{3}', productId {4}, dacId {5}. {6}", new object[]
			{
				databaseContext.Server.ServerReferenceId,
				databaseContext.DatabaseName,
				databaseContext.PackageSource,
				databaseContext.PackageType,
				databaseContext.ProductId,
				databaseContext.DacId,
				TaskContext.Current.ToString()
			});
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			ProvisionedDatabaseContext provisionedDatabaseContext = this.DatabaseProvider.ProvisionDatabase(databaseContext, dacFileStream);
			base.PopErrorFromContext();
			SPDatabaseDeploymentGroup.ValidateProvisionedDatabaseContext(provisionedDatabaseContext, requiredSqlAuthMode == SqlAuthenticationMode.SqlServerAuth);
			this.VerifyContextMatch(databaseContext, provisionedDatabaseContext);
			ULS.SendTraceTag(1353379U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Done calling ProvisionDatabase with accessAccount '{0}', dboCredentials '{1}'. {2}", new object[]
			{
				provisionedDatabaseContext.AccessAccount,
				(provisionedDatabaseContext.DboCredential == null) ? "null" : "notnull",
				TaskContext.Current.ToString()
			});
			string serverName = this.DatabaseProvider.GetServerName(provisionedDatabaseContext.DatabaseContext.Server.ServerReferenceId);
			if (string.IsNullOrEmpty(serverName))
			{
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Validation");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "serverName" }));
			}
			if (dataPopulationScriptStream != null)
			{
				base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_Database_Script");
				this.ExecuteScriptOnDatabase(dataPopulationScriptStream, text, provisionedDatabaseContext.DboCredential.UserName, provisionedDatabaseContext.DboCredential.SecurePassword, serverName);
				base.PopErrorFromContext();
			}
			else
			{
				ULS.SendTraceTag(1353408U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: Deploy: Skipping execution of data population script");
			}
			string text2 = null;
			if (provisionedDatabaseContext.DboCredential != null)
			{
				text2 = SPDatabaseDeploymentGroup.GenerateSSSTargetAppId(base.AppInstanceId);
				base.SetAppInstallationProperty(DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId, text2);
				this.CreateTargetAppAndStoreCredentials(text2, provisionedDatabaseContext.DboCredential, provisionedDatabaseContext.LoginCredential, provisionedDatabaseContext.AccessAccount);
			}
			else
			{
				ULS.SendTraceTag(1353409U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: No DboCredentials were received from the IDatabaseProvider, skipping target app creation.");
			}
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				base.PushContentDBErrorToContext();
				SprocWrappers.SetAppDatabaseMetadata(spsite.SqlSession, base.AppInstanceId, text, provisionedDatabaseContext.DatabaseContext.Server.ServerReferenceId, text2, base.SiteId, this.PackageSource);
				base.PopErrorFromContext();
			}
			this.AddAppDatabaseColdStorageWorkItem();
			this.AddAccessOrphanDetectionWorkItem();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B4D RID: 76621 RVA: 0x00729CEC File Offset: 0x00727EEC
		private void SetReadWrite(DatabaseContext databaseContext, DatabaseReadWriteState readWriteState)
		{
			try
			{
				this.DatabaseProvider.SetReadWrite(databaseContext, readWriteState);
			}
			catch (DatabaseProviderException ex)
			{
				if (ex.Error != DatabaseProviderError.NotSupported)
				{
					ULS.SendTraceTag(1704669U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: Exception Caught when trying to set readwrite state to '{0}' using Provider '{1}'. Exception: {2}. TaskContext: {3}.", new object[]
					{
						readWriteState,
						this.DatabaseProvider.GetType().AssemblyQualifiedName,
						ex.ToString(),
						TaskContext.Current.ToString()
					});
					throw;
				}
				ULS.SendTraceTag(1353414U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: DatabaseProviderError.NotSupported Caught when trying to set readwrite state to '{0}' using Provider '{1}'. Exception: {2}. TaskContext: {3}.", new object[]
				{
					readWriteState,
					this.DatabaseProvider.GetType().AssemblyQualifiedName,
					ex.ToString(),
					TaskContext.Current.ToString()
				});
			}
		}

		// Token: 0x06012B4E RID: 76622 RVA: 0x00729DCC File Offset: 0x00727FCC
		private TaskSuccess UpgradeCopyInternal(Stream dacFileStream, string loginName, Stream dataPopulationScriptStream, Guid productId, Version version, string appTitle, Guid dacId)
		{
			DatabaseContext databaseContext = this.RetrieveDatabaseContext(DatabaseDeploymentConstants.UpgradeDatabaseName, productId, version, appTitle, dacId);
			ULS.SendTraceTag(1642821U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: setting database '{0}' to read/write to perform upgrade. {1}", new object[]
			{
				databaseContext.DatabaseName,
				TaskContext.Current.ToString()
			});
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			this.SetReadWrite(databaseContext, DatabaseReadWriteState.ReadWrite);
			base.PopErrorFromContext();
			ULS.SendTraceTag(1642822U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: executing DAC incremental upgrade on database '{0}' with login '{1}'. {2}", new object[]
			{
				databaseContext.DatabaseName,
				loginName,
				TaskContext.Current.ToString()
			});
			base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_Database_DAC");
			this.DatabaseProvider.ExecuteDacIncrementalUpgrade(databaseContext, loginName, dacFileStream);
			base.PopErrorFromContext();
			if (dataPopulationScriptStream != null)
			{
				ULS.SendTraceTag(1642823U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: dataPopulationScriptStream is not null, running script on database '{0}'. {1}", new object[]
				{
					databaseContext.DatabaseName,
					TaskContext.Current.ToString()
				});
				string serverName = this.DatabaseProvider.GetServerName(databaseContext.Server.ServerReferenceId);
				if (string.IsNullOrEmpty(serverName))
				{
					ULS.SendTraceTag(1642824U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: database provider returned unexpected null when trying to resolve reference Id '{0}' for database '{1}'. {2}", new object[]
					{
						databaseContext.Server.ServerReferenceId,
						databaseContext.DatabaseName,
						TaskContext.Current.ToString()
					});
					base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Validation");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "serverFQDN" }));
				}
				string appInstallationProperty = base.GetAppInstallationProperty(DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId);
				ULS.SendTraceTag(1642825U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: retrieving credentials from secure store for database '{0}'. {1}", new object[]
				{
					databaseContext.DatabaseName,
					TaskContext.Current.ToString()
				});
				string text;
				SecureString secureString;
				SPDatabaseDeploymentGroup.GetCredentialsFromSecureStore(appInstallationProperty, base.SiteId, out text, out secureString);
				ULS.SendTraceTag(1642826U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: UpgradeCopyInternal: executing script on database '{0}'. {1}", new object[]
				{
					databaseContext.DatabaseName,
					TaskContext.Current.ToString()
				});
				base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_Database_Script");
				this.ExecuteScriptOnDatabase(dataPopulationScriptStream, databaseContext.DatabaseName, text, secureString, serverName);
				base.PopErrorFromContext();
			}
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Database_Transient");
			this.SetReadWrite(databaseContext, DatabaseReadWriteState.Read);
			base.PopErrorFromContext();
			this.AddAppDatabaseColdStorageWorkItem();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B4F RID: 76623 RVA: 0x0072A054 File Offset: 0x00728254
		private void CreateTargetAppAndStoreCredentials(string dbConnStringSsoApplicationId, NetworkCredential dboCredential, NetworkCredential loginCredential, string groupAccount)
		{
			ULS.SendTraceTag(1353430U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup - Creating Target Application and storing credentials. Target Application Id='{0}', DboCredential='{1}', LoginCredential='{2}'. {3}", new object[]
			{
				dbConnStringSsoApplicationId,
				(dboCredential == null) ? "null" : "not null",
				(loginCredential == null) ? "null" : "not null",
				TaskContext.Current.ToString()
			});
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Credentials");
				SPAppDeploymentUtility.WriteConnectionStringPartsToSecureStore(dbConnStringSsoApplicationId, base.AppInstanceId, spsite, dboCredential, loginCredential, groupAccount);
				base.PopErrorFromContext();
			}
		}

		// Token: 0x06012B50 RID: 76624 RVA: 0x0072A104 File Offset: 0x00728304
		internal static string GetConnectionStringForApp(string sssTargetAppId, Guid siteId, string databaseName, Guid serverReferenceId)
		{
			if (string.IsNullOrEmpty(sssTargetAppId))
			{
				throw new ArgumentNullException("sssTargetAppId");
			}
			if (siteId == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "GuidCannotBeEmpty", new object[] { "siteId" }), "siteId");
			}
			if (string.IsNullOrEmpty(databaseName))
			{
				throw new ArgumentNullException("databaseName");
			}
			if (serverReferenceId == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "GuidCannotBeEmpty", new object[] { "serverReferenceId" }), "serverReferenceId");
			}
			string text = null;
			SecureString secureString = null;
			SPDatabaseDeploymentGroup.GetCredentialsFromSecureStore(sssTargetAppId, siteId, out text, out secureString);
			object[] array = null;
			IDatabaseProvider databaseProvider = DatabaseProviderFactory.Create(array);
			string serverName = databaseProvider.GetServerName(serverReferenceId);
			if (string.IsNullOrEmpty(serverName))
			{
				SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPDatabaseDeploymentGroup), "AppLifecycleError_Database_NotAvailable");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderReturnedUnexpectedNull", new object[] { "serverName" }));
			}
			return new SqlConnectionStringBuilder
			{
				DataSource = serverName,
				InitialCatalog = databaseName,
				UserID = text,
				Password = SPSecureString.ToString(secureString)
			}.ToString();
		}

		// Token: 0x06012B51 RID: 76625 RVA: 0x0072A248 File Offset: 0x00728448
		private static void GetCredentialsFromSecureStore(string targetAppId, Guid siteId, out string userName, out SecureString password)
		{
			using (SPSite spsite = new SPSite(siteId))
			{
				SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPDatabaseDeploymentGroup), "AppLifecycleError_Database_Credentials");
				SPAppDeploymentUtility.GetConnectionStringPartsFromSecureStore(targetAppId, spsite, out userName, out password);
				SPAppInstanceErrorTracker.PopErrorContext();
			}
		}

		// Token: 0x06012B52 RID: 76626 RVA: 0x0072A29C File Offset: 0x0072849C
		private static string GenerateDatabaseName(Guid appInstanceId)
		{
			return "db_" + appInstanceId.ToString("D", CultureInfo.InvariantCulture).Replace('-', '_');
		}

		// Token: 0x06012B53 RID: 76627 RVA: 0x0072A2C2 File Offset: 0x007284C2
		private static string GenerateUpgradeDatabaseName(Guid appInstanceId)
		{
			return "dbu_" + appInstanceId.ToString("D", CultureInfo.InvariantCulture).Replace('-', '_');
		}

		// Token: 0x06012B54 RID: 76628 RVA: 0x0072A2E8 File Offset: 0x007284E8
		private static string GenerateTempDatabaseName(Guid appInstanceId)
		{
			return "dbt_" + appInstanceId.ToString("D", CultureInfo.InvariantCulture).Replace('-', '_');
		}

		// Token: 0x06012B55 RID: 76629 RVA: 0x0072A30E File Offset: 0x0072850E
		private static string GenerateSSSTargetAppId(Guid appInstanceId)
		{
			return "AppDBCredentials_" + appInstanceId.ToString("D", CultureInfo.InvariantCulture).Replace('-', '_');
		}

		// Token: 0x06012B56 RID: 76630 RVA: 0x0072A334 File Offset: 0x00728534
		private void SetSqlAuthMode()
		{
			SqlAuthenticationMode sqlAuthenticationMode = SqlAuthenticationMode.SqlServerAuthOrWindowsAuth;
			foreach (SPAppPart spappPart in base.AppParts)
			{
				foreach (Tuple<Uri, string> tuple in spappPart.IncomingDependencies)
				{
					if (string.Compare(tuple.Item2, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/connectionstring", StringComparison.Ordinal) == 0)
					{
						sqlAuthenticationMode = SqlAuthenticationMode.SqlServerAuth;
					}
				}
			}
			((SPDatabaseDeploymentGroupTaskData)this.TaskState).RequiredSqlAuthMode = sqlAuthenticationMode;
		}

		// Token: 0x06012B57 RID: 76631 RVA: 0x0072A3DC File Offset: 0x007285DC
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

		// Token: 0x06012B58 RID: 76632 RVA: 0x0072A424 File Offset: 0x00728624
		private static DatabaseContext CreateDatabaseContext(Guid serverReferenceId, string databaseName, SPAppSource packageSource, string packageType, string collation, int installationLocaleId, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId, Guid productId, Version version, string appTitle, Guid dacId)
		{
			ServerContext serverContext = new ServerContext(serverReferenceId);
			return new DatabaseContext(serverContext, databaseName, DatabaseProviderUtils.PackageSourceFromSPAppSource(packageSource), packageType, collation, installationLocaleId, siteId, siteSubscriptionId, appInstanceId, timeZoneId, null, productId, version, appTitle, dacId, false);
		}

		// Token: 0x06012B59 RID: 76633 RVA: 0x0072A460 File Offset: 0x00728660
		private static DatabaseContext CreateDatabaseContext(Guid serverReferenceId, string databaseName, SPAppSource packageSource, string packageType, string collation, int installationLocaleId, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId)
		{
			ServerContext serverContext = new ServerContext(serverReferenceId);
			return new DatabaseContext(serverContext, databaseName, DatabaseProviderUtils.PackageSourceFromSPAppSource(packageSource), packageType, collation, installationLocaleId, siteId, siteSubscriptionId, appInstanceId, timeZoneId, null);
		}

		// Token: 0x06012B5A RID: 76634 RVA: 0x0072A491 File Offset: 0x00728691
		private string GetPackageType()
		{
			return ((SPDatabaseDeploymentGroupTaskData)this.TaskState).PackageType;
		}

		// Token: 0x06012B5B RID: 76635 RVA: 0x0072A4A3 File Offset: 0x007286A3
		private string GetCollation()
		{
			return ((SPDatabaseDeploymentGroupTaskData)this.TaskState).Collation;
		}

		// Token: 0x06012B5C RID: 76636 RVA: 0x0072A4B8 File Offset: 0x007286B8
		private string GetTimeZoneInformation()
		{
			string keyName;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(base.WebId))
				{
					SPTimeZone timeZone = spweb.RegionalSettings.TimeZone;
					keyName = timeZone.KeyName;
				}
			}
			return keyName;
		}

		// Token: 0x17005AAC RID: 23212
		// (get) Token: 0x06012B5D RID: 76637 RVA: 0x0072A524 File Offset: 0x00728724
		private SPAppSource PackageSource
		{
			get
			{
				if (this.appSource == SPAppSource.InvalidSource)
				{
					this.appSource = this.AppInstance.App.Source;
				}
				return this.appSource;
			}
		}

		// Token: 0x17005AAD RID: 23213
		// (get) Token: 0x06012B5E RID: 76638 RVA: 0x0072A54A File Offset: 0x0072874A
		private int InstallationLocaleId
		{
			get
			{
				return this.AppInstance.InstallationLocaleSettings.LocaleId;
			}
		}

		// Token: 0x17005AAE RID: 23214
		// (get) Token: 0x06012B5F RID: 76639 RVA: 0x0072A55C File Offset: 0x0072875C
		private SPAppInstance AppInstance
		{
			get
			{
				if (this.appInstance == null)
				{
					SqlSession session = TaskContext.Current.Session;
					base.PushContentDBErrorToContext();
					this.appInstance = SprocWrappers.GetAppInstanceById(session, base.SiteId, base.WebId, base.AppInstanceId, Thread.CurrentThread.CurrentUICulture.LCID);
					base.PopErrorFromContext();
				}
				return this.appInstance;
			}
		}

		// Token: 0x06012B60 RID: 76640 RVA: 0x0072A5BB File Offset: 0x007287BB
		private DatabaseContext RetrieveDatabaseContext(string databaseNameKey)
		{
			return this.RetrieveDatabaseContext(databaseNameKey, Guid.NewGuid(), new Version(1, 0, 0, 0), string.Empty, Guid.NewGuid());
		}

		// Token: 0x06012B61 RID: 76641 RVA: 0x0072A5DC File Offset: 0x007287DC
		private DatabaseContext RetrieveDatabaseContext(string databaseNameKey, Guid productId, Version version, string appTitle, Guid dacId)
		{
			string appInstallationProperty = base.GetAppInstallationProperty(databaseNameKey);
			string appInstallationProperty2 = base.GetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId);
			return SPDatabaseDeploymentGroup.CreateDatabaseContext(new Guid(appInstallationProperty2), appInstallationProperty, this.PackageSource, this.GetPackageType(), this.GetCollation(), this.InstallationLocaleId, base.SiteId, base.SiteSubscriptionId, base.AppInstanceId, this.GetTimeZoneInformation(), productId, version, appTitle, dacId);
		}

		// Token: 0x06012B62 RID: 76642 RVA: 0x0072A644 File Offset: 0x00728844
		private Uri GetAppPartUri()
		{
			SPDatabaseDeploymentGroupTaskData spdatabaseDeploymentGroupTaskData = this.taskState as SPDatabaseDeploymentGroupTaskData;
			return spdatabaseDeploymentGroupTaskData.AppParts.Keys.First<Uri>();
		}

		// Token: 0x06012B63 RID: 76643 RVA: 0x0072A670 File Offset: 0x00728870
		private void ExecuteScriptOnDatabase(Stream dataPopulationScriptStream, string databaseName, string dboName, SecureString dboPass, string serverName)
		{
			SqlAzureExecuteScriptStreamCommand sqlAzureExecuteScriptStreamCommand = new SqlAzureExecuteScriptStreamCommand();
			sqlAzureExecuteScriptStreamCommand.DbAdminName = dboName;
			sqlAzureExecuteScriptStreamCommand.DbAdminPassword = SPSecureString.ToString(dboPass);
			sqlAzureExecuteScriptStreamCommand.DbName = databaseName;
			sqlAzureExecuteScriptStreamCommand.ServerName = serverName;
			sqlAzureExecuteScriptStreamCommand.ScriptStream = dataPopulationScriptStream;
			ULS.SendTraceTag(1353440U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup - Executing Data Population Script, cmd='{0}'. {1}", new object[]
			{
				sqlAzureExecuteScriptStreamCommand.ToString(),
				TaskContext.Current.ToString()
			});
			sqlAzureExecuteScriptStreamCommand.Run();
		}

		// Token: 0x06012B64 RID: 76644 RVA: 0x0072A6E7 File Offset: 0x007288E7
		private void VerifyContextMatch(DatabaseContext dbContext, ProvisionedDatabaseContext provisionedDatabaseContext)
		{
		}

		// Token: 0x17005AAF RID: 23215
		// (get) Token: 0x06012B65 RID: 76645 RVA: 0x0072A6E9 File Offset: 0x007288E9
		// (set) Token: 0x06012B66 RID: 76646 RVA: 0x0072A6F4 File Offset: 0x007288F4
		protected override ITaskData TaskState
		{
			get
			{
				return this.taskState;
			}
			set
			{
				SPDatabaseDeploymentGroupTaskData spdatabaseDeploymentGroupTaskData = value as SPDatabaseDeploymentGroupTaskData;
				this.taskState = spdatabaseDeploymentGroupTaskData;
			}
		}

		// Token: 0x06012B67 RID: 76647 RVA: 0x0072A70F File Offset: 0x0072890F
		public void GetConnectionStringParts(out string sssTargetAppId, out string databaseName, out Guid serverReferenceId)
		{
			sssTargetAppId = base.GetAppInstallationProperty(DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId);
			databaseName = base.GetAppInstallationProperty(DatabaseDeploymentConstants.DbName);
			serverReferenceId = Guid.Parse(base.GetAppInstallationProperty(DatabaseDeploymentConstants.ServerReferenceId));
		}

		// Token: 0x06012B68 RID: 76648 RVA: 0x0072A744 File Offset: 0x00728944
		private void VerifyAutoProvisionEnabled()
		{
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			base.PopErrorFromContext();
			if (spsite == null)
			{
				ULS.SendTraceTag(2429332U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: VerifyAutoProvisionEnabled: Failed to get SPSite, continuing.");
				return;
			}
			bool flag;
			using (spsite)
			{
				flag = SPAppDeploymentUtility.IsDatabaseProviderEnabled(spsite);
			}
			if (!flag)
			{
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Database_Disabled");
				ULS.SendTraceTag(2429333U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeployInternal: Attempted app deployment when it was disabled. Preview Features Enabled: {0} . {1}", new object[]
				{
					flag.ToString(),
					TaskContext.Current.ToString()
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AutoProvisioningDisabled", new object[0]));
			}
		}

		// Token: 0x17005AB0 RID: 23216
		// (get) Token: 0x06012B69 RID: 76649 RVA: 0x0072A808 File Offset: 0x00728A08
		internal override Guid DeploymentId
		{
			get
			{
				return new Guid("{5BBD7167-D324-4E54-99E4-4E84F5FCD029}");
			}
		}

		// Token: 0x06012B6A RID: 76650 RVA: 0x0072A814 File Offset: 0x00728A14
		internal bool IsAccessApp()
		{
			bool flag;
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				SPAppManifest appManifest = spappPackage.AppManifest;
				flag = appManifest.WebTemplateId == "ACCSVC#1";
			}
			return flag;
		}

		// Token: 0x06012B6B RID: 76651 RVA: 0x0072A868 File Offset: 0x00728A68
		private static bool IsFeatureFlighted(ExpFeatureId featureId)
		{
			return DarkDeploymentUtility.IsFeatureEnabled(featureId, null);
		}

		// Token: 0x17005AB1 RID: 23217
		// (get) Token: 0x06012B6C RID: 76652 RVA: 0x0072A871 File Offset: 0x00728A71
		internal bool IsPublicAzureAutohostingEnabled
		{
			get
			{
				return Convert.ToBoolean(base.GetAppInstallationProperty(DatabaseDeploymentConstants.DbServerPublicHost)) && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps, null) && !this.IsAccessApp();
			}
		}

		// Token: 0x06012B6D RID: 76653 RVA: 0x0072A89C File Offset: 0x00728A9C
		private void AddAppWorkItem(DateTime deliveryTime, Guid subType)
		{
			try
			{
				using (SPSite spsite = new SPSite(base.SiteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(base.WebId))
					{
						SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(spsite, spweb, null, subType, Guid.Empty);
						spworkItemCollection.Add(deliveryTime, Guid.NewGuid(), subType, 1, Guid.NewGuid(), base.AppInstanceId, true, (base.User == null) ? spweb.CurrentUser.ID : base.User.ID, null, null, false);
					}
				}
				ULS.SendTraceTag(6100117U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: AddAppWorkItem: AppInstanceId='{0}'; DeliveryTime='{1}'; WorkItemSubType='{2}'. Successful.", new object[] { base.AppInstanceId, deliveryTime, subType });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6100118U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: AddAppWorkItem: AppInstanceId='{0}'; DeliveryTime='{1}'; WorkItemSubType='{2}'. Failed with exception: {3}", new object[] { base.AppInstanceId, deliveryTime, subType, ex });
			}
		}

		// Token: 0x06012B6E RID: 76654 RVA: 0x0072A9E0 File Offset: 0x00728BE0
		private void AddAppDatabaseColdStorageWorkItem()
		{
			if (SPDatabaseDeploymentGroup.IsFeatureFlighted(ExpFeatureId.AccessOrphanDetection))
			{
				this.AddAppWorkItem(DateTime.UtcNow.AddHours(1.0), DatabaseDeploymentConstants.DatabaseColdStorageWorkItemType);
				return;
			}
			try
			{
				using (SPSite spsite = new SPSite(base.SiteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(base.WebId))
					{
						SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(spsite, spweb, null, DatabaseDeploymentConstants.DatabaseColdStorageWorkItemType, Guid.Empty);
						spworkItemCollection.Add(DateTime.UtcNow.AddHours(1.0), base.AppInstanceId, DatabaseDeploymentConstants.DatabaseColdStorageWorkItemType, 1, Guid.NewGuid(), base.AppInstanceId, true, (base.User == null) ? spweb.CurrentUser.ID : base.User.ID, null, null, false);
					}
				}
				ULS.SendTraceTag(4325955U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: AddAppDatabaseColdStorageWorkItem: AppInstanceId='{0}'. Successful.", new object[] { base.AppInstanceId });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4325956U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: AddAppDatabaseColdStorageWorkItem: AppInstanceId='{0}'. Failed with exception: {1}", new object[] { base.AppInstanceId, ex });
			}
		}

		// Token: 0x06012B6F RID: 76655 RVA: 0x0072AB4C File Offset: 0x00728D4C
		private void AddAccessOrphanDetectionWorkItem()
		{
			if (SPDatabaseDeploymentGroup.IsFeatureFlighted(ExpFeatureId.AccessOrphanDetection))
			{
				this.AddAppWorkItem(DateTime.UtcNow.AddDays(1.0), DatabaseDeploymentConstants.AccessOrphanAppDetectionWorkItemType);
			}
		}

		// Token: 0x06012B70 RID: 76656 RVA: 0x0072AB88 File Offset: 0x00728D88
		private void DeleteAppWorkItem(Guid subType)
		{
			try
			{
				using (SPSite spsite = new SPSite(base.SiteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(base.WebId))
					{
						SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(spsite, spweb, null, subType, Guid.Empty);
						spworkItemCollection.MustGetAllWorkItems = true;
						uint num;
						uint num2;
						object obj;
						spsite.GetWorkItems(spworkItemCollection, out num, out num2, out obj);
						ULS.SendTraceTag(6100119U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeleteAppWorkItem: Get a list of workitems matching the timerjob type. WorkItemSubType='{0}'; Count = '{1}'. ", new object[] { subType, spworkItemCollection.Count });
						foreach (object obj2 in spworkItemCollection)
						{
							SPWorkItem spworkItem = (SPWorkItem)obj2;
							if (spworkItem.ItemGuid.Equals(base.AppInstanceId))
							{
								spworkItemCollection.DeleteWorkItem(spworkItem.Id);
								ULS.SendTraceTag(6100120U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeleteAppWorkItem: AppInstanceId='{0}'; WorkItemId='{1}'; WorkItemSubType='{2}'; InternalState='{3}'. Successful.", new object[] { base.AppInstanceId, spworkItem.Id, spworkItem.SubType, spworkItem.InternalState });
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6100121U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: DeleteAppWorkItem: AppInstanceId='{0}'. Failed with exception: {1}", new object[] { base.AppInstanceId, ex });
			}
		}

		// Token: 0x06012B71 RID: 76657 RVA: 0x0072AD88 File Offset: 0x00728F88
		private void DeleteAppDatabaseColdStorageWorkItem()
		{
			ULS.SendTraceTag(6100122U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeleteAppDatabaseColdStorageWorkItem: Delete work item for app. AppInstanceId='{0}'.", new object[] { base.AppInstanceId });
			if (SPDatabaseDeploymentGroup.IsFeatureFlighted(ExpFeatureId.AccessOrphanDetection))
			{
				this.DeleteAppWorkItem(DatabaseDeploymentConstants.DatabaseColdStorageWorkItemType);
				return;
			}
			try
			{
				using (SPSite spsite = new SPSite(base.SiteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(base.WebId))
					{
						SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(spsite, spweb, null, DatabaseDeploymentConstants.DatabaseColdStorageWorkItemType, Guid.Empty);
						spworkItemCollection.DeleteWorkItem(base.AppInstanceId);
					}
				}
				ULS.SendTraceTag(4325957U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPDatabaseDeploymentGroup: DeleteAppDatabaseColdStorageWorkItem: AppInstanceId='{0}'. Successful.", new object[] { base.AppInstanceId });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4325958U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPDatabaseDeploymentGroup: DeleteAppDatabaseColdStorageWorkItem: AppInstanceId='{0}'. Failed with exception: {1}", new object[] { base.AppInstanceId, ex });
			}
		}

		// Token: 0x06012B72 RID: 76658 RVA: 0x0072AEBC File Offset: 0x007290BC
		private void DeleteAccessOrphanDetectionWorkItem()
		{
			if (SPDatabaseDeploymentGroup.IsFeatureFlighted(ExpFeatureId.AccessOrphanDetection))
			{
				this.DeleteAppWorkItem(DatabaseDeploymentConstants.AccessOrphanAppDetectionWorkItemType);
			}
		}

		// Token: 0x0400C546 RID: 50502
		private IDatabaseProvider databaseProvider;

		// Token: 0x0400C547 RID: 50503
		private SPAppSource appSource;

		// Token: 0x0400C548 RID: 50504
		private SPAppInstance appInstance;
	}
}
