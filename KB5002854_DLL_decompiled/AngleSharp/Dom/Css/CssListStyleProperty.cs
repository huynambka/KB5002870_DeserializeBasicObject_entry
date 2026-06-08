using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssListStyleProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.WithAny(Converters.ListStyleConverter.Option().For(PropertyNames.ListStyleType), Converters.ListPositionConverter.Option().For(PropertyNames.ListStylePosition), Converters.OptionalImageSourceConverter.Option().For(PropertyNames.ListStyleImage)).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssListStyleProperty()
		: base(PropertyNames.ListStyle, PropertyFlags.Inherited)
	{
	}
}
