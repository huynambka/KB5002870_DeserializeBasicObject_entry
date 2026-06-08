using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SecureStoreProvider : ISecureStoreProviderExtended, ISecureStoreProvider, IConnectionSettingsProvider, ISecureStoreServiceContext, ICredentialEntry
{
	private SecureStoreServiceApplicationProxy proxy;

	private bool proxyCreationDirtyFlag;

	private SPServiceContext serviceContext;

	private Guid rawPartitionId;

	public SPServiceContext Context
	{
		get
		{
			return serviceContext;
		}
		set
		{
			serviceContext = value;
			proxyCreationDirtyFlag = true;
		}
	}

	public ISecureStoreProviderInformation ProviderInformation => (ISecureStoreProviderInformation)(object)new SecureStoreProviderInformation();

	private SecureStoreServiceApplicationProxy Proxy
	{
		get
		{
			if (Context != (SPServiceContext)null)
			{
				if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null || proxyCreationDirtyFlag)
				{
					proxy = (SecureStoreServiceApplicationProxy)(object)Context.GetDefaultProxy(typeof(SecureStoreServiceApplicationProxy));
					if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
					{
						ULS.SendTraceTag(1701604917u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Proxy creation failed. Unable to get the application proxy");
						string message = Resources.ResourceManager.GetString("SSProvider_UnableToGetApplicationProxy");
						throw new SecureStoreServiceException(message);
					}
					rawPartitionId = SecureStoreServiceApplicationProxy.GetRawPartitionId(Context, proxy);
					proxyCreationDirtyFlag = false;
				}
			}
			else
			{
				if (!(SPServiceContext.Current != (SPServiceContext)null))
				{
					ULS.SendTraceTag(1701604919u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Proxy creation failed. Default context not found.");
					string message2 = Resources.ResourceManager.GetString("SSProvider_UnableToGetDefaultContext");
					throw new SecureStoreServiceException(message2);
				}
				proxy = (SecureStoreServiceApplicationProxy)(object)SPServiceContext.Current.GetDefaultProxy(typeof(SecureStoreServiceApplicationProxy));
				if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1701604918u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Proxy creation failed. Unable to get the application proxy");
					string message3 = Resources.ResourceManager.GetString("SSProvider_UnableToGetApplicationProxy");
					throw new SecureStoreServiceException(message3);
				}
				rawPartitionId = SecureStoreServiceApplicationProxy.GetRawPartitionId(SPServiceContext.Current, proxy);
			}
			return proxy;
		}
	}

	public SecureStoreProvider()
	{
	}

	internal SecureStoreProvider(SecureStoreServiceApplicationProxy applicationProxy)
	{
		proxy = applicationProxy;
		rawPartitionId = SecureStoreServiceApplicationProxy.GetRawPartitionId(Context, proxy);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public ITargetApplicationDefinition GetTargetApplication(string appId)
	{
		return (ITargetApplicationDefinition)(object)Proxy.GetUserApplication(rawPartitionId, appId);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public ReadOnlyCollection<ITargetApplicationField> GetTargetApplicationFields(string appId)
	{
		IList<TargetApplicationField> userApplicationFields = Proxy.GetUserApplicationFields(rawPartitionId, appId);
		List<ITargetApplicationField> list = new List<ITargetApplicationField>(userApplicationFields.Count);
		foreach (TargetApplicationField item in userApplicationFields)
		{
			list.Add((ITargetApplicationField)(object)item);
		}
		return list.AsReadOnly();
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public ReadOnlyCollection<ITargetApplicationDefinition> GetTargetApplications()
	{
		IList<TargetApplication> userApplications = Proxy.GetUserApplications(rawPartitionId);
		List<ITargetApplicationDefinition> list = new List<ITargetApplicationDefinition>(userApplications.Count);
		foreach (TargetApplication item in userApplications)
		{
			list.Add((ITargetApplicationDefinition)(object)item);
		}
		return list.AsReadOnly();
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public SecureStoreCredentialCollection GetCredentials(string appId)
	{
		return Proxy.GetCredentials(rawPartitionId, appId);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public void DeleteCredentials(string appId)
	{
		Proxy.DeleteCredentials(rawPartitionId, appId);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public SecureStoreCredentialCollection GetCredentialsUsingTicket(string ticket, string appId)
	{
		return Proxy.RedeemTicket(rawPartitionId, appId, ticket);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public SecureStoreCredentialCollection GetRestrictedCredentials(string appId)
	{
		return Proxy.GetRestrictedCredentials(rawPartitionId, appId);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public string IssueTicket()
	{
		return Proxy.IssueTicket(rawPartitionId);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public Uri GetCredentialManagementUrl(string appId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Uri result = null;
		ITargetApplicationDefinition targetApplication = GetTargetApplication(appId);
		if ((targetApplication.Type & 1) == 0)
		{
			result = targetApplication.CredentialManagementUrl;
		}
		return result;
	}

	public void CreateConnectionSettings(ConnectionSettings endpoint)
	{
		Proxy.CreateConnectionSettings(rawPartitionId, endpoint);
	}

	public IEnumerable<ConnectionSettings> GetAllConnectionSettings(ConnectionSettingsType type)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return Proxy.GetAllConnectionSettings(rawPartitionId, type);
	}

	public ConnectionSettings GetChildConnectionSettings(string parentName)
	{
		return Proxy.GetChildConnectionSettings(rawPartitionId, parentName);
	}

	public ConnectionSettings GetConnectionSettings(string name, bool includeCredentials)
	{
		return Proxy.GetConnectionSettings(rawPartitionId, name, includeCredentials);
	}

	public void UpdateConnectionSettings(ConnectionSettings connectionSettings)
	{
		Proxy.UpdateConnectionSettings(rawPartitionId, connectionSettings);
	}

	public void DeleteConnectionSettings(string name)
	{
		Proxy.DeleteConnectionSettings(rawPartitionId, name);
	}
}
