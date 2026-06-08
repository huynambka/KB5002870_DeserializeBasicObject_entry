using System;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D7F RID: 7551
	internal class WebIdTokenValue : ITokenValue
	{
		// Token: 0x06012A59 RID: 76377 RVA: 0x007249DF File Offset: 0x00722BDF
		public WebIdTokenValue(Guid value)
		{
			this.value = value;
		}

		// Token: 0x17005A6C RID: 23148
		// (get) Token: 0x06012A5A RID: 76378 RVA: 0x007249EE File Offset: 0x00722BEE
		public Guid Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x0400C4F6 RID: 50422
		private Guid value;
	}
}
