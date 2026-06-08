using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("GetStyleUtils")]
[DomNoInterfaceObject]
public interface IStyleUtilities
{
	[DomName("cascadedStyle")]
	ICssStyleDeclaration CascadedStyle { get; }

	[DomName("defaultStyle")]
	ICssStyleDeclaration DefaultStyle { get; }

	[DomName("rawComputedStyle")]
	ICssStyleDeclaration RawComputedStyle { get; }

	[DomName("UsedStyle")]
	ICssStyleDeclaration UsedStyle { get; }
}
