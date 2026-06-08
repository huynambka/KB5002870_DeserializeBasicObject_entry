namespace Microsoft.Office.Project.Server.Library;

public interface IPSCacheContainer
{
	string Name { get; }

	void Set<T>(string key, T value);

	bool TryGet<T>(string key, out T value);

	void Invalidate(string key);
}
