using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBoxShadowProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.MultipleShadowConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBoxShadowProperty()
		: base(PropertyNames.BoxShadow, PropertyFlags.Animatable)
	{
	}
}
