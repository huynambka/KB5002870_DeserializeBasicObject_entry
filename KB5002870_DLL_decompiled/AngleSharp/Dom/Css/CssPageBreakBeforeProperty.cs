using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssPageBreakBeforeProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.PageBreakModeConverter.OrDefault(BreakMode.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssPageBreakBeforeProperty()
		: base(PropertyNames.PageBreakBefore)
	{
	}
}
