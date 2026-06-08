using Microsoft.Office.Web.RequestParser;

namespace Microsoft.Office.Web.Common;

public static class OfficeApplicationIdConverter
{
	public static string ToApplicationString(this OfficeApplicationId applicationId)
	{
		string result = string.Empty;
		switch (applicationId)
		{
		case OfficeApplicationId.WebWord:
			result = FlightContext.WordAppName;
			break;
		case OfficeApplicationId.WebPowerPoint:
			result = FlightContext.PowerPointAppName;
			break;
		case OfficeApplicationId.WebExcel:
			result = FlightContext.ExcelAppName;
			break;
		case OfficeApplicationId.WebOneNote:
			result = FlightContext.OneNoteAppName;
			break;
		case OfficeApplicationId.WebVisio:
			result = FlightContext.VisioAppName;
			break;
		}
		return result;
	}

	public static string ToApplicationString(this string applicationId)
	{
		string result = string.Empty;
		switch (applicationId.ToUpperInvariant())
		{
		case "WORD":
			result = FlightContext.WordAppName;
			break;
		case "POWERPOINT":
			result = FlightContext.PowerPointAppName;
			break;
		case "EXCEL":
			result = FlightContext.ExcelAppName;
			break;
		case "ONENOTE":
			result = FlightContext.OneNoteAppName;
			break;
		case "VISIO":
			result = FlightContext.VisioAppName;
			break;
		}
		return result;
	}

	public static string ToApplicationString(this Application applicationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		string result = string.Empty;
		switch (applicationId - 2)
		{
		case 0:
			result = FlightContext.WordAppName;
			break;
		case 2:
			result = FlightContext.PowerPointAppName;
			break;
		case 1:
			result = FlightContext.ExcelAppName;
			break;
		case 4:
			result = FlightContext.OneNoteAppName;
			break;
		case 8:
			result = FlightContext.VisioAppName;
			break;
		}
		return result;
	}
}
