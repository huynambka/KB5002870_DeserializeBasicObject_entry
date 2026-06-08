using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssCounterIncrementProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.Continuous(Converters.WithOrder(Converters.IdentifierConverter.Required(), Converters.IntegerConverter.Option(1))).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssCounterIncrementProperty()
		: base(PropertyNames.CounterIncrement)
	{
	}
}
