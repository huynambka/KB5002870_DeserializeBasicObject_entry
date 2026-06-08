using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FA4 RID: 4004
	internal class InsertCSSLinkTagCompatRecord : InsertTagCompatRecord
	{
		// Token: 0x0600A2F7 RID: 41719 RVA: 0x0041E247 File Offset: 0x0041C447
		internal InsertCSSLinkTagCompatRecord(int startPos)
			: base(startPos, false)
		{
		}

		// Token: 0x0600A2F8 RID: 41720 RVA: 0x0041E254 File Offset: 0x0041C454
		internal override string GetText(CompatibilityParser compatParser)
		{
			if (this._tagText == null)
			{
				string text = "SharePoint";
				CompatibilityParser.RegisterTagData tagPrefix = compatParser.GetTagPrefix("Microsoft.SharePoint.WebControls");
				if (tagPrefix != null)
				{
					text = tagPrefix.Prefix;
				}
				this._tagText = "<" + text + ":CssLink DefaultUrl=\"/_layouts/styles/corefixup.css\" runat=\"server\"/>";
			}
			return this._tagText;
		}

		// Token: 0x0600A2F9 RID: 41721 RVA: 0x0041E2A1 File Offset: 0x0041C4A1
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return compatParser._addCSSLink;
		}

		// Token: 0x04005DAD RID: 23981
		private string _tagText;
	}
}
