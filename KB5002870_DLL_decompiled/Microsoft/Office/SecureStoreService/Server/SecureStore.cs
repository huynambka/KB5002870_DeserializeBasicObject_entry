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
internal class SecureStore : ISecureStore
{
	private SecureStoreServiceApplicationProxy proxy;

	private Guid rawPartitionId;

	private SPServiceContext serviceContext;

	private SPServiceContext Context => serviceContext;

	private SecureStoreServiceApplicationProxy Proxy
	{
		get
		{
			if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
			{
				if (!(Context != (SPServiceContext)null))
				{
					ULS.SendTraceTag(1681155958u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Proxy creation failed. Default context not found.");
					string message = Resources.ResourceManager.GetString("SSProvider_UnableToGetDefaultContext");
					throw new SecureStoreServiceException(message);
				}
				proxy = Context.GetDefaultProxy(typeof(SecureStoreServiceApplicationProxy)) as SecureStoreServiceApplicationProxy;
			}
			if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1681155959u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Proxy creation failed. Unable to get the application proxy.");
				string message2 = Resources.ResourceManager.GetString("SSProvider_UnableToGetApplicationProxy");
				throw new SecureStoreServiceException(message2);
			}
			return proxy;
		}
	}

	public SecureStore(SPServiceContext context)
	{
		if (context == (SPServiceContext)null)
		{
			throw new ArgumentNullException("context");
		}
		serviceContext = context;
		StoreRawPartitionId();
	}

	public SecureStore(SPServiceContext context, SecureStoreServiceApplicationProxy proxy)
	{
		if (context == (SPServiceContext)null)
		{
			throw new ArgumentNullException("context");
		}
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("proxy");
		}
		this.proxy = proxy;
		serviceContext = context;
		StoreRawPartitionId();
	}

	public void CreateApplication(TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims)
	{
		Proxy.CreateApplication(rawPartitionId, application, applicationFields, applicationClaims);
	}

	public void DeleteAllUserCredentials(SecureStoreServiceClaim claim)
	{
		Proxy.DeleteAllUserCredentials(rawPartitionId, claim);
	}

	public void DeleteApplication(string applicationId)
	{
		Proxy.DeleteApplication(rawPartitionId, applicationId);
	}

	public void DeleteCredentials(string applicationId)
	{
		Proxy.DeleteCredentials(rawPartitionId, applicationId);
	}

	public void DeleteUserCredentials(string applicationId, SecureStoreServiceClaim claim)
	{
		Proxy.DeleteUserCredentials(rawPartitionId, applicationId, claim);
	}

	public TargetApplication GetApplication(string applicationId)
	{
		return Proxy.GetApplication(rawPartitionId, applicationId);
	}

	public IList<SecureStoreServiceClaim> GetApplicationAdministratorClaims(string applicationId)
	{
		return Proxy.GetApplicationAdministratorClaims(rawPartitionId, applicationId);
	}

	public TargetApplicationClaims GetApplicationClaims(string applicationId)
	{
		return Proxy.GetApplicationClaims(rawPartitionId, applicationId);
	}

	public IList<TargetApplicationField> GetApplicationFields(string applicationId)
	{
		return Proxy.GetApplicationFields(rawPartitionId, applicationId);
	}

	public IList<SecureStoreServiceClaim> GetApplicationGroupClaims(string applicationId)
	{
		return Proxy.GetApplicationGroupClaims(rawPartitionId, applicationId);
	}

	public IList<SecureStoreServiceClaim> GetApplicationTicketRedeemerClaims(string applicationId)
	{
		return Proxy.GetApplicationTicketRedeemerClaims(rawPartitionId, applicationId);
	}

	public IList<TargetApplication> GetApplications()
	{
		return Proxy.GetApplications(rawPartitionId);
	}

	public SecureStoreCredentialCollection GetCredentials(string applicationId)
	{
		return Proxy.GetCredentials(rawPartitionId, applicationId);
	}

	public SecureStoreCredentialCollection GetRestrictedCredentials(string applicationId)
	{
		return Proxy.GetRestrictedCredentials(rawPartitionId, applicationId);
	}

	public TargetApplication GetUserApplication(string applicationId)
	{
		return Proxy.GetUserApplication(rawPartitionId, applicationId);
	}

	public IList<TargetApplicationField> GetUserApplicationFields(string applicationId)
	{
		return Proxy.GetUserApplicationFields(rawPartitionId, applicationId);
	}

	public IList<TargetApplication> GetUserApplications()
	{
		return Proxy.GetUserApplications(rawPartitionId);
	}

	public string IssueTicket()
	{
		return Proxy.IssueTicket(rawPartitionId);
	}

	public SecureStoreCredentialCollection RedeemTicket(string applicationId, string base64EncodedTicket)
	{
		return Proxy.RedeemTicket(rawPartitionId, applicationId, base64EncodedTicket);
	}

	public void SetCredentials(string applicationId, SecureStoreCredentialCollection credentials)
	{
		Proxy.SetCredentials(rawPartitionId, applicationId, credentials);
	}

	public void SetGroupCredentials(string applicationId, SecureStoreCredentialCollection credentials)
	{
		Proxy.SetGroupCredentials(rawPartitionId, applicationId, credentials);
	}

	public void SetUserCredentials(string applicationId, SecureStoreServiceClaim claim, SecureStoreCredentialCollection credentials)
	{
		Proxy.SetUserCredentials(rawPartitionId, applicationId, claim, credentials);
	}

	public void UpdateApplication(TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims)
	{
		Proxy.UpdateApplication(rawPartitionId, application, applicationFields, applicationClaims);
	}

	private void StoreRawPartitionId()
	{
		rawPartitionId = SecureStoreServiceApplicationProxy.GetRawPartitionId(Context, Proxy);
	}
}
