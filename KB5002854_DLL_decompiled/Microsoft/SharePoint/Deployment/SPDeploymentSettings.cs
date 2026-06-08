using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType("DeploymentSettings")]
public abstract class SPDeploymentSettings
{
	public const string FileExtension = ".cmp";

	private ArrayList m_dataFiles;

	private Uri m_siteUrl;

	private string m_fileLocation = string.Empty;

	private string m_azureContainerSourceUri = string.Empty;

	private string m_azureContainerManifestUri = string.Empty;

	private string m_azureQueueReportUri = string.Empty;

	private IngestionTaskKey m_ingestionTaskKey;

	private string m_azureQueueDebugUri = string.Empty;

	private AzureHelperObj m_azureHelper;

	private Guid m_jobId;

	private byte[] m_key;

	private SPMigrationJobEncryptionMethod m_encryptionMethod;

	private Guid m_webID = Guid.Empty;

	private Guid m_subscriptionId = Guid.Empty;

	private Guid m_dbId = Guid.Empty;

	private string m_baseFileName = string.Empty;

	private SPIncludeSecurity m_includeSecurity;

	private bool m_CommandLineVerbose;

	private DeploymentLogger m_Logger;

	private bool m_fileCompression = true;

	private bool m_WarnOnUsingLastMajor;

	private bool m_AllowApps;

	internal ArrayList InternalDataFiles
	{
		get
		{
			if (m_dataFiles == null)
			{
				m_dataFiles = new ArrayList(1);
			}
			return m_dataFiles;
		}
	}

	internal DeploymentLogger Logger
	{
		get
		{
			if (m_Logger == null)
			{
				m_Logger = new DeploymentLogger();
			}
			return m_Logger;
		}
	}

	[XmlIgnore]
	public bool CommandLineVerbose
	{
		get
		{
			return m_CommandLineVerbose;
		}
		set
		{
			m_CommandLineVerbose = value;
			Logger.WriteToConsole = CommandLineVerbose;
		}
	}

	[XmlIgnore]
	internal bool WarnOnUsingLastMajor
	{
		get
		{
			return m_WarnOnUsingLastMajor;
		}
		set
		{
			m_WarnOnUsingLastMajor = value;
		}
	}

	[XmlAttribute(AttributeName = "SiteUrl", DataType = "string")]
	public string SiteUrl
	{
		get
		{
			if (!(m_siteUrl == null))
			{
				return m_siteUrl.ToString();
			}
			return string.Empty;
		}
		set
		{
			m_siteUrl = new Uri(value);
		}
	}

	[XmlIgnore]
	public Guid WebId
	{
		get
		{
			return m_webID;
		}
		set
		{
			if (value == Guid.Empty)
			{
				throw new ArgumentNullException("value");
			}
			m_webID = value;
		}
	}

	internal byte[] Key
	{
		get
		{
			return m_key;
		}
		set
		{
			m_key = value;
		}
	}

	internal SPMigrationJobEncryptionMethod EncryptionMethod
	{
		get
		{
			return m_encryptionMethod;
		}
		set
		{
			m_encryptionMethod = value;
		}
	}

	internal Guid SubscriptionId
	{
		get
		{
			return m_subscriptionId;
		}
		set
		{
			m_subscriptionId = value;
		}
	}

	internal Guid DbId
	{
		get
		{
			return m_dbId;
		}
		set
		{
			m_dbId = value;
		}
	}

	internal bool IsMigrationJob
	{
		get
		{
			_ = JobId;
			return !JobId.Equals(Guid.Empty);
		}
	}

	[XmlIgnore]
	internal bool IsMove { get; set; }

	[XmlIgnore]
	internal bool IsCrossGeoMove { get; set; }

	[XmlIgnore]
	internal SPUserToken UserToken { get; set; }

	[XmlAttribute(AttributeName = "FileLocation")]
	public string FileLocation
	{
		get
		{
			return m_fileLocation;
		}
		set
		{
			m_fileLocation = value;
		}
	}

	[XmlAttribute(AttributeName = "AzureContainerSourceUri")]
	public string AzureContainerSourceUri
	{
		get
		{
			return m_azureContainerSourceUri;
		}
		set
		{
			m_azureContainerSourceUri = value;
		}
	}

	[XmlAttribute(AttributeName = "AzureContainerManifestUri")]
	public string AzureContainerManifestUri
	{
		get
		{
			return m_azureContainerManifestUri;
		}
		set
		{
			m_azureContainerManifestUri = value;
		}
	}

	[XmlAttribute(AttributeName = "AzureQueueReportUri")]
	public string AzureQueueReportUri
	{
		get
		{
			return m_azureQueueReportUri;
		}
		set
		{
			m_azureQueueReportUri = value;
		}
	}

	[XmlIgnore]
	public IngestionTaskKey IngestionTaskKey
	{
		get
		{
			return m_ingestionTaskKey;
		}
		set
		{
			m_ingestionTaskKey = value;
		}
	}

	[Obsolete("Property for internal use only")]
	[XmlIgnore]
	public string AzureQueueDebugUri
	{
		get
		{
			return m_azureQueueDebugUri;
		}
		set
		{
			m_azureQueueDebugUri = value;
		}
	}

	[XmlAttribute(AttributeName = "UseBlob")]
	public BlobType UseBlob
	{
		get
		{
			if (m_azureContainerManifestUri != string.Empty)
			{
				return BlobType.Blob;
			}
			return BlobType.None;
		}
	}

	[XmlIgnore]
	internal AzureHelperObj AzureHelper
	{
		get
		{
			return m_azureHelper;
		}
		set
		{
			m_azureHelper = value;
		}
	}

	[XmlIgnore]
	internal Guid JobId
	{
		get
		{
			return m_jobId;
		}
		set
		{
			m_jobId = value;
		}
	}

	[XmlIgnore]
	internal Guid SiteId { get; set; }

	[XmlIgnore]
	internal SPWorkItem MigrationJobWorkItem { get; set; }

	[XmlIgnore]
	internal bool InRetryMode { get; set; }

	[XmlIgnore]
	internal Guid LastObjectId { get; set; }

	[XmlIgnore]
	internal int LastObjectRetryCount { get; set; }

	[XmlIgnore]
	internal int TotalJobRetryCount { get; set; }

	[XmlIgnore]
	internal string LastManifestContentMD5 { get; set; }

	[XmlIgnore]
	internal string LastManifestFileName { get; set; }

	[XmlIgnore]
	internal uint CheckpointUpdateIntervalInSec { get; set; }

	[XmlIgnore]
	internal int CheckSqlHealthIntervalMilliseconds { get; set; }

	[XmlIgnore]
	internal int DelayUponBadSqlHealthMilliseconds { get; set; }

	[XmlIgnore]
	internal double MaxDbUtilizationThreshold { get; set; }

	[XmlIgnore]
	internal SPMigrationType MigrationType { get; set; }

	[XmlAttribute(AttributeName = "BaseFileName")]
	public string BaseFileName
	{
		get
		{
			return m_baseFileName;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				if (this is SPExportSettings && !value.EndsWith(".cmp") && !value.Contains("."))
				{
					value += ".cmp";
				}
				Path.GetFullPath(value);
				m_baseFileName = value;
				if (m_dataFiles == null)
				{
					m_dataFiles = new ArrayList(1);
				}
				else
				{
					m_dataFiles.Clear();
				}
				m_dataFiles.Add(m_baseFileName);
			}
		}
	}

	[XmlAttribute(AttributeName = "IncludeSecurity")]
	public SPIncludeSecurity IncludeSecurity
	{
		get
		{
			return m_includeSecurity;
		}
		set
		{
			if (value < SPIncludeSecurity.None || value > SPIncludeSecurity.All)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_includeSecurity = value;
		}
	}

	[XmlIgnore]
	public string LogFilePath
	{
		get
		{
			return Logger.LogFullPathAndFileName;
		}
		set
		{
			Logger.LogFullPathAndFileName = value;
			Logger.WriteToDisk = !string.IsNullOrEmpty(value);
		}
	}

	[XmlIgnore]
	public string ErrorLogFilePath
	{
		get
		{
			return Logger.ErrorLogFullPathAndFileName;
		}
		set
		{
			Logger.ErrorLogFullPathAndFileName = value;
		}
	}

	[XmlIgnore]
	public string WarningLogFilePath
	{
		get
		{
			return Logger.WarningLogFullPathAndFileName;
		}
		set
		{
			Logger.WarningLogFullPathAndFileName = value;
		}
	}

	[XmlIgnore]
	public string AppLogFilePath
	{
		get
		{
			return Logger.AppLogFullPathAndFileName;
		}
		set
		{
			if (value != null && !Path.IsPathRooted(value))
			{
				throw new SPException(SPResource.GetString("ValueMustBeAbsolutePath"));
			}
			Logger.AppLogFullPathAndFileName = value;
		}
	}

	[XmlIgnore]
	public bool FileCompression
	{
		get
		{
			return m_fileCompression;
		}
		set
		{
			m_fileCompression = value;
		}
	}

	[XmlIgnore]
	public bool HaltOnWarning
	{
		get
		{
			return Logger.HaltOnWarning;
		}
		set
		{
			Logger.HaltOnWarning = value;
		}
	}

	[XmlIgnore]
	public bool HaltOnNonfatalError
	{
		get
		{
			return Logger.HaltOnNonfatalError;
		}
		set
		{
			Logger.HaltOnNonfatalError = value;
		}
	}

	internal bool AllowApps
	{
		get
		{
			return m_AllowApps;
		}
		set
		{
			m_AllowApps = value;
		}
	}

	protected SPDeploymentSettings()
	{
	}

	protected SPDeploymentSettings(Uri siteUrl, string fileLocation, bool fileCompression, string baseFileName)
	{
		FileLocation = fileLocation;
		FileCompression = fileCompression;
		BaseFileName = baseFileName;
		m_siteUrl = siteUrl;
	}

	public bool ShouldSerializeAzureContainerSourceUri()
	{
		return !string.IsNullOrEmpty(AzureContainerSourceUri);
	}

	public bool ShouldSerializeAzureContainerManifestUri()
	{
		return !string.IsNullOrEmpty(AzureContainerManifestUri);
	}

	public bool ShouldSerializeAzureQueueReportUri()
	{
		return !string.IsNullOrEmpty(AzureQueueReportUri);
	}

	public bool ShouldSerializeUseBlob()
	{
		return UseBlob != BlobType.None;
	}

	public virtual void Validate()
	{
		if (m_siteUrl == null)
		{
			throw new SPException(SPResource.GetString("InvalidDeploymentSetting", "SiteUrl"));
		}
		if (string.IsNullOrEmpty(m_baseFileName) && m_fileCompression)
		{
			throw new SPException(SPResource.GetString("InvalidDeploymentSetting", "BaseFileName"));
		}
		if (UseBlob != BlobType.None && FileCompression)
		{
			throw new SPException(SPResource.GetString("InvalidDeploymentSetting", "FileCompression"));
		}
	}
}
