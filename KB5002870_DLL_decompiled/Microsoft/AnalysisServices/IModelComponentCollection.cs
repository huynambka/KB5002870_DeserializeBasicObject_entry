using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("BFF9CB56-3205-452b-B02C-C9603FCDF2C3")]
public interface IModelComponentCollection : ICollection, IEnumerable
{
	IModelComponent Parent { get; }

	bool Contains(IModelComponent obj);

	void Remove(IModelComponent obj);

	void Remove(IModelComponent obj, bool cleanUp);
}
