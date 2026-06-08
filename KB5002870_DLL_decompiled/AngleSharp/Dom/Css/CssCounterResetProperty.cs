using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssCounterResetProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.Continuous(Converters.WithOrder(Converters.IdentifierConverter.Required(), Converters.IntegerConverter.Option(0))).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssCounterResetProperty()
		: base(PropertyNames.CounterReset)
	{
	}
}
