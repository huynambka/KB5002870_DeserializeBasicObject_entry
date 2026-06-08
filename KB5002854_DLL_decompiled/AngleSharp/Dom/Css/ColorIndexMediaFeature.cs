using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class ColorIndexMediaFeature : MediaFeature
{
	internal override IValueConverter Converter
	{
		get
		{
			if (!base.IsMinimum && !base.IsMaximum)
			{
				return Converters.NaturalIntegerConverter.Option(1);
			}
			return Converters.NaturalIntegerConverter;
		}
	}

	public ColorIndexMediaFeature(string name)
		: base(name)
	{
	}

	public override bool Validate(RenderDevice device)
	{
		int num = 0;
		int colorBits = device.ColorBits;
		if (base.IsMaximum)
		{
			return colorBits <= num;
		}
		if (base.IsMinimum)
		{
			return colorBits >= num;
		}
		return num == colorBits;
	}
}
