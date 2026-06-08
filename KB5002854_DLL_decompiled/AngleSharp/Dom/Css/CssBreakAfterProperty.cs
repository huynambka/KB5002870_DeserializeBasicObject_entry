using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBreakAfterProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.BreakModeConverter.OrDefault(BreakMode.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBreakAfterProperty()
		: base(PropertyNames.BreakAfter)
	{
	}
}
