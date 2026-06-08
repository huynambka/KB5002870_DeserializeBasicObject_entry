using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderImageSliceProperty : CssProperty
{
	internal static readonly IValueConverter TheConverter = Converters.WithAny(Converters.BorderSliceConverter.Option(new Length(100f, Length.Unit.Percent)), Converters.BorderSliceConverter.Option(), Converters.BorderSliceConverter.Option(), Converters.BorderSliceConverter.Option(), Converters.Assign(Keywords.Fill, result: true).Option(defaultValue: false));

	private static readonly IValueConverter StyleConverter = TheConverter.OrDefault(Length.Full);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderImageSliceProperty()
		: base(PropertyNames.BorderImageSlice)
	{
	}
}
