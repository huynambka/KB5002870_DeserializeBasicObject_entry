using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client.Microfeed;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("This class is for internal use only", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMicrofeedDataLinkCollection : List<SPMicrofeedDataLink>
{
	internal List<SPMicrofeedDataLink> TagDataLinks
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal List<SPMicrofeedDataLink> UriDataLinks
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal List<SPMicrofeedDataLink> UserDataLinks
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPMicrofeedDataLinkCollection()
	{
	}

	public SPMicrofeedDataLinkCollection(List<SPMicrofeedDataLink> dataLinks)
	{
	}

	internal static MicrofeedDataLinkCollection ToClient(SPMicrofeedDataLinkCollection srvrObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPMicrofeedDataLinkCollection ToServer(MicrofeedDataLinkCollection clientObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
