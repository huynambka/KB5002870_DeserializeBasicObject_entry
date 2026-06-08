using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssMarginLeftProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.AutoLengthOrPercentConverter.OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssMarginLeftProperty()
		: base(PropertyNames.MarginLeft, PropertyFlags.Unitless | PropertyFlags.Animatable)
	{
	}
}
