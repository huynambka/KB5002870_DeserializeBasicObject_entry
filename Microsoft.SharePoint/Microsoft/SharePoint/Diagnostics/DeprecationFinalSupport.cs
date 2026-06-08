using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B85 RID: 11141
	internal sealed class DeprecationFinalSupport : SqlExtendedEvent
	{
		// Token: 0x17008841 RID: 34881
		// (get) Token: 0x0601AD9B RID: 109979 RVA: 0x0094EE15 File Offset: 0x0094D015
		// (set) Token: 0x0601AD9C RID: 109980 RVA: 0x0094EE1D File Offset: 0x0094D01D
		public string Feature { get; set; }

		// Token: 0x17008842 RID: 34882
		// (get) Token: 0x0601AD9D RID: 109981 RVA: 0x0094EE26 File Offset: 0x0094D026
		// (set) Token: 0x0601AD9E RID: 109982 RVA: 0x0094EE2E File Offset: 0x0094D02E
		public string Message { get; set; }

		// Token: 0x17008843 RID: 34883
		// (get) Token: 0x0601AD9F RID: 109983 RVA: 0x0094EE37 File Offset: 0x0094D037
		public override string EventName
		{
			get
			{
				return "sqlserver.deprecation_final_support";
			}
		}

		// Token: 0x0601ADA0 RID: 109984 RVA: 0x0094EE40 File Offset: 0x0094D040
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Feature = value;
				return;
			case 1:
				this.Message = value;
				return;
			default:
				return;
			}
		}
	}
}
