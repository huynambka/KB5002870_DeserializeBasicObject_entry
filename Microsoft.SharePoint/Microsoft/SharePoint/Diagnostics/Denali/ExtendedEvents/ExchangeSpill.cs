using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002903 RID: 10499
	internal sealed class ExchangeSpill : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A8A RID: 31370
		// (get) Token: 0x06018FEA RID: 102378 RVA: 0x0092F32F File Offset: 0x0092D52F
		// (set) Token: 0x06018FEB RID: 102379 RVA: 0x0092F337 File Offset: 0x0092D537
		public uint QueryOperationNodeId { get; set; }

		// Token: 0x17007A8B RID: 31371
		// (get) Token: 0x06018FEC RID: 102380 RVA: 0x0092F340 File Offset: 0x0092D540
		// (set) Token: 0x06018FED RID: 102381 RVA: 0x0092F348 File Offset: 0x0092D548
		public SqlserverEventOpcode Opcode { get; set; }

		// Token: 0x17007A8C RID: 31372
		// (get) Token: 0x06018FEE RID: 102382 RVA: 0x0092F351 File Offset: 0x0092D551
		public override string EventName
		{
			get
			{
				return "sqlserver.exchange_spill";
			}
		}

		// Token: 0x06018FEF RID: 102383 RVA: 0x0092F358 File Offset: 0x0092D558
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.QueryOperationNodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Opcode = (SqlserverEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
