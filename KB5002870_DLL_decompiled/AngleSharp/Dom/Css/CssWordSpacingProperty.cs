using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssWordSpacingProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.OptionalLengthConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssWordSpacingProperty()
		: base(PropertyNames.WordSpacing, PropertyFlags.Inherited | PropertyFlags.Unitless | PropertyFlags.Animatable)
	{
	}
}
