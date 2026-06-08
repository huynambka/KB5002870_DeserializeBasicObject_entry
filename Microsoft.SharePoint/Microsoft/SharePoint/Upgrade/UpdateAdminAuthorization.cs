using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003255 RID: 12885
	[TargetSchemaVersion("4.0.5.0")]
	internal class UpdateAdminAuthorization : SPWebServerAction
	{
		// Token: 0x17009DEB RID: 40427
		// (get) Token: 0x0601E92D RID: 125229 RVA: 0x00A86FA7 File Offset: 0x00A851A7
		public override string Description
		{
			get
			{
				return "Update the autorization section of the _admin and _vti_adm web.config";
			}
		}

		// Token: 0x0601E92E RID: 125230 RVA: 0x00A86FB0 File Offset: 0x00A851B0
		public override void Upgrade()
		{
			string genericSetupPath = SPUtility.GetGenericSetupPath3("Template\\admin\\web.config");
			if (genericSetupPath != null && File.Exists(genericSetupPath))
			{
				base.Log.DebugTag(2458625U, string.Format(CultureInfo.InvariantCulture, "Updating the _admin and _vti_adm web.config authorization sections", new object[0]));
				SPAdministrationWebApplication.UpdateAdminWebConfigAuthorization();
				return;
			}
			base.Log.DebugTag(2458626U, string.Format(CultureInfo.InvariantCulture, "The central admin web.config does not exist on this server, so no update is necessary.", new object[0]));
		}

		// Token: 0x04019388 RID: 103304
		private const string strV3AdminWebConfig = "Template\\admin\\web.config";
	}
}
