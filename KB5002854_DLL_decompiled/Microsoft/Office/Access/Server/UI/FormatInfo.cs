namespace Microsoft.Office.Access.Server.UI;

public class FormatInfo
{
	public string Format { get; set; }

	public string Currency { get; set; }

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
}
