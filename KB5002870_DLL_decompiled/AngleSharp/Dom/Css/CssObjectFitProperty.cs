using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssObjectFitProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ObjectFittingConverter.OrDefault(ObjectFitting.Fill);

	internal override IValueConverter Converter => StyleConverter;

	internal CssObjectFitProperty()
		: base(PropertyNames.ObjectFit)
	{
	}
}
