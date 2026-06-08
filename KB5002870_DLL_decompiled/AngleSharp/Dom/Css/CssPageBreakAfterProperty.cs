using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssPageBreakAfterProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.PageBreakModeConverter.OrDefault(BreakMode.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssPageBreakAfterProperty()
		: base(PropertyNames.PageBreakAfter)
	{
	}
}
