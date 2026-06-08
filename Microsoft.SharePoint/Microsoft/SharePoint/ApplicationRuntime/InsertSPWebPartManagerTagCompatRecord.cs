using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FA2 RID: 4002
	internal class InsertSPWebPartManagerTagCompatRecord : InsertTagCompatRecord
	{
		// Token: 0x0600A2F1 RID: 41713 RVA: 0x0041E1A2 File Offset: 0x0041C3A2
		internal InsertSPWebPartManagerTagCompatRecord(int startPos)
			: base(startPos, false)
		{
		}

		// Token: 0x0600A2F2 RID: 41714 RVA: 0x0041E1AC File Offset: 0x0041C3AC
		internal override string GetText(CompatibilityParser compatParser)
		{
			if (this._tagText == null)
			{
				string text = "WebPartPages";
				CompatibilityParser.RegisterTagData tagPrefix = compatParser.GetTagPrefix("Microsoft.SharePoint.WebPartPages");
				if (tagPrefix != null)
				{
					text = tagPrefix.Prefix;
				}
				this._tagText = "<" + text + ":SPWebPartManager ID=\"SPWebPartManager\" runat=\"Server\" />";
			}
			return this._tagText;
		}

		// Token: 0x0600A2F3 RID: 41715 RVA: 0x0041E1F9 File Offset: 0x0041C3F9
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return compatParser._addSPWebPartManager;
		}

		// Token: 0x04005DAB RID: 23979
		private string _tagText;
	}
}
