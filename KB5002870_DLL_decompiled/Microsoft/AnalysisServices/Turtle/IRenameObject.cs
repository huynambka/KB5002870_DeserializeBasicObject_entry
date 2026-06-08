namespace Microsoft.AnalysisServices.Turtle;

public interface IRenameObject
{
	string Name { get; set; }

	void Rename(string newName);
}
