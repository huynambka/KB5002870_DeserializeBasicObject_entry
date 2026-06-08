using System;

namespace Microsoft.Office.Server.Search.WebServices;

public interface IElevatedExecutor<T>
{
	T Execute(Guid realmId, Guid subscriptionId, Func<T> action);
}
