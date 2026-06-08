using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.SoapServer;

[Guid("D106059D-F4DD-4EAA-84B2-8118A15CCA3C")]
public class EmbedProvider : SPPersistedObject
{
	[Persisted]
	private string providerName;

	[Persisted]
	private Dictionary<string, DataProviderType> serviceUrl = new Dictionary<string, DataProviderType>();

	[Persisted]
	private List<string> schemes = new List<string>();

	public string ProviderName
	{
		get
		{
			return providerName;
		}
		set
		{
			providerName = value;
		}
	}

	public Dictionary<string, DataProviderType> ServiceUrl
	{
		get
		{
			return serviceUrl;
		}
		set
		{
			serviceUrl = value;
		}
	}

	public List<string> Schemes
	{
		get
		{
			return schemes;
		}
		set
		{
			schemes = value;
		}
	}

	public bool IsTypeSupported(DataProviderType dataProviderType)
	{
		foreach (KeyValuePair<string, DataProviderType> item in ServiceUrl)
		{
			if (item.Value == dataProviderType)
			{
				return true;
			}
		}
		return false;
	}
}
