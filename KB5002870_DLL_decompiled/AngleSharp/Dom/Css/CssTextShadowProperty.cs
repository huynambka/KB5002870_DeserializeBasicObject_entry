using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTextShadowProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.MultipleShadowConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssTextShadowProperty()
		: base(PropertyNames.TextShadow, PropertyFlags.Inherited | PropertyFlags.Animatable)
	{
	}
}
