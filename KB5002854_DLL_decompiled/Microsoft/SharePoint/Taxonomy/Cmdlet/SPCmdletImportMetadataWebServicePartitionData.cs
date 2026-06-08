using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet("Import", "SPMetadataWebServicePartitionData")]
internal class SPCmdletImportMetadataWebServicePartitionData : SPCmdlet
{
	private bool passThrough;

	private string path;

	private Guid? targetDBId;

	private SPSiteSubscription siteSubscription;

	private SPSiteSubscriptionPipeBind identity;

	private MetadataWebServiceApplicationProxy metadataServiceProxy;

	private SPMetadataServiceProxyCmdletPipeBind serviceProxyBind;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	[ValidateNotNull]
	public SPSiteSubscriptionPipeBind Identity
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

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public string Path
	{
		get
		{
			return path;
		}
		set
		{
			path = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPMetadataServiceProxyCmdletPipeBind ServiceProxy
	{
		get
		{
			return serviceProxyBind;
		}
		set
		{
			serviceProxyBind = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter ToServiceDatabase { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateNotNull]
	public SPContentDatabasePipeBind ToContentDatabase { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter NoCompression { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public SwitchParameter OverwriteExisting
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(passThrough);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			passThrough = SwitchParameter.op_Implicit(value);
		}
	}

	protected override void InternalValidate()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		siteSubscription = Identity.Read();
		metadataServiceProxy = ((SPCmdletPipeBind<MetadataWebServiceApplicationProxy>)serviceProxyBind).Read();
		if ((SPPersistedObject)(object)metadataServiceProxy == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorNonexistingServiceApplication")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (ToContentDatabase != null)
		{
			SwitchParameter toServiceDatabase = ToServiceDatabase;
			if (((SwitchParameter)(ref toServiceDatabase)).IsPresent)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorCmdletSpecifiedBothDatabaseParams")), (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			SPContentDatabase val = ToContentDatabase.Read();
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorCmdletCannotFindContentDatabase")), (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			else
			{
				targetDBId = ((SPPersistedObject)val).Id;
			}
		}
		else
		{
			SwitchParameter toServiceDatabase2 = ToServiceDatabase;
			if (((SwitchParameter)(ref toServiceDatabase2)).IsPresent)
			{
				targetDBId = Guid.Empty;
			}
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (targetDBId.HasValue)
		{
			MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = metadataServiceProxy;
			Guid value = targetDBId.Value;
			Guid rawPartitionId = metadataServiceProxy.GetRawPartitionId(siteSubscription);
			string filePath = Path;
			SwitchParameter overwriteExisting = OverwriteExisting;
			bool overwriteExistingData = ((SwitchParameter)(ref overwriteExisting)).ToBool();
			SwitchParameter noCompression = NoCompression;
			metadataWebServiceApplicationProxy.ImportPartitionDataToDatabase(value, rawPartitionId, filePath, overwriteExistingData, ((SwitchParameter)(ref noCompression)).IsPresent);
		}
		else
		{
			MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy2 = metadataServiceProxy;
			Guid rawPartitionId2 = metadataServiceProxy.GetRawPartitionId(siteSubscription);
			string filePath2 = Path;
			SwitchParameter overwriteExisting2 = OverwriteExisting;
			bool overwriteExistingData2 = ((SwitchParameter)(ref overwriteExisting2)).ToBool();
			SwitchParameter noCompression2 = NoCompression;
			metadataWebServiceApplicationProxy2.ImportPartitionData(rawPartitionId2, filePath2, overwriteExistingData2, ((SwitchParameter)(ref noCompression2)).IsPresent);
		}
	}
}
