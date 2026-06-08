using System;
using System.Diagnostics;
using System.Reflection;

namespace Microsoft.SharePoint.Client;

internal class OfficeVersionInternal
{
	public const int MajorBuildVersion = 16;

	public const int PreviousMajorBuildVersion = 14;

	public const int MaxCompatibilityLevel = 15;

	public const string MajorVersion = "16";

	public const string PreviousVersion = "14";

	public const string MaxCompatibility = "15";

	public const string MajorVersionDotZero = "16.0";

	public const string PreviousVersionDotZero = "14.0";

	public const string AssemblyVersion = "16.0.0.0";

	public const string WssMajorVersion = "4";

	public static readonly string FullBuildVersion = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion ?? "0.0.0.0";

	public static readonly string FullBuildBase = new Version(FullBuildVersion).ToString(3) + ".0";

	private OfficeVersionInternal()
	{
	}
}
