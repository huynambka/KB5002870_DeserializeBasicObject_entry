using System;
using System.IO;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032E5 RID: 13029
	[TargetSchemaVersion("15.0.3.0")]
	internal class DeleteAppMonitoredFileFolder2 : SPServerAction
	{
		// Token: 0x17009E7E RID: 40574
		// (get) Token: 0x0601EAD7 RID: 125655 RVA: 0x00A8ACA5 File Offset: 0x00A88EA5
		public override string Description
		{
			get
			{
				return "Delete the old AppInstallations folder again if it exists.";
			}
		}

		// Token: 0x0601EAD8 RID: 125656 RVA: 0x00A8ACAC File Offset: 0x00A88EAC
		public override void Upgrade()
		{
			base.Log.InfoTag(2458510U, "Checking for folder.");
			string text = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).TrimEnd(new char[] { '\\' }) + "\\Microsoft\\SharePoint\\AppInstallation";
			if (Directory.Exists(text))
			{
				base.Log.InfoTag(2458511U, "Folder exists; delete it.");
				Directory.Delete(text, true);
				base.Log.InfoTag(2458512U, "Deleted folder.");
				return;
			}
			base.Log.InfoTag(2458513U, "Folder did not exist; nothing to do.");
		}
	}
}
