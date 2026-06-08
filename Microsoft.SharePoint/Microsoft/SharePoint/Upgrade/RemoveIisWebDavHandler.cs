using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003202 RID: 12802
	[TargetSchemaVersion("4.0.19.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class RemoveIisWebDavHandler : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D8B RID: 40331
		// (get) Token: 0x0601E7F8 RID: 124920 RVA: 0x00A81523 File Offset: 0x00A7F723
		public override string Description
		{
			get
			{
				return "Removes the IIS WebDAV handler which cannot coexist with SharePoint DAV.";
			}
		}

		// Token: 0x0601E7F9 RID: 124921 RVA: 0x00A8152A File Offset: 0x00A7F72A
		public override void Upgrade()
		{
			if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/handlers", "WebDAV"))
			{
				base.Log.InfoTag(2467224U, "Added the entry to remove the WebDAV handler.");
				base.AppWebConfigModified = true;
			}
		}
	}
}
