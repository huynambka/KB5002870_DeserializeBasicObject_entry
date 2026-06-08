using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColumnGapProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LengthOrNormalConverter.OrDefault(new Length(1f, Length.Unit.Em));

	internal override IValueConverter Converter => StyleConverter;

	internal CssColumnGapProperty()
		: base(PropertyNames.ColumnGap, PropertyFlags.Animatable)
	{
	}
}
