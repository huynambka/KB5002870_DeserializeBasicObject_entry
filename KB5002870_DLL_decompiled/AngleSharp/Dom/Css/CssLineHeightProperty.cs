using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssLineHeightProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LineHeightConverter.OrDefault(new Length(120f, Length.Unit.Percent));

	internal override IValueConverter Converter => StyleConverter;

	internal CssLineHeightProperty()
		: base(PropertyNames.LineHeight, PropertyFlags.Inherited | PropertyFlags.Animatable)
	{
	}
}
