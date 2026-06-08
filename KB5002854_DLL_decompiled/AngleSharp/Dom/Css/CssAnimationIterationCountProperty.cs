using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssAnimationIterationCountProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.PositiveOrInfiniteNumberConverter.FromList().OrDefault(1f);

	internal override IValueConverter Converter => ListConverter;

	internal CssAnimationIterationCountProperty()
		: base(PropertyNames.AnimationIterationCount)
	{
	}
}
