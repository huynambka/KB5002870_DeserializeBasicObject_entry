using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBreakBeforeProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.BreakModeConverter.OrDefault(BreakMode.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBreakBeforeProperty()
		: base(PropertyNames.BreakBefore)
	{
	}
}
