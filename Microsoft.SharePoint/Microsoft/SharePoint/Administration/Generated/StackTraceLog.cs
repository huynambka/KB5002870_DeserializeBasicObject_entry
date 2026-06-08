using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000E7 RID: 231
	internal class StackTraceLog : BaseSlapiEvent
	{
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x00089214 File Offset: 0x00087414
		// (set) Token: 0x0600086D RID: 2157 RVA: 0x0008921C File Offset: 0x0008741C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string StackTraceHash { get; private set; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x00089225 File Offset: 0x00087425
		// (set) Token: 0x0600086F RID: 2159 RVA: 0x0008922D File Offset: 0x0008742D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Location { get; private set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x00089236 File Offset: 0x00087436
		// (set) Token: 0x06000871 RID: 2161 RVA: 0x0008923E File Offset: 0x0008743E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Operation { get; private set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x00089247 File Offset: 0x00087447
		// (set) Token: 0x06000873 RID: 2163 RVA: 0x0008924F File Offset: 0x0008744F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Info1 { get; private set; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x00089258 File Offset: 0x00087458
		// (set) Token: 0x06000875 RID: 2165 RVA: 0x00089260 File Offset: 0x00087460
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Info2 { get; private set; }

		// Token: 0x06000876 RID: 2166 RVA: 0x0008926C File Offset: 0x0008746C
		public StackTraceLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("StackTraceHash", out obj))
			{
				this.StackTraceHash = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Location", out obj))
			{
				this.Location = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Operation", out obj))
			{
				this.Operation = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Info1", out obj))
			{
				this.Info1 = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Info2", out obj))
			{
				this.Info2 = obj as string;
			}
		}
	}
}
