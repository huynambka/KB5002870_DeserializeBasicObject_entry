namespace Microsoft.SharePoint;

internal class SPResourceTallySnapshot
{
	internal SPResourceTallyType TallyType { get; private set; }

	internal SPResourceKind Kind { get; private set; }

	internal int Limit { get; private set; }

	internal int Value { get; private set; }

	internal bool IsFarmWide { get; private set; }

	internal SPResourceTallySnapshot(SPResourceTallyType tallyType, SPResourceKind kind, int limit, int value, bool isFarmWide)
	{
		TallyType = tallyType;
		Kind = kind;
		Limit = limit;
		Value = value;
		IsFarmWide = isFarmWide;
	}
}
