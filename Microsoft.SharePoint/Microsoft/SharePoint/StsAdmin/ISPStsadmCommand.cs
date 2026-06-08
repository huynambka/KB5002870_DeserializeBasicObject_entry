using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.StsAdmin
{
	// Token: 0x02000652 RID: 1618
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPStsadmCommand
	{
		// Token: 0x06003FF7 RID: 16375
		int Run(string command, StringDictionary keyValues, out string output);

		// Token: 0x06003FF8 RID: 16376
		string GetHelpMessage(string command);
	}
}
