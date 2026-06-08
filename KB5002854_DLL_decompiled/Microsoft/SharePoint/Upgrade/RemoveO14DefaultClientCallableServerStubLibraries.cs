using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class RemoveO14DefaultClientCallableServerStubLibraries : SPWebApplicationAction
{
	public override string Description => "Remove Office 14 default client callable server stub libraries.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (wssWebApplication.ClientCallableSettings.RemoveO14DefaultServerStubLibraries())
		{
			wssWebApplication.Update();
		}
	}
}
