using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssRightProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.AutoLengthOrPercentConverter.OrDefault(Keywords.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssRightProperty()
		: base(PropertyNames.Right, PropertyFlags.Unitless | PropertyFlags.Animatable)
	{
	}
}
