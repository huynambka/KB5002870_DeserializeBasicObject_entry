using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingObjectReference
{
	string LastKnownName { get; }

	ObjectPath ObjectPath { get; }

	bool IsValid(DataModelingSandbox sandbox);
}
public interface IDataModelingObjectReference<T> : IDataModelingObjectReference
{
	T Resolve(DataModelingSandbox sandbox);

	bool TryResolve(DataModelingSandbox sandbox, out T result);
}
