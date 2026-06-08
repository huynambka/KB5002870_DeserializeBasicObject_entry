using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssAnimationTimingFunctionProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.TransitionConverter.FromList().OrDefault(Map.TimingFunctions[Keywords.Ease]);

	internal override IValueConverter Converter => ListConverter;

	internal CssAnimationTimingFunctionProperty()
		: base(PropertyNames.AnimationTimingFunction)
	{
	}
}
