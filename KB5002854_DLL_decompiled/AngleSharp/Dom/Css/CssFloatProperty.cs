using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssFloatProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.FloatingConverter.OrDefault(Floating.None);

	internal override IValueConverter Converter => StyleConverter;

	internal CssFloatProperty()
		: base(PropertyNames.Float)
	{
	}
}
