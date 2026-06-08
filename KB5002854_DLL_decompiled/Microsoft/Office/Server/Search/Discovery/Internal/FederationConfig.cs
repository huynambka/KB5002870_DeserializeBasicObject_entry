using System;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

public class FederationConfig
{
	private string name;

	private Guid id;

	private int type;

	private string webserviceUrl;

	private string version;

	private string userdomain;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public Guid Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public int Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public string WebserviceUrl
	{
		get
		{
			return webserviceUrl;
		}
		set
		{
			webserviceUrl = value;
		}
	}

	public string Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	public string Userdomain
	{
		get
		{
			return userdomain;
		}
		set
		{
			userdomain = value;
		}
	}

	public FederationConfig()
	{
	}

	public FederationConfig(string webserviceUrl)
	{
		this.webserviceUrl = webserviceUrl;
	}

	public bool IsLocalSharePoint()
	{
		if (Id == DiscoveryFederationConstants.LocalFederationId)
		{
			return Type == DiscoveryFederationConstants.LocalSharepointFederationType;
		}
		return false;
	}

	public bool IsExchange()
	{
		return Type == DiscoveryFederationConstants.ExchangeFederationType;
	}
}
