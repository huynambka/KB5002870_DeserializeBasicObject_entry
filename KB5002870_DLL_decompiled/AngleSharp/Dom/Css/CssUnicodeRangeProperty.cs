using AngleSharp.Css;

namespace AngleSharp.Dom.Css;

internal sealed class CssUnicodeRangeProperty : CssProperty
{
	internal override IValueConverter Converter => Converters.Any;

	public CssUnicodeRangeProperty()
		: base(PropertyNames.UnicodeRange)
	{
	}
}
