using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.BusinessData.Runtime;

public interface IBatchableEntityInstanceEnumerator : IEntityInstanceEnumerator, IEnumerator<IEntityInstance>, IDisposable, IEnumerator, ICloseable
{
	IFilterCollection Filters { get; }

	bool IsBatchingEnabled { get; set; }

	event BatchCompletionEventHandler OnBatchCompletion;
}
