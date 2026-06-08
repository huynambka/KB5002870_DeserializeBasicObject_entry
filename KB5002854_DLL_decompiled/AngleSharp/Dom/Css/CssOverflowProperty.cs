using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssOverflowProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.OverflowModeConverter.OrDefault(OverflowMode.Visible);

	internal override IValueConverter Converter => StyleConverter;

	internal CssOverflowProperty()
		: base(PropertyNames.Overflow)
	{
	}
}
