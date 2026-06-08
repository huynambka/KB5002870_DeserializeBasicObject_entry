using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003287 RID: 12935
	[TargetSchemaVersion("15.0.3.0")]
	internal class FixMaxFileSize : SPWebApplicationAction
	{
		// Token: 0x17009E19 RID: 40473
		// (get) Token: 0x0601E9C2 RID: 125378 RVA: 0x00A885FF File Offset: 0x00A867FF
		public override string Description
		{
			get
			{
				return "Set the maximum file size value if not at allowed max/min.";
			}
		}

		// Token: 0x0601E9C3 RID: 125379 RVA: 0x00A88608 File Offset: 0x00A86808
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			wssWebApplication.MaximumFileSize = Math.Min(2047, wssWebApplication.MaximumFileSize);
			wssWebApplication.MaximumFileSize = Math.Max(0, wssWebApplication.MaximumFileSize);
			wssWebApplication.Update();
		}
	}
}
