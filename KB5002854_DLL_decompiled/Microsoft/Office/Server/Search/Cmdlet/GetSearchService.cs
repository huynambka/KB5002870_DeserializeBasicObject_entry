using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchService")]
internal sealed class GetSearchService : SPGetCmdletBase<SearchService>
{
	private SPFarm farm;

	protected override void InternalValidate()
	{
		farm = DataUtility.ResolveFarm();
		base.DataObject = SearchService.GetService(farm);
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override IEnumerable<SearchService> RetrieveDataObjects()
	{
		SearchService service = SearchService.GetService(farm);
		return (IEnumerable<SearchService>)(object)new SearchService[1] { service };
	}
}
