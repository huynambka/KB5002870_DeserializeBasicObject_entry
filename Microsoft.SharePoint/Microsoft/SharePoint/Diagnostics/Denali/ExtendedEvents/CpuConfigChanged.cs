using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002834 RID: 10292
	internal sealed class CpuConfigChanged : SqlDenaliExtendedEvent
	{
		// Token: 0x170075A9 RID: 30121
		// (get) Token: 0x06018559 RID: 99673 RVA: 0x00923E9F File Offset: 0x0092209F
		// (set) Token: 0x0601855A RID: 99674 RVA: 0x00923EA7 File Offset: 0x009220A7
		public ulong OldCpuMask { get; set; }

		// Token: 0x170075AA RID: 30122
		// (get) Token: 0x0601855B RID: 99675 RVA: 0x00923EB0 File Offset: 0x009220B0
		// (set) Token: 0x0601855C RID: 99676 RVA: 0x00923EB8 File Offset: 0x009220B8
		public ulong NewCpuMask { get; set; }

		// Token: 0x170075AB RID: 30123
		// (get) Token: 0x0601855D RID: 99677 RVA: 0x00923EC1 File Offset: 0x009220C1
		// (set) Token: 0x0601855E RID: 99678 RVA: 0x00923EC9 File Offset: 0x009220C9
		public ushort CpuGroup { get; set; }

		// Token: 0x170075AC RID: 30124
		// (get) Token: 0x0601855F RID: 99679 RVA: 0x00923ED2 File Offset: 0x009220D2
		public override string EventName
		{
			get
			{
				return "sqlos.cpu_config_changed";
			}
		}

		// Token: 0x06018560 RID: 99680 RVA: 0x00923EDC File Offset: 0x009220DC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.OldCpuMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NewCpuMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CpuGroup = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
