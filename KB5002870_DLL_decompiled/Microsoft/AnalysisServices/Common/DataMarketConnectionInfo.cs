using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.Common;

public class DataMarketConnectionInfo
{
	private const string RegistryKey = "SOFTWARE\\Microsoft\\Office\\15.0\\PowerPivot\\DataMarketConnectionInfo";

	private static DataMarketConnectionInfo Default = new DataMarketConnectionInfo
	{
		InitialUriFormat = "https://datamarket.azure.com/embedded/catalog?client_id={0}&require_query=true&require_authcode=true",
		ConnectionPropertiesUriFormat = "https://datamarket.azure.com/embedded/consent?client_id={0}&response_type=code&x_permissions=account",
		ServiceDocumentUriFormat = "https://api.datamarket.azure.com/data.ashx/{0}",
		BaseUrlFmt = "https://api.datamarket.azure.com/data.ashx/{0}/{1}",
		QueryPageUrlFmt = "https://datamarket.azure.com/embedded/query?client_id={0}&offer_id={1}&queries={2}&require_authcode=true",
		OAuthClientId = "PowerPivotExcel15",
		OAuthClientRedirectUri = "https://datamarket.azure.com/embedded/result",
		OAuthTokenUri = "https://datamarket.accesscontrol.windows.net/v2/OAuth2-13",
		OAuthScope = "https://api.datamarket.azure.com/"
	};

	public string BaseUrlFmt { get; set; }

	public string QueryPageUrlFmt { get; set; }

	public string ServiceDocumentUriFormat { get; set; }

	public string InitialUri => string.Format(CultureInfo.InvariantCulture, InitialUriFormat, OAuthClientId);

	public string InitialUriFormat { get; set; }

	public string ConnectionPropertiesUri => string.Format(CultureInfo.InvariantCulture, ConnectionPropertiesUriFormat, OAuthClientId);

	public string ConnectionPropertiesUriFormat { get; set; }

	public string ResultUri { get; set; }

	public string OAuthClientId { get; set; }

	public string OAuthClientRedirectUri { get; set; }

	public string OAuthTokenUri { get; set; }

	public string OAuthScope { get; set; }

	public DataMarketConnectionInfo()
	{
	}

	public DataMarketConnectionInfo(DataMarketConnectionInfo other)
	{
		InitialUriFormat = other.InitialUriFormat;
		ConnectionPropertiesUriFormat = other.ConnectionPropertiesUriFormat;
		ResultUri = other.ResultUri;
		OAuthClientId = other.OAuthClientId;
		OAuthClientRedirectUri = other.OAuthClientRedirectUri;
		OAuthTokenUri = other.OAuthTokenUri;
		OAuthScope = other.OAuthScope;
		ServiceDocumentUriFormat = other.ServiceDocumentUriFormat;
		BaseUrlFmt = other.BaseUrlFmt;
		QueryPageUrlFmt = other.QueryPageUrlFmt;
	}

	public static DataMarketConnectionInfo GetConnectionInfo()
	{
		DataMarketConnectionInfo dataMarketConnectionInfo = Default;
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office\\15.0\\PowerPivot\\DataMarketConnectionInfo");
			if (registryKey != null)
			{
				using (registryKey)
				{
					string[] valueNames = registryKey.GetValueNames();
					if (valueNames != null)
					{
						string[] array = valueNames;
						foreach (string text in array)
						{
							PropertyInfo[] properties = typeof(DataMarketConnectionInfo).GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty);
							foreach (PropertyInfo propertyInfo in properties)
							{
								if (propertyInfo.Name.Equals(text, StringComparison.OrdinalIgnoreCase) && registryKey.GetValueKind(text) == RegistryValueKind.String)
								{
									try
									{
										string value = (string)registryKey.GetValue(text);
										propertyInfo.SetValue(dataMarketConnectionInfo, value, null);
									}
									catch
									{
									}
								}
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		return dataMarketConnectionInfo;
	}
}
