using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

internal class ExportHelper
{
	public static string GetTranslatedTempFolderPath(string fileName)
	{
		string environmentVariable = Environment.GetEnvironmentVariable("Temp");
		return environmentVariable + "\\" + ((fileName == null) ? "" : fileName);
	}
}
