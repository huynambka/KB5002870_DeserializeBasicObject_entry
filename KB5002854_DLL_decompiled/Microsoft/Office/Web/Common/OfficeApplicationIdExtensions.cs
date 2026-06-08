using Microsoft.Office.Web.RequestParser;

namespace Microsoft.Office.Web.Common;

public static class OfficeApplicationIdExtensions
{
	public static OfficeApplicationId ToOfficeApplicationId(this Application application)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected I4, but got Unknown
		return (application - 2) switch
		{
			1 => OfficeApplicationId.WebExcel, 
			4 => OfficeApplicationId.WebOneNote, 
			2 => OfficeApplicationId.WebPowerPoint, 
			8 => OfficeApplicationId.WebVisio, 
			0 => OfficeApplicationId.WebWord, 
			_ => OfficeApplicationId.Unknown, 
		};
	}
}
