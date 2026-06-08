using System;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006DF RID: 1759
	internal sealed class BooleanTaskSuccess : TaskSuccess
	{
		// Token: 0x060044BF RID: 17599 RVA: 0x0021DEAA File Offset: 0x0021C0AA
		internal BooleanTaskSuccess(bool s)
		{
			this.s = s;
		}

		// Token: 0x060044C0 RID: 17600 RVA: 0x0021DEB9 File Offset: 0x0021C0B9
		internal override bool? GetSuccess()
		{
			return new bool?(this.s);
		}

		// Token: 0x04002B9E RID: 11166
		private bool s;
	}
}
