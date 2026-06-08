using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssHeightProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.AutoLengthOrPercentConverter.OrDefault(Keywords.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssHeightProperty()
		: base(PropertyNames.Height, PropertyFlags.Unitless | PropertyFlags.Animatable)
	{
	}
}
