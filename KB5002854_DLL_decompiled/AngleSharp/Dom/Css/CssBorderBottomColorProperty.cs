using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderBottomColorProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.CurrentColorConverter.OrDefault(Color.Transparent);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderBottomColorProperty()
		: base(PropertyNames.BorderBottomColor)
	{
	}
}
