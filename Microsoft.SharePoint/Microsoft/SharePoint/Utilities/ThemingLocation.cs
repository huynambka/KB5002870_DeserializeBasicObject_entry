using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021DE RID: 8670
	internal class ThemingLocation
	{
		// Token: 0x06015486 RID: 87174 RVA: 0x00832C77 File Offset: 0x00830E77
		public ThemingLocation(string path, string url, int lcid)
		{
			this.Path = path;
			this.Url = url;
			this.LCID = lcid;
		}

		// Token: 0x0400DD18 RID: 56600
		public string Path;

		// Token: 0x0400DD19 RID: 56601
		public string Url;

		// Token: 0x0400DD1A RID: 56602
		public int LCID;
	}
}
