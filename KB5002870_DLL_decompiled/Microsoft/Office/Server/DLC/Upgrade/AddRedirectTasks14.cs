using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[TargetSchemaVersion("13.0.10.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.9999.0")]
internal class AddRedirectTasks14 : AddAssemblyRedirectToWebConfigFiles
{
	public override string Description => "Add assembly version redirect entry for Microsoft.Office.Workflow.Tasks";

	internal override string AssemblyName => "Microsoft.Office.Workflow.Tasks";

	internal override string OldVersion => "14.0.0.0";

	internal override string NewVersion => "16.0.0.0";

	internal override string ActionGuid => "2e7c1877-d70f-4c42-8a77-f8d611bcae85";
}
