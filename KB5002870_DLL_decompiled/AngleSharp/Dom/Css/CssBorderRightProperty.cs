using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderRightProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.WithAny(Converters.LineWidthConverter.Option().For(PropertyNames.BorderRightWidth), Converters.LineStyleConverter.Option().For(PropertyNames.BorderRightStyle), Converters.CurrentColorConverter.Option().For(PropertyNames.BorderRightColor)).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderRightProperty()
		: base(PropertyNames.BorderRight, PropertyFlags.Animatable)
	{
	}
}
