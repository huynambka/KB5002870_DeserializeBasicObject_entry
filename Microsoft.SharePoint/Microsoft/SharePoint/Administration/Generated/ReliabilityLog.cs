using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000DF RID: 223
	internal class ReliabilityLog : BaseSlapiEvent
	{
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x0008850C File Offset: 0x0008670C
		// (set) Token: 0x060007EF RID: 2031 RVA: 0x00088514 File Offset: 0x00086714
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Tag { get; private set; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x0008851D File Offset: 0x0008671D
		// (set) Token: 0x060007F1 RID: 2033 RVA: 0x00088525 File Offset: 0x00086725
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Level { get; private set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0008852E File Offset: 0x0008672E
		// (set) Token: 0x060007F3 RID: 2035 RVA: 0x00088536 File Offset: 0x00086736
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string Message { get; private set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0008853F File Offset: 0x0008673F
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x00088547 File Offset: 0x00086747
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string Misc { get; private set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x00088550 File Offset: 0x00086750
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x00088558 File Offset: 0x00086758
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x00088561 File Offset: 0x00086761
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x00088569 File Offset: 0x00086769
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime ClientTime { get; private set; }

		// Token: 0x060007FA RID: 2042 RVA: 0x00088574 File Offset: 0x00086774
		public ReliabilityLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Tag", out obj))
			{
				this.Tag = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Level", out obj) && obj is int)
			{
				this.Level = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Message", out obj))
			{
				this.Message = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Misc", out obj))
			{
				this.Misc = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ClientTime", out obj) && obj is DateTime)
			{
				this.ClientTime = (DateTime)obj;
			}
		}
	}
}
