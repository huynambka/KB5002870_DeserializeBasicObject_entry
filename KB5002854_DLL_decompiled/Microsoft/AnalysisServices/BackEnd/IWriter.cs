using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IWriter<C, T> where C : ICollection<T> where T : IDataModelingObject
{
	void WriteToServer(C objectCollection, DataModelingSandbox sandbox);
}
