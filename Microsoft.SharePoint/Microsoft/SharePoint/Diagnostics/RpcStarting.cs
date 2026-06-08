using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BBB RID: 11195
	internal sealed class RpcStarting : SqlExtendedEvent
	{
		// Token: 0x170089C1 RID: 35265
		// (get) Token: 0x0601B0D1 RID: 110801 RVA: 0x009525BD File Offset: 0x009507BD
		public override string EventName
		{
			get
			{
				return "sqlserver.rpc_starting";
			}
		}

		// Token: 0x0601B0D2 RID: 110802 RVA: 0x009525C4 File Offset: 0x009507C4
		public override void SetData(int id, string value)
		{
		}
	}
}
