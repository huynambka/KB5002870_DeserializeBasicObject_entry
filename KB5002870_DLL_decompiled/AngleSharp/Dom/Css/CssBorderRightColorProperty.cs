using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderRightColorProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.CurrentColorConverter.OrDefault(Color.Transparent);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderRightColorProperty()
		: base(PropertyNames.BorderRightColor)
	{
	}
}
