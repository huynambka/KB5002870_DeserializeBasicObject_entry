using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBackgroundRepeatProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.BackgroundRepeatsConverter.FromList().OrDefault(BackgroundRepeat.Repeat);

	internal override IValueConverter Converter => ListConverter;

	internal CssBackgroundRepeatProperty()
		: base(PropertyNames.BackgroundRepeat)
	{
	}
}
