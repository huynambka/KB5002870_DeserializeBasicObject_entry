using System;
using System.IO;
using System.Reflection;

namespace Microsoft.AnalysisServices.AdomdClient;

internal static class LocalExcelVar
{
	internal const string MSMGDSRV = "msmgdsrv_xl.dll";

	internal const bool IsLocalExcel = true;

	internal static readonly string MSMDLOCAL_PATH = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\msmdlocal_xl.dll";

	internal static readonly string MSMDLOCAL_FALLBACK_PATH = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles), "Microsoft Shared\\OFFICE16\\DataModel\\msmdlocal_xl.dll");
}
