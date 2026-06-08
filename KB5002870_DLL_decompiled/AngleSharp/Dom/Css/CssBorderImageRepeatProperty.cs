using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderImageRepeatProperty : CssProperty
{
	internal static readonly IValueConverter TheConverter = Map.BorderRepeatModes.ToConverter().Many(1, 2);

	private static readonly IValueConverter StyleConverter = TheConverter.OrDefault(BorderRepeat.Stretch);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderImageRepeatProperty()
		: base(PropertyNames.BorderImageRepeat)
	{
	}
}
