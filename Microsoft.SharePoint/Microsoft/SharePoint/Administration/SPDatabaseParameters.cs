using System;
using System.Data.SqlClient;
using System.Net;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200084A RID: 2122
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDatabaseParameters
	{
		// Token: 0x060056F4 RID: 22260 RVA: 0x002A05F4 File Offset: 0x0029E7F4
		private SPDatabaseParameters(string databaseServer, string databaseName, string username, SecureString password, string failoverPartner)
		{
			if (string.IsNullOrEmpty(databaseServer))
			{
				throw new ArgumentNullException("databaseServer");
			}
			if (string.IsNullOrEmpty(databaseName) && SPKillSwitch.IsActivated(SPDatabaseParameters.StopProvisioningAppsKillSwitch, "3/30/2018", "Sop provisioning app management DB"))
			{
				throw new ArgumentNullException("databaseName");
			}
			this.m_Server = databaseServer;
			this.m_Database = databaseName;
			this.m_Username = username;
			this.m_Password = password;
			this.m_FailoverPartner = failoverPartner;
		}

		// Token: 0x060056F5 RID: 22261 RVA: 0x002A0668 File Offset: 0x0029E868
		public static SPDatabaseParameters FromConnectionString(string connectionString, SPDatabaseParameterOptions options)
		{
			if (connectionString == null)
			{
				return null;
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
			return SPDatabaseParameters.CreateParameters(sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, sqlConnectionStringBuilder.UserID, SPSecureString.FromString(sqlConnectionStringBuilder.Password), sqlConnectionStringBuilder.FailoverPartner, options);
		}

		// Token: 0x060056F6 RID: 22262 RVA: 0x002A06AA File Offset: 0x0029E8AA
		public static SPDatabaseParameters CreateParameters(string initialCatalog, SPDatabaseParameterOptions options)
		{
			return SPDatabaseParameters.CreateParameters(initialCatalog, null, null, null, null, options);
		}

		// Token: 0x060056F7 RID: 22263 RVA: 0x002A06B7 File Offset: 0x0029E8B7
		public static SPDatabaseParameters CreateParameters(string initialCatalog, string dataSource, SPDatabaseParameterOptions options)
		{
			return SPDatabaseParameters.CreateParameters(initialCatalog, dataSource, null, null, null, options);
		}

		// Token: 0x060056F8 RID: 22264 RVA: 0x002A06C4 File Offset: 0x0029E8C4
		public static SPDatabaseParameters CreateParameters(string initialCatalog, string dataSource, NetworkCredential credential, string failoverPartner, SPDatabaseParameterOptions options)
		{
			string text = null;
			SecureString secureString = null;
			if (credential != null)
			{
				text = credential.UserName;
				secureString = SPSecureString.FromString(credential.Password);
			}
			return SPDatabaseParameters.CreateParameters(initialCatalog, dataSource, text, secureString, failoverPartner, options);
		}

		// Token: 0x060056F9 RID: 22265 RVA: 0x002A06F7 File Offset: 0x0029E8F7
		public static SPDatabaseParameters CreateParameters(string initialCatalog, string dataSource, string username, string password, string failoverPartner, SPDatabaseParameterOptions options)
		{
			return SPDatabaseParameters.CreateParameters(initialCatalog, dataSource, username, SPSecureString.FromString(password), failoverPartner, options);
		}

		// Token: 0x060056FA RID: 22266 RVA: 0x002A070C File Offset: 0x0029E90C
		public static SPDatabaseParameters CreateParameters(string initialCatalog, string dataSource, string username, SecureString password, string failoverPartner, SPDatabaseParameterOptions options)
		{
			if (dataSource == null)
			{
				if (username != null)
				{
					throw new ArgumentOutOfRangeException("username");
				}
				if (password != null)
				{
					throw new ArgumentOutOfRangeException("password");
				}
				if (failoverPartner != null)
				{
					throw new ArgumentOutOfRangeException("failoverPartner");
				}
				SPDatabaseServiceInstance spdatabaseServiceInstance = null;
				SPWebService contentService = SPWebService.ContentService;
				if (null != contentService)
				{
					spdatabaseServiceInstance = contentService.DefaultDatabaseInstance;
				}
				if (null == spdatabaseServiceInstance)
				{
					throw new InvalidOperationException(SPResource.GetString("DefaultDatabaseServiceInstanceNotFound", new object[0]));
				}
				dataSource = spdatabaseServiceInstance.NormalizedDataSource;
				username = contentService.DefaultDatabaseUsername;
				password = SPSecureString.FromString(contentService.DefaultDatabasePassword);
			}
			else
			{
				bool flag = SqlSession.DataSourceLooksLikeAzure(dataSource);
				if (flag)
				{
					SPFarm local = SPFarm.Local;
					if (local != null && local.HasFarmLevelAzureCredentials && string.IsNullOrEmpty(username))
					{
						username = local.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Username;
						password = SPSecureString.FromString(local.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Password);
					}
				}
			}
			SPDatabaseParameters spdatabaseParameters = new SPDatabaseParameters(dataSource, initialCatalog, username, password, failoverPartner);
			if (SPDatabaseParameterOptions.GenerateUniqueName == (options & SPDatabaseParameterOptions.GenerateUniqueName))
			{
				spdatabaseParameters.GenerateUniqueName();
			}
			else if (SPDatabaseParameterOptions.ResolveNameConflict == (options & SPDatabaseParameterOptions.ResolveNameConflict))
			{
				spdatabaseParameters.ResolveNameConflict();
			}
			return spdatabaseParameters;
		}

		// Token: 0x17001831 RID: 6193
		// (get) Token: 0x060056FB RID: 22267 RVA: 0x002A081F File Offset: 0x0029EA1F
		public string Database
		{
			get
			{
				return this.m_Database;
			}
		}

		// Token: 0x17001832 RID: 6194
		// (get) Token: 0x060056FC RID: 22268 RVA: 0x002A0827 File Offset: 0x0029EA27
		public string Server
		{
			get
			{
				return this.m_Server;
			}
		}

		// Token: 0x17001833 RID: 6195
		// (get) Token: 0x060056FD RID: 22269 RVA: 0x002A082F File Offset: 0x0029EA2F
		public string Username
		{
			get
			{
				return this.m_Username;
			}
		}

		// Token: 0x17001834 RID: 6196
		// (get) Token: 0x060056FE RID: 22270 RVA: 0x002A0837 File Offset: 0x0029EA37
		public string Password
		{
			get
			{
				return SPSecureString.ToString(this.m_Password);
			}
		}

		// Token: 0x17001835 RID: 6197
		// (get) Token: 0x060056FF RID: 22271 RVA: 0x002A0844 File Offset: 0x0029EA44
		public string FailoverPartner
		{
			get
			{
				return this.m_FailoverPartner;
			}
		}

		// Token: 0x06005700 RID: 22272 RVA: 0x002A084C File Offset: 0x0029EA4C
		public void Validate(SPDatabaseValidation options)
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(this.ConnectionString);
			if (SPDatabaseValidation.CreateNew == options)
			{
				if (SPDatabase.GetExists(sqlConnectionStringBuilder))
				{
					throw new InvalidOperationException(SPResource.GetString("DatabaseExistsValidationErrorMessage", new object[0]));
				}
			}
			else if (SPDatabaseValidation.AttachExisting == options && !SPDatabase.GetExists(sqlConnectionStringBuilder))
			{
				throw new InvalidOperationException(SPResource.GetString("DatabaseDoesNotExistValidationErrorMessage", new object[0]));
			}
		}

		// Token: 0x06005701 RID: 22273 RVA: 0x002A08AC File Offset: 0x0029EAAC
		public SPDatabaseServiceInstance EnsureServiceInstance()
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPDatabaseServiceInstance spdatabaseServiceInstance = null;
			if (this.m_Server == null)
			{
				SPWebService contentService = SPWebService.ContentService;
				if (null != contentService)
				{
					spdatabaseServiceInstance = contentService.DefaultDatabaseInstance;
				}
			}
			else
			{
				spdatabaseServiceInstance = SPDatabaseParameters.EnsureDatabaseServiceInstance(localOrThrow, this.m_Server, this.Username, this.Password);
			}
			return spdatabaseServiceInstance;
		}

		// Token: 0x17001836 RID: 6198
		// (get) Token: 0x06005702 RID: 22274 RVA: 0x002A08FC File Offset: 0x0029EAFC
		internal string ConnectionString
		{
			get
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
				sqlConnectionStringBuilder.DataSource = this.Server;
				sqlConnectionStringBuilder.InitialCatalog = this.Database;
				if (!string.IsNullOrEmpty(this.FailoverPartner))
				{
					sqlConnectionStringBuilder.FailoverPartner = this.FailoverPartner;
				}
				if (string.IsNullOrEmpty(this.Username))
				{
					sqlConnectionStringBuilder.IntegratedSecurity = true;
				}
				else
				{
					sqlConnectionStringBuilder.IntegratedSecurity = false;
					sqlConnectionStringBuilder.UserID = this.Username;
					sqlConnectionStringBuilder.Password = (string.IsNullOrEmpty(this.Password) ? string.Empty : this.Password);
				}
				return sqlConnectionStringBuilder.ConnectionString;
			}
		}

		// Token: 0x06005703 RID: 22275 RVA: 0x002A0990 File Offset: 0x0029EB90
		private static SPDatabaseServiceInstance EnsureDatabaseServiceInstance(SPFarm farm, string databaseServer, string username, string password)
		{
			string text = null;
			string text2 = null;
			bool flag = false;
			SPDatabaseServiceInstance.ValidateDatabaseServer(databaseServer, username, password, out flag);
			SPSqlConnectionString.SplitServerAndInstance(databaseServer, out text, out text2);
			ULS.SendTraceTag(858942314U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Ensuring database server '{0}' exists in configuration database.", new object[] { text });
			SPServer spserver = farm.Servers[text];
			if (null == spserver)
			{
				spserver = new SPServer(text);
				spserver.IsSqlAzure = flag;
				farm.Servers.Ensure(spserver);
			}
			ULS.SendTraceTag(858942315U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Ensuring database service exists in configuration database.");
			SPDatabaseService spdatabaseService = farm.Services.GetValue<SPDatabaseService>();
			if (null == spdatabaseService)
			{
				ULS.SendTraceTag(858942316U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Registering database service in configuration database.");
				spdatabaseService = new SPDatabaseService(SPConstants.DefaultLocalObjectName, farm);
				farm.Services.Ensure(spdatabaseService);
			}
			ULS.SendTraceTag(858942317U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Ensuring database service instance '{0}' on server '{1}' exists in configuration database.", new object[] { text, text2 });
			SPDatabaseServiceInstance spdatabaseServiceInstance = spserver.GetChild<SPDatabaseServiceInstance>(text2);
			if (null == spdatabaseServiceInstance)
			{
				ULS.SendTraceTag(858942318U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Registering database service instance '{0}' on server '{1}' in configuration database.", new object[] { text, text2 });
				spdatabaseServiceInstance = new SPDatabaseServiceInstance(text2, spserver, spdatabaseService);
				spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserver.ServiceInstances.Ensure(spdatabaseServiceInstance);
				if (!string.IsNullOrEmpty(username))
				{
					if (spdatabaseServiceInstance.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth)
					{
						spdatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
						spdatabaseServiceInstance.Update();
					}
					spdatabaseServiceInstance.SecureDBCredential.Username = username;
					spdatabaseServiceInstance.SecureDBCredential.Password = (string.IsNullOrEmpty(password) ? string.Empty : password);
					spdatabaseServiceInstance.SecureDBCredential.Update(true);
				}
			}
			return spdatabaseServiceInstance;
		}

		// Token: 0x06005704 RID: 22276 RVA: 0x002A0B50 File Offset: 0x0029ED50
		private void GenerateUniqueName()
		{
			this.m_Database = this.m_Database + "_" + Guid.NewGuid().ToString("N");
		}

		// Token: 0x06005705 RID: 22277 RVA: 0x002A0B88 File Offset: 0x0029ED88
		private void ResolveNameConflict()
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(this.ConnectionString);
			SPDatabase.GenerateRandomName(ref sqlConnectionStringBuilder);
			this.m_Database = sqlConnectionStringBuilder.InitialCatalog;
		}

		// Token: 0x040034FD RID: 13565
		private string m_Server;

		// Token: 0x040034FE RID: 13566
		private string m_Database;

		// Token: 0x040034FF RID: 13567
		private string m_Username;

		// Token: 0x04003500 RID: 13568
		private SecureString m_Password;

		// Token: 0x04003501 RID: 13569
		private string m_FailoverPartner;

		// Token: 0x04003502 RID: 13570
		private static readonly Guid StopProvisioningAppsKillSwitch = new Guid("C8AB675E-C837-4861-8FBE-BB6068E50DAE");
	}
}
