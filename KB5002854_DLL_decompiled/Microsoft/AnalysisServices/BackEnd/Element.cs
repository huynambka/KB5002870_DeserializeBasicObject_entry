namespace Microsoft.AnalysisServices.BackEnd;

internal class Element : NodeContainer
{
	private bool isInlineClosed;

	private int endPositionOpeningTag;

	private int startPositionClosingTag;

	public int EndPositionOpeningTag => endPositionOpeningTag;

	public bool IsInlineClosed => isInlineClosed;

	public int StartPositionClosingTag => startPositionClosingTag;

	public override MarkupTagType Type => MarkupTagType.Element;

	internal Element()
	{
	}

	internal string GetAttribute(string attributeName)
	{
		return GetAttributeNode(attributeName)?.Value;
	}

	public Attribute GetAttributeNode(string attributeName)
	{
		if (!base.HasAttributes)
		{
			return null;
		}
		return base.Attributes.GetAttribute(attributeName);
	}

	internal void SetElementPosition(int startPosition, int endPositionOpeningTag, int startPositionClosingTag, int endPosition)
	{
		SetPosition(startPosition, endPosition);
		this.endPositionOpeningTag = endPositionOpeningTag;
		this.startPositionClosingTag = startPositionClosingTag;
	}

	internal void SetIsInlineClosed(bool value)
	{
		isInlineClosed = value;
	}
}
