using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Offlining;

namespace Microsoft.BusinessData.Runtime;

internal interface IOfflineExecutionContext : IExecutionContext, IDisposable
{
	IOperation LastOperation { get; }

	void CreateDependencies(IEnumerable<IOperation> explicitDependencies);
}
