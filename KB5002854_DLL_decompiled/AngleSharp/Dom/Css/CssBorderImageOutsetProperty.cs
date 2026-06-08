using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderImageOutsetProperty : CssProperty
{
	internal static readonly IValueConverter TheConverter = Converters.LengthOrPercentConverter.Periodic();

	private static readonly IValueConverter StyleConverter = TheConverter.OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderImageOutsetProperty()
		: base(PropertyNames.BorderImageOutset)
	{
	}
}
