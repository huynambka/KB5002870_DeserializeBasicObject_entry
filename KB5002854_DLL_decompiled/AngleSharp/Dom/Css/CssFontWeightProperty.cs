using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssFontWeightProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.FontWeightConverter.Or(Converters.WeightIntegerConverter).OrDefault(FontWeight.Normal);

	internal override IValueConverter Converter => StyleConverter;

	internal CssFontWeightProperty()
		: base(PropertyNames.FontWeight, PropertyFlags.Inherited | PropertyFlags.Animatable)
	{
	}
}
