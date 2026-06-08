using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteCollectionPropertyCache
{
	internal const string CompatibilityLevelKey = "compatibilityLevel";

	private SPVolatileCache<object, object> m_Cache = new SPVolatileCache<object, object>();

	public object this[object key]
	{
		get
		{
			return m_Cache[key];
		}
		set
		{
			ULS.SendTraceTag(1701474614u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Storing a(n) {0} object in the site property cache.  Value: {1}", value.GetType().FullName, value.ToString());
			m_Cache[key] = value;
		}
	}

	internal SPSiteCollectionPropertyCache()
	{
	}
}
