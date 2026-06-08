namespace Microsoft.SharePoint.ApplicationRuntime;

internal class InsertScriptManagerTagCompatRecord : InsertTagCompatRecord
{
	private string _tagText;

	internal InsertScriptManagerTagCompatRecord(int startPos)
		: base(startPos, isDirective: false)
	{
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		if (_tagText == null)
		{
			_tagText = "<asp:ScriptManager ID=\"ScriptManager\" runat=\"server\" EnablePageMethods=\"false\" EnablePartialRendering=\"true\" EnableScriptGlobalization=\"false\" EnableScriptLocalization=\"true\" />";
		}
		return _tagText;
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		if (compatParser is MasterPageCompatibilityParser masterPageCompatibilityParser)
		{
			return masterPageCompatibilityParser._addScriptManager;
		}
		return false;
	}
}
