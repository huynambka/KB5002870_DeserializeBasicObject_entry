using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200328A RID: 12938
	[TargetSchemaVersion("15.0.7.0")]
	internal class SetNewMaxFileSize : SPWebApplicationAction
	{
		// Token: 0x17009E1C RID: 40476
		// (get) Token: 0x0601E9CB RID: 125387 RVA: 0x00A886AF File Offset: 0x00A868AF
		public override string Description
		{
			get
			{
				return "Set the new maximum file size value.";
			}
		}

		// Token: 0x0601E9CC RID: 125388 RVA: 0x00A886B8 File Offset: 0x00A868B8
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			wssWebApplication.MaximumFileSize = Math.Max(10240, wssWebApplication.MaximumFileSize);
			wssWebApplication.Update();
		}
	}
}
