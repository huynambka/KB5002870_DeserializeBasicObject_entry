using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBackfaceVisibilityProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.BackfaceVisibilityConverter.OrDefault(value: true);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBackfaceVisibilityProperty()
		: base(PropertyNames.BackfaceVisibility)
	{
	}
}
