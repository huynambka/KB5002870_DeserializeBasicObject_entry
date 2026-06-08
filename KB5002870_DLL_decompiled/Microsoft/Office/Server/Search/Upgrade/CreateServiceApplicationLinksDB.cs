using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal sealed class CreateServiceApplicationLinksDB : SearchServiceApplicationAction
{
	public override void Upgrade()
	{
		_ = base.SearchApplication;
	}
}
