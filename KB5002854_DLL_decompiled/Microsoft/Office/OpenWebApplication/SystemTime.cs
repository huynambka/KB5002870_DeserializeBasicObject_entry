using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.Office.OpenWebApplication;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct SystemTime
{
	public static string ConvertToString(ushort year, ushort month, ushort dayOfWeek, ushort day, ushort hour, ushort minute, ushort second, ushort milliseconds)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:0000}-{1:00}-{2:00}-{3:00}T{4:00}:{5:00}:{6:00}:{7:0000}", year, month, dayOfWeek, day, hour, minute, second, milliseconds);
	}
}
