using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTextIndentProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LengthOrPercentConverter.OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssTextIndentProperty()
		: base(PropertyNames.TextIndent, PropertyFlags.Inherited | PropertyFlags.Animatable)
	{
	}
}
