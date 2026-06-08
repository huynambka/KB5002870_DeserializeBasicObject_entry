using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet("Export", "SPMetadataWebServicePartitionData")]
internal class SPCmdletExportMetadataWebServicePartitionData : SPCmdlet
{
	private string path;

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
	public SwitchParameter NoCompression { get; set; }

	protected override void InternalValidate()
	{
		siteSubscription = Identity.Read();
		metadataServiceProxy = ((SPCmdletPipeBind<MetadataWebServiceApplicationProxy>)ServiceProxy).Read();
		if ((SPPersistedObject)(object)metadataServiceProxy == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorNonexistingServiceApplication")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = metadataServiceProxy;
		Guid rawPartitionId = metadataServiceProxy.GetRawPartitionId(siteSubscription);
		string filePath = Path;
		SwitchParameter noCompression = NoCompression;
		metadataWebServiceApplicationProxy.ExportPartitionData(rawPartitionId, filePath, ((SwitchParameter)(ref noCompression)).IsPresent);
	}
}
