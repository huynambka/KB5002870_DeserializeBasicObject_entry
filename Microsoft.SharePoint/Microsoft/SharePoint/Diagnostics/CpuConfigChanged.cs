using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ACC RID: 10956
	internal sealed class CpuConfigChanged : SqlExtendedEvent
	{
		// Token: 0x1700844E RID: 33870
		// (get) Token: 0x0601A4FC RID: 107772 RVA: 0x00945A23 File Offset: 0x00943C23
		// (set) Token: 0x0601A4FD RID: 107773 RVA: 0x00945A2B File Offset: 0x00943C2B
		public ulong OldCpuMask { get; set; }

		// Token: 0x1700844F RID: 33871
		// (get) Token: 0x0601A4FE RID: 107774 RVA: 0x00945A34 File Offset: 0x00943C34
		// (set) Token: 0x0601A4FF RID: 107775 RVA: 0x00945A3C File Offset: 0x00943C3C
		public ulong NewCpuMask { get; set; }

		// Token: 0x17008450 RID: 33872
		// (get) Token: 0x0601A500 RID: 107776 RVA: 0x00945A45 File Offset: 0x00943C45
		// (set) Token: 0x0601A501 RID: 107777 RVA: 0x00945A4D File Offset: 0x00943C4D
		public ushort CpuGroup { get; set; }

		// Token: 0x17008451 RID: 33873
		// (get) Token: 0x0601A502 RID: 107778 RVA: 0x00945A56 File Offset: 0x00943C56
		public override string EventName
		{
			get
			{
				return "sqlos.cpu_config_changed";
			}
		}

		// Token: 0x0601A503 RID: 107779 RVA: 0x00945A60 File Offset: 0x00943C60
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
