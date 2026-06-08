using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003288 RID: 12936
	[TargetSchemaVersion("15.0.4.0")]
	internal class SetMaxFileSizeForOneNote : SPWebApplicationAction
	{
		// Token: 0x17009E1A RID: 40474
		// (get) Token: 0x0601E9C5 RID: 125381 RVA: 0x00A88652 File Offset: 0x00A86852
		public override string Description
		{
			get
			{
				return "Set the maximum file size value for OneNote extensions.";
			}
		}

		// Token: 0x0601E9C6 RID: 125382 RVA: 0x00A8865C File Offset: 0x00A8685C
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			wssWebApplication.InitMaxFileSizePerExtension();
			wssWebApplication.Update();
		}
	}
}
