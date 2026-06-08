namespace Microsoft.AnalysisServices.BackEnd;

internal class TextNode : MarkupTag
{
	public override MarkupTagType Type => MarkupTagType.Text;

	internal TextNode()
	{
	}
}
