using AngleSharp.Css;

namespace AngleSharp.Dom.Css;

internal sealed class CssSrcProperty : CssProperty
{
	internal override IValueConverter Converter => Converters.Any;

	public CssSrcProperty()
		: base(PropertyNames.Src)
	{
	}
}
