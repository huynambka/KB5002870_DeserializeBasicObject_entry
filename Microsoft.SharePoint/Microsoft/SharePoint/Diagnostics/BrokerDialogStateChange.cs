using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AFF RID: 11007
	internal sealed class BrokerDialogStateChange : SqlExtendedEvent
	{
		// Token: 0x170085A9 RID: 34217
		// (get) Token: 0x0601A7E5 RID: 108517 RVA: 0x00948DBD File Offset: 0x00946FBD
		// (set) Token: 0x0601A7E6 RID: 108518 RVA: 0x00948DC5 File Offset: 0x00946FC5
		public int DatabaseId { get; set; }

		// Token: 0x170085AA RID: 34218
		// (get) Token: 0x0601A7E7 RID: 108519 RVA: 0x00948DCE File Offset: 0x00946FCE
		// (set) Token: 0x0601A7E8 RID: 108520 RVA: 0x00948DD6 File Offset: 0x00946FD6
		public SqlserverBrokerDialogState State { get; set; }

		// Token: 0x170085AB RID: 34219
		// (get) Token: 0x0601A7E9 RID: 108521 RVA: 0x00948DDF File Offset: 0x00946FDF
		// (set) Token: 0x0601A7EA RID: 108522 RVA: 0x00948DE7 File Offset: 0x00946FE7
		public bool IsInitiator { get; set; }

		// Token: 0x170085AC RID: 34220
		// (get) Token: 0x0601A7EB RID: 108523 RVA: 0x00948DF0 File Offset: 0x00946FF0
		// (set) Token: 0x0601A7EC RID: 108524 RVA: 0x00948DF8 File Offset: 0x00946FF8
		public string InitiatorServiceName { get; set; }

		// Token: 0x170085AD RID: 34221
		// (get) Token: 0x0601A7ED RID: 108525 RVA: 0x00948E01 File Offset: 0x00947001
		// (set) Token: 0x0601A7EE RID: 108526 RVA: 0x00948E09 File Offset: 0x00947009
		public string TargetServiceName { get; set; }

		// Token: 0x170085AE RID: 34222
		// (get) Token: 0x0601A7EF RID: 108527 RVA: 0x00948E12 File Offset: 0x00947012
		// (set) Token: 0x0601A7F0 RID: 108528 RVA: 0x00948E1A File Offset: 0x0094701A
		public string InitiatorBrokerInstance { get; set; }

		// Token: 0x170085AF RID: 34223
		// (get) Token: 0x0601A7F1 RID: 108529 RVA: 0x00948E23 File Offset: 0x00947023
		// (set) Token: 0x0601A7F2 RID: 108530 RVA: 0x00948E2B File Offset: 0x0094702B
		public string TargetBrokerInstance { get; set; }

		// Token: 0x170085B0 RID: 34224
		// (get) Token: 0x0601A7F3 RID: 108531 RVA: 0x00948E34 File Offset: 0x00947034
		// (set) Token: 0x0601A7F4 RID: 108532 RVA: 0x00948E3C File Offset: 0x0094703C
		public string ContractName { get; set; }

		// Token: 0x170085B1 RID: 34225
		// (get) Token: 0x0601A7F5 RID: 108533 RVA: 0x00948E45 File Offset: 0x00947045
		// (set) Token: 0x0601A7F6 RID: 108534 RVA: 0x00948E4D File Offset: 0x0094704D
		public Guid DialogId { get; set; }

		// Token: 0x170085B2 RID: 34226
		// (get) Token: 0x0601A7F7 RID: 108535 RVA: 0x00948E56 File Offset: 0x00947056
		// (set) Token: 0x0601A7F8 RID: 108536 RVA: 0x00948E5E File Offset: 0x0094705E
		public Guid DialogHandle { get; set; }

		// Token: 0x170085B3 RID: 34227
		// (get) Token: 0x0601A7F9 RID: 108537 RVA: 0x00948E67 File Offset: 0x00947067
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_dialog_state_change";
			}
		}

		// Token: 0x0601A7FA RID: 108538 RVA: 0x00948E70 File Offset: 0x00947070
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.State = (SqlserverBrokerDialogState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.InitiatorServiceName = value;
				return;
			case 4:
				this.TargetServiceName = value;
				return;
			case 5:
				this.InitiatorBrokerInstance = value;
				return;
			case 6:
				this.TargetBrokerInstance = value;
				return;
			case 7:
				this.ContractName = value;
				return;
			case 8:
				this.DialogId = Guid.Parse(value);
				return;
			case 9:
				this.DialogHandle = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
