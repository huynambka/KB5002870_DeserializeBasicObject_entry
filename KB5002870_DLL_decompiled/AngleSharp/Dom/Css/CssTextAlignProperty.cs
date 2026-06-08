using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTextAlignProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.HorizontalAlignmentConverter.OrDefault(HorizontalAlignment.Left);

	internal override IValueConverter Converter => StyleConverter;

	internal CssTextAlignProperty()
		: base(PropertyNames.TextAlign, PropertyFlags.Inherited)
	{
	}
}
