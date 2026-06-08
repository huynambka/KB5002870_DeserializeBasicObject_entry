using System;

namespace Microsoft.Office.Project.Server.Library;

public class TimesheetConst
{
	public const int OneHourOfWork = 60000;

	public static readonly Guid const_StandardLineClassGuid = new Guid("FCDB0E4E-B9C7-4A39-804F-FA44796F71A0");

	public static readonly Guid const_SickTimeLineClassGuid = new Guid("D99828C2-97BE-457B-A376-7876824EA0CE");

	public static readonly Guid const_VacationLineClassGuid = new Guid("60E3ADC6-6D30-4034-82DA-899231460BEC");

	public static readonly Guid const_AdministrativeLineClassGuid = new Guid("20492C14-D411-4E3C-9C64-E17151104486");

	public static readonly Guid const_AdminTimeProjectGuid = new Guid("e38038fa-f8ca-47d1-bfd4-6b45b8462972");

	public static readonly Guid const_UnverifiedProjectGuid = new Guid("cbbeeaf0-ca14-44ab-8a26-665d0cb086b4");

	public static readonly Guid const_TotalLineGuid = new Guid("9F076A35-1394-4c6b-950A-AEE4179FEBDC");
}
