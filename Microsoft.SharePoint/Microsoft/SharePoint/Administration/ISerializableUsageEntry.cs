using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000692 RID: 1682
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISerializableUsageEntry
	{
		// Token: 0x0600426B RID: 17003
		void GetObjectData(SPKeyValuePairSerializationInfo info);
	}
}
