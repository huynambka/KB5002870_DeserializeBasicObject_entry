using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029AB RID: 10667
	internal sealed class Logout : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F3D RID: 32573
		// (get) Token: 0x060199F8 RID: 104952 RVA: 0x0093A012 File Offset: 0x00938212
		// (set) Token: 0x060199F9 RID: 104953 RVA: 0x0093A01A File Offset: 0x0093821A
		public bool IsCached { get; set; }

		// Token: 0x17007F3E RID: 32574
		// (get) Token: 0x060199FA RID: 104954 RVA: 0x0093A023 File Offset: 0x00938223
		// (set) Token: 0x060199FB RID: 104955 RVA: 0x0093A02B File Offset: 0x0093822B
		public bool IsDac { get; set; }

		// Token: 0x17007F3F RID: 32575
		// (get) Token: 0x060199FC RID: 104956 RVA: 0x0093A034 File Offset: 0x00938234
		// (set) Token: 0x060199FD RID: 104957 RVA: 0x0093A03C File Offset: 0x0093823C
		public ulong Duration { get; set; }

		// Token: 0x17007F40 RID: 32576
		// (get) Token: 0x060199FE RID: 104958 RVA: 0x0093A045 File Offset: 0x00938245
		// (set) Token: 0x060199FF RID: 104959 RVA: 0x0093A04D File Offset: 0x0093824D
		public ulong CpuTime { get; set; }

		// Token: 0x17007F41 RID: 32577
		// (get) Token: 0x06019A00 RID: 104960 RVA: 0x0093A056 File Offset: 0x00938256
		// (set) Token: 0x06019A01 RID: 104961 RVA: 0x0093A05E File Offset: 0x0093825E
		public ulong PhysicalReads { get; set; }

		// Token: 0x17007F42 RID: 32578
		// (get) Token: 0x06019A02 RID: 104962 RVA: 0x0093A067 File Offset: 0x00938267
		// (set) Token: 0x06019A03 RID: 104963 RVA: 0x0093A06F File Offset: 0x0093826F
		public ulong LogicalReads { get; set; }

		// Token: 0x17007F43 RID: 32579
		// (get) Token: 0x06019A04 RID: 104964 RVA: 0x0093A078 File Offset: 0x00938278
		// (set) Token: 0x06019A05 RID: 104965 RVA: 0x0093A080 File Offset: 0x00938280
		public ulong Writes { get; set; }

		// Token: 0x17007F44 RID: 32580
		// (get) Token: 0x06019A06 RID: 104966 RVA: 0x0093A089 File Offset: 0x00938289
		public override string EventName
		{
			get
			{
				return "sqlserver.logout";
			}
		}

		// Token: 0x06019A07 RID: 104967 RVA: 0x0093A090 File Offset: 0x00938290
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.IsCached = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsDac = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
