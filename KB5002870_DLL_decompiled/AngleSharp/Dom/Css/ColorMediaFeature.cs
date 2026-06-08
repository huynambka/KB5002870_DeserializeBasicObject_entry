using System;
using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class ColorMediaFeature : MediaFeature
{
	internal override IValueConverter Converter
	{
		get
		{
			if (!base.IsMinimum && !base.IsMaximum)
			{
				return Converters.PositiveIntegerConverter.Option(1);
			}
			return Converters.PositiveIntegerConverter;
		}
	}

	public ColorMediaFeature(string name)
		: base(name)
	{
	}

	public override bool Validate(RenderDevice device)
	{
		int num = 1;
		double num2 = Math.Pow(device.ColorBits, 2.0);
		if (base.IsMaximum)
		{
			return num2 <= (double)num;
		}
		if (base.IsMinimum)
		{
			return num2 >= (double)num;
		}
		return (double)num == num2;
	}
}
