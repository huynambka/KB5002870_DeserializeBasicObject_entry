using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SharedQueryManager
{
	private const string SharedQdraKeySuffix = "_Shared_QDRA";

	private QueryManager _Qdra;

	public QueryManager QueryManager => _Qdra;

	public static SharedQueryManager GetInstance(Page CurrentPage)
	{
		return GetInstance(CurrentPage, QueryId.Query1);
	}

	public static SharedQueryManager GetInstance(Page CurrentPage, QueryId queryId)
	{
		if (CurrentPage == null || CurrentPage.Items == null)
		{
			return null;
		}
		string key = CurrentPage.UniqueID + "_Shared_QDRA" + queryId;
		SharedQueryManager sharedQueryManager = null;
		if (CurrentPage.Items.Contains(key))
		{
			sharedQueryManager = CurrentPage.Items[key] as SharedQueryManager;
		}
		if (sharedQueryManager == null)
		{
			sharedQueryManager = new SharedQueryManager();
			CurrentPage.Items[key] = sharedQueryManager;
		}
		return sharedQueryManager;
	}

	private SharedQueryManager()
	{
		_Qdra = new QueryManager();
	}
}
