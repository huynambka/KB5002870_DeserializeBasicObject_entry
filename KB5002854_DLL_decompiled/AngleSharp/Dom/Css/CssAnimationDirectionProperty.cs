using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssAnimationDirectionProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.AnimationDirectionConverter.FromList().OrDefault(AnimationDirection.Normal);

	internal override IValueConverter Converter => ListConverter;

	internal CssAnimationDirectionProperty()
		: base(PropertyNames.AnimationDirection)
	{
	}
}
