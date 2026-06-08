using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BFF RID: 3071
	[Obsolete("Deprecated object. Do not use except for upgrade scenarios.", false)]
	[Guid("B41B4F35-AC42-46EE-AAB3-314F8CCF5789")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUsageIdentityTable : SPPersistedObject
	{
		// Token: 0x04004A47 RID: 19015
		[Persisted]
		private Hashtable[] m_BrowserDataTables;

		// Token: 0x04004A48 RID: 19016
		[Persisted]
		private Hashtable m_OSDataTable;

		// Token: 0x04004A49 RID: 19017
		[Persisted]
		private Hashtable m_CommonOSDataTable;

		// Token: 0x04004A4A RID: 19018
		[Persisted]
		private Hashtable m_SearchEngineDataTable;

		// Token: 0x04004A4B RID: 19019
		[Persisted]
		private string m_commonBrowserName;

		// Token: 0x04004A4C RID: 19020
		[Persisted]
		private string m_commonBrowserMatch;

		// Token: 0x04004A4D RID: 19021
		[Persisted]
		private string m_commonOSMatch;
	}
}
