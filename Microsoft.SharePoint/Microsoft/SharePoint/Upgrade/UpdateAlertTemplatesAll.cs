using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200326B RID: 12907
	[TargetSchemaVersion("16.0.8.0")]
	internal class UpdateAlertTemplatesAll : SPWebServiceAction
	{
		// Token: 0x17009E01 RID: 40449
		// (get) Token: 0x0601E970 RID: 125296 RVA: 0x00A879A9 File Offset: 0x00A85BA9
		public override string Description
		{
			get
			{
				return "UpdateAlertTemplatesAll:: overiden by version 16.0.9.0 - AlertTemplatesUpdate";
			}
		}

		// Token: 0x0601E971 RID: 125297 RVA: 0x00A879B0 File Offset: 0x00A85BB0
		public override void Upgrade()
		{
		}
	}
}
