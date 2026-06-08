using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000BB RID: 187
	internal class SPSocialActionLog : BaseSlapiEvent
	{
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00084FD0 File Offset: 0x000831D0
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x00084FD8 File Offset: 0x000831D8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Name { get; private set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00084FE1 File Offset: 0x000831E1
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00084FE9 File Offset: 0x000831E9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MBEntityType { get; private set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00084FF2 File Offset: 0x000831F2
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x00084FFA File Offset: 0x000831FA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string YammerSwitchOn { get; private set; }

		// Token: 0x060005EA RID: 1514 RVA: 0x00085004 File Offset: 0x00083204
		public SPSocialActionLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Name", out obj))
			{
				this.Name = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("MBEntityType", out obj))
			{
				this.MBEntityType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out obj))
			{
				this.YammerSwitchOn = obj as string;
			}
		}
	}
}
