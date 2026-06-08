namespace Microsoft.SharePoint.ApplicationRuntime;

internal class InsertSPWebPartManagerTagCompatRecord : InsertTagCompatRecord
{
	private string _tagText;

	internal InsertSPWebPartManagerTagCompatRecord(int startPos)
		: base(startPos, isDirective: false)
	{
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		if (_tagText == null)
		{
			string text = "WebPartPages";
			CompatibilityParser.RegisterTagData tagPrefix = compatParser.GetTagPrefix("Microsoft.SharePoint.WebPartPages");
			if (tagPrefix != null)
			{
				text = tagPrefix.Prefix;
			}
			_tagText = "<" + text + ":SPWebPartManager ID=\"SPWebPartManager\" runat=\"Server\" />";
		}
		return _tagText;
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		return compatParser._addSPWebPartManager;
	}
}
