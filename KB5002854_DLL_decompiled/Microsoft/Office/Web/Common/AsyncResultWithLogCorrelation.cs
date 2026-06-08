using System;
using Microsoft.Office.Web.Common.ServiceDefinitions;

namespace Microsoft.Office.Web.Common;

public class AsyncResultWithLogCorrelation<T> : AsyncResult<T>
{
	public readonly RemoteCorrelationData Correlation;

	public AsyncResultWithLogCorrelation(AsyncCallback callback, object state)
		: base(callback, state)
	{
		Correlation = new RemoteCorrelationData();
	}
}
