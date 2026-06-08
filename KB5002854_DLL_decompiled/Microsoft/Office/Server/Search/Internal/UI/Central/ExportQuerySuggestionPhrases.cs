using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Internal.UI.Central;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ExportQuerySuggestionPhrases : SearchApplicationAdminPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		RankingManager rankingManager = new Ranking(GetCurrentSearchApplication(cached: false), RankingFilter.Administration, new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty));
		ExportQuerySuggestionPhrasesHelper exportQuerySuggestionPhrasesHelper = new ExportQuerySuggestionPhrasesHelper(rankingManager);
		exportQuerySuggestionPhrasesHelper.DoExport(((Control)(object)this).Page.Request, ((Control)(object)this).Page.Response);
	}
}
