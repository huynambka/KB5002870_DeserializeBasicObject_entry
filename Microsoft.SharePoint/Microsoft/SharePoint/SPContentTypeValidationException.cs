using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001317 RID: 4887
	internal class SPContentTypeValidationException : SPException
	{
		// Token: 0x0600C2DD RID: 49885 RVA: 0x004ED47A File Offset: 0x004EB67A
		public SPContentTypeValidationException()
		{
		}

		// Token: 0x0600C2DE RID: 49886 RVA: 0x004ED482 File Offset: 0x004EB682
		public SPContentTypeValidationException(string strMessage)
			: base(strMessage)
		{
		}
	}
}
