using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderCollapseProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.BorderCollapseConverter.OrDefault(value: true);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderCollapseProperty()
		: base(PropertyNames.BorderCollapse, PropertyFlags.Inherited)
	{
	}
}
