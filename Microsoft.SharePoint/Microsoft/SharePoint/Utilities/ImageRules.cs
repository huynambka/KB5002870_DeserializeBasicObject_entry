using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021E5 RID: 8677
	internal class ImageRules
	{
		// Token: 0x060154BE RID: 87230 RVA: 0x00834941 File Offset: 0x00832B41
		public ImageRules(string url, List<ThemingAnnotations.RecolorImageAttribute> operations)
		{
			this.url = url;
			this.operations = operations;
		}

		// Token: 0x0400DD41 RID: 56641
		public string url;

		// Token: 0x0400DD42 RID: 56642
		public List<ThemingAnnotations.RecolorImageAttribute> operations;
	}
}
