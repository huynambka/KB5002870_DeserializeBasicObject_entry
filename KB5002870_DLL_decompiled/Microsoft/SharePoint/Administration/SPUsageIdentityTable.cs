using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("B41B4F35-AC42-46EE-AAB3-314F8CCF5789")]
[Obsolete("Deprecated object. Do not use except for upgrade scenarios.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageIdentityTable : SPPersistedObject
{
	[Persisted]
	private Hashtable[] m_BrowserDataTables;

	[Persisted]
	private Hashtable m_OSDataTable;

	[Persisted]
	private Hashtable m_CommonOSDataTable;

	[Persisted]
	private Hashtable m_SearchEngineDataTable;

	[Persisted]
	private string m_commonBrowserName;

	[Persisted]
	private string m_commonBrowserMatch;

	[Persisted]
	private string m_commonOSMatch;
}
