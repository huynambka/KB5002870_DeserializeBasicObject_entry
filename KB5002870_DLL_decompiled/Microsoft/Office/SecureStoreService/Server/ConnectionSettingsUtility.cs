using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ConnectionSettingsUtility : IConnectionSettingsUtility
{
	private SecureStoreServiceApplicationProxy proxy;

	private Guid rawPartitionId;

	private SPServiceContext serviceContext;

	private SPServiceContext Context => serviceContext;

	public ConnectionSettingsUtility(SPServiceContext context)
	{
		if (context == (SPServiceContext)null)
		{
			throw new ArgumentNullException("context");
		}
		serviceContext = context;
		proxy = GetProxy();
		StoreRawPartitionId();
	}

	public void CreateConnectionSettings(ConnectionSettings connectionSettings)
	{
		proxy.CreateConnectionSettings(rawPartitionId, connectionSettings);
	}

	public void DeleteConnectionSettings(string name)
	{
		proxy.DeleteConnectionSettings(rawPartitionId, name);
	}

	public IEnumerable<ConnectionSettings> GetAllConnectionSettings(ConnectionSettingsType type)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return proxy.GetAllConnectionSettings(rawPartitionId, type);
	}

	public ConnectionSettings GetChildConnectionSettings(string parentName)
	{
		return proxy.GetChildConnectionSettings(rawPartitionId, parentName);
	}

	public ConnectionSettings GetConnectionSettings(string name, bool includeCredentials)
	{
		return proxy.GetConnectionSettings(rawPartitionId, name, includeCredentials);
	}

	public void UpdateConnectionSettings(ConnectionSettings connectionSettings)
	{
		proxy.UpdateConnectionSettings(rawPartitionId, connectionSettings);
	}

	private SecureStoreServiceApplicationProxy GetProxy()
	{
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			if (!(Context != (SPServiceContext)null))
			{
				ULS.SendTraceTag(1345493u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Proxy creation failed. Default context not found.");
				string message = Resources.ResourceManager.GetString("SSProvider_UnableToGetDefaultContext");
				throw new SecureStoreServiceException(message);
			}
			proxy = Context.GetDefaultProxy(typeof(SecureStoreServiceApplicationProxy)) as SecureStoreServiceApplicationProxy;
		}
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1345494u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Proxy creation failed. Unable to get the application proxy.");
			string message2 = Resources.ResourceManager.GetString("SSProvider_UnableToGetApplicationProxy");
			throw new SecureStoreServiceException(message2);
		}
		return proxy;
	}

	private void StoreRawPartitionId()
	{
		rawPartitionId = SecureStoreServiceApplicationProxy.GetRawPartitionId(Context, proxy);
	}
}
