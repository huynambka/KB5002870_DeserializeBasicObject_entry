using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Database;

internal sealed class ApplicationConfiguration : IDatabaseConfiguration, IDatabaseServerConfiguration
{
	private LoginConfiguration m_databaseLogin;

	private LoginConfiguration m_databaseCustomLogin;

	private Guid m_serverReferenceId;

	private IDatabaseServerConfiguration m_databaseServer;

	public string Collation => null;

	public string DatabaseName { get; set; }

	public int LocaleId { get; private set; }

	public string DatabaseSize { get; set; }

	public LoginConfiguration DatabaseLogin
	{
		get
		{
			if (ApplicationSecretId != null && m_databaseLogin == null)
			{
				m_databaseLogin = RequestCache.GetSecureStoreLogin(ApplicationSecretId, LoginType.ApplicationLogin);
			}
			return m_databaseLogin;
		}
		set
		{
			m_databaseLogin = value;
		}
	}

	public LoginConfiguration ServerCredential => DatabaseServer.ServerCredential;

	public string ServerName => DatabaseServer.ServerName;

	public string PrimaryServerName => m_databaseServer.PrimaryServerName;

	public string SecondaryServerName => m_databaseServer.SecondaryServerName;

	public Guid ServerReferenceId => m_serverReferenceId;

	public bool Encrypt => DatabaseServer.Encrypt;

	public bool TrustServerCertificate => DatabaseServer.TrustServerCertificate;

	public string UserDomain => DatabaseServer.UserDomain;

	public bool ReadOnly => DatabaseServer.ReadOnly;

	public Uri Url { get; set; }

	private IDatabaseServerConfiguration DatabaseServer
	{
		get
		{
			if (m_databaseServer == null)
			{
				m_databaseServer = new DatabaseServerConfiguration(m_serverReferenceId);
			}
			return m_databaseServer;
		}
	}

	internal string ApplicationSecretId { get; set; }

	public LoginConfiguration DatabaseCustomLogin
	{
		get
		{
			if (ApplicationSecretId != null && m_databaseCustomLogin == null)
			{
				m_databaseCustomLogin = RequestCache.GetSecureStoreLogin(ApplicationSecretId, LoginType.LocalDBApplicationLogin);
			}
			return m_databaseCustomLogin;
		}
		set
		{
			m_databaseCustomLogin = value;
		}
	}

	internal Guid Id { get; set; }

	public IEnumerable<LoginConfiguration> Logins => new LoginConfiguration[2] { DatabaseLogin, DatabaseCustomLogin };

	public DatabaseLoginTypes LoginTypesRetrieved => DatabaseLoginTypes.DefaultLogins;

	internal ApplicationConfiguration(Guid id, Uri url, string databaseName, IDatabaseServerConfiguration databaseServer, int localeId, LoginConfiguration databaseLogin)
		: this(id, url, databaseServer.ServerReferenceId, databaseName, localeId, databaseLogin?.LoginTargetApplicationId)
	{
		if (databaseServer == null)
		{
			throw new ConfigurationException(AccessServerMessageId.NullArgument, "databaseServer");
		}
		m_databaseServer = databaseServer;
		m_databaseLogin = databaseLogin;
	}

	internal ApplicationConfiguration(Application application)
		: this(application.ID, application.Url, application.ServerReferenceId, application.DatabaseName, (int)application.LocaleId, application.ApplicationSecretId)
	{
	}

	internal ApplicationConfiguration(Guid id, Uri url, Guid refId, string databaseName, int localeId, string applicationSecretId)
	{
		Id = id;
		if (null == url)
		{
			throw new ConfigurationException(AccessServerMessageId.NullArgument, "url");
		}
		Url = url;
		if (string.IsNullOrWhiteSpace(databaseName))
		{
			throw new ConfigurationException(AccessServerMessageId.InvalidArgument, "databaseName");
		}
		DatabaseName = databaseName;
		m_serverReferenceId = refId;
		LocaleId = localeId;
		ApplicationSecretId = applicationSecretId;
		ValidateApplicationConfiguration(this);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Id: {0}, Url: '{1}', ServerReferenceId: {2}, ServerName: '{3}', ServerCredential: '{4}', DatabaseName: '{5}', DatabaseLogin: '{6}'", Id, Url, ServerReferenceId, ServerName, (ServerCredential != null) ? ServerCredential.UserName : null, DatabaseName, (DatabaseLogin != null) ? DatabaseLogin.UserName : null);
	}

	public IDatabaseConfiguration GetSecondaryDatabaseConfiguration()
	{
		throw new NotImplementedException();
	}

	internal static void ValidateApplicationConfiguration(ApplicationConfiguration configuration)
	{
		if (configuration == null)
		{
			throw new ProvisioningException("Application configuration validation failed. The configuration is null.");
		}
		if (string.IsNullOrEmpty(configuration.DatabaseName))
		{
			throw new ProvisioningException("Application configuration validation failed. The application database name is invalid.");
		}
		DatabaseServerConfiguration.ValidateDatabaseServerConfiguration(configuration);
	}

	public IDatabaseServerConfiguration GetSecondaryServerConfiguration()
	{
		return DatabaseServer.GetSecondaryServerConfiguration();
	}
}
