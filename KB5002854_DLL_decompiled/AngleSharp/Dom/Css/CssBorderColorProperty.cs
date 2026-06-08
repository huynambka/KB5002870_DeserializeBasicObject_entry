using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderColorProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.CurrentColorConverter.Periodic(PropertyNames.BorderTopColor, PropertyNames.BorderRightColor, PropertyNames.BorderBottomColor, PropertyNames.BorderLeftColor).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderColorProperty()
		: base(PropertyNames.BorderColor, PropertyFlags.Hashless | PropertyFlags.Animatable)
	{
	}
}
