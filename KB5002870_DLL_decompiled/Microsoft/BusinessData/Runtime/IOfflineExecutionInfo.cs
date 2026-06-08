using System;
using Microsoft.BusinessData.Offlining;

namespace Microsoft.BusinessData.Runtime;

internal interface IOfflineExecutionInfo : IExecutionInfo, IDisposable
{
	bool HasOperation { get; }

	IOperation Operation { get; }
}
