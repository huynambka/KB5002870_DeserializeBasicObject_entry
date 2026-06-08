using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

internal abstract class SearchServiceAction : SPAction
{
	protected SearchService SearchService => (((SPAction)this).SPSequence as SearchServiceSequence).SearchService;

	public override void Rollback()
	{
	}

	public override void Commit()
	{
	}
}
