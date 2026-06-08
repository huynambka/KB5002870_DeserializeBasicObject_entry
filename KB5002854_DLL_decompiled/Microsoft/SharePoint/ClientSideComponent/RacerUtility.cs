using System;
using System.Globalization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ClientSideComponent;

internal static class RacerUtility
{
	private const string ClientSideFrameworkNameSpace = "Microsoft.SharePoint.ClientSideFramework";

	internal static InterfaceType Instantiate<InterfaceType>(string className, string callerMethodName) where InterfaceType : class
	{
		string text = "Microsoft.SharePoint.ClientSideFramework." + className;
		if (!(CompMgrRoot.CreateInstance(text) is InterfaceType result))
		{
			ULS.SendTraceTag(22905351u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[{0}] Cannot instantiate '{1}'. Racer DLL not configured correctly.", new object[2] { callerMethodName, text }));
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot instantiate '{0}' class from racer dll.", new object[1] { text }));
		}
		return result;
	}
}
