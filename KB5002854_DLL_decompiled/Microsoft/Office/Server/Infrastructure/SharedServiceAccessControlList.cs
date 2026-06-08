using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Infrastructure;

[Guid("1F4CF7D3-51DC-49CB-8A5B-E05C5EAF318A")]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SharedServiceAccessControlList
{
	internal const string ClassID = "1F4CF7D3-51DC-49CB-8A5B-E05C5EAF318A";

	internal const string SerializedValueName = "PersistedXml";

	internal static SPAcl<SharedServiceRights> DeserializeAclFromStorage(string persistedAcl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
