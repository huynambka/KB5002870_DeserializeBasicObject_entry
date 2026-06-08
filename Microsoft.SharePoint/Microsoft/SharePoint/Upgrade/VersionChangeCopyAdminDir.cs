using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003254 RID: 12884
	[TargetSchemaVersion("4.0.4.0")]
	internal class VersionChangeCopyAdminDir : SPWebServerAction
	{
		// Token: 0x17009DEA RID: 40426
		// (get) Token: 0x0601E92A RID: 125226 RVA: 0x00A86F3B File Offset: 0x00A8513B
		public override string Description
		{
			get
			{
				return "Copy admin files from previous setup directories to the current version of setup directory.";
			}
		}

		// Token: 0x0601E92B RID: 125227 RVA: 0x00A86F44 File Offset: 0x00A85144
		public override void Upgrade()
		{
			base.Log.DebugTag(2458624U, string.Format(CultureInfo.InvariantCulture, "Upgrading _admin directories", new object[0]));
			string genericSetupPath = SPUtility.GetGenericSetupPath3("Template\\admin");
			if (genericSetupPath != null && Directory.Exists(genericSetupPath))
			{
				base.TryCopyDirectory(genericSetupPath, SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH), true, SPProvisioningAssistant.OverwriteSetting.Never);
			}
		}

		// Token: 0x04019387 RID: 103303
		private const string strV3Admin = "Template\\admin";
	}
}
