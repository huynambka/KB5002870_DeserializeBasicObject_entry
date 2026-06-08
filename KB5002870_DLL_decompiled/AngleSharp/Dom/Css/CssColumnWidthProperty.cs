using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColumnWidthProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.AutoLengthConverter.OrDefault(Keywords.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssColumnWidthProperty()
		: base(PropertyNames.ColumnWidth, PropertyFlags.Animatable)
	{
	}
}
