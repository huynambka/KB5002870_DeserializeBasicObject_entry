namespace Microsoft.AnalysisServices.BackEnd;

internal class ProcessingInstruction : NodeContainer
{
	public override MarkupTagType Type => MarkupTagType.ProcessingInstruction;

	internal ProcessingInstruction()
	{
	}
}
