using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003256 RID: 12886
	[TargetSchemaVersion("4.0.6.0")]
	internal class RemoveApplicationsAndOperationsAdminPages : SPWebServerAction
	{
		// Token: 0x17009DEC RID: 40428
		// (get) Token: 0x0601E930 RID: 125232 RVA: 0x00A8702B File Offset: 0x00A8522B
		public override string Description
		{
			get
			{
				return "Remove the application management and operations pages from the admin pages directory.";
			}
		}

		// Token: 0x0601E931 RID: 125233 RVA: 0x00A87034 File Offset: 0x00A85234
		public override void Upgrade()
		{
			string[] array = new string[] { "applications.aspx", "operations.aspx" };
			string rootSetupPath = SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH);
			foreach (string text in array)
			{
				string text2 = Path.Combine(rootSetupPath, text);
				if (File.Exists(text2))
				{
					base.TryDeleteFile(text2);
					base.Log.DebugTag(2458627U, string.Format(CultureInfo.InvariantCulture, "Deleted obsolete admin page '{0}'.", new object[] { text2 }));
				}
				else
				{
					base.Log.DebugTag(2458628U, string.Format(CultureInfo.InvariantCulture, "Unable to find obsolete admin page '{0}'.  Skipping.", new object[] { text2 }));
				}
			}
		}
	}
}
