namespace Microsoft.PerformancePoint.Scorecards;

public interface IParameterPoint
{
	ParameterDefinitionCollection BeginPoints { get; }

	EndPointCollection EndPoints { get; }

	void InitBeginPoints();

	void InitEndPoints();
}
