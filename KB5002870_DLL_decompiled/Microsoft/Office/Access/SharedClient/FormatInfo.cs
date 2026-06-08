using System;

namespace Microsoft.Office.Access.SharedClient;

[Imported]
public class FormatInfo
{
	[IntrinsicProperty]
	[PreserveCase]
	public string Format { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public string Currency { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public int Precision { get; set; }

	public FormatInfo()
	{
	}

	public FormatInfo(string format, string currencySymbolOverride, int precision)
	{
		Format = format;
		Precision = precision;
		Currency = currencySymbolOverride;
	}

	public bool ValueEquals(FormatInfo formatInfo)
	{
		if (formatInfo == null)
		{
			return false;
		}
		if (Format == formatInfo.Format && Precision == formatInfo.Precision)
		{
			return Currency == formatInfo.Currency;
		}
		return false;
	}
}
