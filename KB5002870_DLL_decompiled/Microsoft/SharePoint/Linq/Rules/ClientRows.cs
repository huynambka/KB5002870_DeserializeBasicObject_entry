namespace Microsoft.SharePoint.Linq.Rules;

internal enum ClientRows
{
	None,
	Single,
	SingleIfEmpty,
	Unknown,
	Known,
	Source,
	SourceAtMost,
	Intersect,
	Join
}
