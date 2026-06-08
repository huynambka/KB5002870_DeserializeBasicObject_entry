namespace Microsoft.AnalysisServices.BackEnd;

internal enum MarkupTagType
{
	Element = 0,
	Text = 1,
	Attribute = 2,
	CloseTag = 3,
	Comment = 4,
	ProcessingInstruction = 5,
	Document = 6,
	CData = 7,
	Invalid = 99
}
