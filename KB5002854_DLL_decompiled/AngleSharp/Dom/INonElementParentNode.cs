using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("NonElementParentNode")]
[DomNoInterfaceObject]
public interface INonElementParentNode
{
	[DomName("getElementById")]
	IElement GetElementById(string elementId);
}
