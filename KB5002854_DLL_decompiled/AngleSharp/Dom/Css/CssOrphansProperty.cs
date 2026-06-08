using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssOrphansProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.NaturalIntegerConverter.OrDefault(2);

	internal override IValueConverter Converter => StyleConverter;

	internal CssOrphansProperty()
		: base(PropertyNames.Orphans, PropertyFlags.Inherited)
	{
	}
}
