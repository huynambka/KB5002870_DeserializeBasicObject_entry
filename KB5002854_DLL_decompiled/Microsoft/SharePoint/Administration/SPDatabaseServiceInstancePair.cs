namespace Microsoft.SharePoint.Administration;

public class SPDatabaseServiceInstancePair
{
	private readonly SPDatabaseServiceInstance _serviceInstance;

	private readonly SPDatabaseServiceInstance _failoverServiceInstance;

	public SPDatabaseServiceInstance ServiceInstance => _serviceInstance;

	public SPDatabaseServiceInstance FailoverServiceInstance => _failoverServiceInstance;

	public SPDatabaseServiceInstancePair(SPDatabaseServiceInstance serviceInstance, SPDatabaseServiceInstance failoverServiceInstance)
	{
		_serviceInstance = serviceInstance;
		_failoverServiceInstance = failoverServiceInstance;
	}
}
