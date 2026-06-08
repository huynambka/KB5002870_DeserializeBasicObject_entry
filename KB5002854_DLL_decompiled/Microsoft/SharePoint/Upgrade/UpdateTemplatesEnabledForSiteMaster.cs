using System;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.24.0")]
internal sealed class UpdateTemplatesEnabledForSiteMaster : SPWebServiceAction
{
	private static readonly Guid enableRedirectSiteTemplateKillSwitch = new Guid("C49E916B-82D6-4A38-AB09-2058948D20B8");

	public override string Description => "Upgrade action to add REDIRECTSITE#0 into TemplatesEnabledForSiteMaster ";

	public override void Upgrade()
	{
	}
}
