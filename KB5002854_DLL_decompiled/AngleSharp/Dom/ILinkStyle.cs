using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("LinkStyle")]
[DomNoInterfaceObject]
public interface ILinkStyle
{
	[DomName("sheet")]
	IStyleSheet Sheet { get; }
}
