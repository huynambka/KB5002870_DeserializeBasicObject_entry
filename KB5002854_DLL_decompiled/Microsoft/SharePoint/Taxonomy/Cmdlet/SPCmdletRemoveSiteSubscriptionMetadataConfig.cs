using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal class SPCmdletRemoveSiteSubscriptionMetadataConfig : SPRemoveCmdletBase<MetadataWebServiceApplicationProxy>
{
	private SPSiteSubscriptionPipeBind identity;

	private SPMetadataServiceProxyCmdletPipeBind serviceProxy;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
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

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPMetadataServiceProxyCmdletPipeBind ServiceProxy
	{
		get
		{
			return serviceProxy;
		}
		set
		{
			serviceProxy = value;
		}
	}

	protected override void InternalValidate()
	{
		if (ServiceProxy != null)
		{
			base.DataObject = ((SPCmdletPipeBind<MetadataWebServiceApplicationProxy>)ServiceProxy).Read();
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void DeleteDataObject()
	{
		Guid rawPartitionId = base.DataObject.GetRawPartitionId(Identity.Read());
		base.DataObject.DeleteServiceSettings(rawPartitionId);
	}
}
