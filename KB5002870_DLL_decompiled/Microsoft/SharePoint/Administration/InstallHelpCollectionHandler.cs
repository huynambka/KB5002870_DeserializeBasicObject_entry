using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Help;

namespace Microsoft.SharePoint.Administration;

internal sealed class InstallHelpCollectionHandler : SPUnattendFarmJoinHandler
{
	public override string ExpectKey => "InstallHelpCollection";

	public override string ExpectValue => "true";

	protected override void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
	{
		if (HelpCollectionManager.GetHelpSiteCollection() == null)
		{
			Guid guid = Guid.NewGuid();
			ULS.SendTraceTag(4535946u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "Install all HelpCollection, for HC using SpTimer, with guid {0} ", guid.ToString("D", CultureInfo.InvariantCulture));
			string jobName = "HcInstall_JobDef HC " + guid.ToString();
			HelpCollectionInstallerJob helpCollectionInstallerJob = new HelpCollectionInstallerJob(jobName, e.Server);
			helpCollectionInstallerJob.Schedule = new SPOneTimeSchedule(DateTime.Now);
			helpCollectionInstallerJob.Update();
		}
	}
}
