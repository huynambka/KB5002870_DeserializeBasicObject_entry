using System.Collections.Generic;
using AngleSharp.Extensions;
using AngleSharp.Parser.Css;

namespace AngleSharp.Css.ValueConverters;

internal sealed class LinearGradientConverter : GradientConverter
{
	private readonly IValueConverter _converter;

	public LinearGradientConverter(bool repeating)
		: base(repeating)
	{
		_converter = Converters.AngleConverter.Or(Converters.SideOrCornerConverter.StartsWithKeyword(Keywords.To));
	}

	protected override IPropertyValue ConvertFirstArgument(IEnumerable<CssToken> value)
	{
		return _converter.Convert(value);
	}
}
