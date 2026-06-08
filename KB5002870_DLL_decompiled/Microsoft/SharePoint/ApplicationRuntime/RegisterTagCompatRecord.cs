namespace Microsoft.SharePoint.ApplicationRuntime;

internal class RegisterTagCompatRecord : ModifyTagCompatRecord
{
	private string _tagPrefix;

	private bool _directiveRemoved;

	internal RegisterTagCompatRecord(string tagPrefix, TagParser tagParser)
		: base(tagParser, writeEvenIfGhosted: true)
	{
		_tagPrefix = tagPrefix;
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		if (_directiveRemoved)
		{
			return string.Empty;
		}
		return base.GetText(compatParser);
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		CompatibilityParser.RegisterTagData registerTagData = compatParser.GetRegisterTagData(_tagPrefix);
		if (registerTagData != null && !registerTagData.IsReferenced)
		{
			_directiveRemoved = true;
			return true;
		}
		return base.WriteRecord(compatParser);
	}
}
