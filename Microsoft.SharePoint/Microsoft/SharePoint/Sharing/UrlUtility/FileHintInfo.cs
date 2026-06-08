using System;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E12 RID: 7698
	internal class FileHintInfo
	{
		// Token: 0x17005B6D RID: 23405
		// (get) Token: 0x06012F74 RID: 77684 RVA: 0x0074C6F0 File Offset: 0x0074A8F0
		public string[] Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x17005B6E RID: 23406
		// (get) Token: 0x06012F75 RID: 77685 RVA: 0x0074C6F8 File Offset: 0x0074A8F8
		public string Hint
		{
			get
			{
				return this.hint;
			}
		}

		// Token: 0x06012F76 RID: 77686 RVA: 0x0074C700 File Offset: 0x0074A900
		public FileHintInfo(string[] extensions, string hint)
		{
			this.extensions = extensions;
			this.hint = hint;
		}

		// Token: 0x0400C6DE RID: 50910
		private string[] extensions;

		// Token: 0x0400C6DF RID: 50911
		private string hint;
	}
}
