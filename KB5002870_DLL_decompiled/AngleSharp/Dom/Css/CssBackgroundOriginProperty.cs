using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBackgroundOriginProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.BoxModelConverter.FromList().OrDefault(BoxModel.PaddingBox);

	internal override IValueConverter Converter => ListConverter;

	internal CssBackgroundOriginProperty()
		: base(PropertyNames.BackgroundOrigin)
	{
	}
}
