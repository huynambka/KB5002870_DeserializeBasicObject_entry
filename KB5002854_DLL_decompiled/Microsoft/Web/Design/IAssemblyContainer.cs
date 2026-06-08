namespace Microsoft.Web.Design;

internal interface IAssemblyContainer
{
	void AddAssembly(string path);

	void ClearAssemblies();

	void RemoveAssembly(string path);

	void SetAssemblies(string[] paths);
}
