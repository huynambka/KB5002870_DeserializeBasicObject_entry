using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IReader<C, T> where C : ICollection<T> where T : IDataModelingObject
{
	IEnumerable<T> ReadFromServer(C collection, DataModelingSandbox sandbox);
}
