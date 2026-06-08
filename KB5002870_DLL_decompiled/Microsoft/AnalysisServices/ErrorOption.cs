using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("28EB23D5-9CB3-4ac6-9AE9-79D6FEE6114B")]
public enum ErrorOption
{
	IgnoreError,
	ReportAndContinue,
	ReportAndStop
}
