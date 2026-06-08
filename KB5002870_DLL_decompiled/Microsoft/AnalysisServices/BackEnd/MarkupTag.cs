namespace Microsoft.AnalysisServices.BackEnd;

internal abstract class MarkupTag
{
	private object tag;

	private NodeContainer parent;

	private int startPosition;

	private int endPosition;

	private string localName;

	private string prefix;

	public virtual TagDocument Document
	{
		get
		{
			if (Parent == null)
			{
				return null;
			}
			return Parent.Document;
		}
	}

	public int EndPosition => endPosition;

	public string LocalName => localName;

	public string Name
	{
		get
		{
			if (prefix != null)
			{
				return prefix + ":" + localName;
			}
			return localName;
		}
	}

	public NodeContainer Parent => parent;

	public string Prefix => prefix;

	public int StartPosition => startPosition;

	public object Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
		}
	}

	public abstract MarkupTagType Type { get; }

	public string GetText(string text)
	{
		if (EndPosition > 0 && StartPosition <= EndPosition && endPosition < text.Length && startPosition >= 0)
		{
			return text.Substring(StartPosition, EndPosition - StartPosition + 1);
		}
		return string.Empty;
	}

	internal void SetName(string prefix, string localName)
	{
		this.prefix = prefix;
		this.localName = localName;
	}

	internal void SetParent(NodeContainer parent)
	{
		this.parent = parent;
	}

	internal void SetPosition(int startPosition, int endPosition)
	{
		this.startPosition = startPosition;
		this.endPosition = endPosition;
	}
}
