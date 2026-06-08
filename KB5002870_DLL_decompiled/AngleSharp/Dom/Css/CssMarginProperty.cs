using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssMarginProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.AutoLengthOrPercentConverter.Periodic(PropertyNames.MarginTop, PropertyNames.MarginRight, PropertyNames.MarginBottom, PropertyNames.MarginLeft).OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssMarginProperty()
		: base(PropertyNames.Margin)
	{
	}
}
