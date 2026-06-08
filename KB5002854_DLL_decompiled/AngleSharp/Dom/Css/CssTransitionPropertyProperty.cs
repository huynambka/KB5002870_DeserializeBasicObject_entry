using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTransitionPropertyProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.AnimatableConverter.FromList().OrNone().OrDefault(Keywords.All);

	internal override IValueConverter Converter => ListConverter;

	internal CssTransitionPropertyProperty()
		: base(PropertyNames.TransitionProperty)
	{
	}
}
