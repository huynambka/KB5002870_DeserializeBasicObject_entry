using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032A9 RID: 12969
	[TargetSchemaVersion("16.0.28.0")]
	internal class UpgradeEMLMimeTypSettings : SPWebApplicationAction
	{
		// Token: 0x17009E3A RID: 40506
		// (get) Token: 0x0601EA27 RID: 125479 RVA: 0x00A89047 File Offset: 0x00A87247
		public override string Description
		{
			get
			{
				return "Update Mimetype setting to set .eml MIMEtype to application/eml";
			}
		}

		// Token: 0x0601EA28 RID: 125480 RVA: 0x00A89050 File Offset: 0x00A87250
		public override void Upgrade()
		{
			using (SPIisMimeMap spiisMimeMap = new SPIisMimeMap())
			{
				spiisMimeMap.Add(".eml", "application/eml");
				spiisMimeMap.Update();
			}
		}
	}
}
