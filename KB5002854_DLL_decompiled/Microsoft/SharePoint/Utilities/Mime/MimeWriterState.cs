namespace Microsoft.SharePoint.Utilities.Mime;

internal enum MimeWriterState
{
	Start,
	StartPreface,
	StartPart,
	Header,
	Content,
	Closed
}
