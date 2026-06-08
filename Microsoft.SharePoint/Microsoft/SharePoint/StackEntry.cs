using System;
using System.Web.UI;

namespace Microsoft.SharePoint
{
	// Token: 0x020015A3 RID: 5539
	internal class StackEntry
	{
		// Token: 0x0600E1EC RID: 57836 RVA: 0x0058F2EA File Offset: 0x0058D4EA
		public StackEntry(Control control, TagParser tagParser)
		{
			this.tagParser = tagParser;
			this.control = control;
		}

		// Token: 0x04008E06 RID: 36358
		public TagParser tagParser;

		// Token: 0x04008E07 RID: 36359
		public Control control;

		// Token: 0x04008E08 RID: 36360
		public int repeatCount;

		// Token: 0x04008E09 RID: 36361
		public bool useAspNetToParseMarkup;

		// Token: 0x04008E0A RID: 36362
		public TagParser DefaultPropertyChildTag;
	}
}
