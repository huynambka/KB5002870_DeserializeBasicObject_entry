using System;

namespace Microsoft.OData;

public interface IContainerProvider
{
	IServiceProvider Container { get; }
}
