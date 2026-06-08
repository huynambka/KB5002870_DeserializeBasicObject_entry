using System;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

[Guid("073740D5-F7EA-402a-865F-F40E1CF50909")]
internal sealed class AccessServicesDatabaseServer : SPPersistedObject, IDatabaseServer
{
	[Persisted]
	private bool m_availableForCreate;

	private NetworkCredential m_credentials;

	[Persisted]
	private Guid m_serverInstanceId;

	[Persisted]
	private Guid m_secondaryServerInstanceId;

	[Persisted]
	private string m_serverSecretId;

	[Persisted]
	private bool m_encrypt;

	[Persisted]
	private bool m_trustServerCertificate;

	[Persisted]
	private bool m_failover;

	[Persisted]
	private string m_port;

	[Persisted]
	private string m_userDomain;

	[Persisted]
	private LoginType m_loginType = LoginType.ServerLogin;

	[Persisted]
	private DatabaseServerStates m_state;

	[Persisted]
	private ServerStateOwner m_stateOwner;

	public bool AvailableForCreate
	{
		get
		{
			return m_availableForCreate;
		}
		set
		{
			m_availableForCreate = value;
		}
	}

	public override string DisplayName => ServerName;

	public string PrimaryServerName
	{
		get
		{
			return GetServerNameFromInstanceId(m_serverInstanceId);
		}
		set
		{
			m_serverInstanceId = EnsureServerInstanceForServerName(value, Credentials);
		}
	}

	public string SecondaryServerName
	{
		get
		{
			if (m_secondaryServerInstanceId == Guid.Empty)
			{
				return null;
			}
			return GetServerNameFromInstanceId(m_secondaryServerInstanceId);
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_secondaryServerInstanceId = Guid.Empty;
			}
			else
			{
				m_secondaryServerInstanceId = EnsureServerInstanceForServerName(value, Credentials);
			}
		}
	}

	public string ServerName
	{
		get
		{
			if (Failover)
			{
				return SecondaryServerName;
			}
			return PrimaryServerName;
		}
	}

	public Guid ServerReferenceId => ParseReferenceIdFromName(((SPPersistedObject)this).Name);

	public string ServerSecretId => m_serverSecretId;

	public NetworkCredential Credentials
	{
		get
		{
			if (m_credentials == null && ServerSecretId != null)
			{
				m_credentials = ApplicationHost.GetSecureStoreManager(m_loginType).GetLogin(m_serverSecretId);
			}
			return m_credentials;
		}
		set
		{
			m_credentials = value;
		}
	}

	public bool TrustServerCertificate
	{
		get
		{
			return m_trustServerCertificate;
		}
		set
		{
			m_trustServerCertificate = value;
		}
	}

	public bool Encrypt
	{
		get
		{
			return m_encrypt;
		}
		set
		{
			m_encrypt = value;
		}
	}

	public bool Failover
	{
		get
		{
			return m_failover;
		}
		set
		{
			m_failover = value;
		}
	}

	public string UserDomain
	{
		get
		{
			return m_userDomain;
		}
		set
		{
			m_userDomain = value;
		}
	}

	public LoginType LoginType
	{
		get
		{
			return m_loginType;
		}
		set
		{
			m_loginType = value;
		}
	}

	public DatabaseServerStates State
	{
		get
		{
			return m_state;
		}
		set
		{
			m_state = value;
			if ((m_state & DatabaseServerStates.Locked) != 0)
			{
				AvailableForCreate = false;
			}
		}
	}

	public bool ReadOnly => m_failover;

	public ServerStateOwner StateOwner
	{
		get
		{
			return m_stateOwner;
		}
		set
		{
			m_stateOwner = value;
		}
	}

	public AccessServicesDatabaseServer()
	{
	}

	internal AccessServicesDatabaseServer(AccessServicesDatabaseServerGroup parent, Guid serverReferenceId, string serverName, NetworkCredential credential, bool availableForCreate, bool encrypt, bool trustServerCertificate, string secondaryServerName, string userDomain, DatabaseServerStates currentState, ServerStateOwner stateOwner)
		: base(GetObjectName(((SPPersistedObject)parent).Id, serverReferenceId), (SPPersistedObject)(object)parent)
	{
		m_credentials = credential;
		PrimaryServerName = serverName;
		m_availableForCreate = availableForCreate;
		m_encrypt = encrypt;
		m_trustServerCertificate = trustServerCertificate;
		SecondaryServerName = secondaryServerName;
		m_userDomain = userDomain;
		State = currentState;
		StateOwner = stateOwner;
	}

	internal AccessServicesDatabaseServer(AccessServicesDatabaseServerGroup parent, Guid serverReferenceId, string serverName, NetworkCredential credential, bool availableForCreate, bool encrypt, bool trustServerCertificate, string secondaryServerName, string userDomain)
		: this(parent, serverReferenceId, serverName, credential, availableForCreate, encrypt, trustServerCertificate, secondaryServerName, userDomain, DatabaseServerStates.Active, ServerStateOwner.NoOwner)
	{
	}

	internal AccessServicesDatabaseServer(AccessServicesDatabaseServerGroup parent, Guid serverReferenceId, string serverName, bool availableForCreate, bool encrypt, bool trustServerCertificate, string secondaryServerName, string userDomain)
		: this(parent, serverReferenceId, serverName, null, availableForCreate, encrypt, trustServerCertificate, secondaryServerName, userDomain)
	{
	}

	public void SetServerStateAndOwner(DatabaseServerStates state, ServerStateOwner owner)
	{
		State = state;
		StateOwner = owner;
	}

	public override void Delete()
	{
		Delete(null);
	}

	public void Delete(AccessServicesWebServiceApplication application)
	{
		ULS.SendTraceTag(1431559u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "Deleting database server '{0}' for application database creation.", ServerName);
		((SPPersistedObject)this).Delete();
		if (ServerSecretId != null)
		{
			SecureStoreFactory.Create(m_loginType, application).DeleteLogin(m_serverSecretId);
		}
		ULS.SendTraceTag(1431560u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "Deleted database server '{0}' for application database creation.", ServerName);
	}

	public override void Update(bool updateCredentials)
	{
		ULS.SendTraceTag(1431561u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "Updating database server '{0}' for application database creation. Setting as available for create {1}.", ServerName, m_availableForCreate);
		if (updateCredentials)
		{
			ISecureStoreManager secureStoreManager = ApplicationHost.GetSecureStoreManager(m_loginType);
			if (m_credentials != null)
			{
				if (!string.IsNullOrWhiteSpace(m_serverSecretId) && secureStoreManager.GetLogin(m_serverSecretId) != null)
				{
					secureStoreManager.SetLogin(m_serverSecretId, m_credentials.UserName, m_credentials.SecurePassword);
				}
				else
				{
					LoginConfiguration loginConfiguration = LoginConfiguration.CreateDatabaseServerLogin(ServerName, ((SPPersistedObject)this).Id, m_credentials.UserName, m_credentials.SecurePassword);
					secureStoreManager.CreateLogin(loginConfiguration.LoginTargetApplicationId, loginConfiguration.UserName, loginConfiguration.SecurePassword);
					m_serverSecretId = loginConfiguration.LoginTargetApplicationId;
				}
			}
			else if (m_serverSecretId != null)
			{
				secureStoreManager.DeleteLogin(m_serverSecretId);
				m_serverSecretId = null;
			}
		}
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(1431562u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "Updated database server '{0}' for application database creation. Setting as available for create {1}.", ServerName, m_availableForCreate);
	}

	internal static string GetObjectName(Guid parentId, Guid serverReferenceId)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:N} - {1:N}", new object[2] { parentId, serverReferenceId });
	}

	internal static Guid ParseReferenceIdFromName(string name)
	{
		return Guid.Parse(name.Substring(name.IndexOf('-') + 1));
	}

	private Guid EnsureServerInstanceForServerName(string serverName, NetworkCredential credentials)
	{
		int num = serverName.IndexOf(",", StringComparison.Ordinal);
		if (num > 0)
		{
			m_port = serverName.Substring(num + 1);
			serverName = serverName.Substring(0, num);
		}
		SPDatabaseParameters val = SPDatabaseParameters.CreateParameters(DataHost.DefaultInitialCatalog, serverName, credentials, (string)null, (SPDatabaseParameterOptions)0);
		SPDatabaseServiceInstance val2 = val.EnsureServiceInstance();
		return ((SPPersistedObject)val2).Id;
	}

	private string GetServerNameFromInstanceId(Guid serverInstanceId)
	{
		SPDatabaseService value = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)this).Farm.Services).GetValue<SPDatabaseService>();
		SPDatabaseServiceInstance value2 = ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)value).Instances).GetValue<SPDatabaseServiceInstance>(serverInstanceId);
		if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
		{
			string text = value2.NormalizedDataSource;
			if (!string.IsNullOrEmpty(m_port))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2] { text, m_port });
			}
			return text;
		}
		ULS.SendTraceTag(1640144u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "Unable to find database server instance for server instance id {0}.", serverInstanceId);
		return null;
	}
}
