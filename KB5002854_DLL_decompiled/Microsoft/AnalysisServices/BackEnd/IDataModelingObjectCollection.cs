using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingObjectCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	T this[string name] { get; }

	DataModelingSandbox Sandbox { get; }

	bool Contains(string name);

	bool TryGetObject(string name, out T dataModelingObject);

	bool Remove(string name);

	void SuspendUpdate();

	void ResumeUpdate();

	void ResumeUpdate(SandboxUpdateOptions updateOptions);

	void UpdateNowOrLater();
}
