using System;
using System.IO;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032E4 RID: 13028
	[TargetSchemaVersion("15.0.2.0")]
	internal class DeleteAppMonitoredFileFolder : SPServerAction
	{
		// Token: 0x17009E7D RID: 40573
		// (get) Token: 0x0601EAD4 RID: 125652 RVA: 0x00A8AC00 File Offset: 0x00A88E00
		public override string Description
		{
			get
			{
				return "Delete the old AppInstallations folder if it exists.";
			}
		}

		// Token: 0x0601EAD5 RID: 125653 RVA: 0x00A8AC08 File Offset: 0x00A88E08
		public override void Upgrade()
		{
			base.Log.InfoTag(2458506U, "Checking for folder.");
			string text = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).TrimEnd(new char[] { '\\' }) + "\\Microsoft\\SharePoint\\AppInstallation";
			if (Directory.Exists(text))
			{
				base.Log.InfoTag(2458507U, "Folder exists; delete it.");
				Directory.Delete(text, true);
				base.Log.InfoTag(2458508U, "Deleted folder.");
				return;
			}
			base.Log.InfoTag(2458509U, "Folder did not exist; nothing to do.");
		}
	}
}
