using System;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E13 RID: 7699
	internal class ProgIdHintInfo
	{
		// Token: 0x06012F77 RID: 77687 RVA: 0x0074C716 File Offset: 0x0074A916
		public ProgIdHintInfo(string[] progIds, string hint)
		{
			this.ProgIds = progIds;
			this.Hint = hint;
		}

		// Token: 0x0400C6E0 RID: 50912
		public string[] ProgIds;

		// Token: 0x0400C6E1 RID: 50913
		public string Hint;
	}
}
