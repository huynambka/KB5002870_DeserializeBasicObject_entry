using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200010A RID: 266
	internal class RUMOneErrors : BaseSlapiEvent
	{
		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x0008F448 File Offset: 0x0008D648
		// (set) Token: 0x06000C0C RID: 3084 RVA: 0x0008F450 File Offset: 0x0008D650
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Reason { get; private set; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000C0D RID: 3085 RVA: 0x0008F459 File Offset: 0x0008D659
		// (set) Token: 0x06000C0E RID: 3086 RVA: 0x0008F461 File Offset: 0x0008D661
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Message { get; private set; }

		// Token: 0x06000C0F RID: 3087 RVA: 0x0008F46C File Offset: 0x0008D66C
		public RUMOneErrors(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Reason", out obj))
			{
				this.Reason = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Message", out obj))
			{
				this.Message = obj as string;
			}
		}
	}
}
