using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("663B8189-4FAF-48ef-A447-394B615D45F0")]
public interface INamedComponentCollection : IModelComponentCollection, ICollection, IEnumerable
{
	string GetNewName();

	string GetNewName(string prefix);

	string GetNewID();

	string GetNewID(string prefix);

	bool ContainsName(string name);

	bool Contains(string id);
}
