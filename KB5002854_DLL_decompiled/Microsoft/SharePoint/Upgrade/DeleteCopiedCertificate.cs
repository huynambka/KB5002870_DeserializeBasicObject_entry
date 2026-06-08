using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal class DeleteCopiedCertificate : SPServerAction
{
	public override string Description => "Delete copied certificate.";

	public override void Upgrade()
	{
		SPFarm local = SPFarm.Local;
		if (local != null)
		{
			SPOdlConfiguration child = local.GetChild<SPOdlConfiguration>();
			if (child != null)
			{
				child.DeleteCopiedCertificate();
			}
		}
	}
}
