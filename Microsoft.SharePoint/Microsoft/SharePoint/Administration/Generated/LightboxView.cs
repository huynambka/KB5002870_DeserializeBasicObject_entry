using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000ED RID: 237
	internal class LightboxView : BaseSlapiEvent
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x0008989C File Offset: 0x00087A9C
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x000898A4 File Offset: 0x00087AA4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MediaUrl { get; private set; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x000898AD File Offset: 0x00087AAD
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x000898B5 File Offset: 0x00087AB5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FileExtension { get; private set; }

		// Token: 0x060008B2 RID: 2226 RVA: 0x000898C0 File Offset: 0x00087AC0
		public LightboxView(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("MediaUrl", out obj))
			{
				this.MediaUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FileExtension", out obj))
			{
				this.FileExtension = obj as string;
			}
		}
	}
}
