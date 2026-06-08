using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020015A1 RID: 5537
	internal class TagNameSrc : RegisterDirectiveSuffix
	{
		// Token: 0x0600E1E8 RID: 57832 RVA: 0x0058F2AE File Offset: 0x0058D4AE
		public TagNameSrc(string tagName, string src)
		{
			this.TagName = tagName;
			this.Src = src;
		}

		// Token: 0x04008E02 RID: 36354
		public readonly string TagName;

		// Token: 0x04008E03 RID: 36355
		public readonly string Src;
	}
}
