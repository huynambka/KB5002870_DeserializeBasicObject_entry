using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Microsoft.Office.Project.Server.Security;

namespace Microsoft.Office.Project.Server;

internal static class AddressSelector
{
	private static IPAddress[] ownAddresses = GetOwnAddresses();

	private static IDictionary<string, bool> cachedResults = new Dictionary<string, bool>();

	private static object syncLock = new object();

	private static IPAddress[] GetOwnAddresses()
	{
		IAsyncResult asyncResult = null;
		IPAddress[] result = null;
		if (ownAddresses == null)
		{
			using (SecurityContext.RevertToSelf())
			{
				string hostName = Dns.GetHostName();
				asyncResult = Dns.BeginGetHostAddresses(hostName, null, null);
				result = Dns.EndGetHostAddresses(asyncResult);
			}
		}
		else
		{
			result = ownAddresses;
		}
		return result;
	}

	public static bool IsLocalTarget(string targetUrl)
	{
		Uri targetUri = new Uri(targetUrl);
		return IsLocalTarget(targetUri);
	}

	internal static bool IsLocalTarget(Uri targetUri)
	{
		string components = targetUri.GetComponents(UriComponents.Host, UriFormat.SafeUnescaped);
		lock (syncLock)
		{
			if (cachedResults.ContainsKey(components))
			{
				return cachedResults[components];
			}
		}
		IAsyncResult asyncResult = null;
		asyncResult = Dns.BeginGetHostAddresses(components, null, null);
		IPAddress[] second = Dns.EndGetHostAddresses(asyncResult);
		bool flag = ownAddresses.Intersect(second).Count() > 0;
		if (!cachedResults.ContainsKey(components))
		{
			lock (syncLock)
			{
				if (!cachedResults.ContainsKey(components))
				{
					cachedResults.Add(components, flag);
				}
			}
		}
		return flag;
	}
}
