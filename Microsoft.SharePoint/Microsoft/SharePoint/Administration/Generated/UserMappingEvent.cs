using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000BD RID: 189
	internal class UserMappingEvent : BaseSlapiEvent
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x000853C4 File Offset: 0x000835C4
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x000853CC File Offset: 0x000835CC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Name { get; private set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x000853D5 File Offset: 0x000835D5
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x000853DD File Offset: 0x000835DD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool success { get; private set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x000853E6 File Offset: 0x000835E6
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x000853EE File Offset: 0x000835EE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string detailedInfo { get; private set; }

		// Token: 0x06000610 RID: 1552 RVA: 0x000853F8 File Offset: 0x000835F8
		public UserMappingEvent(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Name", out obj))
			{
				this.Name = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("success", out obj) && obj is bool)
			{
				this.success = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("detailedInfo", out obj))
			{
				this.detailedInfo = obj as string;
			}
		}
	}
}
