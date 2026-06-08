using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssPageBreakInsideProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.Assign(Keywords.Auto, BreakMode.Auto).Or(Keywords.Avoid, BreakMode.Avoid).OrDefault(BreakMode.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssPageBreakInsideProperty()
		: base(PropertyNames.PageBreakInside)
	{
	}
}
