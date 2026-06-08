using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003253 RID: 12883
	[TargetSchemaVersion("4.0.3.0")]
	internal class VersionChangeCopyLayoutsImagesDir : SPWebServerAction
	{
		// Token: 0x17009DE9 RID: 40425
		// (get) Token: 0x0601E927 RID: 125223 RVA: 0x00A86E07 File Offset: 0x00A85007
		public override string Description
		{
			get
			{
				return "Copy layouts and images files from previous setup directories to the current version of setup directory.";
			}
		}

		// Token: 0x0601E928 RID: 125224 RVA: 0x00A86E10 File Offset: 0x00A85010
		public override void Upgrade()
		{
			base.Log.DebugTag(2458592U, string.Format(CultureInfo.InvariantCulture, "Upgrading layouts, images and controltemplates directories", new object[0]));
			base.Log.InfoTag(2458593U, string.Format(CultureInfo.InvariantCulture, "Caution: Upgrade is copying custom files in from the previous version of _layouts images and controltemplates directories into the new installation path. If you update any software which updates files in these directory of the old version of Microsoft SharePoint Foundation after you upgrade, you must manually recopy the updated files from the old version of Microsoft SharePoint Foundation into the new installation path.", new object[0]));
			string genericSetupPath = SPUtility.GetGenericSetupPath3("Template\\layouts");
			string genericSetupPath2 = SPUtility.GetGenericSetupPath3("Template\\images");
			string genericSetupPath3 = SPUtility.GetGenericSetupPath3("Template\\controltemplates");
			base.Log.DebugTag(2458594U, string.Format(CultureInfo.InvariantCulture, "strOldLayoutsPath = {0}", new object[] { genericSetupPath }));
			base.Log.DebugTag(2458595U, string.Format(CultureInfo.InvariantCulture, "strOldImagesPath = {0}", new object[] { genericSetupPath2 }));
			if (genericSetupPath2 != null && Directory.Exists(genericSetupPath2))
			{
				base.TryCopyDirectory(genericSetupPath2, SPUtility.GetImagesSetupPath(), true, SPProvisioningAssistant.OverwriteSetting.Never);
			}
			if (genericSetupPath != null && Directory.Exists(genericSetupPath))
			{
				base.TryCopyDirectory(genericSetupPath, SPUtility.GetLayoutsSetupPath(), true, SPProvisioningAssistant.OverwriteSetting.Never);
			}
			if (genericSetupPath3 != null && Directory.Exists(genericSetupPath3))
			{
				base.TryCopyDirectory(genericSetupPath3, SPUtility.GetVersionedGenericSetupPath("Template\\controltemplates", 15), true, SPProvisioningAssistant.OverwriteSetting.Never);
			}
		}

		// Token: 0x04019384 RID: 103300
		private const string strSubPathLayouts = "Template\\layouts";

		// Token: 0x04019385 RID: 103301
		private const string strSubPathImages = "Template\\images";

		// Token: 0x04019386 RID: 103302
		private const string strSubPathControlTemplates = "Template\\controltemplates";
	}
}
