using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssEmptyCellsProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.EmptyCellsConverter.OrDefault(value: true);

	internal override IValueConverter Converter => StyleConverter;

	internal CssEmptyCellsProperty()
		: base(PropertyNames.EmptyCells, PropertyFlags.Inherited)
	{
	}
}
