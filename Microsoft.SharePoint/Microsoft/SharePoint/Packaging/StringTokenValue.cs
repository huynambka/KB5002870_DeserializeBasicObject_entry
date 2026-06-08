using System;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D7E RID: 7550
	internal class StringTokenValue : ITokenValue
	{
		// Token: 0x06012A57 RID: 76375 RVA: 0x007249C8 File Offset: 0x00722BC8
		public StringTokenValue(string value)
		{
			this.value = value;
		}

		// Token: 0x17005A6B RID: 23147
		// (get) Token: 0x06012A58 RID: 76376 RVA: 0x007249D7 File Offset: 0x00722BD7
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x0400C4F5 RID: 50421
		private string value;
	}
}
