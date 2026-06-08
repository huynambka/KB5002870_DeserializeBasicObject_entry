using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssCursorProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ImageSourceConverter.Or(Converters.WithOrder(Converters.ImageSourceConverter.Required(), Converters.NumberConverter.Required(), Converters.NumberConverter.Required())).RequiresEnd(Map.Cursors.ToConverter()).OrDefault(SystemCursor.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssCursorProperty()
		: base(PropertyNames.Cursor, PropertyFlags.Inherited)
	{
	}
}
