using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBackgroundClipProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.BoxModelConverter.FromList().OrDefault(BoxModel.BorderBox);

	internal override IValueConverter Converter => ListConverter;

	internal CssBackgroundClipProperty()
		: base(PropertyNames.BackgroundClip)
	{
	}
}
