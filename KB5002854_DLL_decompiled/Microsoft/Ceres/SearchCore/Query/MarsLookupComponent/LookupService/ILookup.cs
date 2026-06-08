using System;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal interface ILookup<T>
{
	T Run(TimeSpan timeout, EventTimer timer);
}
