using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColumnsProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.WithAny(Converters.AutoLengthConverter.Option().For(PropertyNames.ColumnWidth), Converters.OptionalIntegerConverter.Option().For(PropertyNames.ColumnCount)).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssColumnsProperty()
		: base(PropertyNames.Columns, PropertyFlags.Animatable)
	{
	}
}
