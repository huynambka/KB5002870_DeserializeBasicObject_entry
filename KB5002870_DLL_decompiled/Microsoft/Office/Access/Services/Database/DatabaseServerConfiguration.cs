using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Database;

internal class DatabaseServerConfiguration : IDatabaseServerConfiguration
{
	internal class DatabaseServerConfigurationEqualityComparer : IEqualityComparer<IDatabaseServerConfiguration>
	{
		public bool Equals(IDatabaseServerConfiguration x, IDatabaseServerConfiguration y)
		{
			if (x != null || y != null)
			{
				if (x != null && y != null && x.ServerReferenceId == y.ServerReferenceId && x.ServerName == y.ServerName && x.ServerCredential == y.ServerCredential && x.SecondaryServerName == y.SecondaryServerName && x.TrustServerCertificate == y.TrustServerCertificate && x.UserDomain == y.UserDomain && x.ReadOnly == y.ReadOnly)
				{
					return x.Encrypt == y.Encrypt;
				}
				return false;
			}
			return true;
		}

		public int GetHashCode(IDatabaseServerConfiguration obj)
		{
			return obj.ServerReferenceId.GetHashCode();
		}
	}

	private LoginConfiguration m_serverCredential;

	private string m_serverSecretId;

	public LoginConfiguration ServerCredential
	{
		get
		{
			if (m_serverCredential == null && m_serverSecretId != null)
			{
				m_serverCredential = RequestCache.GetSecureStoreLogin(m_serverSecretId, LoginType.ServerLogin);
			}
			return m_serverCredential;
		}
		private set
		{
			m_serverCredential = value;
		}
	}

	public string ServerName { get; set; }

	public string PrimaryServerName { get; set; }

	public string SecondaryServerName { get; set; }

	public Guid ServerReferenceId { get; set; }

	public bool Encrypt { get; set; }

	public bool TrustServerCertificate { get; set; }

	public string UserDomain { get; set; }

	public bool ReadOnly { get; set; }

	internal DatabaseServerConfiguration(Guid refId)
		: this(ApplicationHost.SessionHostInstance.GetServerConfiguration(refId))
	{
	}

	internal DatabaseServerConfiguration(Guid refId, string location, LoginConfiguration loginCredential, bool encrypt, bool trustServerCertificate, string userDomain, bool readOnly)
	{
		ServerReferenceId = refId;
		ServerName = location;
		PrimaryServerName = location;
		ServerCredential = loginCredential;
		Encrypt = encrypt;
		TrustServerCertificate = trustServerCertificate;
		UserDomain = userDomain;
		ReadOnly = readOnly;
	}

	internal DatabaseServerConfiguration(IDatabaseServer databaseServer)
	{
		if (databaseServer == null)
		{
			throw new ArgumentNullException("databaseServer");
		}
		ServerReferenceId = databaseServer.ServerReferenceId;
		ServerName = databaseServer.ServerName;
		PrimaryServerName = databaseServer.PrimaryServerName;
		SecondaryServerName = databaseServer.SecondaryServerName;
		m_serverSecretId = databaseServer.ServerSecretId;
		Encrypt = databaseServer.Encrypt;
		TrustServerCertificate = databaseServer.TrustServerCertificate;
		UserDomain = databaseServer.UserDomain;
		ReadOnly = databaseServer.ReadOnly;
	}

	protected DatabaseServerConfiguration(IDatabaseServerConfiguration databaseServerConfiguration)
	{
		if (databaseServerConfiguration == null)
		{
			throw new ArgumentNullException("databaseServerConfiguration");
		}
		ServerReferenceId = databaseServerConfiguration.ServerReferenceId;
		ServerName = databaseServerConfiguration.ServerName;
		PrimaryServerName = databaseServerConfiguration.PrimaryServerName;
		SecondaryServerName = databaseServerConfiguration.SecondaryServerName;
		ServerCredential = databaseServerConfiguration.ServerCredential;
		Encrypt = databaseServerConfiguration.Encrypt;
		TrustServerCertificate = databaseServerConfiguration.TrustServerCertificate;
		UserDomain = databaseServerConfiguration.UserDomain;
		ReadOnly = databaseServerConfiguration.ReadOnly;
	}

	internal DatabaseServerConfiguration(DatabaseContext databaseContext)
		: this(databaseContext.Server.ServerReferenceId)
	{
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "ServerReferenceId: '{0}', ServerName: '{1}', ServerCredential: '{2}'", new object[3]
		{
			ServerReferenceId,
			ServerName,
			(ServerCredential != null) ? ServerCredential.UserName : null
		});
	}

	internal static void ValidateDatabaseServerConfiguration(IDatabaseServerConfiguration configuration)
	{
		if (configuration == null)
		{
			throw new ProvisioningException("Database server configuration validation failed. The configuration is null.");
		}
		if (Guid.Empty == configuration.ServerReferenceId)
		{
			throw new ProvisioningException("Database server configuration validation failed. The database server refid is invalid.");
		}
	}

	public IDatabaseServerConfiguration GetSecondaryServerConfiguration()
	{
		if (SecondaryServerName == null)
		{
			return null;
		}
		DatabaseServerConfiguration databaseServerConfiguration = (DatabaseServerConfiguration)MemberwiseClone();
		databaseServerConfiguration.ServerName = SecondaryServerName;
		databaseServerConfiguration.SecondaryServerName = null;
		return databaseServerConfiguration;
	}
}
