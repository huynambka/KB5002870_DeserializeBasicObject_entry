using System.Collections.Generic;
using AngleSharp.Dom.Css;
using AngleSharp.Parser.Css;

namespace AngleSharp.Css;

internal interface IValueConverter
{
	IPropertyValue Convert(IEnumerable<CssToken> value);

	IPropertyValue Construct(CssProperty[] properties);
}
