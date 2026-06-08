using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssDisplayProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.DisplayModeConverter.OrDefault(DisplayMode.Inline);

	internal override IValueConverter Converter => StyleConverter;

	internal CssDisplayProperty()
		: base(PropertyNames.Display)
	{
	}
}
