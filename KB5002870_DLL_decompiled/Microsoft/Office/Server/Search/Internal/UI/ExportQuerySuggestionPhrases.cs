using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ExportQuerySuggestionPhrases : SearchObjectAdminPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		RankingManager rankingManager = new RemoteRanking((SearchServiceApplicationProxy)_SearchApplication, _PageOwner, RankingFilter.Administration);
		ExportQuerySuggestionPhrasesHelper exportQuerySuggestionPhrasesHelper = new ExportQuerySuggestionPhrasesHelper(rankingManager);
		exportQuerySuggestionPhrasesHelper.DoExport(((Control)(object)this).Page.Request, ((Control)(object)this).Page.Response);
	}
}
