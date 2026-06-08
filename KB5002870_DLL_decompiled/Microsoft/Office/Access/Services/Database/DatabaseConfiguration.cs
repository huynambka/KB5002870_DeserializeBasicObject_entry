using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class DatabaseConfiguration : DatabaseServerConfiguration, IDatabaseConfiguration, IDatabaseServerConfiguration
{
	internal class DatabaseConfigurationNameEqualityComparer : IEqualityComparer<IDatabaseConfiguration>
	{
		private DatabaseServerConfigurationEqualityComparer m_serverComparer;

		public DatabaseConfigurationNameEqualityComparer()
		{
			m_serverComparer = new DatabaseServerConfigurationEqualityComparer();
		}

		public bool Equals(IDatabaseConfiguration x, IDatabaseConfiguration y)
		{
			if (m_serverComparer.Equals(x, y))
			{
				return x.DatabaseName == y.DatabaseName;
			}
			return false;
		}

		public int GetHashCode(IDatabaseConfiguration obj)
		{
			return obj.DatabaseName.GetHashCode();
		}
	}

	public string Collation { get; private set; }

	public string DatabaseName { get; private set; }

	public int LocaleId { get; private set; }

	public string DatabaseSize { get; private set; }

	public LoginConfiguration DatabaseLogin { get; private set; }

	public LoginConfiguration DatabaseCustomLogin { get; private set; }

	public IEnumerable<LoginConfiguration> Logins { get; private set; }

	public DatabaseLoginTypes LoginTypesRetrieved { get; private set; }

	internal DatabaseConfiguration(IDatabaseServerConfiguration serverConfiguration, string databaseName, int localeId, string leastPrivilegeSecretId)
		: this(serverConfiguration, databaseName, localeId, leastPrivilegeSecretId, DatabaseLoginTypes.DefaultLogins)
	{
	}

	internal DatabaseConfiguration(IDatabaseServerConfiguration serverConfiguration, string databaseName, int localeId)
		: this(serverConfiguration, databaseName, localeId, DatabaseLoginTypes.None, null, null, null, null)
	{
	}

	internal DatabaseConfiguration(IDatabaseServerConfiguration serverConfiguration, string databaseName, int localeId, string leastPrivilegeSecretId, DatabaseLoginTypes loginTypesToRetrieve)
		: this(serverConfiguration, databaseName, localeId, loginTypesToRetrieve, GetLogin(leastPrivilegeSecretId, loginTypesToRetrieve, DatabaseLoginTypes.DboLogin, LoginType.ApplicationLogin), GetLogin(leastPrivilegeSecretId, loginTypesToRetrieve, DatabaseLoginTypes.CustomLogin, LoginType.LocalDBApplicationLogin), GetExternalLogin(leastPrivilegeSecretId, loginTypesToRetrieve, DatabaseLoginTypes.ExternalReaderLogin, ConnectivityPermissionLevel.Reader), GetExternalLogin(leastPrivilegeSecretId, loginTypesToRetrieve, DatabaseLoginTypes.ExternalWriterLogin, ConnectivityPermissionLevel.Writer))
	{
	}

	internal DatabaseConfiguration(IDatabaseServerConfiguration serverConfiguration, string databaseName, int localeId, DatabaseLoginTypes loginTypesRetrieved, LoginConfiguration databaseLogin, LoginConfiguration databaseCustomLogin, LoginConfiguration externalReaderLogin, LoginConfiguration externalWriterLogin)
		: base(serverConfiguration)
	{
		DatabaseName = databaseName;
		LocaleId = localeId;
		DatabaseLogin = databaseLogin;
		DatabaseCustomLogin = databaseCustomLogin;
		LoginTypesRetrieved = loginTypesRetrieved;
		Logins = new LoginConfiguration[4] { databaseLogin, databaseCustomLogin, externalReaderLogin, externalWriterLogin }.Where((LoginConfiguration l) => l != null);
	}

	internal DatabaseConfiguration(DatabaseContext databaseContext)
		: base(databaseContext)
	{
		Collation = databaseContext.Collation;
		DatabaseName = databaseContext.DatabaseName;
		LocaleId = databaseContext.InstallationLocaleId;
		DatabaseSize = databaseContext.DatabaseSize;
		LoginTypesRetrieved = DatabaseLoginTypes.None;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "DatabaseName: '{0}', DatabaseLogin: '{1}', {2}", new object[3]
		{
			DatabaseName,
			(DatabaseLogin != null) ? DatabaseLogin.UserName : null,
			base.ToString()
		});
	}

	public IDatabaseConfiguration GetSecondaryDatabaseConfiguration()
	{
		if (base.SecondaryServerName == null)
		{
			ULS.SendTraceTag(2418059u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "No secondary database available.");
			throw new ConfigurationException("No secondary database available.");
		}
		DatabaseConfiguration databaseConfiguration = (DatabaseConfiguration)MemberwiseClone();
		databaseConfiguration.ServerName = base.SecondaryServerName;
		databaseConfiguration.SecondaryServerName = null;
		return databaseConfiguration;
	}

	private static LoginConfiguration GetLogin(string leastPrivilegeSecretId, DatabaseLoginTypes loginTypesToRetrieve, DatabaseLoginTypes databaseLoginType, LoginType loginType)
	{
		if ((loginTypesToRetrieve & databaseLoginType) != databaseLoginType)
		{
			return null;
		}
		return RequestCache.GetSecureStoreLogin(leastPrivilegeSecretId, loginType);
	}

	private static LoginConfiguration GetExternalLogin(string leastPrivilegeSecretId, DatabaseLoginTypes loginTypesToRetrieve, DatabaseLoginTypes loginType, ConnectivityPermissionLevel permissionLevel)
	{
		LoginConfiguration loginConfiguration = null;
		if ((loginTypesToRetrieve & loginType) == loginType && !DataConnectivityUtilities.TryGetDataConnectivityLogin(leastPrivilegeSecretId, permissionLevel, out loginConfiguration))
		{
			loginConfiguration = null;
		}
		return loginConfiguration;
	}
}
