using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTransformProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.TransformConverter.Many().OrNone().OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssTransformProperty()
		: base(PropertyNames.Transform, PropertyFlags.Animatable)
	{
	}
}
