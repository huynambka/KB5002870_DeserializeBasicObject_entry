using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColumnRuleColorProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ColorConverter.OrDefault(Color.Transparent);

	internal override IValueConverter Converter => StyleConverter;

	internal CssColumnRuleColorProperty()
		: base(PropertyNames.ColumnRuleColor, PropertyFlags.Animatable)
	{
	}
}
