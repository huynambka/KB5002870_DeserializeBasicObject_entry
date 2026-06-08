using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssMarginBottomProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.AutoLengthOrPercentConverter.OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssMarginBottomProperty()
		: base(PropertyNames.MarginBottom, PropertyFlags.Unitless | PropertyFlags.Animatable)
	{
	}
}
