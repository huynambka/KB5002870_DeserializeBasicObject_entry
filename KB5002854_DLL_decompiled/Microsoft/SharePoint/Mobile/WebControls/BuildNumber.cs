using System.Diagnostics;
using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Mobile.WebControls;

public static class BuildNumber
{
	public static readonly string RMJ;

	public static readonly string RMM;

	public static readonly string RUP;

	public static readonly string RPR;

	public static readonly string FULL;

	static BuildNumber()
	{
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);
		RMJ = versionInfo.FileMajorPart.ToString("d", NumberFormatInfo.InvariantInfo);
		RMM = versionInfo.FileMinorPart.ToString("d", NumberFormatInfo.InvariantInfo);
		RUP = versionInfo.FileBuildPart.ToString("d", NumberFormatInfo.InvariantInfo);
		RPR = versionInfo.FilePrivatePart.ToString("d", NumberFormatInfo.InvariantInfo);
		FULL = versionInfo.FileVersion;
	}
}
