namespace Cobalt;

public class DeltaSyncConfig
{
	public UnitOfChangeAnalysis.AnalysisTypes AnalysisType { get; private set; }

	public DeltaSyncConfig(UnitOfChangeAnalysis.AnalysisTypes analysisType)
	{
		AnalysisType = analysisType;
	}
}
