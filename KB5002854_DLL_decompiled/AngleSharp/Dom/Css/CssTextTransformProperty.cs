using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTextTransformProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.TextTransformConverter.OrDefault(TextTransform.None);

	internal override IValueConverter Converter => StyleConverter;

	internal CssTextTransformProperty()
		: base(PropertyNames.TextTransform, PropertyFlags.Inherited)
	{
	}
}
