using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColumnRuleWidthProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LineWidthConverter.OrDefault(Length.Medium);

	internal override IValueConverter Converter => StyleConverter;

	internal CssColumnRuleWidthProperty()
		: base(PropertyNames.ColumnRuleWidth, PropertyFlags.Animatable)
	{
	}
}
