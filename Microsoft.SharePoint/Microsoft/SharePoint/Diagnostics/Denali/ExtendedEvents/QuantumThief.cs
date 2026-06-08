using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002855 RID: 10325
	internal sealed class QuantumThief : SqlDenaliExtendedEvent
	{
		// Token: 0x17007688 RID: 30344
		// (get) Token: 0x06018738 RID: 100152 RVA: 0x00925EBD File Offset: 0x009240BD
		// (set) Token: 0x06018739 RID: 100153 RVA: 0x00925EC5 File Offset: 0x009240C5
		public string TaskAddress { get; set; }

		// Token: 0x17007689 RID: 30345
		// (get) Token: 0x0601873A RID: 100154 RVA: 0x00925ECE File Offset: 0x009240CE
		// (set) Token: 0x0601873B RID: 100155 RVA: 0x00925ED6 File Offset: 0x009240D6
		public string WorkerAddress { get; set; }

		// Token: 0x1700768A RID: 30346
		// (get) Token: 0x0601873C RID: 100156 RVA: 0x00925EDF File Offset: 0x009240DF
		// (set) Token: 0x0601873D RID: 100157 RVA: 0x00925EE7 File Offset: 0x009240E7
		public ulong QuantumTime { get; set; }

		// Token: 0x1700768B RID: 30347
		// (get) Token: 0x0601873E RID: 100158 RVA: 0x00925EF0 File Offset: 0x009240F0
		// (set) Token: 0x0601873F RID: 100159 RVA: 0x00925EF8 File Offset: 0x009240F8
		public long KernelTime { get; set; }

		// Token: 0x1700768C RID: 30348
		// (get) Token: 0x06018740 RID: 100160 RVA: 0x00925F01 File Offset: 0x00924101
		// (set) Token: 0x06018741 RID: 100161 RVA: 0x00925F09 File Offset: 0x00924109
		public long UserTime { get; set; }

		// Token: 0x1700768D RID: 30349
		// (get) Token: 0x06018742 RID: 100162 RVA: 0x00925F12 File Offset: 0x00924112
		// (set) Token: 0x06018743 RID: 100163 RVA: 0x00925F1A File Offset: 0x0092411A
		public int IdlePercentage { get; set; }

		// Token: 0x1700768E RID: 30350
		// (get) Token: 0x06018744 RID: 100164 RVA: 0x00925F23 File Offset: 0x00924123
		// (set) Token: 0x06018745 RID: 100165 RVA: 0x00925F2B File Offset: 0x0092412B
		public bool IsPaging { get; set; }

		// Token: 0x1700768F RID: 30351
		// (get) Token: 0x06018746 RID: 100166 RVA: 0x00925F34 File Offset: 0x00924134
		public override string EventName
		{
			get
			{
				return "sqlos.quantum_thief";
			}
		}

		// Token: 0x06018747 RID: 100167 RVA: 0x00925F3C File Offset: 0x0092413C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TaskAddress = value;
				return;
			case 1:
				this.WorkerAddress = value;
				return;
			case 2:
				this.QuantumTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.KernelTime = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.UserTime = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.IdlePercentage = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.IsPaging = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
