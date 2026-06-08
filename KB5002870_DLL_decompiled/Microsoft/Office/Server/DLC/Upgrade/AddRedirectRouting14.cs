using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[TargetSchemaVersion("13.0.9.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.9999.0")]
internal class AddRedirectRouting14 : AddAssemblyRedirectToWebConfigFiles
{
	public override string Description => "Add assembly version redirect entry for Microsoft.Office.Workflow.Routing";

	internal override string AssemblyName => "Microsoft.Office.Workflow.Routing";

	internal override string OldVersion => "14.0.0.0";

	internal override string NewVersion => "16.0.0.0";

	internal override string ActionGuid => "35dee521-70fb-4aba-b716-96c9607eded5";
}
