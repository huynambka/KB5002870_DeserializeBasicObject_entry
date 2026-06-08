using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028C7 RID: 10439
	internal sealed class CpuThresholdExceeded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007994 RID: 31124
		// (get) Token: 0x06018DC2 RID: 101826 RVA: 0x0092CF13 File Offset: 0x0092B113
		// (set) Token: 0x06018DC3 RID: 101827 RVA: 0x0092CF1B File Offset: 0x0092B11B
		public ulong CpuTime { get; set; }

		// Token: 0x17007995 RID: 31125
		// (get) Token: 0x06018DC4 RID: 101828 RVA: 0x0092CF24 File Offset: 0x0092B124
		// (set) Token: 0x06018DC5 RID: 101829 RVA: 0x0092CF2C File Offset: 0x0092B12C
		public short SessionId { get; set; }

		// Token: 0x17007996 RID: 31126
		// (get) Token: 0x06018DC6 RID: 101830 RVA: 0x0092CF35 File Offset: 0x0092B135
		// (set) Token: 0x06018DC7 RID: 101831 RVA: 0x0092CF3D File Offset: 0x0092B13D
		public uint GroupId { get; set; }

		// Token: 0x17007997 RID: 31127
		// (get) Token: 0x06018DC8 RID: 101832 RVA: 0x0092CF46 File Offset: 0x0092B146
		public override string EventName
		{
			get
			{
				return "sqlserver.cpu_threshold_exceeded";
			}
		}

		// Token: 0x06018DC9 RID: 101833 RVA: 0x0092CF50 File Offset: 0x0092B150
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.GroupId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
