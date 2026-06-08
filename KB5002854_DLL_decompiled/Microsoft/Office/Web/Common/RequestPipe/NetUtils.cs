using System;
using System.Security.Principal;
using System.ServiceModel;

namespace Microsoft.Office.Web.Common.RequestPipe;

public static class NetUtils
{
	public static string GetDomainName()
	{
		string[] array = WindowsIdentity.GetCurrent().Name.Split('\\');
		if (array.Length > 1)
		{
			return array[0];
		}
		return null;
	}

	public static string GetSpnIdentity(string serviceUri)
	{
		return GetDomainName() + "/" + new Uri(serviceUri).Host;
	}

	public static bool IsCommunicationException(Exception e)
	{
		if (!(e is CommunicationException) && !(e is TimeoutException))
		{
			return e is ObjectDisposedException;
		}
		return true;
	}
}
