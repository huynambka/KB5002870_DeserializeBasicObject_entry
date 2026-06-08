using System;
using System.Data.SqlClient;
using System.Net;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseParameters
{
	private string m_Server;

	private string m_Database;

	private string m_Username;

	private SecureString m_Password;

	private string m_FailoverPartner;

	private static readonly Guid StopProvisioningAppsKillSwitch = new Guid("C8AB675E-C837-4861-8FBE-BB6068E50DAE");

	public string Database => m_Database;

	public string Server => m_Server;

	public string Username => m_Username;

	public string Password => SPSecureString.ToString(m_Password);

	public string FailoverPartner => m_FailoverPartner;

	internal string ConnectionString
	{
		get
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.DataSource = Server;
			sqlConnectionStringBuilder.InitialCatalog = Database;
			if (!string.IsNullOrEmpty(FailoverPartner))
			{
				sqlConnectionStringBuilder.FailoverPartner = FailoverPartner;
			}
			if (string.IsNullOrEmpty(Username))
			{
				sqlConnectionStringBuilder.IntegratedSecurity = true;
			}
			else
			{
				sqlConnectionStringBuilder.IntegratedSecurity = false;
				sqlConnectionStringBuilder.UserID = Username;
				sqlConnectionStringBuilder.Password = (string.IsNullOrEmpty(Password) ? string.Empty : Password);
			}
			return sqlConnectionStringBuilder.ConnectionString;
		}
	}

	private SPDatabaseParameters(string databaseServer, string databaseName, string username, SecureString password, string failoverPartner)
	{
		if (string.IsNullOrEmpty(databaseServer))
		{
			throw new ArgumentNullException("databaseServer");
		}
		if (string.IsNullOrEmpty(databaseName) && SPKillSwitch.IsActivated(StopProvisioningAppsKillSwitch, "3/30/2018", "Sop provisioning app management DB"))
		{
			throw new ArgumentNullException("databaseName");
		}
		m_Server = databaseServer;
		m_Database = databaseName;
		m_Username = username;
		m_Password = password;
		m_FailoverPartner = failoverPartner;
	}

	public static SPDatabaseParameters FromConnectionString(string connectionString, SPDatabaseParameterOptions options)
	{
		if (connectionString == null)
		{
			return null;
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		return CreateParameters(sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, sqlConnectionStringBuilder.UserID, SPSecureString.FromString(sqlConnectionStringBuilder.Password), sqlConnectionStringBuilder.FailoverPartner, options);
	}

	public static SPDatabaseParameters CreateParameters(string initialCatalog, SPDatabaseParameterOptions options)
	{
		return CreateParameters(initialCatalog, (string)null, (string)null, (SecureString)null, (string)null, options);
	}

	public static SPDatabaseParameters CreateParameters(string initialCatalog, string dataSource, SPDatabaseParameterOptions options)
	{
		return CreateParameters(initialCatalog, dataSource, (string)null, (SecureString)null, (string)null, options);
	}

	public static SPDatabaseParameters CreateParameters(string initialCatalog, string dataSource, NetworkCredential credential, string failoverPartner, SPDatabaseParameterOptions options)
	{
		string username = null;
		SecureString password = null;
		if (credential != null)
		{
			username = credential.UserName;
			password = SPSecureString.FromString(credential.Password);
		}
		return CreateParameters(initialCatalog, dataSource, username, password, failoverPartner, options);
	}

	public static SPDatabaseParameters CreateParameters(string initialCatalog, string dataSource, string username, string password, string failoverPartner, SPDatabaseParameterOptions options)
	{
		return CreateParameters(initialCatalog, dataSource, username, SPSecureString.FromString(password), failoverPartner, options);
	}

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
			SPDatabaseServiceInstance sPDatabaseServiceInstance = null;
			SPWebService contentService = SPWebService.ContentService;
			if (null != contentService)
			{
				sPDatabaseServiceInstance = contentService.DefaultDatabaseInstance;
			}
			if (null == sPDatabaseServiceInstance)
			{
				throw new InvalidOperationException(SPResource.GetString("DefaultDatabaseServiceInstanceNotFound"));
			}
			dataSource = sPDatabaseServiceInstance.NormalizedDataSource;
			username = contentService.DefaultDatabaseUsername;
			password = SPSecureString.FromString(contentService.DefaultDatabasePassword);
		}
		else if (SqlSession.DataSourceLooksLikeAzure(dataSource))
		{
			SPFarm local = SPFarm.Local;
			if (local != null && local.HasFarmLevelAzureCredentials && string.IsNullOrEmpty(username))
			{
				username = local.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Username;
				password = SPSecureString.FromString(local.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Password);
			}
		}
		SPDatabaseParameters sPDatabaseParameters = new SPDatabaseParameters(dataSource, initialCatalog, username, password, failoverPartner);
		if (SPDatabaseParameterOptions.GenerateUniqueName == (options & SPDatabaseParameterOptions.GenerateUniqueName))
		{
			sPDatabaseParameters.GenerateUniqueName();
		}
		else if (SPDatabaseParameterOptions.ResolveNameConflict == (options & SPDatabaseParameterOptions.ResolveNameConflict))
		{
			sPDatabaseParameters.ResolveNameConflict();
		}
		return sPDatabaseParameters;
	}

	public void Validate(SPDatabaseValidation options)
	{
		SqlConnectionStringBuilder connectionString = new SqlConnectionStringBuilder(ConnectionString);
		if (SPDatabaseValidation.CreateNew == options)
		{
			if (SPDatabase.GetExists(connectionString))
			{
				throw new InvalidOperationException(SPResource.GetString("DatabaseExistsValidationErrorMessage"));
			}
		}
		else if (SPDatabaseValidation.AttachExisting == options && !SPDatabase.GetExists(connectionString))
		{
			throw new InvalidOperationException(SPResource.GetString("DatabaseDoesNotExistValidationErrorMessage"));
		}
	}

	public SPDatabaseServiceInstance EnsureServiceInstance()
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		SPDatabaseServiceInstance result = null;
		if (m_Server == null)
		{
			SPWebService contentService = SPWebService.ContentService;
			if (null != contentService)
			{
				result = contentService.DefaultDatabaseInstance;
			}
		}
		else
		{
			result = EnsureDatabaseServiceInstance(localOrThrow, m_Server, Username, Password);
		}
		return result;
	}

	private static SPDatabaseServiceInstance EnsureDatabaseServiceInstance(SPFarm farm, string databaseServer, string username, string password)
	{
		string server = null;
		string instance = null;
		bool bIsSQLAzure = false;
		SPDatabaseServiceInstance.ValidateDatabaseServer(databaseServer, username, password, out bIsSQLAzure);
		SPSqlConnectionString.SplitServerAndInstance(databaseServer, out server, out instance);
		ULS.SendTraceTag(858942314u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Ensuring database server '{0}' exists in configuration database.", server);
		SPServer sPServer = farm.Servers[server];
		if (null == sPServer)
		{
			sPServer = new SPServer(server);
			sPServer.IsSqlAzure = bIsSQLAzure;
			farm.Servers.Ensure(sPServer);
		}
		ULS.SendTraceTag(858942315u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Ensuring database service exists in configuration database.");
		SPDatabaseService sPDatabaseService = farm.Services.GetValue<SPDatabaseService>();
		if (null == sPDatabaseService)
		{
			ULS.SendTraceTag(858942316u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Registering database service in configuration database.");
			sPDatabaseService = new SPDatabaseService(SPConstants.DefaultLocalObjectName, farm);
			farm.Services.Ensure(sPDatabaseService);
		}
		ULS.SendTraceTag(858942317u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Ensuring database service instance '{0}' on server '{1}' exists in configuration database.", server, instance);
		SPDatabaseServiceInstance sPDatabaseServiceInstance = sPServer.GetChild<SPDatabaseServiceInstance>(instance);
		if (null == sPDatabaseServiceInstance)
		{
			ULS.SendTraceTag(858942318u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Registering database service instance '{0}' on server '{1}' in configuration database.", server, instance);
			sPDatabaseServiceInstance = new SPDatabaseServiceInstance(instance, sPServer, sPDatabaseService);
			sPDatabaseServiceInstance = (SPDatabaseServiceInstance)sPServer.ServiceInstances.Ensure(sPDatabaseServiceInstance);
			if (!string.IsNullOrEmpty(username))
			{
				if (sPDatabaseServiceInstance.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth)
				{
					sPDatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
					sPDatabaseServiceInstance.Update();
				}
				sPDatabaseServiceInstance.SecureDBCredential.Username = username;
				sPDatabaseServiceInstance.SecureDBCredential.Password = (string.IsNullOrEmpty(password) ? string.Empty : password);
				sPDatabaseServiceInstance.SecureDBCredential.Update(ensure: true);
			}
		}
		return sPDatabaseServiceInstance;
	}

	private void GenerateUniqueName()
	{
		m_Database = m_Database + "_" + Guid.NewGuid().ToString("N");
	}

	private void ResolveNameConflict()
	{
		SqlConnectionStringBuilder suggestedConnectionString = new SqlConnectionStringBuilder(ConnectionString);
		SPDatabase.GenerateRandomName(ref suggestedConnectionString);
		m_Database = suggestedConnectionString.InitialCatalog;
	}
}
