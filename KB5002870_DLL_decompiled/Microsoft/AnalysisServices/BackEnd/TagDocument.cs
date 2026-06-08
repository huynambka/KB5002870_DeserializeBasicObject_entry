namespace Microsoft.AnalysisServices.BackEnd;

internal class TagDocument : NodeContainer
{
	private string text;

	public override TagDocument Document => this;

	public string Text => text;

	public override MarkupTagType Type => MarkupTagType.Document;

	internal TagDocument(string text)
	{
		this.text = text;
	}
}
