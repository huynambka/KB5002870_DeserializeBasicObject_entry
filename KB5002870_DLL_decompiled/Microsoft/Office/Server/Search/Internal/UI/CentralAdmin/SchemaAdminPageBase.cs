using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Internal.UI.CentralAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SchemaAdminPageBase : SearchApplicationAdminPageBase
{
	internal SchemaManager SchemaManager;

	protected bool UseSimpleSchemaUI;

	protected static SearchObjectLevel RequestLevel => SearchObjectLevel.Ssa;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		UseSimpleSchemaUI = false;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication();
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			throw new SearchServiceNotFoundException();
		}
		SearchServiceApplicationProxy proxy = SearchService.Service.GetProxy(searchServiceApplication);
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			throw new SearchServiceNotFoundException();
		}
		SchemaManager = new SchemaManager(proxy, new SearchObjectAccessChecker(), new SearchObjectOwner(SearchObjectLevel.Ssa));
	}

	protected string FormatPageUrl(string url)
	{
		return SearchApplicationAdminPageBase.FormatPageUrl(url, ((SPPersistedObject)base.CurrentSearchApplication).Id);
	}
}
