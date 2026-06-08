using System;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.Runtime;

public interface IExecutionContext : IDisposable
{
	IReadOnlyCollection<IExecutionInfo> ExecutedMethods { get; }

	object this[string propertyName] { get; set; }

	event ExecutionEventHandler MethodExecuting;

	event ExecutionEventHandler MethodExecuted;

	bool IsPropertyDefined(string propertyName);

	bool UndefineProperty(string propertyName);

	void ManageProperty(string propertyName);

	void UnManageProperty(string propertyName);

	bool IsManagedProperty(string propertyName);
}
