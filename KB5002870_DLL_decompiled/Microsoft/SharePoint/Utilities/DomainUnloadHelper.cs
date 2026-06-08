using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal sealed class DomainUnloadHelper
{
	static DomainUnloadHelper()
	{
		AppDomain.CurrentDomain.DomainUnload += DomainUnloadHandler;
		ULS.SendTraceTag(1635149175u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An application domain id [{0}] and name [{1}], app pool name [{2}] has just been loaded.", AppDomain.CurrentDomain.Id, AppDomain.CurrentDomain.FriendlyName, SPSecurity.CurrentProcessIsWebServer() ? SPUtility.GetApplicationPoolName() : "N/A");
	}

	internal static void EnsureDomainUnloadHandlerAttached()
	{
	}

	[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
	private static void DomainUnloadHandler(object sender, EventArgs args)
	{
		ULS.SendTraceTag(1635149177u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The application domain id [{0}] and name [{1}], app pool name [{2}] is unloading and going to be recycled.", AppDomain.CurrentDomain.Id, AppDomain.CurrentDomain.FriendlyName, SPSecurity.CurrentProcessIsWebServer() ? SPUtility.GetApplicationPoolName() : "N/A");
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			HttpRuntime httpRuntime = (HttpRuntime)typeof(HttpRuntime).InvokeMember("_theRuntime", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetField, null, null, null, CultureInfo.CurrentCulture);
			string value = (string)httpRuntime.GetType().InvokeMember("_shutDownMessage", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField, null, httpRuntime, null, CultureInfo.CurrentCulture);
			stringBuilder.Append("Shutdown Reason: ");
			stringBuilder.Append(value);
			ULS.SendTraceTag(1635149178u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			if (ex is OutOfMemoryException || ex is AccessViolationException)
			{
				throw;
			}
		}
	}
}
