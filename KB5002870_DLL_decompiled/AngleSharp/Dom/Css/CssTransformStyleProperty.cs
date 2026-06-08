using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTransformStyleProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.Toggle(Keywords.Flat, Keywords.Preserve3d).OrDefault(value: true);

	internal override IValueConverter Converter => StyleConverter;

	internal CssTransformStyleProperty()
		: base(PropertyNames.TransformStyle)
	{
	}
}
