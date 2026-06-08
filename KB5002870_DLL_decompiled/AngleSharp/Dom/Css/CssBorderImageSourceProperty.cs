using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderImageSourceProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.OptionalImageSourceConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderImageSourceProperty()
		: base(PropertyNames.BorderImageSource)
	{
	}
}
