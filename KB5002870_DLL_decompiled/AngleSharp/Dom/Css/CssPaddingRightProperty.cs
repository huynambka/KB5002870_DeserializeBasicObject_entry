using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssPaddingRightProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LengthOrPercentConverter.OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssPaddingRightProperty()
		: base(PropertyNames.PaddingRight, PropertyFlags.Unitless | PropertyFlags.Animatable)
	{
	}
}
