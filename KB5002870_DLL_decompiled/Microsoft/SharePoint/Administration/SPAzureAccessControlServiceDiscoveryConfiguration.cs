using System;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAzureAccessControlServiceDiscoveryConfiguration : SPAutoSerializingObject
{
	[Persisted]
	private string m_SecurityTokenServiceName;

	[Persisted]
	private Uri m_OAuthS2SEndpointUri;

	[Persisted]
	private Uri m_DelegationManagementServiceEndpointUri;

	[Persisted]
	private Uri m_DelegationTokenIssuanceEndpointUri;

	public string SecurityTokenServiceName
	{
		get
		{
			return m_SecurityTokenServiceName;
		}
		set
		{
			m_SecurityTokenServiceName = value;
		}
	}

	public Uri OAuthS2SEndpointUri
	{
		get
		{
			return m_OAuthS2SEndpointUri;
		}
		set
		{
			m_OAuthS2SEndpointUri = value;
		}
	}

	public Uri DelegationManagementServiceEndpointUri
	{
		get
		{
			return m_DelegationManagementServiceEndpointUri;
		}
		set
		{
			m_DelegationManagementServiceEndpointUri = value;
		}
	}

	public Uri DelegationTokenIssuanceEndpointUri
	{
		get
		{
			return m_DelegationTokenIssuanceEndpointUri;
		}
		set
		{
			m_DelegationTokenIssuanceEndpointUri = value;
		}
	}
}
