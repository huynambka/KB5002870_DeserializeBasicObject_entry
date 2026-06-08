namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class ServiceEntry
{
	private object _sync = new object();

	public IService First { get; private set; }

	public IService Last { get; private set; }

	public ServiceEntry(IService service)
	{
		First = service;
		Last = service;
	}

	public void Add(IService service)
	{
		lock (_sync)
		{
			Last.Next = service;
			Last = service;
		}
	}
}
