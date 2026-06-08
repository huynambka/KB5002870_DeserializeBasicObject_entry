using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssClearProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ClearModeConverter.OrDefault(ClearMode.None);

	internal override IValueConverter Converter => StyleConverter;

	internal CssClearProperty()
		: base(PropertyNames.Clear)
	{
	}
}
