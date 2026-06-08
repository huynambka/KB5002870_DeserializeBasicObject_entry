using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[TargetSchemaVersion("13.0.11.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.9999.0")]
internal class AddPolicyRedirect14 : AddAssemblyRedirectToWebConfigFiles
{
	public override string Description => "Add assembly version redirect entry for Microsoft.Office.Policy";

	internal override string AssemblyName => "Microsoft.Office.Policy";

	internal override string OldVersion => "14.0.0.0";

	internal override string NewVersion => "16.0.0.0";

	internal override string ActionGuid => "6EFF9BC8-A42A-4839-BE23-DCB11A5D8AF6";
}
