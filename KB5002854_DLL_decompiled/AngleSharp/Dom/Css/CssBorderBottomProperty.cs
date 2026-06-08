using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderBottomProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.WithAny(Converters.LineWidthConverter.Option().For(PropertyNames.BorderBottomWidth), Converters.LineStyleConverter.Option().For(PropertyNames.BorderBottomStyle), Converters.CurrentColorConverter.Option().For(PropertyNames.BorderBottomColor)).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderBottomProperty()
		: base(PropertyNames.BorderBottom, PropertyFlags.Animatable)
	{
	}
}
