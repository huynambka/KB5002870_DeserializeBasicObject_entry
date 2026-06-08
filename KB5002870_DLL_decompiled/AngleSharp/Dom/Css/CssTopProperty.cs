using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTopProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.AutoLengthOrPercentConverter.OrDefault(Keywords.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssTopProperty()
		: base(PropertyNames.Top, PropertyFlags.Unitless | PropertyFlags.Animatable)
	{
	}
}
