using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssAnimationPlayStateProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.PlayStateConverter.FromList().OrDefault(PlayState.Running);

	internal override IValueConverter Converter => ListConverter;

	internal CssAnimationPlayStateProperty()
		: base(PropertyNames.AnimationPlayState)
	{
	}
}
