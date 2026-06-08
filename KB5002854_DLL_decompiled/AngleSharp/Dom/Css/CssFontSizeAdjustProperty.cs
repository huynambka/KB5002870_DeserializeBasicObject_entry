using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssFontSizeAdjustProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.OptionalNumberConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssFontSizeAdjustProperty()
		: base(PropertyNames.FontSizeAdjust, PropertyFlags.Inherited | PropertyFlags.Animatable)
	{
	}
}
