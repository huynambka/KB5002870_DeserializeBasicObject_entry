namespace Microsoft.AnalysisServices.Turtle;

public interface INamedObject
{
	string Name { get; }

	bool HasNameChanged { get; }
}
