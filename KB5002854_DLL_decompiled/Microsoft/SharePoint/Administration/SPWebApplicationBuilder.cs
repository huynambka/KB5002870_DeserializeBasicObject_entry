using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWebApplicationBuilder
{
	private SPFarm m_Farm;

	private bool m_AutomaticallyResetDefaultsAfterCreation = true;

	private SPWebService m_WebService;

	private Guid m_Id;

	private bool m_DefaultZoneUriCustomized;

	private Uri m_DefaultZoneUri;

	private string m_ApplicationPoolId;

	private IdentityType m_IdentityType;

	private SPManagedAccount m_ManagedAccount;

	private string m_ApplicationPoolUsername;

	private SecureString m_ApplicationPoolPassword;

	private string m_ServerComment;

	private string m_HostHeader;

	private int m_Port;

	private bool m_AllowAnonymousAccess;

	private DirectoryInfo m_RootDirectory;

	private bool m_UseNTLMExclusively;

	private bool m_UseSecureSocketsLayer;

	private bool m_CreateNewDatabase;

	private string m_DatabaseServer;

	private string m_DatabaseName;

	private string m_DatabaseUsername;

	private string m_DatabasePassword;

	private SPSearchServiceInstance m_SearchServiceInstance;

	public bool AutomaticallyResetDefaultsAfterCreation
	{
		get
		{
			return m_AutomaticallyResetDefaultsAfterCreation;
		}
		set
		{
			m_AutomaticallyResetDefaultsAfterCreation = value;
		}
	}

	public SPWebService WebService
	{
		get
		{
			return m_WebService;
		}
		set
		{
			m_WebService = value;
		}
	}

	public Guid Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	public Uri DefaultZoneUri
	{
		get
		{
			return m_DefaultZoneUri;
		}
		set
		{
			m_DefaultZoneUri = value;
			m_DefaultZoneUriCustomized = true;
		}
	}

	public string ApplicationPoolId
	{
		get
		{
			return m_ApplicationPoolId;
		}
		set
		{
			m_ApplicationPoolId = value;
		}
	}

	public IdentityType IdentityType
	{
		get
		{
			return m_IdentityType;
		}
		set
		{
			m_IdentityType = value;
		}
	}

	public SPManagedAccount ManagedAccount
	{
		get
		{
			return m_ManagedAccount;
		}
		set
		{
			m_ManagedAccount = value;
		}
	}

	public string ApplicationPoolUsername
	{
		get
		{
			return m_ApplicationPoolUsername;
		}
		set
		{
			m_ApplicationPoolUsername = value;
		}
	}

	public SecureString ApplicationPoolPassword
	{
		get
		{
			return m_ApplicationPoolPassword;
		}
		set
		{
			m_ApplicationPoolPassword = value;
		}
	}

	public string ServerComment
	{
		get
		{
			return m_ServerComment;
		}
		set
		{
			m_ServerComment = value;
		}
	}

	public string HostHeader
	{
		get
		{
			return m_HostHeader;
		}
		set
		{
			m_HostHeader = value;
			ResetUri();
		}
	}

	public int Port
	{
		get
		{
			return m_Port;
		}
		set
		{
			m_Port = value;
			ResetUri();
		}
	}

	public bool AllowAnonymousAccess
	{
		get
		{
			return m_AllowAnonymousAccess;
		}
		set
		{
			m_AllowAnonymousAccess = value;
		}
	}

	public DirectoryInfo RootDirectory
	{
		get
		{
			return m_RootDirectory;
		}
		set
		{
			m_RootDirectory = value;
		}
	}

	public bool UseNTLMExclusively
	{
		get
		{
			return m_UseNTLMExclusively;
		}
		set
		{
			m_UseNTLMExclusively = value;
		}
	}

	public bool UseSecureSocketsLayer
	{
		get
		{
			return m_UseSecureSocketsLayer;
		}
		set
		{
			m_UseSecureSocketsLayer = value;
			ResetUri();
		}
	}

	public bool CreateNewDatabase
	{
		get
		{
			return m_CreateNewDatabase;
		}
		set
		{
			m_CreateNewDatabase = value;
		}
	}

	public string DatabaseServer
	{
		get
		{
			return m_DatabaseServer;
		}
		set
		{
			m_DatabaseServer = value;
		}
	}

	public string DatabaseName
	{
		get
		{
			return m_DatabaseName;
		}
		set
		{
			m_DatabaseName = value;
		}
	}

	public string DatabaseUsername
	{
		get
		{
			return m_DatabaseUsername;
		}
		set
		{
			m_DatabaseUsername = value;
		}
	}

	public string DatabasePassword
	{
		get
		{
			return m_DatabasePassword;
		}
		set
		{
			m_DatabasePassword = value;
		}
	}

	public SPSearchServiceInstance SearchServiceInstance
	{
		get
		{
			return m_SearchServiceInstance;
		}
		set
		{
			m_SearchServiceInstance = value;
		}
	}

	public SPWebApplicationBuilder(SPFarm farm)
	{
		if (farm == null)
		{
			throw new ArgumentNullException();
		}
		m_Farm = farm;
		ResetDefaults();
	}

	public SPWebApplication Create()
	{
		SPWebApplication result;
		if (null != ManagedAccount)
		{
			SPProcessAccount processAccount = new SPProcessAccount(ManagedAccount);
			result = SPWebApplication.CreateDefaultInstance(WebService, Id, ApplicationPoolId, processAccount, ServerComment, UseSecureSocketsLayer, HostHeader, Port, AllowAnonymousAccess, RootDirectory, DefaultZoneUri, UseNTLMExclusively, CreateNewDatabase, DatabaseServer, DatabaseName, DatabaseUsername, DatabasePassword, SearchServiceInstance, autoActivateFeatures: true);
		}
		else
		{
			result = SPWebApplication.CreateDefaultInstance(WebService, Id, ApplicationPoolId, IdentityType, ApplicationPoolUsername, ApplicationPoolPassword, ServerComment, UseSecureSocketsLayer, HostHeader, Port, AllowAnonymousAccess, RootDirectory, DefaultZoneUri, UseNTLMExclusively, CreateNewDatabase, DatabaseServer, DatabaseName, DatabaseUsername, DatabasePassword, SearchServiceInstance, autoActivateFeatures: true);
		}
		if (AutomaticallyResetDefaultsAfterCreation)
		{
			ResetDefaults();
		}
		return result;
	}

	public void ResetDefaults()
	{
		m_Port = SPGlobalAdmin.GenerateRandomPort();
		m_HostHeader = string.Empty;
		string text = (m_ServerComment = string.Format(CultureInfo.InvariantCulture, SPConstants.SharePointDefaultWebAppName, new object[2] { m_HostHeader, m_Port }));
		m_AllowAnonymousAccess = false;
		m_RootDirectory = new DirectoryInfo(SPAdministrationServiceUtilities.VdirPath + m_HostHeader + m_Port);
		m_UseNTLMExclusively = false;
		m_UseSecureSocketsLayer = false;
		m_DefaultZoneUriCustomized = false;
		m_WebService = m_Farm.Services.GetValue<SPWebService>();
		m_Id = Guid.NewGuid();
		ResetUri();
		m_ApplicationPoolId = text;
		m_IdentityType = IdentityType.NetworkService;
		m_ApplicationPoolUsername = null;
		m_ApplicationPoolPassword = null;
		m_CreateNewDatabase = true;
		m_DatabaseServer = SPSqlConnectionString.GetNormalizedDataSource(m_WebService.DefaultDatabaseInstance.Server.Name, m_WebService.DefaultDatabaseInstance.Instance);
		m_DatabaseName = text;
		m_DatabaseUsername = m_WebService.DefaultDatabaseUsername;
		m_DatabasePassword = m_WebService.DefaultDatabasePassword;
		SearchServiceInstance = FindAvailableSearchServiceInstance();
	}

	private void ResetUri()
	{
		if (!m_DefaultZoneUriCustomized)
		{
			UriBuilder uriBuilder = new UriBuilder();
			uriBuilder.Scheme = (m_UseSecureSocketsLayer ? Uri.UriSchemeHttps : Uri.UriSchemeHttp);
			uriBuilder.Host = (string.IsNullOrEmpty(m_HostHeader) ? Environment.MachineName : m_HostHeader);
			uriBuilder.Port = m_Port;
			m_DefaultZoneUri = uriBuilder.Uri;
		}
	}

	private SPSearchServiceInstance FindAvailableSearchServiceInstance()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		SPSearchService value = ((SPPersistedObjectCollection<SPService>)m_Farm.Services).GetValue<SPSearchService>("SPSearch4");
		if ((SPPersistedObject)(object)value != null)
		{
			SPServiceInstanceDependencyCollection instances = ((SPService)(object)value).Instances;
			foreach (SPServiceInstance item in instances)
			{
				if (!(((item is SPSearchServiceInstance) ? item : null) == null) && item.Status == SPObjectStatus.Online)
				{
					return (SPSearchServiceInstance)item;
				}
			}
		}
		return null;
	}
}
