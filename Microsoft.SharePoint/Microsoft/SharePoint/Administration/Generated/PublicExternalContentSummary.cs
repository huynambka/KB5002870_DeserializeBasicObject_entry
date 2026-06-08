using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000E9 RID: 233
	internal class PublicExternalContentSummary : BaseSlapiEvent
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x000894C4 File Offset: 0x000876C4
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x000894CC File Offset: 0x000876CC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TotalLinkCount { get; private set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x000894D5 File Offset: 0x000876D5
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x000894DD File Offset: 0x000876DD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int AddedLinkCount { get; private set; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x000894E6 File Offset: 0x000876E6
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x000894EE File Offset: 0x000876EE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int IgnoredLinkCount { get; private set; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x000894F7 File Offset: 0x000876F7
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x000894FF File Offset: 0x000876FF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double MaxLinkWeight { get; private set; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x00089508 File Offset: 0x00087708
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x00089510 File Offset: 0x00087710
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageLinkWeight { get; private set; }

		// Token: 0x06000892 RID: 2194 RVA: 0x0008951C File Offset: 0x0008771C
		public PublicExternalContentSummary(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("TotalLinkCount", out obj) && obj is int)
			{
				this.TotalLinkCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("AddedLinkCount", out obj) && obj is int)
			{
				this.AddedLinkCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("IgnoredLinkCount", out obj) && obj is int)
			{
				this.IgnoredLinkCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxLinkWeight", out obj) && obj is double)
			{
				this.MaxLinkWeight = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageLinkWeight", out obj) && obj is double)
			{
				this.AverageLinkWeight = (double)obj;
			}
		}
	}
}
