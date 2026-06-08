using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class Convert
{
	public const int DataEditUnitsPerWebProj = 10000;

	public static readonly int DataEditWorkPerWebProj = Microsoft.Office.Project.Library.Constants.WinProjWorkUnitsPerWebProjUnit;

	public static readonly CalendarExternalData TwentyFourHourCalendar = new CalendarExternalData();

	private static readonly ConvertToDataEdit m_toDataEdit = new ConvertToDataEdit();

	private static readonly ConvertToWebProj m_toWebProj = new ConvertToWebProj();

	private static readonly ConvertToDatabase m_toDatabase = new ConvertToDatabase();

	public static ConvertToDataEdit ToDataEdit => m_toDataEdit;

	public static ConvertToWebProj ToWebProj => m_toWebProj;

	public static ConvertToDatabase ToDatabase => m_toDatabase;

	private Convert()
	{
	}
}
