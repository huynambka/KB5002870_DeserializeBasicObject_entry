using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

[Obsolete("This object will be removed in the next version of the product.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SharedResourceProvider12Action : SPAction
{
	public SharedResourceProvider12 SharedResourceProvider12 => ((SPAction)this).UpgradableObject as SharedResourceProvider12;

	internal SqlSession SharedDatabaseSqlSession => SharedResourceProvider12.ServiceDatabaseSqlSession;

	public override void Rollback()
	{
	}

	public override void Commit()
	{
	}

	public IDictionary<string, object> GetSharedObjectProperties(Guid sharedApplicationId)
	{
		return SharedResourceProvider12.GetSharedObjectProperties(sharedApplicationId);
	}

	public void RegisterProxy(SPServiceApplicationProxy proxy)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)proxy)
		{
			throw new ArgumentNullException("proxy");
		}
		SPServiceApplicationProxyGroup proxyGroup = SharedResourceProvider12.ProxyGroup;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)proxyGroup)
		{
			((SPAction)this).Log.InfoTag(2467678u, string.Format(CultureInfo.InvariantCulture, "Adding proxy {0} to proxy group {1}", new object[2] { proxy, proxyGroup }));
			proxyGroup.Add(proxy);
			((SPPersistedObject)proxyGroup).Update();
		}
		else
		{
			((SPAction)this).Log.WarningTag(2467679u, string.Format(CultureInfo.InvariantCulture, "Proxy group does not exist for {0}", new object[1] { SharedResourceProvider12 }));
		}
	}
}
