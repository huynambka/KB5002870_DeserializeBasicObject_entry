using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C05 RID: 3077
	[Guid("9e0f6aa2-2d6f-4ae4-a691-4e42b1085eea")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUsageApplication : SPServiceApplication
	{
		// Token: 0x06008468 RID: 33896 RVA: 0x003B1D1B File Offset: 0x003AFF1B
		public SPUsageApplication()
		{
		}

		// Token: 0x06008469 RID: 33897 RVA: 0x003B1D38 File Offset: 0x003AFF38
		internal SPUsageApplication(string name, SPUsageService parent, SPUsageDatabase database)
			: base(name, parent)
		{
			if (null == database)
			{
				throw new ArgumentNullException("database");
			}
			this.UsageDatabase = database;
			this.Status = SPObjectStatus.Disabled;
			base.Details["Database"] = database.DisplayName;
		}

		// Token: 0x17002760 RID: 10080
		// (get) Token: 0x0600846A RID: 33898 RVA: 0x003B1D97 File Offset: 0x003AFF97
		// (set) Token: 0x0600846B RID: 33899 RVA: 0x003B1D9F File Offset: 0x003AFF9F
		public SPUsageDatabase UsageDatabase
		{
			get
			{
				return this.m_UsageDatabase;
			}
			set
			{
				this.m_UsageDatabase = value;
			}
		}

		// Token: 0x17002761 RID: 10081
		// (get) Token: 0x0600846C RID: 33900 RVA: 0x003B1DA8 File Offset: 0x003AFFA8
		// (set) Token: 0x0600846D RID: 33901 RVA: 0x003B1DB0 File Offset: 0x003AFFB0
		public bool LoggingEnabled
		{
			get
			{
				return this.m_LoggingEnabled;
			}
			set
			{
				this.m_LoggingEnabled = value;
			}
		}

		// Token: 0x17002762 RID: 10082
		// (get) Token: 0x0600846E RID: 33902 RVA: 0x003B1DB9 File Offset: 0x003AFFB9
		public override SPAdministrationLink ManageLink
		{
			get
			{
				return new SPAdministrationLink("/_admin/LogUsage.aspx");
			}
		}

		// Token: 0x17002763 RID: 10083
		// (get) Token: 0x0600846F RID: 33903 RVA: 0x003B1DC5 File Offset: 0x003AFFC5
		// (set) Token: 0x06008470 RID: 33904 RVA: 0x003B1DCD File Offset: 0x003AFFCD
		public int UsageInsertionTimeOut
		{
			get
			{
				return this.m_UsageInsertionTimeOut;
			}
			set
			{
				this.m_UsageInsertionTimeOut = value;
			}
		}

		// Token: 0x17002764 RID: 10084
		// (get) Token: 0x06008471 RID: 33905 RVA: 0x003B1DD6 File Offset: 0x003AFFD6
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SPUsageApplicationType", new object[0]);
			}
		}

		// Token: 0x17002765 RID: 10085
		// (get) Token: 0x06008472 RID: 33906 RVA: 0x003B1DE8 File Offset: 0x003AFFE8
		public static SPUsageApplication DefaultApplication
		{
			get
			{
				SPUsageApplicationProxy @default = SPUsageApplicationProxy.Default;
				if (@default == null)
				{
					return null;
				}
				return @default.UsageApplication;
			}
		}

		// Token: 0x06008473 RID: 33907 RVA: 0x003B1E0C File Offset: 0x003B000C
		public override void Provision()
		{
			ULS.SendTraceTag(942963297U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage application provisioning.");
			try
			{
				SPUsageService local = SPUsageService.Local;
				if (local != null)
				{
					local.ProvisionUsageServiceInstances();
				}
				else
				{
					ULS.SendTraceTag(17045267U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed finding Local Usage Service to Provision Usage Service Instances");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17045268U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed provisioning Usage Service Instances. {0}", new object[] { ex.Message });
			}
			this.UsageDatabase.Provision();
			this.Update();
			this.ProvisionProviders(true);
			this.UsageDatabase.PostProvision();
			this.Status = SPObjectStatus.Online;
			this.Update();
			ULS.SendTraceTag(942963298U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage application provisioning.");
		}

		// Token: 0x06008474 RID: 33908 RVA: 0x003B1EE0 File Offset: 0x003B00E0
		public override void Unprovision(bool deleteData)
		{
			ULS.SendTraceTag(942963299U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage application unprovisioning.");
			this.UnprovisionProviders();
			if (deleteData)
			{
				ULS.SendTraceTag(1630614649U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Unprovisioning usage database '{0}'.", new object[] { this.m_UsageDatabase.Name });
				this.m_UsageDatabase.Unprovision();
			}
			base.Unprovision(deleteData);
			ULS.SendTraceTag(942963303U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Disabling usage application.");
			this.Status = SPObjectStatus.Disabled;
			this.Update();
			if (SPServerRoleManager.IsMinRoleFeatureEnabled())
			{
				try
				{
					SPUsageService local = SPUsageService.Local;
					if (local != null)
					{
						local.UnprovisionServiceInstances();
					}
					else
					{
						ULS.SendTraceTag(17045269U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed finding Local Usage Service found to Unprovision Usage Service Instances.");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17045270U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed UnProvisioning Usage Service Instances. {0}", new object[] { ex.Message });
				}
			}
			ULS.SendTraceTag(942963304U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage application unprovisioning.");
		}

		// Token: 0x06008475 RID: 33909 RVA: 0x003B1FF4 File Offset: 0x003B01F4
		public override bool IsConnected(SPServiceApplicationProxy proxy)
		{
			SPUsageApplicationProxy spusageApplicationProxy = proxy as SPUsageApplicationProxy;
			if (null == spusageApplicationProxy)
			{
				return false;
			}
			bool flag = false;
			if (spusageApplicationProxy.UsageApplication != null && spusageApplicationProxy.UsageApplication.Id == base.Id)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06008476 RID: 33910 RVA: 0x003B2040 File Offset: 0x003B0240
		public override void Delete()
		{
			ULS.SendTraceTag(943023468U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage application named: {0}.", new object[] { this.Name });
			if (null != this.m_UsageDatabase)
			{
				ULS.SendTraceTag(942963300U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Dereferencing usage database for application '{0}'.", new object[] { this.Name });
				this.m_UsageDatabaseId = this.m_UsageDatabase.Id;
				this.m_UsageDatabase = null;
				this.Update();
			}
			if (Guid.Empty != this.m_UsageDatabaseId)
			{
				SPUsageDatabase spusageDatabase = (SPUsageDatabase)base.Farm.GetObject(this.m_UsageDatabaseId);
				if (null != spusageDatabase)
				{
					ULS.SendTraceTag(942963301U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage database '{0}'.", new object[] { spusageDatabase.Name });
					spusageDatabase.Delete();
				}
				ULS.SendTraceTag(942963302U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Removing temporary references to usage database.");
				this.m_UsageDatabaseId = Guid.Empty;
				this.Update();
			}
			base.Delete();
			ULS.SendTraceTag(943023469U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleted usage application named: {0}.", new object[] { this.Name });
		}

		// Token: 0x06008477 RID: 33911 RVA: 0x003B2180 File Offset: 0x003B0380
		internal static SPUsageApplication Create(string usageApplicationName, SPUsageService usageService, SPDatabaseParameters usageDatabaseParameters)
		{
			if (string.IsNullOrEmpty(usageApplicationName))
			{
				throw new ArgumentNullException("usageApplicationName");
			}
			if (null == usageService)
			{
				throw new ArgumentNullException("usageService");
			}
			if (usageDatabaseParameters == null)
			{
				throw new ArgumentNullException("usageDatabaseParameters");
			}
			ULS.SendTraceTag(942963309U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Validating usage application parameters.");
			if (usageService.Applications != null && usageService.Applications.Count > 0)
			{
				throw new InvalidOperationException(SPResource.GetString("UsageApplicationAlreadyCreatedException", new object[0]));
			}
			if (null != usageService.Applications.GetValue<SPUsageApplication>(usageApplicationName))
			{
				throw new ArgumentException(SPResource.GetString("UsageApplicationNameNotUniqueException", new object[0]), "usageApplicationName");
			}
			usageDatabaseParameters.Validate(SPDatabaseValidation.CreateNew);
			SPUsageDatabase spusageDatabase = null;
			try
			{
				ULS.SendTraceTag(942963310U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage database.");
				spusageDatabase = SPUsageDatabase.Create(usageDatabaseParameters);
				spusageDatabase.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943023470U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creation of usage database failed with error: '{0}'.", new object[] { ex.Message });
				if (null != spusageDatabase && spusageDatabase.WasCreated)
				{
					spusageDatabase.Delete();
				}
				throw;
			}
			SPUsageApplication spusageApplication = null;
			try
			{
				ULS.SendTraceTag(942963312U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage application.");
				spusageApplication = new SPUsageApplication(usageApplicationName, usageService, spusageDatabase);
				usageService.Applications.Add(spusageApplication);
				ULS.SendTraceTag(942963313U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage application has been created.");
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(943023471U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creation of usage application failed with error: '{0}'.", new object[] { ex2.Message });
				if (null != spusageDatabase && spusageDatabase.WasCreated)
				{
					spusageDatabase.Delete();
				}
				if (null != spusageApplication && spusageApplication.WasCreated)
				{
					spusageApplication.Delete();
				}
				throw;
			}
			return spusageApplication;
		}

		// Token: 0x06008478 RID: 33912 RVA: 0x003B2364 File Offset: 0x003B0564
		internal static string GenerateUniqueName()
		{
			SPUsageService local = SPUsageService.Local;
			if (local == null)
			{
				return null;
			}
			ULS.SendTraceTag(942963315U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Generating unique name for usage application.");
			string text = "WSS_UsageApplication";
			int num = local.Applications.Count;
			while (local.Applications.GetValue<SPUsageApplication>(text) != null)
			{
				num++;
				text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[] { "WSS_UsageApplication", num });
			}
			ULS.SendTraceTag(943023472U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Generated unique name for usage application: '{0}'.", new object[] { text });
			return text;
		}

		// Token: 0x06008479 RID: 33913 RVA: 0x003B2414 File Offset: 0x003B0614
		internal void AttachDatabase(SPDatabaseParameters usageDatabaseParameters)
		{
			if (usageDatabaseParameters == null)
			{
				throw new ArgumentNullException("usageDatabaseParameters");
			}
			ULS.SendTraceTag(1630890353U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Attaching new usage database.");
			SPUsageDatabase spusageDatabase = null;
			try
			{
				ULS.SendTraceTag(1630890354U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage database.");
				spusageDatabase = SPUsageDatabase.Create(usageDatabaseParameters);
				spusageDatabase.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630890355U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creation of usage database failed with exception: '{0}'.", new object[] { ex.ToString() });
				if (null != spusageDatabase && spusageDatabase.WasCreated)
				{
					spusageDatabase.Delete();
				}
				throw;
			}
			if (null != this.UsageDatabase)
			{
				ULS.SendTraceTag(1630890356U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Dereferencing old usage database for application '{0}'.", new object[] { this.Name });
				this.m_UsageDatabaseId = this.UsageDatabase.Id;
			}
			this.UsageDatabase = spusageDatabase;
			this.Update();
			if (Guid.Empty != this.m_UsageDatabaseId)
			{
				SPUsageDatabase spusageDatabase2 = (SPUsageDatabase)base.Farm.GetObject(this.m_UsageDatabaseId);
				if (null != spusageDatabase2)
				{
					ULS.SendTraceTag(1630890357U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting old usage database '{0}'.", new object[] { spusageDatabase2.Name });
					spusageDatabase2.Delete();
				}
				ULS.SendTraceTag(1630890358U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Removing temporary references to old usage database.");
				this.m_UsageDatabaseId = Guid.Empty;
				this.Update();
			}
			ULS.SendTraceTag(1630890359U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Attached new usage database.");
		}

		// Token: 0x0600847A RID: 33914 RVA: 0x003B25B4 File Offset: 0x003B07B4
		internal void ProvisionProviders(bool enableAll)
		{
			if (enableAll)
			{
				ULS.SendTraceTag(1630890360U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin provisioning health data collectors.");
				SPDiagnosticsProvider.ProvisionAll(base.Farm);
				ULS.SendTraceTag(1630890361U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended provisioning health data collectors.");
			}
			SPUsageManager local = SPUsageManager.Local;
			if (local == null)
			{
				return;
			}
			ULS.SendTraceTag(943023473U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin provisioning usage definitions for Usage Application named '{0}'.", new object[] { this.Name });
			SPUsageDataProcessor spusageDataProcessor = new SPUsageDataProcessor(this);
			foreach (SPUsageDefinition spusageDefinition in local.RegisteredUsageDefinitions)
			{
				SPUsageProvider spusageProvider = spusageDefinition as SPUsageProvider;
				if (!(spusageProvider == null) && spusageProvider.ProvisionSchema)
				{
					try
					{
						spusageDataProcessor.InstallProvider(spusageProvider);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943023474U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creation of schema for usage definition '{0}' failed with error: '{1}'.", new object[] { spusageProvider.TypeName, ex.Message });
					}
				}
			}
			ULS.SendTraceTag(943023475U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Calling OnProvisioning method of usage definitions for Usage Application named '{0}'.", new object[] { this.Name });
			foreach (SPUsageDefinition spusageDefinition2 in local.RegisteredUsageDefinitions)
			{
				SPUsageProvider spusageProvider2 = spusageDefinition2 as SPUsageProvider;
				if (!(spusageProvider2 == null))
				{
					try
					{
						ULS.SendTraceTag(943023476U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin OnProvisioning for usage definition '{0}'.", new object[] { spusageProvider2.TypeName });
						spusageProvider2.UsageApplication = this;
						spusageProvider2.OnProvisioning();
						ULS.SendTraceTag(943023477U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended OnProvisioning for usage definition '{0}'.", new object[] { spusageProvider2.TypeName });
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(943023478U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "OnProvisioning method of usage definition '{0}' failed with error: '{1}'.", new object[]
						{
							spusageProvider2.TypeName,
							ex2.ToString()
						});
						throw;
					}
				}
			}
			ULS.SendTraceTag(943023479U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended provisioning usage definitions for Usage Application named {0}.", new object[] { this.Name });
		}

		// Token: 0x0600847B RID: 33915 RVA: 0x003B2838 File Offset: 0x003B0A38
		private void UnprovisionProviders()
		{
			ULS.SendTraceTag(1630890362U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin unprovisioning health data collectors.");
			SPDiagnosticsProvider.DisableAll(base.Farm);
			ULS.SendTraceTag(1630890544U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended unprovisioning health data collectors.");
			SPUsageManager local = SPUsageManager.Local;
			if (local == null)
			{
				return;
			}
			ULS.SendTraceTag(943023480U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin unprovisioning usage definitions for Usage Application named '{0}'.", new object[] { this.Name });
			foreach (SPUsageDefinition spusageDefinition in local.RegisteredUsageDefinitions)
			{
				SPUsageProvider spusageProvider = spusageDefinition as SPUsageProvider;
				if (!(spusageProvider == null))
				{
					try
					{
						ULS.SendTraceTag(943023481U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin OnUnprovisioning for usage definition '{0}'.", new object[] { spusageProvider.TypeName });
						spusageProvider.OnUnprovisioning();
						ULS.SendTraceTag(943023482U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended OnUnprovisioning for usage definition '{0}'.", new object[] { spusageProvider.TypeName });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943023664U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "OnUnprovisioning method of usage definition '{0}' failed with error: '{1}'.", new object[]
						{
							spusageProvider.TypeName,
							ex.ToString()
						});
					}
				}
			}
			ULS.SendTraceTag(943023665U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended unprovisioning usage definitions for Usage Application named '{0}'.", new object[] { this.Name });
		}

		// Token: 0x04004A6B RID: 19051
		internal const string UsageApplicationNamePrefix = "WSS_UsageApplication";

		// Token: 0x04004A6C RID: 19052
		[Persisted]
		private Guid m_UsageDatabaseId;

		// Token: 0x04004A6D RID: 19053
		[Persisted]
		private SPUsageDatabase m_UsageDatabase;

		// Token: 0x04004A6E RID: 19054
		[Persisted]
		private bool m_LoggingEnabled = true;

		// Token: 0x04004A6F RID: 19055
		[Persisted]
		private int m_UsageInsertionTimeOut = 900;
	}
}
