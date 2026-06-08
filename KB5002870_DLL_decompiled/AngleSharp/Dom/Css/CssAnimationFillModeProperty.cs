using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssAnimationFillModeProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.AnimationFillStyleConverter.FromList().OrDefault(AnimationFillStyle.None);

	internal override IValueConverter Converter => ListConverter;

	internal CssAnimationFillModeProperty()
		: base(PropertyNames.AnimationFillMode)
	{
	}
}
