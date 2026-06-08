namespace Microsoft.OData;

internal class ServicePrototype<TService>
{
	public TService Instance { get; private set; }

	public ServicePrototype(TService instance)
	{
		Instance = instance;
	}
}
