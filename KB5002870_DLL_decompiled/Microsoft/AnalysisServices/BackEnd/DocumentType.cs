namespace Microsoft.AnalysisServices.BackEnd;

internal class DocumentType : NodeContainer
{
	public override MarkupTagType Type => MarkupTagType.ProcessingInstruction;

	internal DocumentType()
	{
	}
}
