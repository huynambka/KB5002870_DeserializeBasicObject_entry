using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPOnlineApplicationPrincipalManager : SPApplicationAuthenticationManagementComponent, IApplicationPrincipalManager, IApplicationPrincipalCredentialsManager
{
	private SPOnlineApplicationPrincipalManagementServiceApplicationProxy m_SPOnlineApplicationPrincipalManagementServiceApplicationProxy;

	private SPOnlineApplicationPrincipalManagementServiceApplicationProxy SharePointOnlineApplicationPrincipalManagementServiceApplicationProxy
	{
		get
		{
			if (null == m_SPOnlineApplicationPrincipalManagementServiceApplicationProxy)
			{
				m_SPOnlineApplicationPrincipalManagementServiceApplicationProxy = SPOnlineApplicationPrincipalManagementServiceApplicationProxy.GetServiceApplicationProxy(base.ServiceContext);
			}
			if (null == m_SPOnlineApplicationPrincipalManagementServiceApplicationProxy)
			{
				ULS.SendTraceTag(2482693u, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.Unexpected, "A SharePoint Online App Principal service application proxy is required to complete this action.");
				throw new InvalidOperationException();
			}
			return m_SPOnlineApplicationPrincipalManagementServiceApplicationProxy;
		}
	}

	internal SPOnlineApplicationPrincipalManager(SPServiceContext serviceContext)
		: base(serviceContext)
	{
	}

	SPApplicationPrincipal IApplicationPrincipalManager.CreateApplicationPrincipal(SPApplicationPrincipalCreationParameters creationParameters)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (creationParameters == null)
		{
			throw new ArgumentNullException("creationParameters");
		}
		ULS.SendTraceTag(20017349u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOnlineApplicationPrincipalManager creating application principal");
		try
		{
			using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.CreateApplicationPrincipal"))
			{
				using (new SPServiceContextScope(base.ServiceContext))
				{
					ClientContext val = CreateAndConfigureClientContext();
					try
					{
						AppPrincipalManager manager = AppPrincipalManager.GetManager((ClientRuntimeContext)(object)val, val.Web);
						ExternalAppPrincipalCreationParameters val2 = new ExternalAppPrincipalCreationParameters();
						val2.AppIdentifier = creationParameters.ApplicationIdentifier;
						val2.DisplayName = creationParameters.DisplayName;
						val2.ApplicationEndpointAuthorities = creationParameters.ApplicationEndpointAuthorities;
						val2.Credential = CreateAppPrincipalCredentialFromSPApplicationPrincipalCredential(val, creationParameters.ApplicationPrincipalCredential);
						val2.RedirectAddresses = UriListToUrlStrings(creationParameters.RedirectAddresses);
						val2.TrustedForDelegation = creationParameters.TrustedForDelegation;
						AppPrincipal val3 = manager.CreateAppPrincipal(val2);
						((ClientRuntimeContext)val).Load<AppPrincipal>(val3, new Expression<Func<AppPrincipal, object>>[0]);
						((ClientRuntimeContext)val).ExecuteQuery();
						List<string> applicationPrincipalNames = new List<string>();
						List<string> applicationEndpointAuthorities = StringsToStringList(val3.EndpointAuthorities);
						List<Uri> redirectAddresses = UrlStringsToUriList(val3.RedirectAddresses);
						return new SPApplicationPrincipal(val3.NameIdentifier, val3.DisplayName, creationParameters.TrustedForDelegation, applicationEndpointAuthorities, applicationPrincipalNames, redirectAddresses);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2482656u, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while creating app principal AppIdentifier={0}, DisplayName={1}, Exception={2}", creationParameters.ApplicationIdentifier, creationParameters.DisplayName, ex.ToString());
			throw;
		}
	}

	SPApplicationPrincipal IApplicationPrincipalManager.LookupApplicationPrincipal(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		try
		{
			using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.LookupApplicationPrincipal"))
			{
				using (new SPServiceContextScope(base.ServiceContext))
				{
					ClientContext val = CreateAndConfigureClientContext();
					try
					{
						AppPrincipalManager manager = AppPrincipalManager.GetManager((ClientRuntimeContext)(object)val, val.Web);
						AppPrincipal val2 = manager.LookupAppPrincipal(AppPrincipalIdentityProvider.GetExternal((ClientRuntimeContext)(object)val), AppPrincipalName.CreateFromNameIdentifier((ClientRuntimeContext)(object)val, nameIdentifier));
						((ClientRuntimeContext)val).Load<AppPrincipal>(val2, new Expression<Func<AppPrincipal, object>>[0]);
						((ClientRuntimeContext)val).ExecuteQuery();
						if (((ClientObject)val2).ServerObjectIsNull.HasValue && ((ClientObject)val2).ServerObjectIsNull.Value)
						{
							ULS.SendTraceTag(2482657u, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.Medium, "Server return null while looking up app principal {0}", nameIdentifier);
							return null;
						}
						List<Uri> redirectAddresses = UrlStringsToUriList(val2.RedirectAddresses);
						List<string> applicationEndpointAuthorities = StringsToStringList(val2.EndpointAuthorities);
						bool trustedForDelegation = false;
						List<string> applicationPrincipalNames = new List<string>();
						return new SPApplicationPrincipal(val2.NameIdentifier, val2.DisplayName, trustedForDelegation, applicationEndpointAuthorities, applicationPrincipalNames, redirectAddresses);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2482658u, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while looking up app principal {0}, Exception={1}", nameIdentifier, ex.ToString());
			throw;
		}
	}

	void IApplicationPrincipalManager.DeleteApplicationPrincipal(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		try
		{
			using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.DeleteApplicationPrincipal"))
			{
				using (new SPServiceContextScope(base.ServiceContext))
				{
					ClientContext val = CreateAndConfigureClientContext();
					try
					{
						AppPrincipalManager manager = AppPrincipalManager.GetManager((ClientRuntimeContext)(object)val, val.Web);
						AppPrincipal val2 = manager.LookupAppPrincipal(AppPrincipalIdentityProvider.GetExternal((ClientRuntimeContext)(object)val), AppPrincipalName.CreateFromNameIdentifier((ClientRuntimeContext)(object)val, nameIdentifier));
						manager.DeleteAppPrincipal(val2);
						((ClientRuntimeContext)val).ExecuteQuery();
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2482659u, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while deleting app principal {0}, Exception={1}", nameIdentifier, ex.ToString());
			throw;
		}
	}

	SPApplicationPrincipalConfiguration IApplicationPrincipalManager.GetApplicationPrincipalConfiguration(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		try
		{
			using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.GetApplicationPrincipalConfiguration"))
			{
				using (new SPServiceContextScope(base.ServiceContext))
				{
					ClientContext val = CreateAndConfigureClientContext();
					try
					{
						AppPrincipalManager manager = AppPrincipalManager.GetManager((ClientRuntimeContext)(object)val, val.Web);
						AppPrincipal val2 = manager.LookupAppPrincipal(AppPrincipalIdentityProvider.GetExternal((ClientRuntimeContext)(object)val), AppPrincipalName.CreateFromNameIdentifier((ClientRuntimeContext)(object)val, nameIdentifier));
						ClientResult<AppPrincipalConfiguration> appPrincipalConfiguration = manager.GetAppPrincipalConfiguration(val2);
						((ClientRuntimeContext)val).ExecuteQuery();
						List<string> applicationEndpointAuthorities = StringsToStringList(appPrincipalConfiguration.Value.ApplicationEndpointAuthorities);
						List<Uri> redirectAddresses = UrlStringsToUriList(appPrincipalConfiguration.Value.RedirectAddresses);
						List<string> applicationPrincipalNames = new List<string>();
						return new SPApplicationPrincipalConfiguration(appPrincipalConfiguration.Value.NameIdentifier, applicationEndpointAuthorities, applicationPrincipalNames, redirectAddresses);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2482688u, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while getting app principal configuration for app {0}, Exception={1}", nameIdentifier, ex.ToString());
			throw;
		}
	}

	void IApplicationPrincipalManager.SetApplicationPrincipalConfiguration(SPApplicationPrincipalConfiguration principalConfiguration)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (principalConfiguration == null)
		{
			throw new ArgumentNullException("principalConfiguration");
		}
		try
		{
			using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.SetApplicationPrincipalConfiguration"))
			{
				using (new SPServiceContextScope(base.ServiceContext))
				{
					ClientContext val = CreateAndConfigureClientContext();
					try
					{
						AppPrincipalConfiguration val2 = new AppPrincipalConfiguration();
						val2.ApplicationEndpointAuthorities = principalConfiguration.ApplicationEndpointAuthorities;
						val2.ApplicationPrincipalNames = principalConfiguration.ApplicationPrincipalNames;
						val2.RedirectAddresses = UriListToUrlStrings(principalConfiguration.RedirectAddresses);
						val2.NameIdentifier = principalConfiguration.NameIdentifier;
						AppPrincipalManager manager = AppPrincipalManager.GetManager((ClientRuntimeContext)(object)val, val.Web);
						manager.SetAppPrincipalConfiguration(val2);
						((ClientRuntimeContext)val).ExecuteQuery();
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2482689u, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while setting app principal configuration for app {0}, Exception={1}", principalConfiguration.NameIdentifier, ex.ToString());
			throw;
		}
	}

	void IApplicationPrincipalCredentialsManager.AddApplicationPrincipalCredential(string nameIdentifier, SPApplicationPrincipalCredential credential)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		if (credential == null)
		{
			throw new ArgumentNullException("credential");
		}
		try
		{
			using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.AddApplicationPrincipalCredential"))
			{
				using (new SPServiceContextScope(base.ServiceContext))
				{
					ClientContext val = CreateAndConfigureClientContext();
					try
					{
						AppPrincipalManager manager = AppPrincipalManager.GetManager((ClientRuntimeContext)(object)val, val.Web);
						AppPrincipal val2 = manager.LookupAppPrincipal(AppPrincipalIdentityProvider.GetExternal((ClientRuntimeContext)(object)val), AppPrincipalName.CreateFromNameIdentifier((ClientRuntimeContext)(object)val, nameIdentifier));
						AppPrincipalCredential val3 = CreateAppPrincipalCredentialFromSPApplicationPrincipalCredential(val, credential);
						manager.AddAppPrincipalCredential(val2, val3);
						((ClientRuntimeContext)val).ExecuteQuery();
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2482690u, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while adding app principal credential for app {0}, Exception={1}", nameIdentifier, ex.ToString());
			throw;
		}
	}

	IEnumerable<SPApplicationPrincipalCredentialReference> IApplicationPrincipalCredentialsManager.GetApplicationPrincipalCredentials(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		try
		{
			using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.GetApplicationPrincipalCredentials"))
			{
				using (new SPServiceContextScope(base.ServiceContext))
				{
					ClientContext val = CreateAndConfigureClientContext();
					try
					{
						AppPrincipalManager manager = AppPrincipalManager.GetManager((ClientRuntimeContext)(object)val, val.Web);
						AppPrincipal val2 = manager.LookupAppPrincipal(AppPrincipalIdentityProvider.GetExternal((ClientRuntimeContext)(object)val), AppPrincipalName.CreateFromNameIdentifier((ClientRuntimeContext)(object)val, nameIdentifier));
						IEnumerable<AppPrincipalCredentialReference> appPrincipalCredentials = manager.GetAppPrincipalCredentials(val2);
						((ClientRuntimeContext)val).ExecuteQuery();
						List<SPApplicationPrincipalCredentialReference> list = new List<SPApplicationPrincipalCredentialReference>();
						foreach (AppPrincipalCredentialReference item in appPrincipalCredentials)
						{
							list.Add(new SPApplicationPrincipalCredentialReference(item.NameIdentifier, item.Id, item.NotBefore, item.NotAfter));
						}
						return list;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2482691u, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while getting app principal credentials for app {0}, Exception={1}", nameIdentifier, ex.ToString());
			throw;
		}
	}

	void IApplicationPrincipalCredentialsManager.DeleteApplicationPrincipalCredential(SPApplicationPrincipalCredentialReference credentialReference)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (credentialReference == null)
		{
			throw new ArgumentNullException("credentialReference");
		}
		try
		{
			using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.DeleteApplicationPrincipalCredential"))
			{
				using (new SPServiceContextScope(base.ServiceContext))
				{
					ClientContext val = CreateAndConfigureClientContext();
					try
					{
						AppPrincipalCredentialReference val2 = new AppPrincipalCredentialReference();
						val2.NameIdentifier = credentialReference.NameIdentifier;
						val2.Id = credentialReference.ID;
						val2.NotAfter = credentialReference.NotAfter;
						val2.NotBefore = credentialReference.NotBefore;
						AppPrincipalManager manager = AppPrincipalManager.GetManager((ClientRuntimeContext)(object)val, val.Web);
						manager.DeleteAppPrincipalCredential(val2);
						((ClientRuntimeContext)val).ExecuteQuery();
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2482692u, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while deleting app principal credential for app {0}, Exception={1}", credentialReference.NameIdentifier, ex.ToString());
			throw;
		}
	}

	private ClientContext CreateAndConfigureClientContext()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		SPIdentityContext elevatedIdentityContext = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			elevatedIdentityContext = SPIdentityContext.Current;
		});
		ClientContext val = new ClientContext(SharePointOnlineApplicationPrincipalManagementServiceApplicationProxy.OnlineTenantUri.ToString());
		((ClientRuntimeContext)val).TraceCorrelationId = ULS.CorrelationGetVisibleID().ToString("D");
		((ClientRuntimeContext)val).Credentials = SPOAuth2BearerCredentials.Create(elevatedIdentityContext);
		val.FormDigestHandlingEnabled = false;
		((ClientRuntimeContext)val).ExecutingWebRequest += delegate(object sender, WebRequestEventArgs args)
		{
			args.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Authorization, "Bearer");
		};
		return val;
	}

	private AppPrincipalCredential CreateAppPrincipalCredentialFromSPApplicationPrincipalCredential(ClientContext ctx, SPApplicationPrincipalCredential credential)
	{
		if (credential == null)
		{
			return null;
		}
		if (credential.CredentialType == SPApplicationPrincipalCredentialType.KeyGroupIdentifier)
		{
			return AppPrincipalCredential.CreateFromKeyGroup((ClientRuntimeContext)(object)ctx, credential.AsKeyGroupIdentifier());
		}
		string text = SPSecureString.ToString(credential.AsSymmetricKey());
		return AppPrincipalCredential.CreateFromSymmetricKey((ClientRuntimeContext)(object)ctx, text, credential.NotBefore, credential.NotAfter);
	}

	private List<Uri> UrlStringsToUriList(IEnumerable<string> urls)
	{
		List<Uri> list = new List<Uri>();
		if (urls != null)
		{
			foreach (string url in urls)
			{
				if (!string.IsNullOrEmpty(url))
				{
					list.Add(new Uri(url));
				}
			}
		}
		return list;
	}

	private List<string> UriListToUrlStrings(IEnumerable<Uri> urls)
	{
		List<string> list = new List<string>();
		if (urls != null)
		{
			foreach (Uri url in urls)
			{
				if (url != null)
				{
					list.Add(url.OriginalString);
				}
			}
		}
		return list;
	}

	private List<string> StringsToStringList(IEnumerable<string> strs)
	{
		if (strs == null)
		{
			return new List<string>();
		}
		return strs.ToList();
	}
}
