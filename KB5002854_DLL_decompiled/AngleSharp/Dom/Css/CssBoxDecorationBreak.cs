using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBoxDecorationBreak : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.BoxDecorationConverter.OrDefault(value: false);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBoxDecorationBreak()
		: base(PropertyNames.BoxDecorationBreak)
	{
	}
}
