using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.1.0", FromBuild = "12.0.0.4518", ToBuild = "13.0.1616.1000")]
internal class MajorVersionChangeIisSitePathFixUp : SPIisWebSiteWssAction
{
	public override string Description => "Fix the virtual directories to point to the latest version setup path.";

	public override void Upgrade()
	{
		bool flag = base.WebApplication is SPAdministrationWebApplication;
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPUpgradeAssistant.MajorIisWebSiteFixUp(base.IisWebSite.InstanceId, flag);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (administrationOperation.DoMajorIisWebSiteFixUp(base.IisWebSite.InstanceId, flag))
		{
			return;
		}
		throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoMajorIisWebSiteFixUp {0} failed.", new object[1] { base.IisWebSite.InstanceId }));
	}
}
