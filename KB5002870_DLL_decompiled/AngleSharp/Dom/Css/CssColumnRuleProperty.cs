using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColumnRuleProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.WithAny(Converters.ColorConverter.Option().For(PropertyNames.ColumnRuleColor), Converters.LineWidthConverter.Option().For(PropertyNames.ColumnRuleWidth), Converters.LineStyleConverter.Option().For(PropertyNames.ColumnRuleStyle)).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssColumnRuleProperty()
		: base(PropertyNames.ColumnRule, PropertyFlags.Animatable)
	{
	}
}
