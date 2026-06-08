namespace Microsoft.SharePoint.ApplicationRuntime;

internal class RemoveTagCompatRecord : TagCompatRecord
{
	internal override int StartPos => base.Tag.StartPos;

	internal override int Length => base.Tag.EndPos - StartPos + 1;

	internal RemoveTagCompatRecord(TagParser tagParser)
		: base(tagParser)
	{
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		return string.Empty;
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		if (!compatParser._haveScriptTag)
		{
			return !compatParser._ghostedPage;
		}
		return false;
	}
}
