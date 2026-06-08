using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct AdminConsts
{
	public const int PeriodType_EverSent = 0;

	public const int PeriodType_OlderThan = 1;

	public const int PeriodType_SentBtw = 2;

	public const string UserAccountDirectoryPath = "UserAccountDirectoryPath";
}
