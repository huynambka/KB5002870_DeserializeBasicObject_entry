using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssPerspectiveProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LengthConverter.OrNone().OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssPerspectiveProperty()
		: base(PropertyNames.Perspective, PropertyFlags.Animatable)
	{
	}
}
