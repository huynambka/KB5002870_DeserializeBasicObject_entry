using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Search.Administration;

namespace Microsoft.SharePoint.Search.Cmdlet;

[Cmdlet("Get", "SPSearchService")]
internal sealed class GetSPSearchService : SPGetCmdletBase<SPSearchService>
{
	private SPFarm farm;

	protected override void InternalValidate()
	{
		farm = SPFarm.Local;
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2054));
		}
		base.DataObject = SPSearchService.GetService(farm);
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override IEnumerable<SPSearchService> RetrieveDataObjects()
	{
		return (IEnumerable<SPSearchService>)(object)new SPSearchService[1] { base.DataObject };
	}
}
