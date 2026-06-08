using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000F9C RID: 3996
	internal abstract class TagCompatRecord : CompatRecord
	{
		// Token: 0x0600A2D4 RID: 41684 RVA: 0x0041DF2F File Offset: 0x0041C12F
		protected TagCompatRecord(TagParser tagParser)
		{
			this._tagParser = tagParser;
			this._originalMarkup = tagParser.TagText;
		}

		// Token: 0x1700319F RID: 12703
		// (get) Token: 0x0600A2D5 RID: 41685 RVA: 0x0041DF55 File Offset: 0x0041C155
		protected TagParser Tag
		{
			get
			{
				return this._tagParser;
			}
		}

		// Token: 0x170031A0 RID: 12704
		// (get) Token: 0x0600A2D6 RID: 41686 RVA: 0x0041DF5D File Offset: 0x0041C15D
		protected bool IsDirective
		{
			get
			{
				return this._tagParser.IsDirective;
			}
		}

		// Token: 0x170031A1 RID: 12705
		// (get) Token: 0x0600A2D7 RID: 41687 RVA: 0x0041DF6A File Offset: 0x0041C16A
		internal override string OriginalMarkup
		{
			get
			{
				return this._originalMarkup;
			}
		}

		// Token: 0x0600A2D8 RID: 41688 RVA: 0x0041DF72 File Offset: 0x0041C172
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return !compatParser._ghostedPage;
		}

		// Token: 0x04005DA2 RID: 23970
		private TagParser _tagParser;

		// Token: 0x04005DA3 RID: 23971
		private string _originalMarkup = string.Empty;
	}
}
