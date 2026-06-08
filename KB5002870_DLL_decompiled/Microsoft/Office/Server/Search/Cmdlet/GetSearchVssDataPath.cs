using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchVssDataPath")]
internal sealed class GetSearchVssDataPath : SPGetCmdletBase<VssData>
{
	protected override IEnumerable<VssData> RetrieveDataObjects()
	{
		SPFarm val = DataUtility.ResolveFarm();
		SearchService service = SearchService.GetService(val);
		return service.GetVssData();
	}
}
