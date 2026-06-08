using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderSpacingProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LengthConverter.Many(1, 2).OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderSpacingProperty()
		: base(PropertyNames.BorderSpacing, PropertyFlags.Inherited)
	{
	}
}
