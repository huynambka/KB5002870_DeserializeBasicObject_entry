using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("NonDocumentTypeChildNode")]
[DomNoInterfaceObject]
public interface INonDocumentTypeChildNode
{
	[DomName("nextElementSibling")]
	IElement NextElementSibling { get; }

	[DomName("previousElementSibling")]
	IElement PreviousElementSibling { get; }
}
