using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderLeftProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.WithAny(Converters.LineWidthConverter.Option().For(PropertyNames.BorderLeftWidth), Converters.LineStyleConverter.Option().For(PropertyNames.BorderLeftStyle), Converters.CurrentColorConverter.Option().For(PropertyNames.BorderLeftColor)).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderLeftProperty()
		: base(PropertyNames.BorderLeft, PropertyFlags.Animatable)
	{
	}
}
