using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Help;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A59 RID: 2649
	internal sealed class InstallHelpCollectionHandler : SPUnattendFarmJoinHandler
	{
		// Token: 0x17001F42 RID: 8002
		// (get) Token: 0x06006E5E RID: 28254 RVA: 0x003397CB File Offset: 0x003379CB
		public override string ExpectKey
		{
			get
			{
				return "InstallHelpCollection";
			}
		}

		// Token: 0x17001F43 RID: 8003
		// (get) Token: 0x06006E5F RID: 28255 RVA: 0x003397D2 File Offset: 0x003379D2
		public override string ExpectValue
		{
			get
			{
				return "true";
			}
		}

		// Token: 0x06006E60 RID: 28256 RVA: 0x003397DC File Offset: 0x003379DC
		protected override void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
		{
			if (HelpCollectionManager.GetHelpSiteCollection() == null)
			{
				Guid guid = Guid.NewGuid();
				ULS.SendTraceTag(4535946U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "Install all HelpCollection, for HC using SpTimer, with guid {0} ", new object[] { guid.ToString("D", CultureInfo.InvariantCulture) });
				string text = "HcInstall_JobDef HC " + guid.ToString();
				new HelpCollectionInstallerJob(text, e.Server)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
			}
		}
	}
}
