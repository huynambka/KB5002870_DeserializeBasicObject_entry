using System;

namespace Microsoft.SharePoint.Client.Services;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class ServiceFactoryUsingAuthSchemeInEndpointAddressAttribute : Attribute
{
	private bool m_usingAuthSchemeInEndpointAddress = true;

	public bool UsingAuthSchemeInEndpointAddress
	{
		get
		{
			return m_usingAuthSchemeInEndpointAddress;
		}
		set
		{
			m_usingAuthSchemeInEndpointAddress = value;
		}
	}
}
