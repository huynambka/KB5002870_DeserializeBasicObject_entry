using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface IMethodExecutionInfo : IExecutionInfo, IDisposable
{
	object[] Parameters { get; }

	IMethodInstance MethodInstance { get; }

	Type SystemUtilityType { get; }

	IFilterCollection Filters { get; }
}
