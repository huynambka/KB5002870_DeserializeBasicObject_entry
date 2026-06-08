using System;
using System.Management.Automation;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal class SPCmdletSetMetadataService : SPSetCmdletBase<MetadataWebServiceApplication>
{
	private const int MaxNameLength = 128;

	private string administratorAccount;

	private bool doResetPermissions;

	private SPIisWebServiceApplicationPoolPipeBind applicationPool;

	private string databaseName;

	private string credentialDatabasePassword;

	private string databaseServer;

	private bool doSetAuthenticationMode;

	private string credentialDatabaseUserName;

	private PSCredential databaseCredentials;

	private string failoverDatabaseServer;

	private bool doSetFailoverDatabaseServer;

	private string fullAccessAccount;

	private string hubUri;

	private int cacheTimeCheckInterval;

	private int maxChannelCache;

	private bool doNotUnpublishAllPackages;

	private SPMetadataServiceCmdletPipeBind identity;

	private string name;

	private string readAccessAccount;

	private string restrictedAccount;

	private SwitchParameter syndicationErrorReportEnabled;

	private bool syndicationErrorReportEnabledIsPresent;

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

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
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
			doSetAuthenticationMode = true;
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
			doSetAuthenticationMode = true;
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

	[Parameter(Mandatory = false)]
	public SwitchParameter DoNotUnpublishAllPackages
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(doNotUnpublishAllPackages);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			doNotUnpublishAllPackages = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "Default")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "NoQuota")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "Quota")]
	public SPMetadataServiceCmdletPipeBind Identity
	{
		get
		{
			return identity;
		}
		set
		{
			identity = value;
		}
	}

	[Parameter(Mandatory = false)]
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
			syndicationErrorReportEnabledIsPresent = true;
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

	internal static InvalidOperationException ValidateName(string name)
	{
		InvalidOperationException result = null;
		if (name.Length > 128)
		{
			result = new InvalidOperationException(Resources.GetFormattedString("ErrorNameTooLong", 128));
		}
		return result;
	}

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<MetadataWebServiceApplication>)Identity).Read();
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorNonexistingServiceApplication")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (!string.IsNullOrEmpty(Name))
		{
			InvalidOperationException ex = ValidateName(Name);
			if (ex != null)
			{
				((SPCmdlet)this).WriteError((Exception)ex, (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		if (!ShouldProcessHubUrlChange())
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		PartitionSettings serviceApplicationPartitionSettings = base.DataObject.DatabaseMapper.GetServiceApplicationPartitionSettings();
		maxChannelCache = serviceApplicationPartitionSettings.maxChannelCacheSize;
		cacheTimeCheckInterval = serviceApplicationPartitionSettings.cacheCheckIntervalInSeconds;
	}

	protected override void UpdateDataObject()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (doResetPermissions)
		{
			base.DataObject.UpdatePermissions(AdministratorAccount, FullAccessAccount, RestrictedAccount, ReadAccessAccount);
		}
		SPIisWebServiceApplicationPool val = null;
		if (ApplicationPool != null)
		{
			val = ApplicationPool.Read();
		}
		MetadataWebServiceApplication dataObject = base.DataObject;
		string sharedAppName = Name;
		string text = DatabaseName;
		string text2 = DatabaseServer;
		bool num = doSetAuthenticationMode;
		string sqlAuthUserName = CredentialDatabaseUserName;
		string sqlAuthPassword = CredentialDatabasePassword;
		bool doSetFailoverServer = doSetFailoverDatabaseServer;
		string failoverServer = FailoverDatabaseServer;
		SPIisWebServiceApplicationPool obj = val;
		bool unpublishAllPackages = !SwitchParameter.op_Implicit(DoNotUnpublishAllPackages);
		string text3 = HubUri;
		bool doSetErrorReport = syndicationErrorReportEnabledIsPresent;
		SwitchParameter val2 = SyndicationErrorReportEnabled;
		dataObject.Update(sharedAppName, text, text2, num, sqlAuthUserName, sqlAuthPassword, doSetFailoverServer, failoverServer, obj, unpublishAllPackages, text3, doSetErrorReport, ((SwitchParameter)(ref val2)).ToBool(), cacheTimeCheckInterval, maxChannelCache);
		if (!string.IsNullOrEmpty(HubUri))
		{
			SPCmdletNewMetadataService.ProvisionHub((Cmdlet)(object)this, HubUri, base.DataObject.IsPartitioned);
		}
		SwitchParameter disablePartitionQuota = DisablePartitionQuota;
		if (((SwitchParameter)(ref disablePartitionQuota)).IsPresent)
		{
			base.DataObject.DatabaseMapper.DisablePartitionQuota();
		}
		else if (((PSCmdlet)this).ParameterSetName.Equals("Quota", StringComparison.OrdinalIgnoreCase))
		{
			base.DataObject.DatabaseMapper.EnableAndUpdatePartitionQuota(GroupsPerPartition, TermSetsPerPartition, TermsPerPartition, LabelsPerPartition, PropertiesPerPartition);
		}
	}

	private bool ShouldProcessHubUrlChange()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (string.IsNullOrEmpty(HubUri))
		{
			return true;
		}
		Uri contentTypeSyndicationHubLocal = base.DataObject.DatabaseMapper.GetContentTypeSyndicationHubLocal(base.DataObject.ResolvePartitionId(SPServiceApplicationUtilities.DefaultPartitionId));
		if (contentTypeSyndicationHubLocal != null)
		{
			return ShouldProcessHubUriChange((SPCmdlet)(object)this, ((SPPersistedObject)base.DataObject).Name, contentTypeSyndicationHubLocal, new Uri(HubUri), SwitchParameter.op_Implicit(DoNotUnpublishAllPackages));
		}
		return true;
	}

	internal static bool ShouldProcessHubUriChange(SPCmdlet cmdlet, string dataObjectName, Uri existingHubUri, Uri newHubUri, bool doNotUnpublishAllPackages)
	{
		bool flag = false;
		flag = !(existingHubUri != null) || (SyndicationUtility.IsHubSite(existingHubUri, newHubUri) ? true : false);
		if (!flag && ((PSCmdlet)cmdlet).Host != null)
		{
			flag = ((Cmdlet)cmdlet).ShouldProcess(dataObjectName, Resources.GetFormattedString("HubUrlChangeConfirmation", newHubUri.ToString()));
			if (flag && doNotUnpublishAllPackages)
			{
				flag = ((Cmdlet)cmdlet).ShouldProcess(dataObjectName, Resources.GetString("NoUnpublishAllConfirmation"));
			}
		}
		return flag;
	}
}
