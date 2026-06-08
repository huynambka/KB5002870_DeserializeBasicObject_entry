using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B00 RID: 2816
	internal class SPRangeHeaderValue
	{
		// Token: 0x17002362 RID: 9058
		// (get) Token: 0x06007956 RID: 31062 RVA: 0x00381795 File Offset: 0x0037F995
		// (set) Token: 0x06007957 RID: 31063 RVA: 0x0038179D File Offset: 0x0037F99D
		public string Unit { get; set; }

		// Token: 0x17002363 RID: 9059
		// (get) Token: 0x06007958 RID: 31064 RVA: 0x003817A6 File Offset: 0x0037F9A6
		// (set) Token: 0x06007959 RID: 31065 RVA: 0x003817AE File Offset: 0x0037F9AE
		public long? Start { get; set; }

		// Token: 0x17002364 RID: 9060
		// (get) Token: 0x0600795A RID: 31066 RVA: 0x003817B7 File Offset: 0x0037F9B7
		// (set) Token: 0x0600795B RID: 31067 RVA: 0x003817BF File Offset: 0x0037F9BF
		public long? End { get; set; }
	}
}
