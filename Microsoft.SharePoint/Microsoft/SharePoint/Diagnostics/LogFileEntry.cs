using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002C1C RID: 11292
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class LogFileEntry
	{
		// Token: 0x17008A5A RID: 35418
		// (get) Token: 0x0601B3DB RID: 111579 RVA: 0x0095C3A9 File Offset: 0x0095A5A9
		// (set) Token: 0x0601B3DC RID: 111580 RVA: 0x0095C3B1 File Offset: 0x0095A5B1
		public DateTime Timestamp { get; set; }

		// Token: 0x17008A5B RID: 35419
		// (get) Token: 0x0601B3DD RID: 111581 RVA: 0x0095C3BA File Offset: 0x0095A5BA
		// (set) Token: 0x0601B3DE RID: 111582 RVA: 0x0095C3C2 File Offset: 0x0095A5C2
		public bool Continuation { get; set; }

		// Token: 0x17008A5C RID: 35420
		// (get) Token: 0x0601B3DF RID: 111583 RVA: 0x0095C3CB File Offset: 0x0095A5CB
		// (set) Token: 0x0601B3E0 RID: 111584 RVA: 0x0095C3D3 File Offset: 0x0095A5D3
		public string Process { get; set; }

		// Token: 0x17008A5D RID: 35421
		// (get) Token: 0x0601B3E1 RID: 111585 RVA: 0x0095C3DC File Offset: 0x0095A5DC
		// (set) Token: 0x0601B3E2 RID: 111586 RVA: 0x0095C3E4 File Offset: 0x0095A5E4
		public uint ThreadID { get; set; }

		// Token: 0x17008A5E RID: 35422
		// (get) Token: 0x0601B3E3 RID: 111587 RVA: 0x0095C3ED File Offset: 0x0095A5ED
		// (set) Token: 0x0601B3E4 RID: 111588 RVA: 0x0095C3F5 File Offset: 0x0095A5F5
		public string Area { get; set; }

		// Token: 0x17008A5F RID: 35423
		// (get) Token: 0x0601B3E5 RID: 111589 RVA: 0x0095C3FE File Offset: 0x0095A5FE
		// (set) Token: 0x0601B3E6 RID: 111590 RVA: 0x0095C406 File Offset: 0x0095A606
		public string Category { get; set; }

		// Token: 0x17008A60 RID: 35424
		// (get) Token: 0x0601B3E7 RID: 111591 RVA: 0x0095C40F File Offset: 0x0095A60F
		// (set) Token: 0x0601B3E8 RID: 111592 RVA: 0x0095C417 File Offset: 0x0095A617
		public string EventID { get; set; }

		// Token: 0x17008A61 RID: 35425
		// (get) Token: 0x0601B3E9 RID: 111593 RVA: 0x0095C420 File Offset: 0x0095A620
		// (set) Token: 0x0601B3EA RID: 111594 RVA: 0x0095C428 File Offset: 0x0095A628
		public string Level { get; set; }

		// Token: 0x17008A62 RID: 35426
		// (get) Token: 0x0601B3EB RID: 111595 RVA: 0x0095C431 File Offset: 0x0095A631
		// (set) Token: 0x0601B3EC RID: 111596 RVA: 0x0095C439 File Offset: 0x0095A639
		public string Message { get; set; }

		// Token: 0x17008A63 RID: 35427
		// (get) Token: 0x0601B3ED RID: 111597 RVA: 0x0095C442 File Offset: 0x0095A642
		// (set) Token: 0x0601B3EE RID: 111598 RVA: 0x0095C44A File Offset: 0x0095A64A
		public Guid Correlation { get; set; }

		// Token: 0x17008A64 RID: 35428
		// (get) Token: 0x0601B3EF RID: 111599 RVA: 0x0095C453 File Offset: 0x0095A653
		// (set) Token: 0x0601B3F0 RID: 111600 RVA: 0x0095C45B File Offset: 0x0095A65B
		public Dictionary<string, string> Context { get; internal set; }

		// Token: 0x0601B3F1 RID: 111601 RVA: 0x0095C464 File Offset: 0x0095A664
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0:MM/dd/yyyy HH:mm:ss.ff}{1}\t{2,-40}\t0x{3:X4}\t{4,-30}\t{5,-30}\t{6}\t{7,-8}\t{8}\t{9}", new object[]
			{
				this.Timestamp,
				this.Continuation ? "*" : "",
				this.Process,
				this.ThreadID,
				this.Area,
				this.Category,
				this.EventID,
				this.Level,
				this.Message,
				(this.Correlation == Guid.Empty) ? "" : this.Correlation.ToString()
			});
		}
	}
}
