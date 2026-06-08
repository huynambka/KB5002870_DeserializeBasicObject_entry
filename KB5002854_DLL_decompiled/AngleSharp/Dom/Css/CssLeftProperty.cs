using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssLeftProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.AutoLengthOrPercentConverter.OrDefault(Keywords.Auto);

	internal override IValueConverter Converter => StyleConverter;

	internal CssLeftProperty()
		: base(PropertyNames.Left, PropertyFlags.Unitless | PropertyFlags.Animatable)
	{
	}
}
