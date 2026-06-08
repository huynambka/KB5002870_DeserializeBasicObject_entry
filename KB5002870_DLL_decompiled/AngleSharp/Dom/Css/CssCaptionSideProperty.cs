using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssCaptionSideProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.CaptionSideConverter.OrDefault(value: true);

	internal override IValueConverter Converter => StyleConverter;

	internal CssCaptionSideProperty()
		: base(PropertyNames.CaptionSide)
	{
	}
}
