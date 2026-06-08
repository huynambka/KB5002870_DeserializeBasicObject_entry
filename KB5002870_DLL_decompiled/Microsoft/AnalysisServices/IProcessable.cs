using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("69A3B7FE-4E35-4238-BAD2-EA107BE0694F")]
public interface IProcessable
{
	DateTime LastProcessed { get; }

	AnalysisState State { get; }

	bool CanProcess(ProcessType processType);

	void Process();

	void Process(ProcessType processType);

	void Process(ProcessType processType, ErrorConfiguration errorConfiguration);

	void Process(ProcessType processType, ErrorConfiguration errorConfiguration, XmlaWarningCollection warnings);

	void Process(ProcessType processType, ErrorConfiguration errorConfiguration, XmlaWarningCollection warnings, ImpactDetailCollection impactResult);

	void Process(ProcessType processType, ErrorConfiguration errorConfiguration, XmlaWarningCollection warnings, ImpactDetailCollection impactResult, bool analyzeImpactOnly);
}
