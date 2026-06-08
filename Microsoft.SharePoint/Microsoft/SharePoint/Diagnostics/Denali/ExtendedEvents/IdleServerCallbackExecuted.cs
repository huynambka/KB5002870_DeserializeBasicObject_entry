using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200283D RID: 10301
	internal sealed class IdleServerCallbackExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x170075CB RID: 30155
		// (get) Token: 0x060185A6 RID: 99750 RVA: 0x00924379 File Offset: 0x00922579
		// (set) Token: 0x060185A7 RID: 99751 RVA: 0x00924381 File Offset: 0x00922581
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170075CC RID: 30156
		// (get) Token: 0x060185A8 RID: 99752 RVA: 0x0092438A File Offset: 0x0092258A
		// (set) Token: 0x060185A9 RID: 99753 RVA: 0x00924392 File Offset: 0x00922592
		public SqlosWakeUpReason WakeUpReason { get; set; }

		// Token: 0x170075CD RID: 30157
		// (get) Token: 0x060185AA RID: 99754 RVA: 0x0092439B File Offset: 0x0092259B
		// (set) Token: 0x060185AB RID: 99755 RVA: 0x009243A3 File Offset: 0x009225A3
		public uint Interval { get; set; }

		// Token: 0x170075CE RID: 30158
		// (get) Token: 0x060185AC RID: 99756 RVA: 0x009243AC File Offset: 0x009225AC
		public override string EventName
		{
			get
			{
				return "sqlos.idle_server_callback_executed";
			}
		}

		// Token: 0x060185AD RID: 99757 RVA: 0x009243B4 File Offset: 0x009225B4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.WakeUpReason = (SqlosWakeUpReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Interval = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
