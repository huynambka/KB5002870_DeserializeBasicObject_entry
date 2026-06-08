using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBackgroundImageProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.MultipleImageSourceConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBackgroundImageProperty()
		: base(PropertyNames.BackgroundImage)
	{
	}
}
