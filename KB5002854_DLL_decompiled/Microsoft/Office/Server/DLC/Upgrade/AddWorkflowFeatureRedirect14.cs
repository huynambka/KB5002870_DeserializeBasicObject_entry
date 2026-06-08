using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[TargetSchemaVersion("13.0.12.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.9999.0")]
internal class AddWorkflowFeatureRedirect14 : AddAssemblyRedirectToWebConfigFiles
{
	public override string Description => "Add assembly version redirect entry for Microsoft.Office.Workflow.Feature";

	internal override string AssemblyName => "Microsoft.Office.Workflow.Feature";

	internal override string OldVersion => "14.0.0.0";

	internal override string NewVersion => "16.0.0.0";

	internal override string ActionGuid => "282CA3DA-439A-4f7d-BCD1-3EF6B3CC4C25";
}
