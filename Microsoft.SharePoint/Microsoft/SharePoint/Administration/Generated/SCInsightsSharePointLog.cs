using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000125 RID: 293
	internal class SCInsightsSharePointLog : BaseSlapiEvent
	{
		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x00092CF8 File Offset: 0x00090EF8
		// (set) Token: 0x06000E31 RID: 3633 RVA: 0x00092D00 File Offset: 0x00090F00
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x00092D09 File Offset: 0x00090F09
		// (set) Token: 0x06000E33 RID: 3635 RVA: 0x00092D11 File Offset: 0x00090F11
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DataType { get; private set; }

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000E34 RID: 3636 RVA: 0x00092D1A File Offset: 0x00090F1A
		// (set) Token: 0x06000E35 RID: 3637 RVA: 0x00092D22 File Offset: 0x00090F22
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long Data { get; private set; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x00092D2B File Offset: 0x00090F2B
		// (set) Token: 0x06000E37 RID: 3639 RVA: 0x00092D33 File Offset: 0x00090F33
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalSize { get; private set; }

		// Token: 0x06000E38 RID: 3640 RVA: 0x00092D3C File Offset: 0x00090F3C
		public SCInsightsSharePointLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("TenantId", out obj) && obj is Guid)
			{
				this.TenantId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("DataType", out obj))
			{
				this.DataType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Data", out obj) && obj is long)
			{
				this.Data = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalSize", out obj) && obj is long)
			{
				this.TotalSize = (long)obj;
			}
		}
	}
}
