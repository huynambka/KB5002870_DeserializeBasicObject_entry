using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200286B RID: 10347
	internal sealed class WaitInfo : SqlDenaliExtendedEvent
	{
		// Token: 0x1700773E RID: 30526
		// (get) Token: 0x060188BA RID: 100538 RVA: 0x00927929 File Offset: 0x00925B29
		// (set) Token: 0x060188BB RID: 100539 RVA: 0x00927931 File Offset: 0x00925B31
		public SqlosWaitTypes WaitType { get; set; }

		// Token: 0x1700773F RID: 30527
		// (get) Token: 0x060188BC RID: 100540 RVA: 0x0092793A File Offset: 0x00925B3A
		// (set) Token: 0x060188BD RID: 100541 RVA: 0x00927942 File Offset: 0x00925B42
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17007740 RID: 30528
		// (get) Token: 0x060188BE RID: 100542 RVA: 0x0092794B File Offset: 0x00925B4B
		// (set) Token: 0x060188BF RID: 100543 RVA: 0x00927953 File Offset: 0x00925B53
		public ulong Duration { get; set; }

		// Token: 0x17007741 RID: 30529
		// (get) Token: 0x060188C0 RID: 100544 RVA: 0x0092795C File Offset: 0x00925B5C
		// (set) Token: 0x060188C1 RID: 100545 RVA: 0x00927964 File Offset: 0x00925B64
		public ulong SignalDuration { get; set; }

		// Token: 0x17007742 RID: 30530
		// (get) Token: 0x060188C2 RID: 100546 RVA: 0x0092796D File Offset: 0x00925B6D
		public override string EventName
		{
			get
			{
				return "sqlos.wait_info";
			}
		}

		// Token: 0x060188C3 RID: 100547 RVA: 0x00927974 File Offset: 0x00925B74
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
			case 3:
				this.SignalDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
