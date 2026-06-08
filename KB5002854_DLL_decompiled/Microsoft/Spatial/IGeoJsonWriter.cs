namespace Microsoft.Spatial;

public interface IGeoJsonWriter
{
	void StartObjectScope();

	void EndObjectScope();

	void StartArrayScope();

	void EndArrayScope();

	void AddPropertyName(string name);

	void AddValue(double value);

	void AddValue(string value);
}
