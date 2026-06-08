using System;
using System.Security.Permissions;
using System.Xml.XPath;

namespace Microsoft.Office.Server.UserProfiles.Hybrid;

internal sealed class SPMinimalRestClient
{
	internal Uri Host
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPMinimalRestClient(Uri baseSiteUri)
	{
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal string Query(string query)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal IXPathNavigable QueryXml(string query)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
