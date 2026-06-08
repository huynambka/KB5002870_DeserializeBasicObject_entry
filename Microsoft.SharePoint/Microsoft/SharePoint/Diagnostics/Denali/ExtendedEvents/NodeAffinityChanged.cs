using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200284B RID: 10315
	internal sealed class NodeAffinityChanged : SqlDenaliExtendedEvent
	{
		// Token: 0x17007659 RID: 30297
		// (get) Token: 0x060186D0 RID: 100048 RVA: 0x0092582D File Offset: 0x00923A2D
		// (set) Token: 0x060186D1 RID: 100049 RVA: 0x00925835 File Offset: 0x00923A35
		public ushort Id { get; set; }

		// Token: 0x1700765A RID: 30298
		// (get) Token: 0x060186D2 RID: 100050 RVA: 0x0092583E File Offset: 0x00923A3E
		// (set) Token: 0x060186D3 RID: 100051 RVA: 0x00925846 File Offset: 0x00923A46
		public ulong OldAffinityMask { get; set; }

		// Token: 0x1700765B RID: 30299
		// (get) Token: 0x060186D4 RID: 100052 RVA: 0x0092584F File Offset: 0x00923A4F
		// (set) Token: 0x060186D5 RID: 100053 RVA: 0x00925857 File Offset: 0x00923A57
		public ulong NewAffinityMask { get; set; }

		// Token: 0x1700765C RID: 30300
		// (get) Token: 0x060186D6 RID: 100054 RVA: 0x00925860 File Offset: 0x00923A60
		public override string EventName
		{
			get
			{
				return "sqlos.node_affinity_changed";
			}
		}

		// Token: 0x060186D7 RID: 100055 RVA: 0x00925868 File Offset: 0x00923A68
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.OldAffinityMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.NewAffinityMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
