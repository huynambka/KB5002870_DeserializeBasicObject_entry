using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssVisibilityProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.VisibilityConverter.OrDefault(Visibility.Visible);

	internal override IValueConverter Converter => StyleConverter;

	internal CssVisibilityProperty()
		: base(PropertyNames.Visibility, PropertyFlags.Inherited | PropertyFlags.Animatable)
	{
	}
}
