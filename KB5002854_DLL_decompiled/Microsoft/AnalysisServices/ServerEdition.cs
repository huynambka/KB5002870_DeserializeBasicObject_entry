using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("AD7AE324-F5BD-4e52-8BF7-B228C23C0E95")]
public enum ServerEdition
{
	Standard,
	Standard64,
	Enterprise,
	Enterprise64,
	Developer,
	Developer64,
	Evaluation,
	Evaluation64,
	LocalCube,
	LocalCube64,
	BusinessIntelligence,
	BusinessIntelligence64,
	EnterpriseCore,
	EnterpriseCore64
}
