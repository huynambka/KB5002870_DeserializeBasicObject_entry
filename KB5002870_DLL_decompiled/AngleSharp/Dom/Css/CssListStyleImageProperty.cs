using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssListStyleImageProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.OptionalImageSourceConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssListStyleImageProperty()
		: base(PropertyNames.ListStyleImage, PropertyFlags.Inherited)
	{
	}
}
