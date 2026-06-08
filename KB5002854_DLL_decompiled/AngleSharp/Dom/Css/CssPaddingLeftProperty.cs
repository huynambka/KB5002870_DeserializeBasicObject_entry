using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssPaddingLeftProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LengthOrPercentConverter.OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssPaddingLeftProperty()
		: base(PropertyNames.PaddingLeft, PropertyFlags.Unitless | PropertyFlags.Animatable)
	{
	}
}
