using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("DOMException")]
public interface IDomException
{
	[DomName("code")]
	int Code { get; }
}
