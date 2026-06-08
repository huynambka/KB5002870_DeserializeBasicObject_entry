namespace Microsoft.SharePoint.ApplicationRuntime;

internal class AbortFixupCompatRecord : TagCompatRecord
{
	internal override int StartPos => base.Tag.StartPos;

	internal override int Length => 0;

	internal AbortFixupCompatRecord(TagParser tagParser, string message)
		: base(tagParser)
	{
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		return string.Empty;
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		return true;
	}
}
