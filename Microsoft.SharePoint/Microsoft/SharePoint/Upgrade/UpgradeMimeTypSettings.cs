using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003290 RID: 12944
	[TargetSchemaVersion("16.0.3.0")]
	internal class UpgradeMimeTypSettings : SPWebApplicationAction
	{
		// Token: 0x17009E21 RID: 40481
		// (get) Token: 0x0601E9DC RID: 125404 RVA: 0x00A88930 File Offset: 0x00A86B30
		public override string Description
		{
			get
			{
				return "Update Mimetype setting to reset .ai MIMEtype";
			}
		}

		// Token: 0x0601E9DD RID: 125405 RVA: 0x00A88938 File Offset: 0x00A86B38
		public override void Upgrade()
		{
			using (SPIisMimeMap spiisMimeMap = new SPIisMimeMap())
			{
				spiisMimeMap.Remove(".ai");
				spiisMimeMap.Update();
			}
		}
	}
}
