using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBreakInsideProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.BreakInsideModeConverter.OrDefault(BreakMode.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBreakInsideProperty()
		: base(PropertyNames.BreakInside)
	{
	}
}
