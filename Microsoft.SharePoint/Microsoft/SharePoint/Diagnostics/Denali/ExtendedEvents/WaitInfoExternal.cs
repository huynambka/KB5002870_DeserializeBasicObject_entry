using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200286C RID: 10348
	internal sealed class WaitInfoExternal : SqlDenaliExtendedEvent
	{
		// Token: 0x17007743 RID: 30531
		// (get) Token: 0x060188C5 RID: 100549 RVA: 0x009279E9 File Offset: 0x00925BE9
		// (set) Token: 0x060188C6 RID: 100550 RVA: 0x009279F1 File Offset: 0x00925BF1
		public SqlosWaitTypes WaitType { get; set; }

		// Token: 0x17007744 RID: 30532
		// (get) Token: 0x060188C7 RID: 100551 RVA: 0x009279FA File Offset: 0x00925BFA
		// (set) Token: 0x060188C8 RID: 100552 RVA: 0x00927A02 File Offset: 0x00925C02
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17007745 RID: 30533
		// (get) Token: 0x060188C9 RID: 100553 RVA: 0x00927A0B File Offset: 0x00925C0B
		// (set) Token: 0x060188CA RID: 100554 RVA: 0x00927A13 File Offset: 0x00925C13
		public ulong Duration { get; set; }

		// Token: 0x17007746 RID: 30534
		// (get) Token: 0x060188CB RID: 100555 RVA: 0x00927A1C File Offset: 0x00925C1C
		public override string EventName
		{
			get
			{
				return "sqlos.wait_info_external";
			}
		}

		// Token: 0x060188CC RID: 100556 RVA: 0x00927A24 File Offset: 0x00925C24
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WaitType = (SqlosWaitTypes)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
