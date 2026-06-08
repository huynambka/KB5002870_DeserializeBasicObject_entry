using AngleSharp.Css;

namespace AngleSharp.Dom.Css;

internal sealed class CssUnknownProperty : CssProperty
{
	internal override IValueConverter Converter => Converters.Any;

	internal CssUnknownProperty(string name)
		: base(name)
	{
	}
}
