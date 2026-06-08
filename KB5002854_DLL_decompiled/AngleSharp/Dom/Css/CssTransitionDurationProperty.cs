using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTransitionDurationProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.TimeConverter.FromList().OrDefault(Time.Zero);

	internal override IValueConverter Converter => ListConverter;

	internal CssTransitionDurationProperty()
		: base(PropertyNames.TransitionDuration)
	{
	}
}
