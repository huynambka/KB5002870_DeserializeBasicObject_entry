using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssVerticalAlignProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LengthOrPercentConverter.Or(Converters.VerticalAlignmentConverter).OrDefault(VerticalAlignment.Baseline);

	internal override IValueConverter Converter => StyleConverter;

	internal CssVerticalAlignProperty()
		: base(PropertyNames.VerticalAlign, PropertyFlags.Animatable)
	{
	}
}
