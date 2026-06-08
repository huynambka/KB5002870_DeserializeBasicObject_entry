using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet("Get", "SPMetadataServiceApplication")]
internal class SPCmdletGetMetadataService : SPGetCmdletBase<MetadataWebServiceApplication>
{
	private SPMetadataServiceCmdletPipeBind identity;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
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

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<MetadataWebServiceApplication>)Identity).Read();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override IEnumerable<MetadataWebServiceApplication> RetrieveDataObjects()
	{
		IEnumerable<MetadataWebServiceApplication> result = null;
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			Collection<MetadataWebServiceApplication> collection = new Collection<MetadataWebServiceApplication>();
			collection.Add(base.DataObject);
			result = collection;
		}
		return result;
	}
}
