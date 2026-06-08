using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003286 RID: 12934
	[TargetSchemaVersion("15.0.2.0")]
	internal class RemoveO14DefaultClientCallableServerStubLibraries : SPWebApplicationAction
	{
		// Token: 0x17009E18 RID: 40472
		// (get) Token: 0x0601E9BF RID: 125375 RVA: 0x00A885C6 File Offset: 0x00A867C6
		public override string Description
		{
			get
			{
				return "Remove Office 14 default client callable server stub libraries.";
			}
		}

		// Token: 0x0601E9C0 RID: 125376 RVA: 0x00A885D0 File Offset: 0x00A867D0
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (wssWebApplication.ClientCallableSettings.RemoveO14DefaultServerStubLibraries())
			{
				wssWebApplication.Update();
			}
		}
	}
}
