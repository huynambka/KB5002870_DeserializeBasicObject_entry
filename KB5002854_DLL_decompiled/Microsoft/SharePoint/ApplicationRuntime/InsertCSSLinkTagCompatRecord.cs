namespace Microsoft.SharePoint.ApplicationRuntime;

internal class InsertCSSLinkTagCompatRecord : InsertTagCompatRecord
{
	private string _tagText;

	internal InsertCSSLinkTagCompatRecord(int startPos)
		: base(startPos, isDirective: false)
	{
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		if (_tagText == null)
		{
			string text = "SharePoint";
			CompatibilityParser.RegisterTagData tagPrefix = compatParser.GetTagPrefix("Microsoft.SharePoint.WebControls");
			if (tagPrefix != null)
			{
				text = tagPrefix.Prefix;
			}
			_tagText = "<" + text + ":CssLink DefaultUrl=\"/_layouts/styles/corefixup.css\" runat=\"server\"/>";
		}
		return _tagText;
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		return compatParser._addCSSLink;
	}
}
