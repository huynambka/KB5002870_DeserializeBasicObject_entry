using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTableLayoutProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.TableLayoutConverter.OrDefault(value: false);

	internal override IValueConverter Converter => StyleConverter;

	internal CssTableLayoutProperty()
		: base(PropertyNames.TableLayout)
	{
	}
}
