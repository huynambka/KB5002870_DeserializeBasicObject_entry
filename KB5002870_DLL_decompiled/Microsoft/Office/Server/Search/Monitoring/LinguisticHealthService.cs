using System;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.Monitoring;

[Obsolete("This class is unused - TODO: Remove")]
public sealed class LinguisticHealthService
{
	private static readonly LinguisticHealthService instance = new LinguisticHealthService();

	public DictionaryHealthAnalyzer CustomDictionaryHealthAnalyzer = new DictionaryHealthAnalyzer("Microsoft.CustomDictionaryDeployment");

	public DictionaryHealthAnalyzer SpellingDictionaryUpdateHealthAnalyzer = new DictionaryHealthAnalyzer("Microsoft.ContentAlignmentFlow");

	public DictionaryHealthAnalyzer QueryClassificationDictionaryHealthAnalyzer = new DictionaryHealthAnalyzer("Microsoft.QueryClassificationDictionaryCompilationFlow");

	public static LinguisticHealthService Instance => instance;

	public DateTime StartupTime { get; private set; }

	public string HostName { get; private set; }

	public string ProcessName { get; private set; }

	private LinguisticHealthService()
	{
		StartupTime = DateTime.UtcNow;
		HostName = Environment.MachineName;
		ProcessName = Process.GetCurrentProcess().ProcessName;
		ULS.SendTraceTag(2168337u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, string.Format(CultureInfo.InvariantCulture, "LHS- Instantiated LinguisticHealthService on host: {0}, process: {1}", new object[2] { HostName, ProcessName }));
	}
}
