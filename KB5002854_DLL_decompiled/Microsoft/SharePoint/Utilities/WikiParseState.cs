namespace Microsoft.SharePoint.Utilities;

internal enum WikiParseState
{
	Outside,
	OutsideOneBracket,
	Inside,
	InsideOneBracket,
	Target,
	TargetOneBracket,
	Display,
	DisplayOneBracket
}
