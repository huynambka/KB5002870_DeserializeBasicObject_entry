using System.IO;

namespace Microsoft.Office.Web.Common;

public class WacCommonConfig
{
	private static string _complianceCleanupFolderPath = "wac\\ComplianceCleanup";

	private static string _complianceSafeToKeep = "wac\\ComplianceSafeToKeep";

	public static string WacDataDirectoryCleanup = Path.Combine(Config.DataDirectory, _complianceCleanupFolderPath);

	public static string WacDataDirectoryKeep = Path.Combine(Config.DataDirectory, _complianceSafeToKeep);
}
