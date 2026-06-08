using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColumnRuleStyleProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LineStyleConverter.OrDefault(LineStyle.None);

	internal override IValueConverter Converter => StyleConverter;

	internal CssColumnRuleStyleProperty()
		: base(PropertyNames.ColumnRuleStyle)
	{
	}
}
