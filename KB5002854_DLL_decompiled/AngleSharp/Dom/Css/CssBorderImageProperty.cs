using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderImageProperty : CssShorthandProperty
{
	private static readonly IValueConverter ImageConverter = Converters.WithAny(Converters.OptionalImageSourceConverter.Option().For(PropertyNames.BorderImageSource), Converters.WithOrder(CssBorderImageSliceProperty.TheConverter.Option().For(PropertyNames.BorderImageSlice), CssBorderImageWidthProperty.TheConverter.StartsWithDelimiter().Option().For(PropertyNames.BorderImageWidth), CssBorderImageOutsetProperty.TheConverter.StartsWithDelimiter().Option().For(PropertyNames.BorderImageOutset)), CssBorderImageRepeatProperty.TheConverter.Option().For(PropertyNames.BorderImageRepeat)).OrDefault();

	internal override IValueConverter Converter => ImageConverter;

	internal CssBorderImageProperty()
		: base(PropertyNames.BorderImage)
	{
	}
}
