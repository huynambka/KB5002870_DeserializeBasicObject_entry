using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssLetterSpacingProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.OptionalLengthConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssLetterSpacingProperty()
		: base(PropertyNames.LetterSpacing, PropertyFlags.Inherited | PropertyFlags.Unitless)
	{
	}
}
