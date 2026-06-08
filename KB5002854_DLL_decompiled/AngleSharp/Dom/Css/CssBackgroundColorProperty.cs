using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBackgroundColorProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.CurrentColorConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBackgroundColorProperty()
		: base(PropertyNames.BackgroundColor, PropertyFlags.Hashless | PropertyFlags.Animatable)
	{
	}
}
