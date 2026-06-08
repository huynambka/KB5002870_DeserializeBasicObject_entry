using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003201 RID: 12801
	[TargetSchemaVersion("4.0.18.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4100.1000")]
	internal class RemoveIisWebDavModule : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D8A RID: 40330
		// (get) Token: 0x0601E7F5 RID: 124917 RVA: 0x00A814DF File Offset: 0x00A7F6DF
		public override string Description
		{
			get
			{
				return "Removes the IIS WebDAV module which cannot coexist with SharePoint DAV.";
			}
		}

		// Token: 0x0601E7F6 RID: 124918 RVA: 0x00A814E6 File Offset: 0x00A7F6E6
		public override void Upgrade()
		{
			if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "WebDAVModule"))
			{
				base.Log.InfoTag(2467223U, "Added the entry to remove the WebDAVModule module.");
				base.AppWebConfigModified = true;
			}
		}
	}
}
