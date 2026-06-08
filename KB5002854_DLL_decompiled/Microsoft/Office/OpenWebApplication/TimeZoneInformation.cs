using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.Office.OpenWebApplication;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct TimeZoneInformation
{
	private const string TimeZoneFormatSpecification = "{0:+0000;-0000;+0000}#{1}#{2:+0000;-0000;+0000}#{3}#{4:+0000;-0000;+0000}";

	private const string BiasFormatSpecification = "+0000;-0000;+0000";

	private const string TimeZoneDelimiter = "#";

	internal const string SystemTimeFormatSpecification = "{0:0000}-{1:00}-{2:00}-{3:00}T{4:00}:{5:00}:{6:00}:{7:0000}";

	public static string ConvertToString(int bias, string standardDate, int standardBias, string daylightDate, int daylightBias)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:+0000;-0000;+0000}#{1}#{2:+0000;-0000;+0000}#{3}#{4:+0000;-0000;+0000}", bias, standardDate, standardBias, daylightDate, daylightBias);
	}
}
