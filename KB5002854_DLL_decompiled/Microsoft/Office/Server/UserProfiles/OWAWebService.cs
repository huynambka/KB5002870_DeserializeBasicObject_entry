using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class OWAWebService : IRESTfulRequestHandler
{
	public Stream ProcessRequest(string path, Stream inputStream)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static HttpCookie ParseCookieFromSetCookieHeader(string chunk, string header)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ParseCookieDetailsFromCookieString(string cookieString, HttpCookie cookie)
	{
	}

	internal static double GetExecutionTime(SPMonitoredScope scope)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
