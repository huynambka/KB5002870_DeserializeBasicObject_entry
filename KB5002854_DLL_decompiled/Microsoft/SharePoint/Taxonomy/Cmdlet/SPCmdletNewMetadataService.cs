using System;
using System.Management.Automation;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet("New", "SPMetadataServiceApplication", SupportsShouldProcess = true, DefaultParameterSetName = "Default")]
internal class SPCmdletNewMetadataService : SPNewCmdletBase<MetadataWebServiceApplication>
{
	private string administratorAccount;

	private bool doResetPermissions;

	private SPIisWebServiceApplicationPoolPipeBind applicationPool;

	private string databaseName;

	private string credentialDatabasePassword;

	private string databaseServer;

	private string credentialDatabaseUserName;

	private PSCredential databaseCredentials;

	private string failoverDatabaseServer;

	private string fullAccessAccount;

	private string hubUri;

	private string name;

	private SwitchParameter partitionMode;

	private string readAccessAccount;

	private string restrictedAccount;

	private SwitchParameter syndicationErrorReportEnabled;

	private int cacheTimeCheckInterval = PartitionSettings.DefaultCacheCheckInterval;

	private int maxChannelCache = PartitionSettings.DefaultCacheChannelSize;

	[Parameter(Mandatory = false)]
	public string AdministratorAccount
	{
		get
		{
			return administratorAccount;
		}
		set
		{
			administratorAccount = value;
			doResetPermissions = true;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool
	{
		get
		{
			return applicationPool;
		}
		set
		{
			applicationPool = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string DatabaseName
	{
		get
		{
			return databaseName;
		}
		set
		{
			databaseName = value;
		}
	}

	private string CredentialDatabasePassword
	{
		get
		{
			return credentialDatabasePassword;
		}
		set
		{
			credentialDatabasePassword = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string DatabaseServer
	{
		get
		{
			return databaseServer;
		}
		set
		{
			databaseServer = value;
		}
	}

	private string CredentialDatabaseUserName
	{
		get
		{
			return credentialDatabaseUserName;
		}
		set
		{
			credentialDatabaseUserName = value;
		}
	}

	[Parameter(Mandatory = false)]
	public PSCredential DatabaseCredentials
	{
		get
		{
			return databaseCredentials;
		}
		set
		{
			databaseCredentials = value;
			if (databaseCredentials == null)
			{
				throw new ArgumentNullException("DatabaseCredentials");
			}
			CredentialDatabaseUserName = CommonUtilities.GetPSCredentialUserName(databaseCredentials);
			CredentialDatabasePassword = SPSecureString.ToString(databaseCredentials.Password);
		}
	}

	[Parameter(Mandatory = false)]
	public string FailoverDatabaseServer
	{
		get
		{
			return failoverDatabaseServer;
		}
		set
		{
			failoverDatabaseServer = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string FullAccessAccount
	{
		get
		{
			return fullAccessAccount;
		}
		set
		{
			fullAccessAccount = value;
			doResetPermissions = true;
		}
	}

	[Parameter(Mandatory = false)]
	public string HubUri
	{
		get
		{
			return hubUri;
		}
		set
		{
			hubUri = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, ParameterSetName = "Default")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, ParameterSetName = "NoQuota")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, ParameterSetName = "Quota")]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter PartitionMode
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return partitionMode;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			partitionMode = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string ReadAccessAccount
	{
		get
		{
			return readAccessAccount;
		}
		set
		{
			readAccessAccount = value;
			doResetPermissions = true;
		}
	}

	[Parameter(Mandatory = false)]
	public string RestrictedAccount
	{
		get
		{
			return restrictedAccount;
		}
		set
		{
			restrictedAccount = value;
			doResetPermissions = true;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter SyndicationErrorReportEnabled
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return syndicationErrorReportEnabled;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			syndicationErrorReportEnabled = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int CacheTimeCheckInterval
	{
		get
		{
			return cacheTimeCheckInterval;
		}
		set
		{
			if (value < 1)
			{
				value = 1;
			}
			cacheTimeCheckInterval = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int MaxChannelCache
	{
		get
		{
			return maxChannelCache;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			maxChannelCache = value;
		}
	}

	[Parameter(Mandatory = true, ParameterSetName = "NoQuota")]
	public SwitchParameter DisablePartitionQuota { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "Quota")]
	[ValidateRange(0, int.MaxValue)]
	public int GroupsPerPartition { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "Quota")]
	[ValidateRange(0, int.MaxValue)]
	public int TermSetsPerPartition { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "Quota")]
	[ValidateRange(0, int.MaxValue)]
	public int TermsPerPartition { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "Quota")]
	[ValidateRange(0, int.MaxValue)]
	public int LabelsPerPartition { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "Quota")]
	[ValidateRange(0, int.MaxValue)]
	public int PropertiesPerPartition { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter DeferUpgradeActions { get; set; }

	protected override void InternalValidate()
	{
		if (!string.IsNullOrEmpty(Name))
		{
			InvalidOperationException ex = SPCmdletSetMetadataService.ValidateName(Name);
			if (ex != null)
			{
				((SPCmdlet)this).WriteError((Exception)ex, (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override MetadataWebServiceApplication CreateDataObject()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		SPIisWebServiceApplicationPool val = null;
		if (ApplicationPool != null)
		{
			val = ApplicationPool.Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorInvalidApplicationPool")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return null;
		}
		string sharedAppName = Name;
		string text = DatabaseName;
		string text2 = DatabaseServer;
		string sqlAuthUserName = CredentialDatabaseUserName;
		string sqlAuthPassword = CredentialDatabasePassword;
		string failoverServer = FailoverDatabaseServer;
		SPIisWebServiceApplicationPool obj = val;
		string hubUriString = HubUri;
		SwitchParameter val2 = SyndicationErrorReportEnabled;
		bool isErrorReportEnabled = ((SwitchParameter)(ref val2)).ToBool();
		SwitchParameter val3 = PartitionMode;
		bool isPartitioned = ((SwitchParameter)(ref val3)).ToBool();
		int cacheCheckInterval = cacheTimeCheckInterval;
		int num = maxChannelCache;
		SwitchParameter deferUpgradeActions = DeferUpgradeActions;
		MetadataWebServiceApplication metadataWebServiceApplication = MetadataWebServiceApplication.Create(sharedAppName, text, text2, sqlAuthUserName, sqlAuthPassword, failoverServer, obj, hubUriString, isErrorReportEnabled, isInDefaultAssociation: false, isPartitioned, cacheCheckInterval, num, forceProxyCreation: false, ((SwitchParameter)(ref deferUpgradeActions)).ToBool());
		if (doResetPermissions)
		{
			metadataWebServiceApplication.UpdatePermissions(AdministratorAccount, FullAccessAccount, RestrictedAccount, ReadAccessAccount);
		}
		if (!string.IsNullOrEmpty(HubUri))
		{
			string text3 = HubUri;
			SwitchParameter val4 = PartitionMode;
			ProvisionHub((Cmdlet)(object)this, text3, ((SwitchParameter)(ref val4)).ToBool());
		}
		SwitchParameter disablePartitionQuota = DisablePartitionQuota;
		if (((SwitchParameter)(ref disablePartitionQuota)).IsPresent)
		{
			metadataWebServiceApplication.DatabaseMapper.DisablePartitionQuota();
		}
		else if (((PSCmdlet)this).ParameterSetName.Equals("Quota", StringComparison.OrdinalIgnoreCase))
		{
			metadataWebServiceApplication.DatabaseMapper.EnableAndUpdatePartitionQuota(GroupsPerPartition, TermSetsPerPartition, TermsPerPartition, LabelsPerPartition, PropertiesPerPartition);
		}
		return metadataWebServiceApplication;
	}

	internal static void ProvisionHub(Cmdlet cmdlet, string hubUri, bool isPartitioned)
	{
		if (string.IsNullOrEmpty(hubUri))
		{
			return;
		}
		if (!isPartitioned)
		{
			if (!TaxonomyDatabaseMapper.ProvisionContentTypeSyndicationHub(new Uri(hubUri)))
			{
				cmdlet.WriteWarning(Resources.GetString("ErrorFailedToProvisionHub"));
			}
		}
		else
		{
			cmdlet.WriteWarning(Resources.GetString("WarningHubIgnoredInPartitionMode"));
		}
	}
}
