using System;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

internal interface IRemoteServiceCallExecutor<TService> : IDisposable where TService : class
{
	TResult RemoteCall<TResult>(Func<TService, TResult> callback, int maxRetries);

	void RemoteCall(Action<TService> callback, int maxRetries);
}
