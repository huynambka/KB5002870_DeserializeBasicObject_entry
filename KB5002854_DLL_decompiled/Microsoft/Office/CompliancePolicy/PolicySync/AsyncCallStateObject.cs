namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal class AsyncCallStateObject
{
	public object CallerStateObject { get; private set; }

	internal IPooledServiceProxy<IPolicySyncWebserviceClient> ProxyToUse { get; private set; }

	internal TenantCookie TenantCookie { get; private set; }

	public AsyncCallStateObject(object callerStateObject, IPooledServiceProxy<IPolicySyncWebserviceClient> proxyToUse, TenantCookie tenantCookie = null)
	{
		ArgumentValidator.ThrowIfNull("proxyToUse", proxyToUse);
		CallerStateObject = callerStateObject;
		ProxyToUse = proxyToUse;
		TenantCookie = tenantCookie;
	}
}
