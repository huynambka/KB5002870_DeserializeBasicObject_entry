namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

public interface INamedPlugInResolver<T> where T : NamedPlugIn
{
	T Resolve(string name);

	T Resolve(string name, string namespaceValue);
}
