using System;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Description;

namespace Microsoft.SharePoint.Client.Services;

internal static class ServiceUtility
{
	public static HttpClientCredentialType ClientCredentialTypeFromAuthenticationScheme(AuthenticationSchemes oneAuthScheme)
	{
		HttpClientCredentialType result = HttpClientCredentialType.None;
		switch (oneAuthScheme)
		{
		case AuthenticationSchemes.Digest:
			result = HttpClientCredentialType.Digest;
			break;
		case AuthenticationSchemes.Negotiate:
		case AuthenticationSchemes.IntegratedWindowsAuthentication:
			result = HttpClientCredentialType.Windows;
			break;
		case AuthenticationSchemes.Ntlm:
			result = HttpClientCredentialType.Ntlm;
			break;
		case AuthenticationSchemes.Basic:
			result = HttpClientCredentialType.Basic;
			break;
		case AuthenticationSchemes.Anonymous:
			result = HttpClientCredentialType.None;
			break;
		}
		return result;
	}

	public static Uri[] GetBaseAddressesWithUniqueScheme(Uri[] baseAddresses)
	{
		Dictionary<string, Uri> dictionary = new Dictionary<string, Uri>();
		foreach (Uri uri in baseAddresses)
		{
			if (!dictionary.ContainsKey(uri.Scheme))
			{
				dictionary.Add(uri.Scheme, uri);
			}
		}
		Uri[] array = new Uri[dictionary.Values.Count];
		int num = 0;
		foreach (Uri value in dictionary.Values)
		{
			array[num++] = value;
		}
		return array;
	}

	public static Type GetContractType(IDictionary<string, ContractDescription> implementedContracts)
	{
		Type result = null;
		using (IEnumerator<ContractDescription> enumerator = implementedContracts.Values.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				ContractDescription current = enumerator.Current;
				result = current.ContractType;
			}
		}
		return result;
	}
}
