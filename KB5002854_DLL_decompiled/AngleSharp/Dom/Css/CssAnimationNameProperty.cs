using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssAnimationNameProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.IdentifierConverter.FromList().OrNone().OrDefault();

	internal override IValueConverter Converter => ListConverter;

	internal CssAnimationNameProperty()
		: base(PropertyNames.AnimationName)
	{
	}
}
