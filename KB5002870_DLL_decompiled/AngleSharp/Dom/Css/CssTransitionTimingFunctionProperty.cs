using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTransitionTimingFunctionProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.TransitionConverter.FromList().OrDefault(Map.TimingFunctions[Keywords.Ease]);

	internal override IValueConverter Converter => ListConverter;

	internal CssTransitionTimingFunctionProperty()
		: base(PropertyNames.TransitionTimingFunction)
	{
	}
}
