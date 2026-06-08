using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class ServiceDatabase
{
	private IServiceConfiguration m_serviceConfiguration;

	public static ServiceDatabase Current
	{
		get
		{
			IAccessServicesHostInstance sessionHostInstance = ApplicationHost.SessionHostInstance;
			return Get(sessionHostInstance.GetServiceConfiguration());
		}
	}

	private ServiceDatabase(IServiceConfiguration serviceConfiguration)
	{
		if (serviceConfiguration == null)
		{
			throw new ArgumentNullException("serviceConfiguration");
		}
		m_serviceConfiguration = serviceConfiguration;
	}

	public static ServiceDatabase Get(IServiceConfiguration serviceConfiguration)
	{
		return new ServiceDatabase(serviceConfiguration);
	}

	public static DatabaseValidationCheckError ValidateDatabaseServer(DatabaseServerConfiguration serverConfiguration)
	{
		DatabaseValidationCheckError databaseValidationCheckError = DatabaseValidationCheckError.NoError;
		using SqlServer sqlServer = (SqlServer)ServerFactory.Create(serverConfiguration);
		try
		{
			_ = sqlServer.Connection;
		}
		catch (SqlException ex)
		{
			if (ex.Number != 53)
			{
				throw;
			}
			databaseValidationCheckError = DatabaseValidationCheckError.ServerNotFound;
		}
		if (!DataHost.ServerSupportsApplicationDatabases(sqlServer.Connection))
		{
			databaseValidationCheckError = DatabaseValidationCheckError.UnsupportedVersion;
		}
		if (!sqlServer.UserHasPrivilege(ServerPrivileges.SecurityAdministration))
		{
			databaseValidationCheckError = DatabaseValidationCheckError.InsufficientAccess;
		}
		if (!DataHost.IsSqlAuthEnabled(sqlServer.Connection))
		{
			databaseValidationCheckError = DatabaseValidationCheckError.SqlAuthDisabled;
		}
		if (!DataHost.IsFulltextInstalled(sqlServer.Connection) && !(sqlServer is SqlAzureServer))
		{
			databaseValidationCheckError = DatabaseValidationCheckError.FtsNotInstalled;
		}
		if (databaseValidationCheckError != DatabaseValidationCheckError.NoError)
		{
			ULS.SendTraceTag(1877128u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Failed to validate database server. Reason for failure: {0:G}.", databaseValidationCheckError);
			ULSEvent.eventAccSrvFailedToRegisterDatabaseServer_ss.Send(serverConfiguration.ServerName, databaseValidationCheckError.ToString("G"));
		}
		return databaseValidationCheckError;
	}

	internal IDatabaseServerConfiguration GetNewDatabaseServerConfiguration(PackageSource packageSourceType, SqlAuthenticationMode authMode, bool loginConfigurationNeeded)
	{
		DatabaseServerConfiguration databaseServerConfiguration = null;
		IDatabaseServer databaseServer = DatabaseServersSelectAvailableForCreate(packageSourceType, authMode);
		LoginConfiguration loginCredential = null;
		if (loginConfigurationNeeded && databaseServer.ServerSecretId != null)
		{
			loginCredential = RequestCache.GetSecureStoreLogin(databaseServer.ServerSecretId, LoginType.ServerLogin);
		}
		return new DatabaseServerConfiguration(databaseServer.ServerReferenceId, databaseServer.ServerName, loginCredential, databaseServer.Encrypt, databaseServer.TrustServerCertificate, databaseServer.UserDomain, databaseServer.ReadOnly);
	}

	internal static string CreateApplicationDatabaseName()
	{
		return "ACCESS_" + Guid.NewGuid().ToString("N").ToUpper(CultureInfo.InvariantCulture);
	}

	public IDatabaseServer DatabaseServersSelectAvailableForCreate(PackageSource packageSource, SqlAuthenticationMode authMode)
	{
		IEnumerable<IDatabaseServer> databaseServers = m_serviceConfiguration.GetDatabaseServers(packageSource);
		IDatabaseServer databaseServer = null;
		if (authMode == SqlAuthenticationMode.SqlServerAuth)
		{
			databaseServer = databaseServers.FirstOrDefault((IDatabaseServer ds) => ds.AvailableForCreate && !ds.Failover && !ds.ReadOnly && ds.ServerSecretId != null && GetUpdatedAvailableForCreate(new DatabaseServerConfiguration(ds)));
			if (databaseServer == null)
			{
				ULSEvent.eventAccSrvNoAvailableDatabaseServer.Send();
				throw new ApplicationDesignException(AccessServerMessageId.NoSQLAuthDatabaseServersAvailableForCreate);
			}
		}
		else
		{
			databaseServer = databaseServers.FirstOrDefault((IDatabaseServer ds) => ds.AvailableForCreate && !ds.Failover && !ds.ReadOnly && GetUpdatedAvailableForCreate(new DatabaseServerConfiguration(ds)));
			if (databaseServer == null)
			{
				ULSEvent.eventAccSrvNoAvailableDatabaseServer.Send();
				throw new ApplicationDesignException(AccessServerMessageId.NoDatabaseServersAvailableForCreate);
			}
		}
		ULS.SendTraceTag(2393379u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer {0} returned for package source {1:G} and auth mode {2:G}.", databaseServer.ServerName, packageSource, authMode);
		return databaseServer;
	}

	public int DatabaseServersSelectAvailableForCreateCount(PackageSource packageSourceType)
	{
		IEnumerable<IDatabaseServer> databaseServers = m_serviceConfiguration.GetDatabaseServers(packageSourceType);
		return databaseServers.Select((IDatabaseServer ds) => ds.AvailableForCreate).Count();
	}

	internal static bool GetUpdatedAvailableForCreate(IDatabaseServerConfiguration serverConfiguration)
	{
		using IServer server = ServerFactory.Create(serverConfiguration);
		return GetAvailableForCreate(server, ApplicationHost.GetMaxDatabasesPerLogicalServer());
	}

	internal static bool GetAvailableForCreate(IServer server, int maxDatabasesPerServer)
	{
		ULS.SendTraceTag(6375131u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ServiceDatabase.GetUpdatedAvailableForCreate: ServerName='{0}'; MaxDatabasesPerServer='{1}'. Start.", server.Name, maxDatabasesPerServer);
		bool flag = true;
		if (maxDatabasesPerServer > 0)
		{
			flag = server.Databases.Count() < maxDatabasesPerServer;
		}
		ULS.SendTraceTag(6375133u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ServiceDatabase.GetUpdatedAvailableForCreate: ServerName='{0}'; MaxDatabasesPerServer='{1}'. AvailableForCreate='{2}'. End.", server.Name, maxDatabasesPerServer, flag);
		return flag;
	}
}
