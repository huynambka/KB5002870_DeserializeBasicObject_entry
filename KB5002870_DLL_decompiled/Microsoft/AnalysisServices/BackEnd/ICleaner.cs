using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface ICleaner<C, T> where C : ICollection<T> where T : IDataModelingObject
{
	void Clean(C objectCollection, DataModelingSandboxAmo sandbox);
}
