using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SearchServicePipeBind : SPCmdletPipeBind<SearchService>
{
	private SearchService pipedObject;

	public SearchServicePipeBind(string inputString)
	{
	}

	public SearchServicePipeBind(SearchService inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SearchService searchService)
	{
		pipedObject = searchService;
	}

	public override SearchService Read()
	{
		if ((SPPersistedObject)(object)pipedObject != (SPPersistedObject)null)
		{
			object obj = ((SPPersistedObject)pipedObject).Clone();
			return (SearchService)((obj is SearchService) ? obj : null);
		}
		SPFarm val = DataUtility.ResolveFarm();
		return SearchService.GetService(val);
	}
}
