using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200386D RID: 14445
	[Guid("BD3EE366-F3FD-4eb0-AD9A-6F7261740869")]
	[IisWebServiceApplicationBackupBehavior]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class BdcServiceApplication : SPIisWebServiceApplication, IBdcServiceApplication
	{
		// Token: 0x06021581 RID: 136577 RVA: 0x00B96B40 File Offset: 0x00B94D40
		public BdcServiceApplication()
		{
		}

		// Token: 0x06021582 RID: 136578 RVA: 0x00B96B48 File Offset: 0x00B94D48
		private BdcServiceApplication(string name, BdcService service, SPIisWebServiceApplicationPool pool)
			: base(name, service, pool)
		{
			SPServiceApplicationUtilities.SetPartitionOptions(this, SPPartitionOptions.UniquePartitionPerSubscription);
			this.Status = SPObjectStatus.Disabled;
		}

		// Token: 0x06021583 RID: 136579 RVA: 0x00B96B64 File Offset: 0x00B94D64
		private BdcServiceApplication(string name, BdcService service, bool partitionMode, SPIisWebServiceApplicationPool pool)
			: base(name, service, pool)
		{
			SPPartitionOptions sppartitionOptions = (partitionMode ? SPPartitionOptions.UniquePartitionPerSubscription : SPPartitionOptions.UnPartitioned);
			SPServiceApplicationUtilities.SetPartitionOptions(this, sppartitionOptions);
			this.Status = SPObjectStatus.Disabled;
		}

		// Token: 0x06021584 RID: 136580 RVA: 0x00B96D4C File Offset: 0x00B94F4C
		void IBdcServiceApplication.ReadSlicedXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct, int callerCultureLcid)
		{
			string[] tempErrors = null;
			MetadataObjectStruct tempStruct = readStruct;
			this.Execute<object>("ReadSlicedXml", uint.MaxValue, delegate
			{
				object obj;
				try
				{
					ParseContext parseContext = new ParseContext();
					if (tempStruct.GetType().Equals(typeof(LobSystemStruct)))
					{
						using (XmlReader xmlReader = this.CreateXmlReader(xml, true, packageContents))
						{
							LobSystemStruct lobSystemStruct = tempStruct as LobSystemStruct;
							tempStruct = lobSystemStruct.Accessor.ReadXml(xmlReader, parseContext, packageContents, parentStruct, this, callerCultureLcid, this.GetDbSessionWrapper(parentStruct), true);
							goto IL_0130;
						}
					}
					if (tempStruct.GetType().Equals(typeof(ModelStruct)))
					{
						using (XmlReader xmlReader2 = this.CreateXmlReader(xml, true, packageContents))
						{
							ModelStruct modelStruct = tempStruct as ModelStruct;
							tempStruct = ((ModelAccessor)modelStruct.Accessor).ReadXml(xmlReader2, parseContext, packageContents, parentStruct, this, callerCultureLcid, this.GetDbSessionWrapper(parentStruct), true, false);
							goto IL_0130;
						}
					}
					throw new ArgumentException("readStruct");
					IL_0130:
					tempErrors = parseContext.Errors;
					obj = null;
				}
				catch (ArgumentException ex)
				{
					throw new PackageFormatException(ex.Message, ex);
				}
				return obj;
			});
			errors = tempErrors;
			readStruct = tempStruct;
		}

		// Token: 0x06021585 RID: 136581 RVA: 0x00B96DE8 File Offset: 0x00B94FE8
		string IBdcServiceApplication.WriteSlicedXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents)
		{
			return this.Execute<string>("WriteSlicedXml", uint.MaxValue, () => this.WriteXml(metadataObjectStruct, packageContents, null, this, true));
		}

		// Token: 0x06021586 RID: 136582 RVA: 0x00B96E28 File Offset: 0x00B95028
		internal static BdcServiceApplication Create(string name, BdcService service, SPDatabaseParameters databaseParameters, bool createServiceApplicationProxy, SPIisWebServiceApplicationPool applicationPool)
		{
			return BdcServiceApplication.Create(name, service, databaseParameters, createServiceApplicationProxy, applicationPool, false);
		}

		// Token: 0x06021587 RID: 136583 RVA: 0x00B96E38 File Offset: 0x00B95038
		internal static BdcServiceApplication Create(string name, BdcService service, SPDatabaseParameters databaseParameters, bool createServiceApplicationProxy, SPIisWebServiceApplicationPool applicationPool, bool partitionMode)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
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
			ULS.SendTraceTag(962999142U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplication::Create()");
			ULS.SendTraceTag(962999143U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Validating Database parameters");
			BdcServiceDatabase bdcServiceDatabase = ((SPGlobal.IsSPO && (string.IsNullOrEmpty(databaseParameters.Server) || databaseParameters.Server.Equals("WARNING_SPO_NO_SERVICE_DB_E6ECC41D-EB92-4AAF-8244-118AC73B542E") || string.IsNullOrEmpty(databaseParameters.Database) || databaseParameters.Database.Equals("WARNING_SPO_NO_SERVICE_DB_E6ECC41D-EB92-4AAF-8244-118AC73B542E"))) ? null : BdcServiceDatabase.Create(databaseParameters));
			ULS.SendTraceTag(962999144U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Creating the service app with application pool : {0}", new object[] { applicationPool.DisplayName });
			BdcServiceApplication bdcServiceApplication = new BdcServiceApplication(name, service, partitionMode, applicationPool);
			bdcServiceApplication.database = bdcServiceDatabase;
			ULS.SendTraceTag(962999146U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Persisting the application '{0}' with Update.", new object[] { bdcServiceApplication.Name });
			try
			{
				bdcServiceApplication.Update();
			}
			catch (SPDuplicateObjectException)
			{
				ULS.SendTraceTag(962999147U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "The service app already exists - trying to delete the newly created DB.");
				if (bdcServiceDatabase != null)
				{
					bdcServiceDatabase.Delete();
				}
				ULS.SendTraceTag(962999148U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "The service app already exists; deleted the newly created DB; now giving up.");
				throw;
			}
			BdcServiceApplicationProxy bdcServiceApplicationProxy = null;
			if (createServiceApplicationProxy)
			{
				ULS.SendTraceTag(962999149U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Creating the service app proxy for the newly created service app ");
				BdcServiceProxy value = SPFarm.Local.Services.GetValue<BdcServiceProxy>();
				if (value == null)
				{
					throw new BdcException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_ProxyNotInstalled"));
				}
				SPPartitionOptions sppartitionOptions = (partitionMode ? SPPartitionOptions.UniquePartitionPerSubscription : SPPartitionOptions.UnPartitioned);
				bdcServiceApplicationProxy = new BdcServiceApplicationProxy(name, value, bdcServiceApplication.Uri, sppartitionOptions);
				bdcServiceApplicationProxy.Update();
			}
			else
			{
				ULS.SendTraceTag(962999150U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Skipping creating the service app proxy for the newly created service app ");
			}
			if (createServiceApplicationProxy)
			{
				ULS.SendTraceTag(962999151U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Adding application proxy to default proxy group");
				SPServiceApplicationProxyGroup @default = SPServiceApplicationProxyGroup.Default;
				@default.Add(bdcServiceApplicationProxy);
				@default.Update();
				ULS.SendTraceTag(962999152U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Application proxy added to default proxy group");
			}
			bdcServiceApplication.AddServiceEndpoint("http", SPIisWebServiceBindingType.Http, "http");
			bdcServiceApplication.AddServiceEndpoint("https", SPIisWebServiceBindingType.Https, "https");
			ULS.SendTraceTag(962999153U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplication::Create()");
			return bdcServiceApplication;
		}

		// Token: 0x1700A868 RID: 43112
		// (get) Token: 0x06021588 RID: 136584 RVA: 0x00B970C4 File Offset: 0x00B952C4
		protected override string DefaultEndpointName
		{
			get
			{
				return "http";
			}
		}

		// Token: 0x06021589 RID: 136585 RVA: 0x00B970CC File Offset: 0x00B952CC
		internal void Update(string dbServer, string dbName, string dbUserName, string dbPassword, string failOverServerInstance, SPIisWebServiceApplicationPool applicationPool)
		{
			if (applicationPool == null)
			{
				throw new ArgumentNullException("applicationPool");
			}
			try
			{
				ULS.SendTraceTag(962999156U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Updating BDC database to existing database.");
				SPDatabaseParameters databaseParameters = BdcServiceApplication.GetDatabaseParameters(dbServer, dbName, dbUserName, dbPassword, failOverServerInstance);
				if (this.database == null || !this.database.IsMatch(databaseParameters))
				{
					ULS.SendTraceTag(962999157U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Database parameters changed, will update the database.");
					BdcServiceDatabase bdcServiceDatabase = BdcServiceDatabase.Create(databaseParameters);
					ULS.SendTraceTag(962999158U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Persisting the newly created database object to config db.");
					try
					{
						bdcServiceDatabase.Update();
					}
					catch (SPDuplicateObjectException)
					{
						BdcService value = SPFarm.Local.Services.GetValue<BdcService>();
						SPServiceApplicationCollection applications = value.Applications;
						foreach (SPServiceApplication spserviceApplication in applications)
						{
							BdcServiceApplication bdcServiceApplication = (BdcServiceApplication)spserviceApplication;
							if (!(bdcServiceApplication == null) && !(bdcServiceApplication.Id == base.Id))
							{
								if (bdcServiceApplication.Database.IsMatch(databaseParameters))
								{
									throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DatabaseAlreadyInUse"), new object[] { dbName, dbServer }));
								}
								bdcServiceDatabase.Update(true);
							}
						}
					}
					ULS.SendTraceTag(962999159U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Setting BDC database to application.");
					BdcServiceDatabase bdcServiceDatabase2 = this.Database;
					bool flag = false;
					this.database = bdcServiceDatabase;
					try
					{
						this.Update();
						flag = true;
					}
					catch (Exception ex)
					{
						this.database = bdcServiceDatabase2;
						ULS.SendTraceTag(1048611U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Updating BDC service application database to new database failed. Exception : {0}", new object[] { ex });
						throw;
					}
					if (flag && bdcServiceDatabase2 != null)
					{
						bdcServiceDatabase2.Delete();
					}
					ULS.SendTraceTag(962999160U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Updated the database.");
				}
				else
				{
					ULS.SendTraceTag(962999161U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "No update in database, just adding failOverServerInstance {0} to the existing database.", new object[] { failOverServerInstance });
					this.database.AddFailoverServiceInstance(failOverServerInstance);
					this.database.Update();
					ULS.SendTraceTag(962999162U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "failOverServerInstance added to the existing database.");
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(962999344U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Updating BDC database to existing database failed. Exception : {0}", new object[] { ex2 });
				throw;
			}
			this.GrantContentDbAccess(applicationPool.GetSecurityIdentifier());
			this.ApplicationPool = applicationPool;
			this.Update();
		}

		// Token: 0x0602158A RID: 136586 RVA: 0x00B973B0 File Offset: 0x00B955B0
		private static SPDatabaseParameters GetDatabaseParameters(string dbServer, string dbName, string dbUserName, string dbPassword, string failOverServerInstance)
		{
			return SPDatabaseParameters.CreateParameters(dbName, dbServer, dbUserName, dbPassword, failOverServerInstance, SPDatabaseParameterOptions.None);
		}

		// Token: 0x0602158B RID: 136587 RVA: 0x00B973CC File Offset: 0x00B955CC
		internal BdcServiceApplicationProxy GetAssociatedProxy()
		{
			BdcServiceApplicationProxy bdcServiceApplicationProxy = null;
			BdcServiceProxy value = SPFarm.Local.ServiceProxies.GetValue<BdcServiceProxy>();
			bdcServiceApplicationProxy = value.ApplicationProxies.GetValue<BdcServiceApplicationProxy>(this.Name);
			if (bdcServiceApplicationProxy == null || !this.IsConnected(bdcServiceApplicationProxy))
			{
				foreach (SPServiceApplicationProxy spserviceApplicationProxy in value.ApplicationProxies)
				{
					if (this.IsConnected(spserviceApplicationProxy))
					{
						bdcServiceApplicationProxy = spserviceApplicationProxy as BdcServiceApplicationProxy;
						break;
					}
				}
			}
			return bdcServiceApplicationProxy;
		}

		// Token: 0x1700A869 RID: 43113
		// (get) Token: 0x0602158C RID: 136588 RVA: 0x00B9745C File Offset: 0x00B9565C
		protected override string InstallPath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath("WebServices\\Bdc");
			}
		}

		// Token: 0x1700A86A RID: 43114
		// (get) Token: 0x0602158D RID: 136589 RVA: 0x00B97468 File Offset: 0x00B95668
		protected override string VirtualPath
		{
			get
			{
				return "BdcService.svc";
			}
		}

		// Token: 0x1700A86B RID: 43115
		// (get) Token: 0x0602158E RID: 136590 RVA: 0x00B9746F File Offset: 0x00B9566F
		public override string TypeName
		{
			get
			{
				return Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_TypeName");
			}
		}

		// Token: 0x1700A86C RID: 43116
		// (get) Token: 0x0602158F RID: 136591 RVA: 0x00B97480 File Offset: 0x00B95680
		public override Guid ApplicationClassId
		{
			get
			{
				return new Guid("8801A560-B15B-41e5-A661-E1AC85BDAD9E");
			}
		}

		// Token: 0x1700A86D RID: 43117
		// (get) Token: 0x06021590 RID: 136592 RVA: 0x00B9748C File Offset: 0x00B9568C
		public override Version ApplicationVersion
		{
			get
			{
				return new Version("1.0.0.0");
			}
		}

		// Token: 0x1700A86E RID: 43118
		// (get) Token: 0x06021591 RID: 136593 RVA: 0x00B97498 File Offset: 0x00B95698
		public BdcServiceDatabase Database
		{
			get
			{
				return this.database;
			}
		}

		// Token: 0x1700A86F RID: 43119
		// (get) Token: 0x06021592 RID: 136594 RVA: 0x00B974A0 File Offset: 0x00B956A0
		public override SPAdministrationLink PropertiesLink
		{
			get
			{
				return new SPAdministrationLink("/_admin/bdc/ManageBDCServiceApp.aspx?scenarioid=bdcservice&appid=" + base.Id.ToString());
			}
		}

		// Token: 0x1700A870 RID: 43120
		// (get) Token: 0x06021593 RID: 136595 RVA: 0x00B974D0 File Offset: 0x00B956D0
		public override SPAdministrationLink ManageLink
		{
			get
			{
				BdcServiceApplicationProxy associatedProxy = this.GetAssociatedProxy();
				string text = ((associatedProxy != null) ? associatedProxy.Id.ToString() : string.Empty);
				return new SPAdministrationLink("/_admin/BDC/ViewBDCApplication.aspx?AppId=" + text);
			}
		}

		// Token: 0x06021594 RID: 136596 RVA: 0x00B9751C File Offset: 0x00B9571C
		protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
		{
			base.OnProcessIdentityChanged(processSecurityIdentifier);
			if (this.database != null)
			{
				this.database.GrantAccess(processSecurityIdentifier, "SPDataAccess");
				ULS.SendTraceTag(962999347U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Changed {0} to database owner.", new object[] { processSecurityIdentifier.Translate(typeof(NTAccount)).ToString() });
			}
			this.GrantContentDbAccess(processSecurityIdentifier);
		}

		// Token: 0x06021595 RID: 136597 RVA: 0x00B9759C File Offset: 0x00B9579C
		public override void Provision()
		{
			ULS.SendTraceTag(962999348U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplication::Provision()");
			base.RunWithConcurrencyRetries(delegate
			{
				this.Status = SPObjectStatus.Provisioning;
				this.Update();
			});
			try
			{
				if (this.database != null)
				{
					try
					{
						this.database.Provision();
					}
					catch (InvalidOperationException ex)
					{
						BdcServiceDatabase bdcServiceDatabase = this.database;
						this.database = null;
						this.Update();
						ULS.SendTraceTag(1718839092U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Database provision failed with the following error: {0}.", new object[] { ex });
						try
						{
							bdcServiceDatabase.Delete();
						}
						catch (InvalidOperationException ex2)
						{
							ULS.SendTraceTag(1718839093U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting the database from config db failed: {0}.", new object[] { ex2 });
						}
						throw;
					}
					ULS.SendTraceTag(962999349U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Finished provisioning database.");
				}
				this.GrantContentDbAccess(this.ApplicationPool.GetSecurityIdentifier());
				base.Provision();
				ULS.SendTraceTag(962999350U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Finished superclass provisioning.");
			}
			catch
			{
				this.Status = SPObjectStatus.Offline;
				this.Update();
				throw;
			}
			this.Status = SPObjectStatus.Online;
			this.Update();
			ULS.SendTraceTag(962999351U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplication::Provision()");
		}

		// Token: 0x06021596 RID: 136598 RVA: 0x00B976F8 File Offset: 0x00B958F8
		public override void Unprovision(bool deleteData)
		{
			ULS.SendTraceTag(962999352U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplication::Unprovision()");
			this.Status = SPObjectStatus.Unprovisioning;
			this.Update();
			base.Unprovision(deleteData);
			if (deleteData)
			{
				if (this.database != null)
				{
					this.database.Unprovision();
				}
				this.DeleteExtensionData();
			}
			this.Status = SPObjectStatus.Disabled;
			this.Update();
			ULS.SendTraceTag(962999353U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplication::Unprovision()");
		}

		// Token: 0x06021597 RID: 136599 RVA: 0x00B97774 File Offset: 0x00B95974
		public override void Delete()
		{
			ULS.SendTraceTag(1630826618U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting BDC application named : {0}", new object[] { this.Name });
			base.Delete();
			if (this.database != null)
			{
				ULS.SendTraceTag(1630826800U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting database for the application.");
				this.database.Delete();
				this.database = null;
			}
			this.DeleteExtensionData();
			ULS.SendTraceTag(1630826801U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Application deleted.");
		}

		// Token: 0x06021598 RID: 136600 RVA: 0x00B97800 File Offset: 0x00B95A00
		private void RetrieveHeadersInfo()
		{
			bool flag = OperationContext.Current != null && OperationContext.Current.IncomingMessageHeaders.FindHeader("IsTenantAdmin", "Bdc") != -1;
			if (flag && SPServiceApplicationUtilities.GetPartitionOptions(this) == SPPartitionOptions.UniquePartitionPerSubscription)
			{
				BdcAccessControlList.CameFromTenantAdminSite = OperationContext.Current.IncomingMessageHeaders.GetHeader<bool>("IsTenantAdmin", "Bdc");
			}
			else
			{
				BdcAccessControlList.CameFromTenantAdminSite = false;
			}
			bool flag2 = OperationContext.Current != null && OperationContext.Current.IncomingMessageHeaders.FindHeader("CameThroughRemoteAdminService", "Bdc") != -1;
			if (flag2)
			{
				BdcAccessControlList.CameThroughRemoteAdminService = OperationContext.Current.IncomingMessageHeaders.GetHeader<bool>("CameThroughRemoteAdminService", "Bdc");
				return;
			}
			BdcAccessControlList.CameThroughRemoteAdminService = false;
		}

		// Token: 0x06021599 RID: 136601 RVA: 0x00B978BC File Offset: 0x00B95ABC
		private T Execute<T>(string operationName, uint maxRunningTime, BdcServiceApplication.ExecuteDelegate<T> operation)
		{
			T t;
			try
			{
				object obj = null;
				this.RetrieveHeadersInfo();
				ULS.SendTraceTag(1714450795U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering Bdc '" + operationName + "' in BdcServiceApplication.");
				if (maxRunningTime == 4294967295U)
				{
					using (new SPMonitoredScope(operationName))
					{
						obj = operation();
						goto IL_0078;
					}
				}
				using (new SPMonitoredScope(operationName, maxRunningTime, new ISPScopedPerformanceMonitor[0]))
				{
					obj = operation();
				}
				IL_0078:
				ULS.SendTraceTag(1714450796U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completed Bdc '" + operationName + "' in BdcServiceApplication.");
				t = (T)((object)obj);
			}
			catch (BdcException ex)
			{
				ULS.SendTraceTag(962999395U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat(new string[]
				{
					"'",
					this.Name,
					"' BdcServiceApplication logging server side ",
					ex.GetType().Name,
					" before marshalling and rethrowing on client side: ",
					ex.ToString()
				}));
				ex.ServerStackTrace = ex.StackTrace;
				throw new FaultException<BdcExceptionState>(ex.State);
			}
			catch (Microsoft.SharePoint.BusinessData.Administration.MetadataException ex2)
			{
				ULS.SendTraceTag(962999396U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Concat(new string[]
				{
					"'",
					this.Name,
					"' BdcServiceApplication logging server side ",
					ex2.GetType().Name,
					" before marshalling and rethrowing on client side: ",
					ex2.ToString()
				}));
				ex2.ServerStackTrace = ex2.StackTrace;
				throw new FaultException<MetadataExceptionState>(ex2.State);
			}
			catch (PackageFormatException ex3)
			{
				ULS.SendTraceTag(962999397U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat(new string[]
				{
					"'",
					this.Name,
					"' BdcServiceApplication logging server side ",
					ex3.GetType().Name,
					" before marshalling and rethrowing on client side: ",
					ex3.ToString()
				}));
				ex3.ServerStackTrace = ex3.StackTrace;
				throw new FaultException<PackageFormatExceptionState>(ex3.State);
			}
			catch (ArgumentNullException ex4)
			{
				ULS.SendTraceTag(962999398U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Concat(new string[]
				{
					"'",
					this.Name,
					"' BdcServiceApplication logging server side ",
					ex4.GetType().Name,
					" before marshalling and rethrowing on client side: ",
					ex4.ToString()
				}));
				throw new FaultException<ArgumentNullException>(ex4);
			}
			catch (ArgumentOutOfRangeException ex5)
			{
				ULS.SendTraceTag(962999399U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat(new string[]
				{
					"'",
					this.Name,
					"' BdcServiceApplication logging server side ",
					ex5.GetType().Name,
					" before marshalling and rethrowing on client side: ",
					ex5.ToString()
				}));
				throw new FaultException<ArgumentOutOfRangeException>(ex5);
			}
			catch (ArgumentException ex6)
			{
				ULS.SendTraceTag(962999400U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat(new string[]
				{
					"'",
					this.Name,
					"' BdcServiceApplication logging server side ",
					ex6.GetType().Name,
					" before marshalling and rethrowing on client side: ",
					ex6.ToString()
				}));
				if (ex6.InnerException != null)
				{
					ex6 = new ArgumentException(ex6.Message, ex6.ParamName);
				}
				throw new FaultException<ArgumentException>(ex6);
			}
			catch (InvalidOperationException ex7)
			{
				ULS.SendTraceTag(962999401U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat(new string[]
				{
					"'",
					this.Name,
					"' BdcServiceApplication logging server side ",
					ex7.GetType().Name,
					" before marshalling and rethrowing on client side: ",
					ex7.ToString()
				}));
				throw new FaultException<InvalidOperationException>(ex7);
			}
			catch (SqlException ex8)
			{
				ULS.SendTraceTag(962999402U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat(new string[]
				{
					"'",
					this.Name,
					"' BdcServiceApplication logging server side ",
					ex8.GetType().Name,
					" before marshalling and rethrowing on client side: ",
					ex8.ToString()
				}));
				string text = string.Empty;
				SqlErrorCollection errors = ex8.Errors;
				if (errors.Count > 0)
				{
					text = errors[0].Number.ToString(CultureInfo.CurrentCulture);
				}
				throw new FaultException<BdcExceptionState>(new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_SqlException"), new object[] { text }), ex8)
				{
					ServerStackTrace = ex8.StackTrace
				}.State);
			}
			catch (Exception ex9)
			{
				ULS.SendTraceTag(962999403U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat(new string[]
				{
					"'",
					this.Name,
					"' BdcServiceApplication logging server side ",
					ex9.GetType().Name,
					" before marshalling and rethrowing on client side: ",
					ex9.ToString()
				}));
				BdcException ex10 = new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_UnknownException"), new object[] { ex9.Message }), ex9);
				ex10.ServerStackTrace = ex9.StackTrace;
				ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcServiceApplicationProxyUnexpectedException, null, new object[] { this.Name, ex9.Message });
				throw new FaultException<BdcExceptionState>(ex10.State);
			}
			finally
			{
				BdcAccessControlList.CameFromTenantAdminSite = false;
				BdcAccessControlList.CameThroughRemoteAdminService = false;
			}
			return t;
		}

		// Token: 0x0602159A RID: 136602 RVA: 0x00B97FA1 File Offset: 0x00B961A1
		Guid[] IBdcServiceApplication.GetAllPartitionIds()
		{
			return this.Execute<Guid[]>("GetAllPartitionIds", 1000U, () => this.GetPartitionIds(BdcServiceApplication.FetchingDataMode.All));
		}

		// Token: 0x0602159B RID: 136603 RVA: 0x00B97FFC File Offset: 0x00B961FC
		LocalizedNameStruct[] IBdcServiceApplication.GetAllLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged)
		{
			return this.Execute<LocalizedNameStruct[]>("GetAllLocalizedNames", 1000U, () => metadataObjectStruct.Accessor.GetAllLocalizedNames(metadataObjectStruct, settingId, merged, this.GetDbSessionWrapper(metadataObjectStruct)));
		}

		// Token: 0x0602159C RID: 136604 RVA: 0x00B98080 File Offset: 0x00B96280
		LocalizedNameStruct[] IBdcServiceApplication.GetAllLocalizedNames(uint metadataObjectId, Guid partitionId, string settingId, bool merged)
		{
			return this.Execute<LocalizedNameStruct[]>("GetAllLocalizedNames", 1000U, () => MetadataObjectAccessor.GetAllLocalizedNames(metadataObjectId, partitionId, settingId, merged, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x0602159D RID: 136605 RVA: 0x00B98120 File Offset: 0x00B96320
		PropertyStruct[] IBdcServiceApplication.GetAllProperties(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged)
		{
			return this.Execute<PropertyStruct[]>("GetAllProperties", 1000U, delegate
			{
				DbSessionWrapper dbSessionWrapper = this.GetDbSessionWrapper(metadataObjectStruct);
				return metadataObjectStruct.Accessor.GetAllProperties(metadataObjectStruct, settingId, merged, dbSessionWrapper);
			});
		}

		// Token: 0x0602159E RID: 136606 RVA: 0x00B981B4 File Offset: 0x00B963B4
		PropertyStruct[] IBdcServiceApplication.GetAllProperties(uint metadataObjectId, Guid partitionId, string settingId, bool merged)
		{
			return this.Execute<PropertyStruct[]>("GetAllProperties", 1000U, delegate
			{
				DbSessionWrapper dbSessionWrapper = this.GetDbSessionWrapper(partitionId);
				return MetadataObjectAccessor.GetAllProperties(metadataObjectId, partitionId, settingId, merged, dbSessionWrapper);
			});
		}

		// Token: 0x0602159F RID: 136607 RVA: 0x00B9824C File Offset: 0x00B9644C
		void IBdcServiceApplication.SaveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId)
		{
			this.Execute<object>("SaveLocalizedName", 1000U, delegate
			{
				metadataObjectStruct.Accessor.SaveLocalizedName(metadataObjectStruct, lcid, name, settingId, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215A0 RID: 136608 RVA: 0x00B982D8 File Offset: 0x00B964D8
		void IBdcServiceApplication.ClearLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId)
		{
			this.Execute<object>("ClearLocalizedName", 1000U, delegate
			{
				metadataObjectStruct.Accessor.ClearLocalizedNames(metadataObjectStruct, settingId, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215A1 RID: 136609 RVA: 0x00B9835C File Offset: 0x00B9655C
		void IBdcServiceApplication.RemoveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId)
		{
			this.Execute<object>("RemoveLocalizedName", 1000U, delegate
			{
				metadataObjectStruct.Accessor.RemoveLocalizedName(metadataObjectStruct, lcid, settingId, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215A2 RID: 136610 RVA: 0x00B983E0 File Offset: 0x00B965E0
		void IBdcServiceApplication.SaveProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct)
		{
			this.Execute<object>("SaveProperty", 1000U, delegate
			{
				metadataObjectStruct.Accessor.SaveProperty(metadataObjectStruct, propertyStruct, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215A3 RID: 136611 RVA: 0x00B98460 File Offset: 0x00B96660
		void IBdcServiceApplication.ClearProperties(MetadataObjectStruct metadataObjectStruct, string settingId)
		{
			this.Execute<object>("ClearProperties", 1000U, delegate
			{
				metadataObjectStruct.Accessor.ClearProperties(metadataObjectStruct, settingId, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215A4 RID: 136612 RVA: 0x00B984E4 File Offset: 0x00B966E4
		void IBdcServiceApplication.RemoveProperty(MetadataObjectStruct metadataObjectStruct, string name, string settingId)
		{
			this.Execute<object>("RemoveProperty", 1000U, delegate
			{
				metadataObjectStruct.Accessor.RemoveProperty(metadataObjectStruct, name, settingId, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215A5 RID: 136613 RVA: 0x00B98570 File Offset: 0x00B96770
		bool IBdcServiceApplication.HaveRights(MetadataObjectStruct metadataObjectStruct, BdcRights rights, bool fallBack, string settingId)
		{
			AccessControlledMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			return this.Execute<bool>("HaveRights", 1000U, () => accessor.HaveRights(metadataObjectStruct, rights, settingId, fallBack, this.GetDbSessionWrapper(metadataObjectStruct)));
		}

		// Token: 0x060215A6 RID: 136614 RVA: 0x00B98614 File Offset: 0x00B96814
		AccessControlEntryStruct[] IBdcServiceApplication.GetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback)
		{
			AccessControlledMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
			return this.Execute<AccessControlEntryStruct[]>("GetAccessControlEntries", 1000U, () => accessor.GetAccessControlEntriesExternal(metadataObjectStruct, settingId, fallback, this.GetDbSessionWrapper(metadataObjectStruct)));
		}

		// Token: 0x060215A7 RID: 136615 RVA: 0x00B986B0 File Offset: 0x00B968B0
		void IBdcServiceApplication.SetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] aces, string settingId)
		{
			BcsUsage bcsUsage = new BcsUsage("SetBcsPermission", "", "", "", "", 0, "", "");
			SPSimpleUsageEventLog.WriteLog(bcsUsage);
			IndividuallySecurableMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
			this.Execute<object>("SetAccessControlEntries", 1000U, delegate
			{
				accessor.SetAccessControlEntries(metadataObjectStruct, aces, settingId, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215A8 RID: 136616 RVA: 0x00B9877C File Offset: 0x00B9697C
		MetadataObjectStruct IBdcServiceApplication.Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct)
		{
			return this.Execute<MetadataObjectStruct>("Create", 1000U, () => rawValues.Accessor.Create(rawValues, parentStruct, this.GetDbSessionWrapper(rawValues)));
		}

		// Token: 0x060215A9 RID: 136617 RVA: 0x00B987F4 File Offset: 0x00B969F4
		MetadataObjectStruct IBdcServiceApplication.Update(MetadataObjectStruct metadataObjectStruct)
		{
			return this.Execute<MetadataObjectStruct>("Update", 1000U, () => metadataObjectStruct.Accessor.Update(metadataObjectStruct, this.GetDbSessionWrapper(metadataObjectStruct)));
		}

		// Token: 0x060215AA RID: 136618 RVA: 0x00B9895C File Offset: 0x00B96B5C
		void IBdcServiceApplication.Delete(MetadataObjectStruct metadataObjectStruct)
		{
			if (metadataObjectStruct is ModelStruct)
			{
				BcsUsage bcsUsage = new BcsUsage("DeleteBDCModel", "", "", "", "", 0, "", "");
				SPSimpleUsageEventLog.WriteLog(bcsUsage);
			}
			this.Execute<object>("Delete", uint.MaxValue, delegate
			{
				metadataObjectStruct.Accessor.Delete(metadataObjectStruct, this.GetDbSessionWrapper(metadataObjectStruct));
				if (metadataObjectStruct is AdministrationMetadataCatalogStruct && this.IsMigratedToContentDB)
				{
					Guid guid = Guid.Empty;
					try
					{
						guid = metadataObjectStruct.PartitionId;
						List<SPContentDatabase> serviceDataDsn = DbObjectFactory.GetServiceDataDsn(guid);
						if (serviceDataDsn != null && serviceDataDsn.Count > 0 && serviceDataDsn[0] != null)
						{
							ULS.SendTraceTag(8783123U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Resetting service data DSN ({0}) for partition {1}", new object[]
							{
								serviceDataDsn[0].Name,
								guid.ToString()
							});
							SPServiceDataMap.ResetServiceDataDsn(guid, ServiceExtensionType.BDC, serviceDataDsn[0]);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(8783124U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Resetting service data DSN for partition {0} failed. Exception is: {1}", new object[]
						{
							guid.ToString(),
							ex
						});
					}
				}
				return null;
			});
		}

		// Token: 0x060215AB RID: 136619 RVA: 0x00B98A98 File Offset: 0x00B96C98
		void IBdcServiceApplication.MergeXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct mergedStruct, string settingId, int callerCultureLcid)
		{
			string[] tempErrors = null;
			MetadataObjectStruct tempStruct = mergedStruct;
			this.Execute<object>("MergeXml", uint.MaxValue, delegate
			{
				object obj;
				try
				{
					using (XmlReader xmlReader = this.CreateXmlReader(xml, false, packageContents))
					{
						ParseContext parseContext = new ParseContext();
						tempStruct = tempStruct.Accessor.MergeXml(xmlReader, parseContext, packageContents, parentStruct, settingId, this, callerCultureLcid, this.GetDbSessionWrapper(parentStruct));
						tempErrors = parseContext.Errors;
					}
					obj = null;
				}
				catch (ArgumentException ex)
				{
					throw new PackageFormatException(ex.Message, ex);
				}
				return obj;
			});
			errors = tempErrors;
			mergedStruct = tempStruct;
		}

		// Token: 0x060215AC RID: 136620 RVA: 0x00B98BD0 File Offset: 0x00B96DD0
		void IBdcServiceApplication.ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct, int callerCultureLcid)
		{
			string[] tempErrors = null;
			MetadataObjectStruct tempStruct = readStruct;
			this.Execute<object>("ReadXml", uint.MaxValue, delegate
			{
				object obj;
				try
				{
					using (XmlReader xmlReader = this.CreateXmlReader(xml, false, packageContents))
					{
						ParseContext parseContext = new ParseContext();
						tempStruct = tempStruct.Accessor.ReadXml(xmlReader, parseContext, packageContents, parentStruct, this, callerCultureLcid, this.GetDbSessionWrapper(parentStruct), false);
						tempErrors = parseContext.Errors;
						obj = null;
					}
				}
				catch (ArgumentException ex)
				{
					throw new PackageFormatException(ex.Message, ex);
				}
				return obj;
			});
			errors = tempErrors;
			readStruct = tempStruct;
		}

		// Token: 0x060215AD RID: 136621 RVA: 0x00B98C70 File Offset: 0x00B96E70
		string IBdcServiceApplication.WriteXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents, string settingId)
		{
			return this.Execute<string>("WriteXml", uint.MaxValue, () => this.WriteXml(metadataObjectStruct, packageContents, settingId, this, false));
		}

		// Token: 0x060215AE RID: 136622 RVA: 0x00B98CE4 File Offset: 0x00B96EE4
		void IBdcServiceApplication.CopyAclAcrossChildren(MetadataObjectStruct metadataObjectStruct)
		{
			IndividuallySecurableMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
			this.Execute<object>("CopyAclAcrossChildren", uint.MaxValue, delegate
			{
				accessor.CopyAclAcrossChildren(metadataObjectStruct, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215AF RID: 136623 RVA: 0x00B98D68 File Offset: 0x00B96F68
		void IBdcServiceApplication.CopyAclAcrossChildrenForSetting(MetadataObjectStruct metadataObjectStruct, string settingId)
		{
			IndividuallySecurableMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
			this.Execute<object>("CopyAclAcrossChildren", uint.MaxValue, delegate
			{
				accessor.CopyAclAcrossChildrenForSetting(metadataObjectStruct, settingId, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215B0 RID: 136624 RVA: 0x00B98DF4 File Offset: 0x00B96FF4
		void IBdcServiceApplication.CopyAclToSetting(MetadataObjectStruct metadataObjectStruct, string settingId)
		{
			IndividuallySecurableMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
			this.Execute<object>("CopyAclToSetting", 1000U, delegate
			{
				accessor.CopyAclToSetting(metadataObjectStruct, settingId, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215B1 RID: 136625 RVA: 0x00B98E57 File Offset: 0x00B97057
		Guid IBdcServiceApplication.GetServiceApplicationId()
		{
			return this.Execute<Guid>("GetServiceApplicationId", 1000U, () => base.Id);
		}

		// Token: 0x060215B2 RID: 136626 RVA: 0x00B98E9C File Offset: 0x00B9709C
		CacheInvalidationRecordStruct[] IBdcServiceApplication.GetCacheInvalidationRecordsSince(DateTime dateTime)
		{
			return this.Execute<CacheInvalidationRecordStruct[]>("GetCacheInvalidationRecordsSince", 1000U, () => ApplicationRegistryAccessor.Value.GetCacheInvalidationRecordsSince(dateTime, this.GetCachingDatabaseSessionWrapper()));
		}

		// Token: 0x060215B3 RID: 136627 RVA: 0x00B98EDC File Offset: 0x00B970DC
		ModelStruct IBdcServiceApplication.ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, int callerCultureLcid, bool updateModel)
		{
			return ((IBdcServiceApplication)this).ImportPackage(xml, out errors, packageContents, adminStruct, settingId, callerCultureLcid, updateModel, Guid.NewGuid());
		}

		// Token: 0x060215B4 RID: 136628 RVA: 0x00B98F90 File Offset: 0x00B97190
		ModelStruct IBdcServiceApplication.ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, int callerCultureLcid, bool updateModel, Guid jobId)
		{
			this.SwitchCulture(callerCultureLcid);
			ModelStruct modelStruct2;
			try
			{
				Thread.CurrentThread.CurrentUICulture = new CultureInfo(callerCultureLcid);
				string[] tempErrors = null;
				DbSessionWrapper dbSessionWrapper = this.GetDbSessionWrapper(adminStruct);
				ModelStruct modelStruct = this.Execute<ModelStruct>("ImportPackage", uint.MaxValue, () => ApplicationRegistryAccessor.Value.ImportPackage(xml, out tempErrors, packageContents, adminStruct, settingId, this, callerCultureLcid, dbSessionWrapper, false, updateModel, jobId));
				errors = tempErrors;
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					LobSystemStruct[] lobSystemsReferencedByEntitiesAssociatedWithModel = LobSystemAccessor.Value.GetLobSystemsReferencedByEntitiesAssociatedWithModel(modelStruct.Id, LobSystemConstants.LobSystemsInModelQuery.OwnedLobSystemsInModel, adminStruct.PartitionId, dbSessionWrapper);
					foreach (LobSystemStruct lobSystemStruct in lobSystemsReferencedByEntitiesAssociatedWithModel)
					{
						BcsUsage bcsUsage = new BcsUsage("ImportBDCModel", lobSystemStruct.SystemType.ToString(), "", lobSystemStruct.Id.ToString(NumberFormatInfo.InvariantInfo), "", 0, "", "");
						SPSimpleUsageEventLog.WriteLog(bcsUsage);
					}
				}
				modelStruct2 = modelStruct;
			}
			finally
			{
				this.RevertCulture();
			}
			return modelStruct2;
		}

		// Token: 0x060215B5 RID: 136629 RVA: 0x00B99154 File Offset: 0x00B97354
		double IBdcServiceApplication.GetImportProgress(Guid jobId, Guid partitionId)
		{
			return this.Execute<double>("GetImportProgress", 1000U, () => ApplicationRegistryAccessor.Value.GetImportProgress(jobId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215B6 RID: 136630 RVA: 0x00B991D8 File Offset: 0x00B973D8
		string IBdcServiceApplication.ExportPackage(ModelStruct modelStruct, PackageContents packageContents, string settingId)
		{
			BcsUsage bcsUsage = new BcsUsage("ExportBDCModel", "", "", "", "", 0, "", "");
			SPSimpleUsageEventLog.WriteLog(bcsUsage);
			return this.Execute<string>("ExportPackage", uint.MaxValue, () => ApplicationRegistryAccessor.Value.ExportPackage(modelStruct, packageContents, settingId, this, this.GetDbSessionWrapper(modelStruct), false));
		}

		// Token: 0x060215B7 RID: 136631 RVA: 0x00B9928C File Offset: 0x00B9748C
		ModelStruct IBdcServiceApplication.GetModelById(uint modelId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<ModelStruct>("GetModelById", 1000U, () => (ModelStruct)ModelAccessor.Value.GetMetadataObjectById(modelId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215B8 RID: 136632 RVA: 0x00B99310 File Offset: 0x00B97510
		ModelStruct[] IBdcServiceApplication.GetModelsByName(string wildcardedName, int callerCultureLcid, Guid partitionId)
		{
			return this.Execute<ModelStruct[]>("GetModelsByName", 10000U, () => ModelAccessor.Value.GetModelsByName(wildcardedName, callerCultureLcid, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215B9 RID: 136633 RVA: 0x00B9938C File Offset: 0x00B9758C
		ModelStruct IBdcServiceApplication.GetModelByName(string name, Guid partitionId)
		{
			return this.Execute<ModelStruct>("GetModelByName", 1000U, () => ModelAccessor.Value.GetModelByName(name, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215BA RID: 136634 RVA: 0x00B99404 File Offset: 0x00B97604
		ModelStruct[] IBdcServiceApplication.GetModelsByEntityId(uint entityId, Guid partitionId)
		{
			return this.Execute<ModelStruct[]>("GetModelsByEntityId", 1000U, () => ModelAccessor.Value.GetModelsByEntityId(entityId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215BB RID: 136635 RVA: 0x00B9947C File Offset: 0x00B9767C
		void IBdcServiceApplication.AddEntityToModel(ModelStruct modelStruct, EntityStruct entityStruct)
		{
			this.Execute<object>("AddEntityToModel", 1000U, delegate
			{
				ModelAccessor.Value.AddEntityToModel(modelStruct, entityStruct, this.GetDbSessionWrapper(modelStruct));
				return null;
			});
		}

		// Token: 0x060215BC RID: 136636 RVA: 0x00B994F4 File Offset: 0x00B976F4
		void IBdcServiceApplication.RemoveEntityFromModel(ModelStruct modelStruct, EntityStruct entityStruct)
		{
			this.Execute<object>("RemoveEntityFromModel", 1000U, delegate
			{
				ModelAccessor.Value.RemoveEntityFromModel(modelStruct, entityStruct, this.GetDbSessionWrapper(modelStruct));
				return null;
			});
		}

		// Token: 0x060215BD RID: 136637 RVA: 0x00B995D4 File Offset: 0x00B977D4
		void IBdcServiceApplication.DeleteNoCascade(MetadataObjectStruct metadataObjectStruct)
		{
			this.Execute<object>("DeleteNoCascade", 1000U, delegate
			{
				ModelStruct modelStruct = metadataObjectStruct as ModelStruct;
				if (modelStruct != null)
				{
					ModelAccessor.Value.DeleteNoCascade(modelStruct, this.GetDbSessionWrapper(metadataObjectStruct));
					return null;
				}
				EntityStruct entityStruct = metadataObjectStruct as EntityStruct;
				if (entityStruct != null)
				{
					EntityAccessor.Value.DeleteNoCascade(entityStruct, this.GetDbSessionWrapper(metadataObjectStruct));
					return null;
				}
				metadataObjectStruct.Accessor.Delete(metadataObjectStruct, this.GetDbSessionWrapper(metadataObjectStruct));
				return null;
			});
		}

		// Token: 0x060215BE RID: 136638 RVA: 0x00B996CC File Offset: 0x00B978CC
		ModelStruct IBdcServiceApplication.ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, int callerCultureLcid, bool updateModel)
		{
			string[] tempErrors = null;
			MetadataObjectStruct tempApplicationRegistryStruct = applicationRegistryStruct;
			ModelStruct modelStruct = this.Execute<ModelStruct>("ReadXml", uint.MaxValue, delegate
			{
				ModelStruct modelStruct3;
				try
				{
					using (XmlReader xmlReader = this.CreateXmlReader(xml, false, packageContents))
					{
						ParseContext parseContext = new ParseContext();
						ModelStruct modelStruct2 = ModelAccessor.Value.ReadXml(xmlReader, parseContext, packageContents, tempApplicationRegistryStruct, this, callerCultureLcid, this.GetDbSessionWrapper(applicationRegistryStruct), false, updateModel);
						tempErrors = parseContext.Errors;
						modelStruct3 = modelStruct2;
					}
				}
				catch (ArgumentException ex)
				{
					throw new PackageFormatException(ex.Message, ex);
				}
				return modelStruct3;
			});
			errors = tempErrors;
			return modelStruct;
		}

		// Token: 0x060215BF RID: 136639 RVA: 0x00B9976C File Offset: 0x00B9796C
		List<byte[]> IBdcServiceApplication.GetLobSystemAllAssembliesBytes(LobSystemStruct lobSystemStruct)
		{
			return this.Execute<List<byte[]>>("GetLobSystemAllAssembliesBytes", 20000U, () => LobSystemAccessor.Value.GetLobSystemAllAssembliesBytes(lobSystemStruct, this.GetDbSessionWrapper(lobSystemStruct)));
		}

		// Token: 0x060215C0 RID: 136640 RVA: 0x00B997D4 File Offset: 0x00B979D4
		byte[] IBdcServiceApplication.GetLobSystemProxyAssemblyBytesByLobSystemId(LobSystemStruct lobSystemStruct)
		{
			return this.Execute<byte[]>("GetLobSystemProxyAssemblyBytesByLobSystemId", 20000U, () => LobSystemAccessor.Value.GetLobSystemProxyAssemblyBytesByLobSystemId(lobSystemStruct, this.GetDbSessionWrapper(lobSystemStruct)));
		}

		// Token: 0x060215C1 RID: 136641 RVA: 0x00B9983C File Offset: 0x00B97A3C
		ProxyGenerationResult IBdcServiceApplication.GetLobSystemDataByLobSystem(LobSystemStruct lobSystemStruct)
		{
			return this.Execute<ProxyGenerationResult>("GetLobSystemDataByLobSystem", 20000U, () => LobSystemAccessor.Value.GetLobSystemDataByLobSystem(lobSystemStruct, this.GetDbSessionWrapper(lobSystemStruct)));
		}

		// Token: 0x060215C2 RID: 136642 RVA: 0x00B998B4 File Offset: 0x00B97AB4
		void IBdcServiceApplication.SetLobSystemDataByLobSystemId(uint lobSystemId, ProxyGenerationResult proxyGenerationResult, Guid partitionId)
		{
			this.Execute<object>("SetLobSystemDataByLobSystemId", 20000U, delegate
			{
				LobSystemAccessor.Value.SetLobSystemDataByLobSystemId(lobSystemId, proxyGenerationResult, partitionId, this.GetDbSessionWrapper(partitionId));
				return null;
			});
		}

		// Token: 0x060215C3 RID: 136643 RVA: 0x00B99934 File Offset: 0x00B97B34
		LobSystemStruct IBdcServiceApplication.GetLobSystemByName(string name, Guid partitionId)
		{
			return this.Execute<LobSystemStruct>("GetLobSystemByName", 1000U, () => LobSystemAccessor.Value.GetLobSystemByName(name, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215C4 RID: 136644 RVA: 0x00B999C0 File Offset: 0x00B97BC0
		LobSystemStruct[] IBdcServiceApplication.GetLobSystemsLikeName(string searchLikeName, int callerCultureLcid, Guid partitionId)
		{
			return this.Execute<LobSystemStruct[]>("GetLobSystemsLikeName", 10000U, delegate
			{
				DbSessionWrapper dbSessionWrapper = this.GetDbSessionWrapper(partitionId);
				return LobSystemAccessor.Value.GetLobSystemsLikeName(searchLikeName, callerCultureLcid, partitionId, dbSessionWrapper);
			});
		}

		// Token: 0x060215C5 RID: 136645 RVA: 0x00B99A54 File Offset: 0x00B97C54
		LobSystemStruct[] IBdcServiceApplication.GetLobSystemsReferencedByEntitiesAssociatedWithModel(uint modelId, LobSystemConstants.LobSystemsInModelQuery queryMode, Guid partitionId)
		{
			return this.Execute<LobSystemStruct[]>("GetLobSystemsReferencedByEntitiesAssociatedWithModel", 1000U, delegate
			{
				DbSessionWrapper dbSessionWrapper = this.GetDbSessionWrapper(partitionId);
				return LobSystemAccessor.Value.GetLobSystemsReferencedByEntitiesAssociatedWithModel(modelId, queryMode, partitionId, dbSessionWrapper);
			});
		}

		// Token: 0x060215C6 RID: 136646 RVA: 0x00B99B84 File Offset: 0x00B97D84
		LobSystemStruct IBdcServiceApplication.GetLobSystemById(uint lobSystemId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<LobSystemStruct>("GetLobSystemById", 1000U, delegate
			{
				DbSessionWrapper dbSessionWrapper = this.GetDbSessionWrapper(partitionId);
				LobSystemStruct lobSystemStruct = (LobSystemStruct)LobSystemAccessor.Value.GetMetadataObjectById(lobSystemId, performErrorCheck, partitionId, dbSessionWrapper);
				if (BdcAccessControlList.CameThroughRemoteAdminService && (lobSystemStruct == null || !LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit)))
				{
					ULS.SendTraceTag(1718838069U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Do not have permission to read {0} with name {1} and Id {2}", new object[]
					{
						"LobSystem",
						(lobSystemStruct == null) ? "<not found>" : lobSystemStruct.Name,
						lobSystemId
					}));
					throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead"), new object[0]));
				}
				return lobSystemStruct;
			});
		}

		// Token: 0x060215C7 RID: 136647 RVA: 0x00B99C00 File Offset: 0x00B97E00
		int IBdcServiceApplication.GetEntityCount(uint lobSystemId, Guid partitionId)
		{
			return this.Execute<int>("GetEntityCount", 1000U, () => LobSystemAccessor.Value.GetEntityCount(lobSystemId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215C8 RID: 136648 RVA: 0x00B99C70 File Offset: 0x00B97E70
		string IBdcServiceApplication.GetSystemUtilityTypeNameForLobSystem(LobSystemStruct lobSystemStruct)
		{
			return this.Execute<string>("GetSystemUtilityTypeNameForLobSystem", 1000U, () => LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, this.GetDbSessionWrapper(lobSystemStruct)));
		}

		// Token: 0x060215C9 RID: 136649 RVA: 0x00B99CE0 File Offset: 0x00B97EE0
		void IBdcServiceApplication.GenerateProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct)
		{
			this.Execute<object>("GenerateProxyAssemblyForLobSystem", uint.MaxValue, delegate
			{
				LobSystemAccessor.Value.GenerateProxyAssemblyForLobSystem(lobSystemStruct, this, this.GetDbSessionWrapper(lobSystemStruct));
				return null;
			});
		}

		// Token: 0x060215CA RID: 136650 RVA: 0x00B99D4C File Offset: 0x00B97F4C
		void IBdcServiceApplication.DeleteProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct)
		{
			this.Execute<object>("DeleteProxyAssemblyForLobSystem", 1000U, delegate
			{
				LobSystemAccessor.Value.DeleteProxyAssemblyForLobSystem(lobSystemStruct, this, this.GetDbSessionWrapper(lobSystemStruct));
				return null;
			});
		}

		// Token: 0x060215CB RID: 136651 RVA: 0x00B99DBC File Offset: 0x00B97FBC
		LobSystemInstanceStruct[] IBdcServiceApplication.GetLobSystemInstancesForLobSystem(uint lobSystemId, Guid partitionId)
		{
			return this.Execute<LobSystemInstanceStruct[]>("GetLobSystemInstancesForLobSystem", 1000U, () => LobSystemInstanceAccessor.Value.GetLobSystemInstancesForLobSystem(lobSystemId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215CC RID: 136652 RVA: 0x00B99EE4 File Offset: 0x00B980E4
		LobSystemInstanceStruct IBdcServiceApplication.GetLobSystemInstanceById(uint lobSystemInstanceId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<LobSystemInstanceStruct>("GetLobSystemInstanceById", 1000U, delegate
			{
				DbSessionWrapper dbSessionWrapper = this.GetDbSessionWrapper(partitionId);
				LobSystemInstanceStruct lobSystemInstanceStruct = (LobSystemInstanceStruct)LobSystemInstanceAccessor.Value.GetMetadataObjectById(lobSystemInstanceId, performErrorCheck, partitionId, dbSessionWrapper);
				if (BdcAccessControlList.CameThroughRemoteAdminService && (lobSystemInstanceStruct == null || !LobSystemInstanceAccessor.Value.GetAccessControlList(lobSystemInstanceStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit)))
				{
					ULS.SendTraceTag(1718838070U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Do not have permission to read {0} with name {1} and Id {2}", new object[]
					{
						"LobSystemInstance",
						(lobSystemInstanceStruct == null) ? "<not found>" : lobSystemInstanceStruct.Name,
						lobSystemInstanceId
					}));
					throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead"), new object[0]));
				}
				return lobSystemInstanceStruct;
			});
		}

		// Token: 0x060215CD RID: 136653 RVA: 0x00B99F68 File Offset: 0x00B98168
		DataClassStruct[] IBdcServiceApplication.GetDataClassesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId)
		{
			return this.Execute<DataClassStruct[]>("GetDataClassesForSystem", 1000U, () => DataClassAccessor.Value.GetDataClassesForSystem(lobSystemId, activeOnly, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215CE RID: 136654 RVA: 0x00B99FF0 File Offset: 0x00B981F0
		DataClassStruct IBdcServiceApplication.GetDataClassById(uint dataClassId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<DataClassStruct>("GetDataClassById", 1000U, () => (DataClassStruct)DataClassAccessor.Value.GetMetadataObjectById(dataClassId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215CF RID: 136655 RVA: 0x00B9A078 File Offset: 0x00B98278
		EntityStruct[] IBdcServiceApplication.GetEntitiesReferencedByModelId(uint metadataObjectId, EntityConstants.EntitiesInModelQuery mode, bool activeOnly, Guid partitionId)
		{
			return this.Execute<EntityStruct[]>("GetEntitiesReferencedByModelId", 1000U, () => EntityAccessor.Value.GetEntitiesReferencedByModelId(metadataObjectId, mode, activeOnly, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215D0 RID: 136656 RVA: 0x00B9A110 File Offset: 0x00B98310
		EntityStruct[] IBdcServiceApplication.GetEntitiesLikeNameAndNamespace(string wildcardedNamespace, string wildcardedName, int callerCultureLcid, bool activeOnly, Guid partitionId)
		{
			return this.Execute<EntityStruct[]>("GetEntitiesLikeNameAndNamespace", 20000U, () => EntityAccessor.Value.GetEntitiesLikeNameAndNamespace(wildcardedNamespace, wildcardedName, callerCultureLcid, activeOnly, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215D1 RID: 136657 RVA: 0x00B9A1A4 File Offset: 0x00B983A4
		EntityStruct IBdcServiceApplication.GetEntityWithNameAndNamespace(string @namespace, string name, Guid partitionId)
		{
			return this.Execute<EntityStruct>("GetEntityWithNameAndNamespace", 1000U, () => EntityAccessor.Value.GetEntityWithNameAndNamespace(@namespace, name, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215D2 RID: 136658 RVA: 0x00B9A22C File Offset: 0x00B9842C
		EntityStruct IBdcServiceApplication.GetEntityWithNameAndNamespaceAndVersion(string @namespace, string name, Version version, Guid partitionId)
		{
			return this.Execute<EntityStruct>("GetEntityWithNameAndNamespaceAndVersion", 1000U, () => EntityAccessor.Value.GetEntityWithNameAndNamespaceAndVersion(@namespace, name, version, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215D3 RID: 136659 RVA: 0x00B9A2B8 File Offset: 0x00B984B8
		EntityStruct[] IBdcServiceApplication.GetEntitiesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId)
		{
			return this.Execute<EntityStruct[]>("GetEntitiesForSystem", 1000U, () => EntityAccessor.Value.GetEntitiesForSystem(lobSystemId, activeOnly, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215D4 RID: 136660 RVA: 0x00B9A340 File Offset: 0x00B98540
		EntityStruct[] IBdcServiceApplication.GetEntitiesForAssociationAndRole(uint associationId, byte role, bool activeOnly, Guid partitionId)
		{
			return this.Execute<EntityStruct[]>("GetEntitiesForAssociationAndRole", 1000U, () => EntityAccessor.Value.GetEntitiesForAssociationAndRole(associationId, role, activeOnly, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215D5 RID: 136661 RVA: 0x00B9A3D8 File Offset: 0x00B985D8
		void IBdcServiceApplication.GetEntityNameAndNamespacesForAssociationAndRole(uint associationId, byte role, out string[] namespaces, out string[] names, Guid partitionId)
		{
			string[] innerNamespaces = null;
			string[] innerNames = null;
			this.Execute<object>("GetEntityNameAndNamespacesForAssociationAndRole", 1000U, delegate
			{
				EntityAccessor.Value.GetEntityNameAndNamespacesForAssociationAndRole(associationId, role, out innerNamespaces, out innerNames, partitionId, this.GetDbSessionWrapper(partitionId));
				return null;
			});
			namespaces = innerNamespaces;
			names = innerNames;
		}

		// Token: 0x060215D6 RID: 136662 RVA: 0x00B9A47C File Offset: 0x00B9867C
		void IBdcServiceApplication.SetDefaultActionForEntity(EntityStruct entityStruct, string actionName, Guid partitionId)
		{
			this.Execute<object>("SetDefaultActionForEntity", 1000U, delegate
			{
				EntityAccessor.Value.SetDefaultActionForEntity(entityStruct, actionName, partitionId, this.GetDbSessionWrapper(partitionId));
				return null;
			});
		}

		// Token: 0x060215D7 RID: 136663 RVA: 0x00B9A504 File Offset: 0x00B98704
		EntityStruct IBdcServiceApplication.GetEntityById(uint entityId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<EntityStruct>("GetEntityById", 1000U, () => (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(entityId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215D8 RID: 136664 RVA: 0x00B9A588 File Offset: 0x00B98788
		EntityStruct IBdcServiceApplication.Create(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct)
		{
			return this.Execute<EntityStruct>("Create", 1000U, () => EntityAccessor.Value.Create(rawValues, lobSystemStruct, modelStruct, this.GetDbSessionWrapper(rawValues)));
		}

		// Token: 0x060215D9 RID: 136665 RVA: 0x00B9A600 File Offset: 0x00B98800
		EntityStruct IBdcServiceApplication.Activate(EntityStruct rawValues)
		{
			return this.Execute<EntityStruct>("Activate", 15000U, () => EntityAccessor.Value.Activate(rawValues, this.GetDbSessionWrapper(rawValues)));
		}

		// Token: 0x060215DA RID: 136666 RVA: 0x00B9A668 File Offset: 0x00B98868
		EntityStruct IBdcServiceApplication.Deactivate(EntityStruct rawValues)
		{
			return this.Execute<EntityStruct>("Deactivate", 10000U, () => EntityAccessor.Value.Deactivate(rawValues, this.GetDbSessionWrapper(rawValues)));
		}

		// Token: 0x060215DB RID: 136667 RVA: 0x00B9A724 File Offset: 0x00B98924
		ActivationErrorRecordStruct[] IBdcServiceApplication.BulkSwitchActiveOrValidate(ref EntityStruct[] rawValues, bool validate, ModelStruct modelStruct)
		{
			EntityStruct[] refRawValues = rawValues;
			ActivationErrorRecordStruct[] array = this.Execute<ActivationErrorRecordStruct[]>("BulkSwitchActiveOrValidate", 60000U, delegate
			{
				Guid guid = Guid.Empty;
				if (modelStruct != null)
				{
					guid = modelStruct.PartitionId;
				}
				else if (refRawValues != null && refRawValues.Length > 0)
				{
					guid = refRawValues[0].PartitionId;
				}
				return EntityAccessor.Value.BulkSwitchActiveOrValidate(ref refRawValues, validate, modelStruct, this.GetDbSessionWrapper(guid));
			});
			rawValues = refRawValues;
			return array;
		}

		// Token: 0x060215DC RID: 136668 RVA: 0x00B9A7B8 File Offset: 0x00B989B8
		ActionStruct IBdcServiceApplication.GetActionById(uint actionId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<ActionStruct>("GetActionById", 1000U, () => (ActionStruct)ActionAccessor.Value.GetMetadataObjectById(actionId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215DD RID: 136669 RVA: 0x00B9A834 File Offset: 0x00B98A34
		ActionStruct[] IBdcServiceApplication.GetActionsForEntity(uint entityId, Guid partitionId)
		{
			return this.Execute<ActionStruct[]>("GetActionsForEntity", 1000U, () => ActionAccessor.Value.GetActionsForEntity(entityId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215DE RID: 136670 RVA: 0x00B9A8B4 File Offset: 0x00B98AB4
		ActionParameterStruct IBdcServiceApplication.GetActionParameterById(uint actionParameterId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<ActionParameterStruct>("GetActionParameterById", 1000U, () => (ActionParameterStruct)ActionParameterAccessor.Value.GetMetadataObjectById(actionParameterId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215DF RID: 136671 RVA: 0x00B9A930 File Offset: 0x00B98B30
		ActionParameterStruct[] IBdcServiceApplication.GetActionParametersForAction(uint actionId, Guid partitionId)
		{
			return this.Execute<ActionParameterStruct[]>("GetActionParametersForAction", 1000U, () => ActionParameterAccessor.Value.GetActionParametersForAction(actionId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215E0 RID: 136672 RVA: 0x00B9A9B0 File Offset: 0x00B98BB0
		IdentifierStruct IBdcServiceApplication.GetIdentifierById(uint identifierId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<IdentifierStruct>("GetIdentifierById", 1000U, () => (IdentifierStruct)IdentifierAccessor.Value.GetMetadataObjectById(identifierId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215E1 RID: 136673 RVA: 0x00B9AA2C File Offset: 0x00B98C2C
		IdentifierStruct[] IBdcServiceApplication.GetIdentifiersForEntity(uint entityId, Guid partitionId)
		{
			return this.Execute<IdentifierStruct[]>("GetIdentifiersForEntity", 1000U, () => IdentifierAccessor.Value.GetIdentifiersForEntity(entityId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215E2 RID: 136674 RVA: 0x00B9AAAC File Offset: 0x00B98CAC
		MethodStruct IBdcServiceApplication.GetMethodById(uint methodId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<MethodStruct>("GetMethodById", 1000U, () => (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(methodId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215E3 RID: 136675 RVA: 0x00B9AB28 File Offset: 0x00B98D28
		MethodStruct[] IBdcServiceApplication.GetMethodsForDataClass(uint dataClassId, Guid partitionId)
		{
			return this.Execute<MethodStruct[]>("GetMethodsForDataClass", 1000U, () => MethodAccessor.Value.GetMethodsForDataClass(dataClassId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215E4 RID: 136676 RVA: 0x00B9ABA0 File Offset: 0x00B98DA0
		bool IBdcServiceApplication.IsMethodInstantiated(uint methodId, Guid partitionId)
		{
			return this.Execute<bool>("IsMethodInstantiated", 1000U, () => MethodAccessor.Value.IsInstantiated(methodId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215E5 RID: 136677 RVA: 0x00B9AC20 File Offset: 0x00B98E20
		FilterDescriptorStruct IBdcServiceApplication.GetFilterDescriptorById(uint filterDescriptorId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<FilterDescriptorStruct>("GetFilterDescriptorById", 1000U, () => (FilterDescriptorStruct)FilterDescriptorAccessor.Value.GetMetadataObjectById(filterDescriptorId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215E6 RID: 136678 RVA: 0x00B9AC9C File Offset: 0x00B98E9C
		FilterDescriptorStruct[] IBdcServiceApplication.GetFilterDescriptorsForMethod(uint methodId, Guid partitionId)
		{
			return this.Execute<FilterDescriptorStruct[]>("GetFilterDescriptorsForMethod", 1000U, () => FilterDescriptorAccessor.Value.GetFilterDescriptorsForMethod(methodId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215E7 RID: 136679 RVA: 0x00B9AD1C File Offset: 0x00B98F1C
		MethodInstanceStruct IBdcServiceApplication.GetMethodInstanceById(uint methodInstanceId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<MethodInstanceStruct>("GetMethodInstanceById", 1000U, () => (MethodInstanceStruct)MethodInstanceAccessor.Value.GetMetadataObjectById(methodInstanceId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215E8 RID: 136680 RVA: 0x00B9AD98 File Offset: 0x00B98F98
		MethodInstanceStruct[] IBdcServiceApplication.GetMethodInstancesForDataClass(uint dataClassId, Guid partitionId)
		{
			return this.Execute<MethodInstanceStruct[]>("GetMethodInstancesForDataClass", 1000U, () => MethodInstanceAccessor.Value.GetMethodInstancesForDataClass(dataClassId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215E9 RID: 136681 RVA: 0x00B9AE10 File Offset: 0x00B99010
		MethodInstanceStruct[] IBdcServiceApplication.GetMethodInstancesForMethod(uint methodId, Guid partitionId)
		{
			return this.Execute<MethodInstanceStruct[]>("GetMethodInstancesForMethod", 1000U, () => MethodInstanceAccessor.Value.GetMethodInstancesForMethod(methodId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215EA RID: 136682 RVA: 0x00B9AEA8 File Offset: 0x00B990A8
		bool IBdcServiceApplication.CheckPathInMethodInstances(uint dataClassId, string dottedPath, MethodInstanceType type, Guid partitionId, out uint methodInstanceId)
		{
			uint mid = 0U;
			bool flag = this.Execute<bool>("CheckPathInMethodInstances", 1000U, delegate
			{
				uint num;
				bool flag2 = MethodInstanceAccessor.Value.CheckPathInMethodInstances(dataClassId, dottedPath, partitionId, type, out num, this.GetDbSessionWrapper(partitionId));
				mid = num;
				return flag2;
			});
			methodInstanceId = mid;
			return flag;
		}

		// Token: 0x060215EB RID: 136683 RVA: 0x00B9AF4C File Offset: 0x00B9914C
		ParameterStruct IBdcServiceApplication.GetParameterById(uint parameterId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<ParameterStruct>("GetParameterById", 1000U, () => (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(parameterId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215EC RID: 136684 RVA: 0x00B9AFC8 File Offset: 0x00B991C8
		ParameterStruct[] IBdcServiceApplication.GetParametersForMethod(uint methodId, Guid partitionId)
		{
			return this.Execute<ParameterStruct[]>("GetParametersForMethod", 1000U, () => ParameterAccessor.Value.GetParametersForMethod(methodId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215ED RID: 136685 RVA: 0x00B9B040 File Offset: 0x00B99240
		bool IBdcServiceApplication.IsParameterReferencedByMethodInstance(uint parameterId, Guid partitionId)
		{
			return this.Execute<bool>("IsParameterReferencedByMethodInstance", 1000U, () => ParameterAccessor.Value.IsParameterReferencedByMethodInstance(parameterId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215EE RID: 136686 RVA: 0x00B9B0B0 File Offset: 0x00B992B0
		string IBdcServiceApplication.GetTypeReflectorTypeNameForParameter(ParameterStruct parameterStruct)
		{
			return this.Execute<string>("GetTypeReflectorTypeNameForParameter", 1000U, () => ParameterAccessor.Value.GetTypeReflectorTypeNameForParameter(parameterStruct, this.GetDbSessionWrapper(parameterStruct)));
		}

		// Token: 0x060215EF RID: 136687 RVA: 0x00B9B118 File Offset: 0x00B99318
		TypeDescriptorStruct[] IBdcServiceApplication.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct)
		{
			return this.Execute<TypeDescriptorStruct[]>("GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor", 1000U, () => TypeDescriptorAccessor.Value.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(typeDescriptorStruct, this.GetDbSessionWrapper(typeDescriptorStruct)));
		}

		// Token: 0x060215F0 RID: 136688 RVA: 0x00B9B188 File Offset: 0x00B99388
		TypeDescriptorStruct[] IBdcServiceApplication.GetFieldTypeDescriptorsByMethodInstance(string methodInstanceName, EntityStruct entityStruct)
		{
			return this.Execute<TypeDescriptorStruct[]>("GetFieldTypeDescriptorsByMethodInstance", 1000U, () => TypeDescriptorAccessor.Value.GetFieldTypeDescriptorsByMethodInstance(methodInstanceName, entityStruct, this.GetDbSessionWrapper(entityStruct)));
		}

		// Token: 0x060215F1 RID: 136689 RVA: 0x00B9B208 File Offset: 0x00B99408
		TypeDescriptorStruct IBdcServiceApplication.GetTypeDescriptorById(uint typeDescriptorId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<TypeDescriptorStruct>("GetTypeDescriptorById", 1000U, () => (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(typeDescriptorId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215F2 RID: 136690 RVA: 0x00B9B284 File Offset: 0x00B99484
		TypeDescriptorStruct IBdcServiceApplication.GetRootTypeDescriptorForParameter(uint parameterId, Guid partitionId)
		{
			return this.Execute<TypeDescriptorStruct>("GetRootTypeDescriptorForParameter", 1000U, () => TypeDescriptorAccessor.Value.GetRootTypeDescriptorForParameter(parameterId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215F3 RID: 136691 RVA: 0x00B9B308 File Offset: 0x00B99508
		TypeDescriptorStruct[] IBdcServiceApplication.GetTypeDescriptorsByNameAndLevelForParameter(string name, uint parameterId, int level, Guid partitionId)
		{
			return this.Execute<TypeDescriptorStruct[]>("GetTypeDescriptorsByNameAndLevelForParameter", 1000U, () => TypeDescriptorAccessor.Value.GetTypeDescriptorsByNameAndLevelForParameter(parameterId, name, level, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215F4 RID: 136692 RVA: 0x00B9B38C File Offset: 0x00B9958C
		TypeDescriptorStruct[] IBdcServiceApplication.GetChildTypeDescriptorsForTypeDescriptor(uint parentTypeDescriptorId, Guid partitionId)
		{
			return this.Execute<TypeDescriptorStruct[]>("GetChildTypeDescriptorsForTypeDescriptor", 1000U, () => TypeDescriptorAccessor.Value.GetChildTypeDescriptorsForTypeDescriptor(parentTypeDescriptorId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215F5 RID: 136693 RVA: 0x00B9B404 File Offset: 0x00B99604
		TypeDescriptorStruct[] IBdcServiceApplication.GetTypeDescriptorsForFilterDescriptor(uint filterDescriptorId, Guid partitionId)
		{
			return this.Execute<TypeDescriptorStruct[]>("GetTypeDescriptorsForFilterDescriptor", 1000U, () => TypeDescriptorAccessor.Value.GetTypeDescriptorsForFilterDescriptor(filterDescriptorId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215F6 RID: 136694 RVA: 0x00B9B47C File Offset: 0x00B9967C
		DefaultValueStruct[] IBdcServiceApplication.GetDefaultValuesForTypeDescriptor(uint typeDescriptorId, Guid partitionId)
		{
			return this.Execute<DefaultValueStruct[]>("GetDefaultValuesForTypeDescriptor", 1000U, () => TypeDescriptorAccessor.Value.GetDefaultValuesForTypeDescriptor(typeDescriptorId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215F7 RID: 136695 RVA: 0x00B9B4F4 File Offset: 0x00B996F4
		void IBdcServiceApplication.SetDefaultValuesForTypeDescriptor(DefaultValueStruct defaultValueStruct, Guid partitionId)
		{
			this.Execute<object>("SetDefaultValuesForTypeDescriptor", 1000U, delegate
			{
				TypeDescriptorAccessor.Value.SetDefaultValuesForTypeDescriptor(defaultValueStruct, partitionId, this.GetDbSessionWrapper(partitionId));
				return null;
			});
		}

		// Token: 0x060215F8 RID: 136696 RVA: 0x00B9B574 File Offset: 0x00B99774
		void IBdcServiceApplication.DeleteDefaultValueForTypeDescriptor(uint typeDescriptorId, uint methodInstanceId, Guid partitionId)
		{
			this.Execute<object>("DeleteDefaultValueForTypeDescriptor", 1000U, delegate
			{
				TypeDescriptorAccessor.Value.DeleteDefaultValueForTypeDescriptor(typeDescriptorId, methodInstanceId, partitionId, this.GetDbSessionWrapper(partitionId));
				return null;
			});
		}

		// Token: 0x060215F9 RID: 136697 RVA: 0x00B9B5EC File Offset: 0x00B997EC
		uint IBdcServiceApplication.GetLevelForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct)
		{
			return this.Execute<uint>("GetLevelForTypeDescriptor", 1000U, () => TypeDescriptorAccessor.Value.GetLevelForTypeDescriptor(typeDescriptorStruct, this.GetDbSessionWrapper(typeDescriptorStruct)));
		}

		// Token: 0x060215FA RID: 136698 RVA: 0x00B9B668 File Offset: 0x00B99868
		TypeDescriptorStruct IBdcServiceApplication.Create(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct)
		{
			return this.Execute<TypeDescriptorStruct>("Create", 1000U, () => TypeDescriptorAccessor.Value.Create(rawValues, parentTypeDescriptorStruct, parameterStruct, this, this.GetDbSessionWrapper(rawValues)));
		}

		// Token: 0x060215FB RID: 136699 RVA: 0x00B9B788 File Offset: 0x00B99988
		TypeDescriptorStruct IBdcServiceApplication.MergeXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, string settingId, int callerCultureLcid)
		{
			string[] tempErrors = null;
			TypeDescriptorStruct typeDescriptorStruct = this.Execute<TypeDescriptorStruct>("MergeXml", uint.MaxValue, delegate
			{
				TypeDescriptorStruct typeDescriptorStruct3;
				try
				{
					MetadataObjectStruct metadataObjectStruct = ((parameterStruct == null) ? parentTypeDescriptorStruct : parameterStruct);
					using (XmlReader xmlReader = this.CreateXmlReader(xml, false, packageContents))
					{
						ParseContext parseContext = new ParseContext();
						TypeDescriptorStruct typeDescriptorStruct2 = TypeDescriptorAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, parameterStruct, parentTypeDescriptorStruct, settingId, this, callerCultureLcid, this.GetDbSessionWrapper(metadataObjectStruct));
						tempErrors = parseContext.Errors;
						typeDescriptorStruct3 = typeDescriptorStruct2;
					}
				}
				catch (ArgumentException ex)
				{
					throw new PackageFormatException(ex.Message, ex);
				}
				return typeDescriptorStruct3;
			});
			errors = tempErrors;
			return typeDescriptorStruct;
		}

		// Token: 0x060215FC RID: 136700 RVA: 0x00B9B8CC File Offset: 0x00B99ACC
		TypeDescriptorStruct IBdcServiceApplication.ReadXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, int callerCultureLcid)
		{
			string[] tempErrors = null;
			TypeDescriptorStruct typeDescriptorStruct = this.Execute<TypeDescriptorStruct>("ReadXml", uint.MaxValue, delegate
			{
				TypeDescriptorStruct typeDescriptorStruct3;
				try
				{
					MetadataObjectStruct metadataObjectStruct = ((parameterStruct == null) ? parentTypeDescriptorStruct : parameterStruct);
					using (XmlReader xmlReader = this.CreateXmlReader(xml, false, packageContents))
					{
						ParseContext parseContext = new ParseContext();
						TypeDescriptorStruct typeDescriptorStruct2 = TypeDescriptorAccessor.Value.ReadXml(xmlReader, parseContext, packageContents, parameterStruct, parentTypeDescriptorStruct, this, callerCultureLcid, this.GetDbSessionWrapper(metadataObjectStruct), false);
						tempErrors = parseContext.Errors;
						typeDescriptorStruct3 = typeDescriptorStruct2;
					}
				}
				catch (ArgumentException ex)
				{
					throw new PackageFormatException(ex.Message, ex);
				}
				return typeDescriptorStruct3;
			});
			errors = tempErrors;
			return typeDescriptorStruct;
		}

		// Token: 0x060215FD RID: 136701 RVA: 0x00B9B974 File Offset: 0x00B99B74
		AssociationStruct IBdcServiceApplication.GetAssociationById(uint associationId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<AssociationStruct>("GetAssociationById", 1000U, () => (AssociationStruct)AssociationAccessor.Value.GetMetadataObjectById(associationId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215FE RID: 136702 RVA: 0x00B9B9FC File Offset: 0x00B99BFC
		AssociationStruct[] IBdcServiceApplication.GetAssociationsForEntityAndRole(uint entityId, byte role, bool activeOnly, Guid partitionId)
		{
			return this.Execute<AssociationStruct[]>("GetAssociationsForEntityAndRole", 1000U, () => AssociationAccessor.Value.GetAssociationsForEntityAndRole(entityId, role, activeOnly, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x060215FF RID: 136703 RVA: 0x00B9BA80 File Offset: 0x00B99C80
		AssociationStruct[] IBdcServiceApplication.GetAssociationsForDataClass(uint dataClassId, Guid partitionId)
		{
			return this.Execute<AssociationStruct[]>("GetAssociationsForDataClass", 1000U, () => AssociationAccessor.Value.GetAssociationsForDataClass(dataClassId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x06021600 RID: 136704 RVA: 0x00B9BAF8 File Offset: 0x00B99CF8
		AssociationStruct[] IBdcServiceApplication.GetAssociationsForMethod(uint methodId, Guid partitionId)
		{
			return this.Execute<AssociationStruct[]>("GetAssociationsForMethod", 1000U, () => AssociationAccessor.Value.GetAssociationsForMethod(methodId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x06021601 RID: 136705 RVA: 0x00B9BB74 File Offset: 0x00B99D74
		AssociationMemberStruct[] IBdcServiceApplication.GetAssociationMembersInRole(uint associationId, byte role, Guid partitionId)
		{
			return this.Execute<AssociationMemberStruct[]>("GetAssociationMembersInRole", 1000U, () => AssociationAccessor.Value.GetAssociationMembersInRole(associationId, role, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x06021602 RID: 136706 RVA: 0x00B9BBFC File Offset: 0x00B99DFC
		AssociationGroupStruct IBdcServiceApplication.GetAssociationGroupById(uint associationGroupId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<AssociationGroupStruct>("GetAssociationGroupById", 1000U, () => (AssociationGroupStruct)AssociationGroupAccessor.Value.GetMetadataObjectById(associationGroupId, performErrorCheck, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x06021603 RID: 136707 RVA: 0x00B9BC78 File Offset: 0x00B99E78
		AssociationGroupStruct[] IBdcServiceApplication.GetAssociationGroupsForEntity(uint entityId, Guid partitionId)
		{
			return this.Execute<AssociationGroupStruct[]>("GetAssociationGroupsForEntity", 1000U, () => AssociationGroupAccessor.Value.GetAssociationGroupsForEntity(entityId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x06021604 RID: 136708 RVA: 0x00B9BCF0 File Offset: 0x00B99EF0
		AssociationReferenceStruct[] IBdcServiceApplication.GetAssociationReferencesForAssociationGroup(uint associationGroupId, Guid partitionId)
		{
			return this.Execute<AssociationReferenceStruct[]>("GetAssociationReferencesForAssociationGroup", 1000U, () => AssociationGroupAccessor.Value.GetAssociationReferencesForAssociationGroup(associationGroupId, partitionId, this.GetDbSessionWrapper(partitionId)));
		}

		// Token: 0x06021605 RID: 136709 RVA: 0x00B9BD68 File Offset: 0x00B99F68
		AssociationGroupStruct IBdcServiceApplication.AddAssociationReferenceToAssociationGroup(AssociationGroupStruct associationGroupStruct, ref AssociationReferenceStruct associationReferenceStruct)
		{
			AssociationReferenceStruct tmpRefStruct = associationReferenceStruct;
			associationGroupStruct = this.Execute<AssociationGroupStruct>("AddAssociationReferenceToAssociationGroup", 1000U, () => AssociationGroupAccessor.Value.AddAssociationReferenceToAssociationGroup(associationGroupStruct, ref tmpRefStruct, this.GetDbSessionWrapper(associationGroupStruct)));
			associationReferenceStruct = tmpRefStruct;
			return associationGroupStruct;
		}

		// Token: 0x06021606 RID: 136710 RVA: 0x00B9BDF4 File Offset: 0x00B99FF4
		void IBdcServiceApplication.DeleteAssociationReferenceFromAssociationGroup(AssociationReferenceStruct associationReferenceStruct, Guid partitionId)
		{
			this.Execute<object>("DeleteAssociationReferenceFromAssociationGroup", 1000U, delegate
			{
				AssociationGroupAccessor.Value.DeleteAssociationReferenceFromAssociationGroup(associationReferenceStruct, partitionId, this.GetDbSessionWrapper(partitionId));
				return null;
			});
		}

		// Token: 0x06021607 RID: 136711 RVA: 0x00B9BF1C File Offset: 0x00B9A11C
		SafetyNetStruct[] IBdcServiceApplication.GetThrottlingRules()
		{
			return this.Execute<SafetyNetStruct[]>("GetThrottlingRules", 1000U, delegate
			{
				SafetyNetStruct[] array = SafetyNetAccessor.Value.GetSafetyNetStructs(this.GetCachingDatabaseSessionWrapper());
				if (array != null && array.Length > 0)
				{
					return array;
				}
				foreach (SPContentDatabase spcontentDatabase in DbObjectFactory.GetAllServiceDataDsn())
				{
					try
					{
						array = SafetyNetAccessor.Value.GetSafetyNetStructs(new DbSessionWrapper(spcontentDatabase.SqlSession, this.SqlConnectionRetries, this, "bcs"));
						if (array != null && array.Length > 0)
						{
							return array;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5805761U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot get throttings from database {0}. Exception is:\n{1}", new object[] { spcontentDatabase.Name, ex.Message });
					}
				}
				return null;
			});
		}

		// Token: 0x06021608 RID: 136712 RVA: 0x00B9C024 File Offset: 0x00B9A224
		void IBdcServiceApplication.AddThrottlingRule(SafetyNetStruct safetyNetStruct)
		{
			this.Execute<object>("AddThrottlingRule", 1000U, delegate
			{
				SafetyNetAccessor.Value.SetSafetyNetStruct(safetyNetStruct, this.GetCachingDatabaseSessionWrapper());
				foreach (SPContentDatabase spcontentDatabase in DbObjectFactory.GetAllExtensionEnabledDatabases())
				{
					try
					{
						SafetyNetAccessor.Value.SetSafetyNetStruct(safetyNetStruct, new DbSessionWrapper(spcontentDatabase.SqlSession, this.SqlConnectionRetries, this, "bcs"));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5779807U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot update database {0}. Exception is:\n{1}", new object[] { spcontentDatabase.Name, ex.Message });
					}
				}
				return null;
			});
		}

		// Token: 0x06021609 RID: 136713 RVA: 0x00B9C140 File Offset: 0x00B9A340
		void IBdcServiceApplication.RemoveThrottlingRule(SafetyNetStruct safetyNetStruct)
		{
			this.Execute<object>("RemoveThrottlingRule", 1000U, delegate
			{
				SafetyNetAccessor.Value.RemoveSafetyNetStruct(safetyNetStruct, this.GetCachingDatabaseSessionWrapper());
				foreach (SPContentDatabase spcontentDatabase in DbObjectFactory.GetAllExtensionEnabledDatabases())
				{
					try
					{
						SafetyNetAccessor.Value.RemoveSafetyNetStruct(safetyNetStruct, new DbSessionWrapper(spcontentDatabase.SqlSession, this.SqlConnectionRetries, this, "bcs"));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5779808U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot update database {0}. Exception is:\n{1}", new object[] { spcontentDatabase.Name, ex.Message });
					}
				}
				return null;
			});
		}

		// Token: 0x0602160A RID: 136714 RVA: 0x00B9C17E File Offset: 0x00B9A37E
		public string GetXmlSchemaForView(MethodInstanceStruct methodInstanceStruct)
		{
			throw new InvalidProgramException();
		}

		// Token: 0x0602160B RID: 136715 RVA: 0x00B9C188 File Offset: 0x00B9A388
		private string WriteXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, bool sliced)
		{
			DbSessionWrapper dbSessionWrapper = this.GetDbSessionWrapper(metadataObjectStruct);
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				MetadataObjectConstants.MetadataObjectType verifiedType = MetadataObjectAccessor.GetVerifiedType(metadataObjectStruct.Id, dbSessionWrapper);
				if (verifiedType == MetadataObjectConstants.MetadataObjectType.LobSystem)
				{
					LobSystemStruct lobSystemStruct = metadataObjectStruct as LobSystemStruct;
					IAccessControlList accessControlList = LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper);
					if (!accessControlList.AccessCheck(BdcRights.Edit))
					{
						ULS.SendTraceTag(1718838072U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[] { "LobSystem", lobSystemStruct.Name }));
						ULS.SendTraceTag(1731226232U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, metadataObjectStruct.GetType(), metadataObjectStruct.Name));
						throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead"), new object[0]));
					}
				}
				else if (verifiedType == MetadataObjectConstants.MetadataObjectType.LobSystemInstance)
				{
					LobSystemInstanceStruct lobSystemInstanceStruct = metadataObjectStruct as LobSystemInstanceStruct;
					IAccessControlList accessControlList2 = LobSystemInstanceAccessor.Value.GetAccessControlList(lobSystemInstanceStruct, dbSessionWrapper);
					if (!accessControlList2.AccessCheck(BdcRights.Edit))
					{
						ULS.SendTraceTag(1718838073U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[] { "LobSystemInstance", lobSystemInstanceStruct.Name }));
						ULS.SendTraceTag(1731226233U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList2, metadataObjectStruct.GetType(), metadataObjectStruct.Name));
						throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead"), new object[0]));
					}
				}
				else if ((packageContents & PackageContents.Permissions) != PackageContents.None)
				{
					AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
					IAccessControlList accessControlList3 = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper);
					if (!accessControlList3.AccessCheck(BdcRights.Edit))
					{
						ULS.SendTraceTag(1731226234U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[] { "IMetadataObject", metadataObjectStruct.Name }));
						ULS.SendTraceTag(1731226416U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList3, metadataObjectStruct.GetType(), metadataObjectStruct.Name));
						throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead"), new object[0]));
					}
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlWriter xmlWriter = this.CreateXmlWriter(stringBuilder))
			{
				metadataObjectStruct.Accessor.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0602160C RID: 136716 RVA: 0x00B9C418 File Offset: 0x00B9A618
		private XmlReader CreateXmlReader(string xml, bool sliced, PackageContents contents)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\xml", 15);
			if (sliced)
			{
				XmlReader xmlReader = XmlReader.Create(new StringReader("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Model\" type =\"bdc:Model\"/>\r\n  <xs:complexType name=\"Model\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"LobSystems\" type=\"bdc:LobSystems\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"LobSystemNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystems\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LobSystem\" type=\"bdc:LobSystem\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"MetadataObject\" abstract=\"true\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LocalizedDisplayNames\" type=\"bdc:LocalizedDisplayNames\" minOccurs=\"0\" maxOccurs=\"1\">\r\n        <xs:unique name=\"LocalizedDisplayNameLCIDKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@LCID\"/>\r\n          <xs:field xpath=\"@Slice\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n      <xs:element name=\"Properties\" type=\"bdc:Properties\" minOccurs=\"0\" maxOccurs=\"1\">\r\n        <xs:unique name=\"PropertyNameKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n          <xs:field xpath=\"@Slice\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n    <xs:attribute name=\"Name\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"DefaultDisplayName\" type=\"bdc:NameString\"/>\r\n    <xs:attribute name=\"IsCached\" type=\"xs:boolean\" default=\"true\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"IndividuallySecurableMetadataObject\" abstract=\"true\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"AccessControlList\" type=\"bdc:AccessControlList\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LocalizedDisplayNames\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LocalizedDisplayName\" type=\"bdc:LocalizedDisplayName\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LocalizedDisplayName\" mixed=\"true\">\r\n    <xs:attribute name=\"LCID\" type=\"xs:integer\" use=\"required\"/>\r\n    <xs:attribute name=\"Slice\" type=\"xs:string\" use=\"optional\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystem\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Proxy\" type=\"xs:string\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n          <xs:element name=\"LobSystemInstances\" type=\"bdc:LobSystemInstances\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"LobSystemInstanceNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Entities\" type=\"bdc:Entities\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"EntityNameNamespaceVersionKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n              <xs:field xpath=\"@Namespace\"/>\r\n              <xs:field xpath=\"@Version\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Type\" type=\"bdc:LobSystemType\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"LobSystemType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Database\"/>\r\n      <xs:enumeration value=\"DotNetAssembly\"/>\r\n      <xs:enumeration value=\"Wcf\"/>\r\n      <xs:enumeration value=\"WebService\"/>\r\n      <xs:enumeration value=\"Custom\"/>\r\n      <xs:enumeration value=\"OData\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"LobSystemInstances\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LobSystemInstance\" type=\"bdc:LobSystemInstance\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystemInstance\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\"/>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Entities\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Entity\" type=\"bdc:Entity\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:unique name=\"MethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name =\"Entity\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Identifiers\" type=\"bdc:Identifiers\" minOccurs=\"0\">\r\n            <xs:unique name=\"IdentifierNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Methods\" type=\"bdc:Methods\" minOccurs=\"0\">\r\n            <xs:unique name=\"MethodNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"AssociationGroups\" type=\"bdc:AssociationGroups\" minOccurs=\"0\">\r\n            <xs:unique name=\"AssociationGroupNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Actions\" type=\"bdc:Actions\" minOccurs=\"0\">\r\n            <xs:unique name=\"ActionNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Namespace\" type=\"bdc:NameString\" use=\"required\"/>\r\n        <xs:attribute name=\"Version\" type=\"bdc:VersionString\" use=\"required\"/>\r\n        <xs:attribute name=\"EstimatedInstanceCount\" type=\"bdc:InstanceCount\" default=\"10000\"/>\r\n        <xs:attribute name=\"DefaultOperationMode\" type=\"bdc:OperationModeType\" default=\"Default\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"OperationModeType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Online\"/>\r\n      <xs:enumeration value=\"Cached\"/>\r\n      <xs:enumeration value=\"Offline\"/>\r\n      <xs:enumeration value=\"Default\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"AssociationGroups\">\r\n    <xs:sequence>\r\n      <xs:element name =\"AssociationGroup\" type=\"bdc:AssociationGroup\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:unique name=\"AssociationReferenceAssociationNameEntityNameEntityNamespaceKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@EntityNamespace\"/>\r\n          <xs:field xpath=\"@EntityName\"/>\r\n          <xs:field xpath=\"@AssociationName\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name =\"AssociationGroup\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"AssociationReference\" type=\"bdc:AssociationReference\" minOccurs=\"1\" maxOccurs=\"unbounded\" />\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"AssociationReference\">\r\n    <xs:attribute name=\"EntityNamespace\" type=\"bdc:NameString\" use=\"optional\" />\r\n    <xs:attribute name=\"EntityName\" type=\"bdc:NameString\" use=\"optional\" />\r\n    <xs:attribute name=\"AssociationName\" type=\"bdc:NameString\" use=\"required\" />\r\n    <xs:attribute name=\"Reverse\" type=\"xs:boolean\" use=\"optional\" default=\"false\" />\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Identifiers\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Identifier\" type=\"bdc:Identifier\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Identifier\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:attribute name=\"TypeName\" type=\"bdc:IdentifierType\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"IdentifierType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"System.Boolean\"/>\r\n      <xs:enumeration value=\"System.Byte\"/>\r\n      <xs:enumeration value=\"System.Char\"/>\r\n      <xs:enumeration value=\"System.DateTime\"/>\r\n      <xs:enumeration value=\"System.Decimal\"/>\r\n      <xs:enumeration value=\"System.Double\"/>\r\n      <xs:enumeration value=\"System.Guid\"/>\r\n      <xs:enumeration value=\"System.Int16\"/>\r\n      <xs:enumeration value=\"System.Int32\"/>\r\n      <xs:enumeration value=\"System.Int64\"/>\r\n      <xs:enumeration value=\"System.SByte\"/>\r\n      <xs:enumeration value=\"System.Single\"/>\r\n      <xs:enumeration value=\"System.String\"/>\r\n      <xs:enumeration value=\"System.TimeSpan\"/>\r\n      <xs:enumeration value=\"System.UInt16\"/>\r\n      <xs:enumeration value=\"System.UInt32\"/>\r\n      <xs:enumeration value=\"System.UInt64\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"Methods\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Method\" type=\"bdc:Method\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:key name=\"ParameterNameKey\">\r\n          <xs:selector xpath=\".//bdc:Parameter\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:key>\r\n        <xs:keyref name=\"ParameterNameRef\" refer=\"bdc:ParameterNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@ReturnParameterName\"/>\r\n        </xs:keyref>\r\n        <xs:key name=\"MethodMethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:key>\r\n        <xs:keyref name=\"DefaultValueMethodInstanceNameRef\" refer=\"bdc:MethodMethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:DefaultValue\"/>\r\n          <xs:field xpath=\"@MethodInstanceName\"/>\r\n        </xs:keyref>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Method\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"FilterDescriptors\" type=\"bdc:FilterDescriptors\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"FilterDescriptorNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Parameters\" type=\"bdc:Parameters\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n          <xs:element name =\"MethodInstances\" type=\"bdc:MethodInstances\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"IsStatic\" type=\"xs:boolean\" default=\"true\"/>\r\n        <xs:attribute name=\"LobName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"FilterDescriptors\">\r\n    <xs:sequence>\r\n      <xs:element name=\"FilterDescriptor\" type=\"bdc:FilterDescriptor\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"FilterDescriptor\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:attribute name=\"Type\" type=\"bdc:FilterDescriptorType\" use=\"required\"/>\r\n        <xs:attribute name=\"FilterField\" type=\"bdc:NameString\" use=\"optional\" />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"FilterDescriptorType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Limit\"/>\r\n      <xs:enumeration value=\"PageNumber\"/>\r\n      <xs:enumeration value=\"Wildcard\"/>\r\n      <xs:enumeration value=\"UserContext\"/>\r\n      <xs:enumeration value=\"UserCulture\"/>\r\n      <xs:enumeration value=\"Username\"/>\r\n      <xs:enumeration value=\"Password\"/>\r\n      <xs:enumeration value=\"LastId\"/>\r\n      <xs:enumeration value=\"SsoTicket\"/>\r\n      <xs:enumeration value=\"UserProfile\"/>\r\n      <xs:enumeration value=\"Comparison\"/>\r\n      <xs:enumeration value=\"Timestamp\"/>\r\n      <xs:enumeration value=\"Input\"/>\r\n      <xs:enumeration value=\"Output\"/>\r\n      <xs:enumeration value=\"InputOutput\"/>\r\n      <xs:enumeration value=\"Batching\"/>\r\n      <xs:enumeration value=\"BatchingTermination\"/>\r\n      <xs:enumeration value=\"ActivityId\"/>\r\n      <xs:enumeration value=\"Sorting\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n\r\n  <xs:complexType name=\"MethodInstances\">\r\n    <xs:choice minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n      <xs:element name=\"Association\" type=\"bdc:Association\">\r\n        <xs:unique name=\"SourceEntityNameNamespaceKey\">\r\n          <xs:selector xpath=\"bdc:SourceEntity\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n          <xs:field xpath=\"@Namespace\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n      <xs:element name=\"MethodInstance\" type=\"bdc:MethodInstance\" />\r\n    </xs:choice>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name=\"MethodInstance\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:attribute name=\"Type\" type=\"bdc:MethodInstanceType\" use=\"required\"/>\r\n        <xs:attribute name=\"Default\" type=\"xs:boolean\" use=\"optional\" default=\"false\"/>\r\n        <xs:attribute name=\"ReturnParameterName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorLevel\" type=\"bdc:ReturnTypeDescriptorLevel\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorPath\" type=\"xs:string\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"MethodInstanceType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Finder\"/>\r\n      <xs:enumeration value=\"SpecificFinder\"/>\r\n      <xs:enumeration value=\"GenericInvoker\"/>\r\n      <xs:enumeration value=\"IdEnumerator\"/>\r\n      <xs:enumeration value=\"ChangedIdEnumerator\"/>\r\n      <xs:enumeration value=\"DeletedIdEnumerator\"/>\r\n      <xs:enumeration value=\"Scalar\"/>\r\n      <xs:enumeration value=\"AccessChecker\"/>\r\n      <xs:enumeration value=\"AssociationNavigator\" />\r\n      <xs:enumeration value=\"Associator\" />\r\n      <xs:enumeration value=\"Disassociator\" />\r\n      <xs:enumeration value=\"Creator\"/>\r\n      <xs:enumeration value=\"Deleter\"/>\r\n      <xs:enumeration value=\"Updater\"/>\r\n      <xs:enumeration value=\"StreamAccessor\"/>\r\n      <xs:enumeration value=\"BinarySecurityDescriptorAccessor\"/>\r\n      <xs:enumeration value=\"BulkSpecificFinder\"/>\r\n      <xs:enumeration value=\"BulkAssociatedIdEnumerator\" />\r\n      <xs:enumeration value=\"BulkAssociationNavigator\" />\r\n      <xs:enumeration value=\"BulkIdEnumerator\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"Parameters\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Parameter\" type=\"bdc:Parameter\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Parameter\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"TypeDescriptor\" type=\"bdc:TypeDescriptor\"/>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Direction\" type=\"bdc:ParameterDirection\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"ParameterDirection\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"In\"/>\r\n      <xs:enumeration value=\"Out\"/>\r\n      <xs:enumeration value=\"InOut\"/>\r\n      <xs:enumeration value=\"Return\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"TypeDescriptor\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Interpretation\" type=\"bdc:Interpretation\" minOccurs=\"0\"/>\r\n          <xs:element name=\"DefaultValues\" type=\"bdc:DefaultValues\" minOccurs=\"0\">\r\n            <xs:unique name=\"DefaultValueMethodInstanceNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@MethodInstanceName\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"TypeDescriptors\" type=\"bdc:TypeDescriptors\" minOccurs=\"0\">\r\n            <xs:unique name=\"TypeDescriptorNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"TypeName\" type=\"bdc:TypeDescriptorTypeNameString\" use=\"required\"/>\r\n        <xs:attribute name=\"LobName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierEntityNamespace\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierEntityName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationEntityName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationEntityNamespace\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"AssociatedFilter\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IsCollection\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReadOnly\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"CreatorField\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"UpdaterField\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"PreUpdaterField\" type =\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"Significant\" type=\"xs:boolean\" default=\"true\" use=\"optional\"/>\r\n        <xs:attribute name=\"IsSortInput\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"DefaultValues\">\r\n    <xs:sequence>\r\n      <xs:element name=\"DefaultValue\" type=\"bdc:DefaultValue\" minOccurs=\"1\" maxOccurs=\"unbounded\" nillable=\"true\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"DefaultValue\" mixed=\"true\">\r\n    <xs:attribute name=\"MethodInstanceName\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Type\" type=\"bdc:TypeDescriptorTypeNameString\" use=\"required\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Interpretation\">\r\n    <xs:choice minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n      <xs:element name=\"ConvertType\" type=\"bdc:ConvertType\" />\r\n      <xs:element name=\"NormalizeDateTime\" type=\"bdc:NormalizeDateTime\" />\r\n      <xs:element name=\"NormalizeString\" type=\"bdc:NormalizeString\" />\r\n    </xs:choice>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name=\"ConvertType\">\r\n    <xs:attribute name=\"LOBType\" type=\"bdc:TypeNameString\" use=\"required\" />\r\n    <xs:attribute name=\"BDCType\" type=\"bdc:TypeNameString\" use=\"required\" />\r\n    <xs:attribute name=\"LOBLocale\" type=\"bdc:TypeNameString\" use=\"optional\" />\r\n  </xs:complexType>\r\n\r\n  <xs:simpleType name=\"StringNormalizeMode\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"NoChange\" />\r\n      <xs:enumeration value=\"NormalizeToEmptyString\" />\r\n      <xs:enumeration value=\"NormalizeToNull\" />\r\n    </xs:restriction>\r\n  </[...string is too long...]"));
				XmlSchema xmlSchema = XmlSchema.Read(xmlReader, null);
				xmlReaderSettings.Schemas.Add(xmlSchema);
				XmlReader xmlReader2 = XmlReader.Create(new StringReader("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n</xs:schema>"));
				XmlSchema xmlSchema2 = XmlSchema.Read(xmlReader2, null);
				xmlReaderSettings.Schemas.Add(xmlSchema2);
			}
			else if ((contents & PackageContents.Model) == PackageContents.Model)
			{
				xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog", Path.Combine(versionedGenericSetupPath, "BDCMetadata.xsd"));
				XmlReader xmlReader3 = XmlReader.Create(new StringReader("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Action\" type =\"bdc:Action\"/>\r\n  <xs:element name=\"ActionParameter\" type =\"bdc:ActionParameter\"/>\r\n  <xs:element name=\"Association\" type =\"bdc:Association\"/>\r\n  <xs:element name=\"AssociationGroup\" type =\"bdc:AssociationGroup\"/>\r\n  <xs:element name=\"Entity\" type =\"bdc:Entity\"/>\r\n  <xs:element name=\"FilterDescriptor\" type =\"bdc:FilterDescriptor\"/>\r\n  <xs:element name=\"Identifier\" type =\"bdc:Identifier\"/>\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n  <xs:element name=\"LobSystemInstance\" type =\"bdc:LobSystemInstance\"/>\r\n  <xs:element name=\"Method\" type =\"bdc:Method\"/>\r\n  <xs:element name=\"MethodInstance\" type =\"bdc:MethodInstance\"/>\r\n  <xs:element name=\"Parameter\" type =\"bdc:Parameter\"/>\r\n  <xs:element name=\"TypeDescriptor\" type =\"bdc:TypeDescriptor\"/>\r\n</xs:schema>"));
				XmlSchema xmlSchema3 = XmlSchema.Read(xmlReader3, null);
				xmlReaderSettings.Schemas.Add(xmlSchema3);
			}
			else
			{
				xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources", Path.Combine(versionedGenericSetupPath, "BDCMetadataResource.xsd"));
				XmlReader xmlReader4 = XmlReader.Create(new StringReader("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Action\" type =\"bdc:Action\"/>\r\n  <xs:element name=\"ActionParameter\" type =\"bdc:ActionParameter\"/>\r\n  <xs:element name=\"Association\" type =\"bdc:Association\"/>\r\n  <xs:element name=\"AssociationGroup\" type =\"bdc:AssociationGroup\"/>\r\n  <xs:element name=\"Entity\" type =\"bdc:Entity\"/>\r\n  <xs:element name=\"FilterDescriptor\" type =\"bdc:FilterDescriptor\"/>\r\n  <xs:element name=\"Identifier\" type =\"bdc:Identifier\"/>\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n  <xs:element name=\"LobSystemInstance\" type =\"bdc:LobSystemInstance\"/>\r\n  <xs:element name=\"Method\" type =\"bdc:Method\"/>\r\n  <xs:element name=\"MethodInstance\" type =\"bdc:MethodInstance\"/>\r\n  <xs:element name=\"Parameter\" type =\"bdc:Parameter\"/>\r\n  <xs:element name=\"TypeDescriptor\" type =\"bdc:TypeDescriptor\"/>\r\n</xs:schema>"));
				XmlSchema xmlSchema4 = XmlSchema.Read(xmlReader4, null);
				xmlReaderSettings.Schemas.Add(xmlSchema4);
			}
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			XmlParserContext xmlParserContext = new XmlParserContext(null, null, "", XmlSpace.None);
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			return XmlReader.Create(new StringReader(xml), xmlReaderSettings, xmlParserContext);
		}

		// Token: 0x0602160D RID: 136717 RVA: 0x00B9C55C File Offset: 0x00B9A75C
		private XmlWriter CreateXmlWriter(StringBuilder buffer)
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Encoding = Encoding.Unicode;
			xmlWriterSettings.Indent = true;
			return XmlWriter.Create(new StringWriter(buffer, CultureInfo.InvariantCulture), xmlWriterSettings);
		}

		// Token: 0x0602160E RID: 136718 RVA: 0x00B9C594 File Offset: 0x00B9A794
		private Guid[] GetAllPartitionIdsInternal(DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(962999404U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAllPartitionIds");
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAllPartitionIds", dbSessionWrapper);
			IList<Guid> list = new List<Guid>();
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				while (dataReader.Read())
				{
					list.Add((Guid)dataReader["PartitionId"]);
				}
			}
			Guid[] array = new Guid[list.Count];
			list.CopyTo(array, 0);
			return array;
		}

		// Token: 0x1700A871 RID: 43121
		// (get) Token: 0x0602160F RID: 136719 RVA: 0x00B9C628 File Offset: 0x00B9A828
		// (set) Token: 0x06021610 RID: 136720 RVA: 0x00B9C630 File Offset: 0x00B9A830
		public int SqlConnectionRetries
		{
			get
			{
				return this.sqlRetries;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_SqlConnectionRetriesNotNegative"));
				}
				this.sqlRetries = value;
				this.Update();
			}
		}

		// Token: 0x06021611 RID: 136721 RVA: 0x00B9C658 File Offset: 0x00B9A858
		private void SwitchCulture(int lcid)
		{
			CultureInfo cultureInfo = new CultureInfo(lcid);
			this.originalCulture = Thread.CurrentThread.CurrentCulture;
			this.originalUICulture = Thread.CurrentThread.CurrentUICulture;
			Thread.CurrentThread.CurrentCulture = cultureInfo;
			Thread.CurrentThread.CurrentUICulture = cultureInfo;
		}

		// Token: 0x06021612 RID: 136722 RVA: 0x00B9C6A2 File Offset: 0x00B9A8A2
		private void RevertCulture()
		{
			Thread.CurrentThread.CurrentCulture = this.originalCulture;
			Thread.CurrentThread.CurrentUICulture = this.originalUICulture;
		}

		// Token: 0x1700A872 RID: 43122
		// (get) Token: 0x06021613 RID: 136723 RVA: 0x00B9C6C4 File Offset: 0x00B9A8C4
		// (set) Token: 0x06021614 RID: 136724 RVA: 0x00B9C6CC File Offset: 0x00B9A8CC
		public bool RevertToSelfAllowed
		{
			get
			{
				return this.revertToSelfAllowed;
			}
			set
			{
				if (!BdcAccessControlList.IsFarmAdministrator(SPFarm.LocalOrThrow, false))
				{
					throw new AccessDeniedException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_OnlyFarmAdminsAllowRevertToSelf"));
				}
				this.revertToSelfAllowed = value;
				this.Update();
			}
		}

		// Token: 0x1700A873 RID: 43123
		// (get) Token: 0x06021615 RID: 136725 RVA: 0x00B9C6FD File Offset: 0x00B9A8FD
		internal IEnumerable<SecurityIdentifier> WebFrontEndApplicationPools
		{
			get
			{
				return this.GetDependentProcessIdentities();
			}
		}

		// Token: 0x06021616 RID: 136726 RVA: 0x00B9C705 File Offset: 0x00B9A905
		protected override void OnDependentProcessIdentityChanged()
		{
			base.OnDependentProcessIdentityChanged();
			BdcAccessControlList.ClearWebFrontEndApplicationPools();
		}

		// Token: 0x06021617 RID: 136727 RVA: 0x00B9C714 File Offset: 0x00B9A914
		private DbSessionWrapper GetDbSessionWrapper(MetadataObjectStruct metadataObjectStruct)
		{
			if (metadataObjectStruct == null)
			{
				ULS.SendTraceTag(5829080U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Got null metadata object struct. Won't be able to get service data DSN.");
			}
			Guid guid = ((metadataObjectStruct == null) ? Guid.Empty : metadataObjectStruct.PartitionId);
			return this.GetDbSessionWrapper(guid, this.SqlConnectionRetries);
		}

		// Token: 0x06021618 RID: 136728 RVA: 0x00B9C758 File Offset: 0x00B9A958
		private DbSessionWrapper GetDbSessionWrapper(Guid partitionId)
		{
			return this.GetDbSessionWrapper(partitionId, this.SqlConnectionRetries);
		}

		// Token: 0x1700A874 RID: 43124
		// (get) Token: 0x06021619 RID: 136729 RVA: 0x00B9C767 File Offset: 0x00B9A967
		internal bool IsMigratedToContentDB
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0602161A RID: 136730 RVA: 0x00B9C8F0 File Offset: 0x00B9AAF0
		private DbSessionWrapper GetDbSessionWrapper(Guid partitionId, int retries)
		{
			BdcServiceApplication.<>c__DisplayClass151 CS$<>8__locals1 = new BdcServiceApplication.<>c__DisplayClass151();
			CS$<>8__locals1.partitionId = partitionId;
			if (!SPGlobal.IsSPO)
			{
				ULS.SendTraceTag(5570975U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Using service database for partition {0}", new object[] { CS$<>8__locals1.partitionId.ToString() });
				return this.GetServiceDatabaseSessionWrapper(CS$<>8__locals1.partitionId, retries);
			}
			if (CS$<>8__locals1.partitionId == Guid.Empty)
			{
				return this.GetCachingDatabaseSessionWrapper();
			}
			List<SPContentDatabase> dbs = DbObjectFactory.GetServiceDataDsn(CS$<>8__locals1.partitionId);
			if (dbs != null && dbs.Count > 0 && dbs[0] != null)
			{
				ULS.SendTraceTag(5570974U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Using Content DB ({0}) for partition {1}", new object[]
				{
					dbs[0].Name,
					CS$<>8__locals1.partitionId.ToString()
				});
			}
			else
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					try
					{
						dbs = SPServiceDataMap.GetServiceDataDsn(CS$<>8__locals1.partitionId, ServiceExtensionType.BDC, ServiceExtensionOption.CreateNew);
						if (dbs != null && dbs.Count > 0 && dbs[0] != null)
						{
							ULS.SendTraceTag(6911118U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "To set Service Data DSN on Content DB ({0}) for partition {1}", new object[]
							{
								dbs[0].Name,
								CS$<>8__locals1.partitionId.ToString()
							});
							SPServiceDataMap.SetServiceDataDsn(CS$<>8__locals1.partitionId, ServiceExtensionType.BDC, dbs[0]);
							BdcDatabaseExtension.EnsureRolePermissionsOnContentDatabase(dbs[0]);
							BdcService.GrantApplicationPoolAccess(dbs[0]);
						}
						else
						{
							ULS.SendTraceTag(6911119U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "MinDB is enabled and database has been migrated, but we cannot get Content database for partitionId {0}. ", new object[] { CS$<>8__locals1.partitionId });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6911117U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Creating and setting new Service Data DSN for partition {0} got Exception: {1}", new object[]
						{
							CS$<>8__locals1.partitionId.ToString(),
							ex
						});
					}
				});
			}
			if (dbs != null && dbs.Count > 0 && dbs[0] != null)
			{
				return new DbSessionWrapper(dbs[0].SqlSession, retries, this, "bcs");
			}
			ULS.SendTraceTag(5570976U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Cannot get any DB for partition {0}", new object[] { CS$<>8__locals1.partitionId.ToString() });
			return null;
		}

		// Token: 0x0602161B RID: 136731 RVA: 0x00B9CA99 File Offset: 0x00B9AC99
		internal DbSessionWrapper GetServiceDatabaseSessionWrapper()
		{
			return this.GetServiceDatabaseSessionWrapper(Guid.Empty, this.SqlConnectionRetries);
		}

		// Token: 0x0602161C RID: 136732 RVA: 0x00B9CAAC File Offset: 0x00B9ACAC
		internal DbSessionWrapper GetServiceDatabaseSessionWrapper(Guid partitionId, int retries = -1)
		{
			if (SPGlobal.IsSPO)
			{
				ULS.SendTraceTag(23200780U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Should not use service DB in SPO for partition {0}", new object[] { partitionId.ToString() });
				return null;
			}
			if (retries < 0)
			{
				retries = this.SqlConnectionRetries;
			}
			return new DbSessionWrapper(this.database.SqlSession, retries, this)
			{
				PartitionId = partitionId,
				ServiceDatabase = this.database
			};
		}

		// Token: 0x0602161D RID: 136733 RVA: 0x00B9CB24 File Offset: 0x00B9AD24
		internal DbSessionWrapper GetCachingDatabaseSessionWrapper()
		{
			if (!SPGlobal.IsSPO)
			{
				return this.GetServiceDatabaseSessionWrapper(Guid.Empty, -1);
			}
			SPContentDatabase rootContentDatabase = DbObjectFactory.GetRootContentDatabase();
			if (rootContentDatabase == null)
			{
				ULS.SendTraceTag(7886560U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "RootCotent DB is needed but cannot be found.");
				return null;
			}
			return new DbSessionWrapper(rootContentDatabase.SqlSession, this.SqlConnectionRetries, this, "bcs");
		}

		// Token: 0x0602161E RID: 136734 RVA: 0x00B9CB84 File Offset: 0x00B9AD84
		private void DeleteExtensionData()
		{
			if (!BdcDatabaseExtension.IsExtensionEnabled())
			{
				return;
			}
			ULS.SendTraceTag(5570977U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting all BCS extension data from Content DBs");
			foreach (SPContentDatabase spcontentDatabase in DbObjectFactory.GetAllServiceDataDsn())
			{
				if (spcontentDatabase.Status == SPObjectStatus.Online)
				{
					try
					{
						BdcDatabaseExtension.CleanData(spcontentDatabase);
						ULS.SendTraceTag(5570978U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleted BCS extension data from Content DB : {0}", new object[] { spcontentDatabase.Name });
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(7369109U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Failed to access DB '" + spcontentDatabase.Name + "'; exception is: " + ex.ToString());
					}
				}
			}
		}

		// Token: 0x0602161F RID: 136735 RVA: 0x00B9CC5C File Offset: 0x00B9AE5C
		private void GrantContentDbAccess(SecurityIdentifier identifier)
		{
			foreach (SPContentDatabase spcontentDatabase in DbObjectFactory.GetAllExtensionEnabledDatabases())
			{
				spcontentDatabase.GrantAccess(identifier, "SPDataAccess");
			}
		}

		// Token: 0x06021620 RID: 136736 RVA: 0x00B9CCB0 File Offset: 0x00B9AEB0
		private bool IsPartitionExistingInServiceDb(Guid partitionId)
		{
			Guid[] partitionIds = this.GetPartitionIds(BdcServiceApplication.FetchingDataMode.ServiceDBTenantsOnly);
			return partitionIds.Contains(partitionId);
		}

		// Token: 0x06021621 RID: 136737 RVA: 0x00B9CCCC File Offset: 0x00B9AECC
		private Guid[] GetPartitionIds(BdcServiceApplication.FetchingDataMode mode)
		{
			List<Guid> list = new List<Guid>();
			if (mode != BdcServiceApplication.FetchingDataMode.ServiceDBTenantsOnly)
			{
				foreach (SPContentDatabase spcontentDatabase in DbObjectFactory.GetAllServiceDataDsn())
				{
					try
					{
						if (spcontentDatabase.Status == SPObjectStatus.Online)
						{
							list.AddRange(SPServiceDataMap.GetServiceDataSubscription(ServiceExtensionType.BDC, spcontentDatabase));
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7369107U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Failed to access DB '" + spcontentDatabase.Name + "'; exception is: " + ex.ToString());
					}
				}
				if (mode == BdcServiceApplication.FetchingDataMode.MinDBTenantsOnly || (mode == BdcServiceApplication.FetchingDataMode.All && this.IsMigratedToContentDB))
				{
					return list.Distinct<Guid>().ToArray<Guid>();
				}
			}
			List<Guid> list2 = new List<Guid>();
			List<Guid> list3 = new List<Guid>();
			if (this.database != null)
			{
				list3.AddRange(this.GetAllPartitionIdsInternal(this.GetServiceDatabaseSessionWrapper()));
			}
			switch (mode)
			{
			case BdcServiceApplication.FetchingDataMode.All:
				list2.AddRange(list3);
				list2.AddRange(list);
				break;
			case BdcServiceApplication.FetchingDataMode.MigratedTenantsOnly:
				list2.AddRange(list3.Intersect<Guid>(list));
				break;
			case BdcServiceApplication.FetchingDataMode.NonMigratedTenantsOnly:
				list2.AddRange(list3.Except<Guid>(list));
				break;
			case BdcServiceApplication.FetchingDataMode.ServiceDBTenantsOnly:
				list2.AddRange(list3);
				break;
			}
			return list2.Distinct<Guid>().ToArray<Guid>();
		}

		// Token: 0x06021622 RID: 136738 RVA: 0x00B9CE28 File Offset: 0x00B9B028
		private Guid[] GetPartitionIds(string fetchingDataMode)
		{
			BdcServiceApplication.FetchingDataMode fetchingDataMode2 = (BdcServiceApplication.FetchingDataMode)Enum.Parse(typeof(BdcServiceApplication.FetchingDataMode), fetchingDataMode, true);
			return this.GetPartitionIds(fetchingDataMode2);
		}

		// Token: 0x06021623 RID: 136739 RVA: 0x00B9CE54 File Offset: 0x00B9B054
		private void InvalidateCache(Guid partitionId)
		{
			DbSessionWrapper cachingDatabaseSessionWrapper = this.GetCachingDatabaseSessionWrapper();
			ApplicationRegistryAccessor.Value.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.DataClassObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.ParameterObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.ActionObjectCache | MetadataObjectConstants.CacheLineSelector.ActionParameterObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupObjectCache | MetadataObjectConstants.CacheLineSelector.DatabaseBackedMetadataCatalogCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache | MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache | MetadataObjectConstants.CacheLineSelector.AccessControlledMetadataObjectRelationshipCache, partitionId, cachingDatabaseSessionWrapper);
		}

		// Token: 0x0401AFCE RID: 110542
		private const string validationModelHelperXml = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Action\" type =\"bdc:Action\"/>\r\n  <xs:element name=\"ActionParameter\" type =\"bdc:ActionParameter\"/>\r\n  <xs:element name=\"Association\" type =\"bdc:Association\"/>\r\n  <xs:element name=\"AssociationGroup\" type =\"bdc:AssociationGroup\"/>\r\n  <xs:element name=\"Entity\" type =\"bdc:Entity\"/>\r\n  <xs:element name=\"FilterDescriptor\" type =\"bdc:FilterDescriptor\"/>\r\n  <xs:element name=\"Identifier\" type =\"bdc:Identifier\"/>\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n  <xs:element name=\"LobSystemInstance\" type =\"bdc:LobSystemInstance\"/>\r\n  <xs:element name=\"Method\" type =\"bdc:Method\"/>\r\n  <xs:element name=\"MethodInstance\" type =\"bdc:MethodInstance\"/>\r\n  <xs:element name=\"Parameter\" type =\"bdc:Parameter\"/>\r\n  <xs:element name=\"TypeDescriptor\" type =\"bdc:TypeDescriptor\"/>\r\n</xs:schema>";

		// Token: 0x0401AFCF RID: 110543
		private const string validationResourceHelperXml = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Action\" type =\"bdc:Action\"/>\r\n  <xs:element name=\"ActionParameter\" type =\"bdc:ActionParameter\"/>\r\n  <xs:element name=\"Association\" type =\"bdc:Association\"/>\r\n  <xs:element name=\"AssociationGroup\" type =\"bdc:AssociationGroup\"/>\r\n  <xs:element name=\"Entity\" type =\"bdc:Entity\"/>\r\n  <xs:element name=\"FilterDescriptor\" type =\"bdc:FilterDescriptor\"/>\r\n  <xs:element name=\"Identifier\" type =\"bdc:Identifier\"/>\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n  <xs:element name=\"LobSystemInstance\" type =\"bdc:LobSystemInstance\"/>\r\n  <xs:element name=\"Method\" type =\"bdc:Method\"/>\r\n  <xs:element name=\"MethodInstance\" type =\"bdc:MethodInstance\"/>\r\n  <xs:element name=\"Parameter\" type =\"bdc:Parameter\"/>\r\n  <xs:element name=\"TypeDescriptor\" type =\"bdc:TypeDescriptor\"/>\r\n</xs:schema>";

		// Token: 0x0401AFD0 RID: 110544
		private const string slicedXmlSchema = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Model\" type =\"bdc:Model\"/>\r\n  <xs:complexType name=\"Model\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"LobSystems\" type=\"bdc:LobSystems\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"LobSystemNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystems\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LobSystem\" type=\"bdc:LobSystem\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"MetadataObject\" abstract=\"true\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LocalizedDisplayNames\" type=\"bdc:LocalizedDisplayNames\" minOccurs=\"0\" maxOccurs=\"1\">\r\n        <xs:unique name=\"LocalizedDisplayNameLCIDKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@LCID\"/>\r\n          <xs:field xpath=\"@Slice\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n      <xs:element name=\"Properties\" type=\"bdc:Properties\" minOccurs=\"0\" maxOccurs=\"1\">\r\n        <xs:unique name=\"PropertyNameKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n          <xs:field xpath=\"@Slice\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n    <xs:attribute name=\"Name\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"DefaultDisplayName\" type=\"bdc:NameString\"/>\r\n    <xs:attribute name=\"IsCached\" type=\"xs:boolean\" default=\"true\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"IndividuallySecurableMetadataObject\" abstract=\"true\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"AccessControlList\" type=\"bdc:AccessControlList\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LocalizedDisplayNames\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LocalizedDisplayName\" type=\"bdc:LocalizedDisplayName\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LocalizedDisplayName\" mixed=\"true\">\r\n    <xs:attribute name=\"LCID\" type=\"xs:integer\" use=\"required\"/>\r\n    <xs:attribute name=\"Slice\" type=\"xs:string\" use=\"optional\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystem\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Proxy\" type=\"xs:string\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n          <xs:element name=\"LobSystemInstances\" type=\"bdc:LobSystemInstances\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"LobSystemInstanceNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Entities\" type=\"bdc:Entities\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"EntityNameNamespaceVersionKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n              <xs:field xpath=\"@Namespace\"/>\r\n              <xs:field xpath=\"@Version\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Type\" type=\"bdc:LobSystemType\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"LobSystemType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Database\"/>\r\n      <xs:enumeration value=\"DotNetAssembly\"/>\r\n      <xs:enumeration value=\"Wcf\"/>\r\n      <xs:enumeration value=\"WebService\"/>\r\n      <xs:enumeration value=\"Custom\"/>\r\n      <xs:enumeration value=\"OData\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"LobSystemInstances\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LobSystemInstance\" type=\"bdc:LobSystemInstance\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystemInstance\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\"/>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Entities\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Entity\" type=\"bdc:Entity\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:unique name=\"MethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name =\"Entity\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Identifiers\" type=\"bdc:Identifiers\" minOccurs=\"0\">\r\n            <xs:unique name=\"IdentifierNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Methods\" type=\"bdc:Methods\" minOccurs=\"0\">\r\n            <xs:unique name=\"MethodNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"AssociationGroups\" type=\"bdc:AssociationGroups\" minOccurs=\"0\">\r\n            <xs:unique name=\"AssociationGroupNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Actions\" type=\"bdc:Actions\" minOccurs=\"0\">\r\n            <xs:unique name=\"ActionNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Namespace\" type=\"bdc:NameString\" use=\"required\"/>\r\n        <xs:attribute name=\"Version\" type=\"bdc:VersionString\" use=\"required\"/>\r\n        <xs:attribute name=\"EstimatedInstanceCount\" type=\"bdc:InstanceCount\" default=\"10000\"/>\r\n        <xs:attribute name=\"DefaultOperationMode\" type=\"bdc:OperationModeType\" default=\"Default\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"OperationModeType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Online\"/>\r\n      <xs:enumeration value=\"Cached\"/>\r\n      <xs:enumeration value=\"Offline\"/>\r\n      <xs:enumeration value=\"Default\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"AssociationGroups\">\r\n    <xs:sequence>\r\n      <xs:element name =\"AssociationGroup\" type=\"bdc:AssociationGroup\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:unique name=\"AssociationReferenceAssociationNameEntityNameEntityNamespaceKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@EntityNamespace\"/>\r\n          <xs:field xpath=\"@EntityName\"/>\r\n          <xs:field xpath=\"@AssociationName\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name =\"AssociationGroup\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"AssociationReference\" type=\"bdc:AssociationReference\" minOccurs=\"1\" maxOccurs=\"unbounded\" />\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"AssociationReference\">\r\n    <xs:attribute name=\"EntityNamespace\" type=\"bdc:NameString\" use=\"optional\" />\r\n    <xs:attribute name=\"EntityName\" type=\"bdc:NameString\" use=\"optional\" />\r\n    <xs:attribute name=\"AssociationName\" type=\"bdc:NameString\" use=\"required\" />\r\n    <xs:attribute name=\"Reverse\" type=\"xs:boolean\" use=\"optional\" default=\"false\" />\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Identifiers\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Identifier\" type=\"bdc:Identifier\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Identifier\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:attribute name=\"TypeName\" type=\"bdc:IdentifierType\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"IdentifierType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"System.Boolean\"/>\r\n      <xs:enumeration value=\"System.Byte\"/>\r\n      <xs:enumeration value=\"System.Char\"/>\r\n      <xs:enumeration value=\"System.DateTime\"/>\r\n      <xs:enumeration value=\"System.Decimal\"/>\r\n      <xs:enumeration value=\"System.Double\"/>\r\n      <xs:enumeration value=\"System.Guid\"/>\r\n      <xs:enumeration value=\"System.Int16\"/>\r\n      <xs:enumeration value=\"System.Int32\"/>\r\n      <xs:enumeration value=\"System.Int64\"/>\r\n      <xs:enumeration value=\"System.SByte\"/>\r\n      <xs:enumeration value=\"System.Single\"/>\r\n      <xs:enumeration value=\"System.String\"/>\r\n      <xs:enumeration value=\"System.TimeSpan\"/>\r\n      <xs:enumeration value=\"System.UInt16\"/>\r\n      <xs:enumeration value=\"System.UInt32\"/>\r\n      <xs:enumeration value=\"System.UInt64\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"Methods\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Method\" type=\"bdc:Method\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:key name=\"ParameterNameKey\">\r\n          <xs:selector xpath=\".//bdc:Parameter\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:key>\r\n        <xs:keyref name=\"ParameterNameRef\" refer=\"bdc:ParameterNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@ReturnParameterName\"/>\r\n        </xs:keyref>\r\n        <xs:key name=\"MethodMethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:key>\r\n        <xs:keyref name=\"DefaultValueMethodInstanceNameRef\" refer=\"bdc:MethodMethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:DefaultValue\"/>\r\n          <xs:field xpath=\"@MethodInstanceName\"/>\r\n        </xs:keyref>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Method\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"FilterDescriptors\" type=\"bdc:FilterDescriptors\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"FilterDescriptorNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Parameters\" type=\"bdc:Parameters\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n          <xs:element name =\"MethodInstances\" type=\"bdc:MethodInstances\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"IsStatic\" type=\"xs:boolean\" default=\"true\"/>\r\n        <xs:attribute name=\"LobName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"FilterDescriptors\">\r\n    <xs:sequence>\r\n      <xs:element name=\"FilterDescriptor\" type=\"bdc:FilterDescriptor\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"FilterDescriptor\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:attribute name=\"Type\" type=\"bdc:FilterDescriptorType\" use=\"required\"/>\r\n        <xs:attribute name=\"FilterField\" type=\"bdc:NameString\" use=\"optional\" />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"FilterDescriptorType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Limit\"/>\r\n      <xs:enumeration value=\"PageNumber\"/>\r\n      <xs:enumeration value=\"Wildcard\"/>\r\n      <xs:enumeration value=\"UserContext\"/>\r\n      <xs:enumeration value=\"UserCulture\"/>\r\n      <xs:enumeration value=\"Username\"/>\r\n      <xs:enumeration value=\"Password\"/>\r\n      <xs:enumeration value=\"LastId\"/>\r\n      <xs:enumeration value=\"SsoTicket\"/>\r\n      <xs:enumeration value=\"UserProfile\"/>\r\n      <xs:enumeration value=\"Comparison\"/>\r\n      <xs:enumeration value=\"Timestamp\"/>\r\n      <xs:enumeration value=\"Input\"/>\r\n      <xs:enumeration value=\"Output\"/>\r\n      <xs:enumeration value=\"InputOutput\"/>\r\n      <xs:enumeration value=\"Batching\"/>\r\n      <xs:enumeration value=\"BatchingTermination\"/>\r\n      <xs:enumeration value=\"ActivityId\"/>\r\n      <xs:enumeration value=\"Sorting\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n\r\n  <xs:complexType name=\"MethodInstances\">\r\n    <xs:choice minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n      <xs:element name=\"Association\" type=\"bdc:Association\">\r\n        <xs:unique name=\"SourceEntityNameNamespaceKey\">\r\n          <xs:selector xpath=\"bdc:SourceEntity\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n          <xs:field xpath=\"@Namespace\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n      <xs:element name=\"MethodInstance\" type=\"bdc:MethodInstance\" />\r\n    </xs:choice>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name=\"MethodInstance\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:attribute name=\"Type\" type=\"bdc:MethodInstanceType\" use=\"required\"/>\r\n        <xs:attribute name=\"Default\" type=\"xs:boolean\" use=\"optional\" default=\"false\"/>\r\n        <xs:attribute name=\"ReturnParameterName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorLevel\" type=\"bdc:ReturnTypeDescriptorLevel\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorPath\" type=\"xs:string\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"MethodInstanceType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Finder\"/>\r\n      <xs:enumeration value=\"SpecificFinder\"/>\r\n      <xs:enumeration value=\"GenericInvoker\"/>\r\n      <xs:enumeration value=\"IdEnumerator\"/>\r\n      <xs:enumeration value=\"ChangedIdEnumerator\"/>\r\n      <xs:enumeration value=\"DeletedIdEnumerator\"/>\r\n      <xs:enumeration value=\"Scalar\"/>\r\n      <xs:enumeration value=\"AccessChecker\"/>\r\n      <xs:enumeration value=\"AssociationNavigator\" />\r\n      <xs:enumeration value=\"Associator\" />\r\n      <xs:enumeration value=\"Disassociator\" />\r\n      <xs:enumeration value=\"Creator\"/>\r\n      <xs:enumeration value=\"Deleter\"/>\r\n      <xs:enumeration value=\"Updater\"/>\r\n      <xs:enumeration value=\"StreamAccessor\"/>\r\n      <xs:enumeration value=\"BinarySecurityDescriptorAccessor\"/>\r\n      <xs:enumeration value=\"BulkSpecificFinder\"/>\r\n      <xs:enumeration value=\"BulkAssociatedIdEnumerator\" />\r\n      <xs:enumeration value=\"BulkAssociationNavigator\" />\r\n      <xs:enumeration value=\"BulkIdEnumerator\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"Parameters\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Parameter\" type=\"bdc:Parameter\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Parameter\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"TypeDescriptor\" type=\"bdc:TypeDescriptor\"/>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Direction\" type=\"bdc:ParameterDirection\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"ParameterDirection\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"In\"/>\r\n      <xs:enumeration value=\"Out\"/>\r\n      <xs:enumeration value=\"InOut\"/>\r\n      <xs:enumeration value=\"Return\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"TypeDescriptor\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Interpretation\" type=\"bdc:Interpretation\" minOccurs=\"0\"/>\r\n          <xs:element name=\"DefaultValues\" type=\"bdc:DefaultValues\" minOccurs=\"0\">\r\n            <xs:unique name=\"DefaultValueMethodInstanceNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@MethodInstanceName\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"TypeDescriptors\" type=\"bdc:TypeDescriptors\" minOccurs=\"0\">\r\n            <xs:unique name=\"TypeDescriptorNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"TypeName\" type=\"bdc:TypeDescriptorTypeNameString\" use=\"required\"/>\r\n        <xs:attribute name=\"LobName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierEntityNamespace\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierEntityName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationEntityName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationEntityNamespace\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"AssociatedFilter\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IsCollection\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReadOnly\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"CreatorField\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"UpdaterField\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"PreUpdaterField\" type =\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"Significant\" type=\"xs:boolean\" default=\"true\" use=\"optional\"/>\r\n        <xs:attribute name=\"IsSortInput\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"DefaultValues\">\r\n    <xs:sequence>\r\n      <xs:element name=\"DefaultValue\" type=\"bdc:DefaultValue\" minOccurs=\"1\" maxOccurs=\"unbounded\" nillable=\"true\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"DefaultValue\" mixed=\"true\">\r\n    <xs:attribute name=\"MethodInstanceName\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Type\" type=\"bdc:TypeDescriptorTypeNameString\" use=\"required\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Interpretation\">\r\n    <xs:choice minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n      <xs:element name=\"ConvertType\" type=\"bdc:ConvertType\" />\r\n      <xs:element name=\"NormalizeDateTime\" type=\"bdc:NormalizeDateTime\" />\r\n      <xs:element name=\"NormalizeString\" type=\"bdc:NormalizeString\" />\r\n    </xs:choice>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name=\"ConvertType\">\r\n    <xs:attribute name=\"LOBType\" type=\"bdc:TypeNameString\" use=\"required\" />\r\n    <xs:attribute name=\"BDCType\" type=\"bdc:TypeNameString\" use=\"required\" />\r\n    <xs:attribute name=\"LOBLocale\" type=\"bdc:TypeNameString\" use=\"optional\" />\r\n  </xs:complexType>\r\n\r\n  <xs:simpleType name=\"StringNormalizeMode\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"NoChange\" />\r\n      <xs:enumeration value=\"NormalizeToEmptyString\" />\r\n      <xs:enumeration value=\"NormalizeToNull\" />\r\n    </xs:restriction>\r\n  </[...string is too long...]";

		// Token: 0x0401AFD1 RID: 110545
		private const string slicedValidationHelperXml = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n</xs:schema>";

		// Token: 0x0401AFD2 RID: 110546
		[Persisted]
		private BdcServiceDatabase database;

		// Token: 0x0401AFD3 RID: 110547
		[Persisted]
		private int sqlRetries;

		// Token: 0x0401AFD4 RID: 110548
		[Persisted]
		private bool revertToSelfAllowed;

		// Token: 0x0401AFD5 RID: 110549
		[ThreadStatic]
		private CultureInfo originalCulture;

		// Token: 0x0401AFD6 RID: 110550
		[ThreadStatic]
		private CultureInfo originalUICulture;

		// Token: 0x0200386E RID: 14446
		// (Invoke) Token: 0x06021629 RID: 136745
		private delegate T ExecuteDelegate<T>();

		// Token: 0x0200386F RID: 14447
		private enum FetchingDataMode
		{
			// Token: 0x0401AFD8 RID: 110552
			All,
			// Token: 0x0401AFD9 RID: 110553
			MigratedTenantsOnly,
			// Token: 0x0401AFDA RID: 110554
			MinDBTenantsOnly,
			// Token: 0x0401AFDB RID: 110555
			NonMigratedTenantsOnly,
			// Token: 0x0401AFDC RID: 110556
			ServiceDBTenantsOnly
		}
	}
}
