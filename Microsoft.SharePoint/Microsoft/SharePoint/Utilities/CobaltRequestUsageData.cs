using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FD9 RID: 8153
	internal class CobaltRequestUsageData
	{
		// Token: 0x17006097 RID: 24727
		// (get) Token: 0x06014178 RID: 82296 RVA: 0x007C7C1E File Offset: 0x007C5E1E
		// (set) Token: 0x06014179 RID: 82297 RVA: 0x007C7C26 File Offset: 0x007C5E26
		public string DocumentPath { get; set; }

		// Token: 0x17006098 RID: 24728
		// (get) Token: 0x0601417A RID: 82298 RVA: 0x007C7C2F File Offset: 0x007C5E2F
		// (set) Token: 0x0601417B RID: 82299 RVA: 0x007C7C37 File Offset: 0x007C5E37
		public Guid ClientCorrelationId { get; set; }

		// Token: 0x17006099 RID: 24729
		// (get) Token: 0x0601417C RID: 82300 RVA: 0x007C7C40 File Offset: 0x007C5E40
		// (set) Token: 0x0601417D RID: 82301 RVA: 0x007C7C48 File Offset: 0x007C5E48
		public long? OriginalFileSize { get; set; }

		// Token: 0x1700609A RID: 24730
		// (get) Token: 0x0601417E RID: 82302 RVA: 0x007C7C51 File Offset: 0x007C5E51
		// (set) Token: 0x0601417F RID: 82303 RVA: 0x007C7C59 File Offset: 0x007C5E59
		public long? FinalFileSize { get; set; }

		// Token: 0x1700609B RID: 24731
		// (get) Token: 0x06014180 RID: 82304 RVA: 0x007C7C62 File Offset: 0x007C5E62
		// (set) Token: 0x06014181 RID: 82305 RVA: 0x007C7C6A File Offset: 0x007C5E6A
		public long? RoundtripMilliseconds { get; set; }

		// Token: 0x1700609C RID: 24732
		// (get) Token: 0x06014182 RID: 82306 RVA: 0x007C7C73 File Offset: 0x007C5E73
		// (set) Token: 0x06014183 RID: 82307 RVA: 0x007C7C7B File Offset: 0x007C5E7B
		public string EventName { get; set; }

		// Token: 0x1700609D RID: 24733
		// (get) Token: 0x06014184 RID: 82308 RVA: 0x007C7C84 File Offset: 0x007C5E84
		// (set) Token: 0x06014185 RID: 82309 RVA: 0x007C7C8C File Offset: 0x007C5E8C
		public byte[] CobaltTelemetry { get; set; }

		// Token: 0x1700609E RID: 24734
		// (get) Token: 0x06014186 RID: 82310 RVA: 0x007C7C95 File Offset: 0x007C5E95
		// (set) Token: 0x06014187 RID: 82311 RVA: 0x007C7C9D File Offset: 0x007C5E9D
		public uint? ClientScenarioFlags { get; set; }

		// Token: 0x1700609F RID: 24735
		// (get) Token: 0x06014188 RID: 82312 RVA: 0x007C7CA6 File Offset: 0x007C5EA6
		// (set) Token: 0x06014189 RID: 82313 RVA: 0x007C7CAE File Offset: 0x007C5EAE
		public string ContentRequestResult { get; set; }
	}
}
