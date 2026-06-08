using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssPaddingProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LengthOrPercentConverter.Periodic(PropertyNames.PaddingTop, PropertyNames.PaddingRight, PropertyNames.PaddingBottom, PropertyNames.PaddingLeft).OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssPaddingProperty()
		: base(PropertyNames.Padding)
	{
	}
}
