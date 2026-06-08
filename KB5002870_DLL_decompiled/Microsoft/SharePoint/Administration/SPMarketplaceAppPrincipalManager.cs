using System;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPMarketplaceAppPrincipalManager
{
	private SPMarketplaceWebServiceApplicationProxy m_MarketplaceWebServiceApplicationProxy;

	private SPWeb m_web;

	private SPServiceContext m_ServiceContext;

	internal bool HasMarketplaceWebServiceApplicationProxy => MarketplaceWebServiceApplicationProxy != null;

	private SPServiceContext ServiceContext
	{
		get
		{
			if (m_ServiceContext == null)
			{
				m_ServiceContext = SPServiceContext.GetContext(m_web.Site);
			}
			return m_ServiceContext;
		}
	}

	private SPMarketplaceWebServiceApplicationProxy MarketplaceWebServiceApplicationProxy
	{
		get
		{
			if (null == m_MarketplaceWebServiceApplicationProxy)
			{
				m_MarketplaceWebServiceApplicationProxy = SPMarketplaceWebServiceApplicationProxy.GetServiceApplicationProxy(ServiceContext);
			}
			return m_MarketplaceWebServiceApplicationProxy;
		}
	}

	public static SPMarketplaceAppPrincipalManager GetManager(SPWeb web)
	{
		return new SPMarketplaceAppPrincipalManager(web);
	}

	private SPMarketplaceAppPrincipalManager(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_web = web;
	}

	internal SPAppPrincipalInfo LookupAppPrincipalFromMarketplace(SPAppPrincipalIdentifier appPrincipalIdentifier)
	{
		SPAppPrincipalInfo sPAppPrincipalInfo = null;
		if (appPrincipalIdentifier.IdentityProvider == SPAppPrincipalIdentityProvider.External)
		{
			string clientId = appPrincipalIdentifier.ClientId;
			if (Guid.TryParse(clientId, out var result))
			{
				clientId = result.ToString("D");
				SPMarketplaceApplicationIdentityData sPMarketplaceApplicationIdentityData = LookupApplicationPrincipal(clientId);
				if (sPMarketplaceApplicationIdentityData == null)
				{
					ULS.SendTraceTag(1872914u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "App {0} does not exits in marketplace web service.", clientId);
				}
				else
				{
					ULS.SendTraceTag(1872915u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "App {0} exists in marketplace. AppId={1}, KeyGroupId={2}, AccountId={3}, DisplayName={4}, HostUrl={5}, RedirectUrl={6}", clientId, sPMarketplaceApplicationIdentityData.ApplicationClientId, sPMarketplaceApplicationIdentityData.ApplicationIdentityId, sPMarketplaceApplicationIdentityData.AccountId, sPMarketplaceApplicationIdentityData.DisplayName, sPMarketplaceApplicationIdentityData.Domain, sPMarketplaceApplicationIdentityData.RedirectUri);
					sPAppPrincipalInfo = new SPAppPrincipalInfo(appPrincipalIdentifier);
					string text = sPMarketplaceApplicationIdentityData.DisplayName;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = sPMarketplaceApplicationIdentityData.Domain;
					}
					sPAppPrincipalInfo.Title = text;
					sPAppPrincipalInfo.AddEndpointAuthority(sPMarketplaceApplicationIdentityData.Domain);
					sPAppPrincipalInfo.RedirectUrl = SPAppPrincipalInfo.CreateUri(sPMarketplaceApplicationIdentityData.RedirectUri);
				}
			}
		}
		return sPAppPrincipalInfo;
	}

	internal SPAppPrincipalInfo LookupAppPrincipalOrLookupFromMarketplace(SPAppPrincipalIdentifier appPrincipalIdentifier)
	{
		if (appPrincipalIdentifier == null)
		{
			throw new ArgumentNullException("appPrincipalIdentifier");
		}
		SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.GetContext(m_web.Site));
		SPAppPrincipalInfo sPAppPrincipalInfo = null;
		SPAppPrincipal sPAppPrincipal = manager.LookupAppPrincipal(appPrincipalIdentifier);
		if (sPAppPrincipal != null)
		{
			return sPAppPrincipal.AppPrincipalInfo;
		}
		return LookupAppPrincipalFromMarketplace(appPrincipalIdentifier);
	}

	public SPAppPrincipal LookupAppPrincipalOrCreateUsingMarketplaceData(SPAppPrincipalIdentifier appPrincipalIdentifier)
	{
		if (appPrincipalIdentifier == null)
		{
			throw new ArgumentNullException("appPrincipalIdentifier");
		}
		SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.GetContext(m_web.Site));
		SPAppPrincipal sPAppPrincipal = manager.LookupAppPrincipal(appPrincipalIdentifier);
		if (sPAppPrincipal == null)
		{
			sPAppPrincipal = CreateUsingMarketplaceData(appPrincipalIdentifier, manager);
		}
		return sPAppPrincipal;
	}

	public SPAppPrincipal CreateUsingMarketplaceData(SPAppPrincipalIdentifier appPrincipalIdentifier, SPAppPrincipalManager appPrincipalManager = null)
	{
		SPAppPrincipal sPAppPrincipal = null;
		if (appPrincipalManager == null)
		{
			appPrincipalManager = SPAppPrincipalManager.GetManager(SPServiceContext.GetContext(m_web.Site));
		}
		if (Guid.TryParse(appPrincipalIdentifier.ClientId, out var result) && appPrincipalIdentifier.IdentityProvider == SPAppPrincipalIdentityProvider.External)
		{
			string text = result.ToString("D");
			SPMarketplaceApplicationIdentityData sPMarketplaceApplicationIdentityData = LookupApplicationPrincipal(text);
			if (sPMarketplaceApplicationIdentityData == null)
			{
				ULS.SendTraceTag(1872916u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "App {0} does not exits in marketplace web service.", text);
			}
			else
			{
				ULS.SendTraceTag(1872917u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Adding marketplace app {0} to external identity provider. AppId={1}, KeyGroupId={2}, AccountId={3}, DisplayName={4}, HostUrl={5}, RedirectUrl={6}", text, sPMarketplaceApplicationIdentityData.ApplicationClientId, sPMarketplaceApplicationIdentityData.ApplicationIdentityId, sPMarketplaceApplicationIdentityData.AccountId, sPMarketplaceApplicationIdentityData.DisplayName, sPMarketplaceApplicationIdentityData.Domain, sPMarketplaceApplicationIdentityData.RedirectUri);
				List<string> list = new List<string>();
				if (!string.IsNullOrWhiteSpace(sPMarketplaceApplicationIdentityData.Domain))
				{
					string endpointAuthorityFromUrlOrEndpointAuthority = SPAppPrincipalInfo.GetEndpointAuthorityFromUrlOrEndpointAuthority(sPMarketplaceApplicationIdentityData.Domain);
					list.Add(endpointAuthorityFromUrlOrEndpointAuthority);
				}
				SPAppPrincipalCredential credential = SPAppPrincipalCredential.CreateFromKeyGroup(new Guid(sPMarketplaceApplicationIdentityData.ApplicationIdentityId));
				SPExternalAppPrincipalCreationParameters sPExternalAppPrincipalCreationParameters = new SPExternalAppPrincipalCreationParameters(sPMarketplaceApplicationIdentityData.ApplicationClientId, sPMarketplaceApplicationIdentityData.DisplayName, list, credential);
				if (!string.IsNullOrEmpty(sPMarketplaceApplicationIdentityData.RedirectUri))
				{
					sPExternalAppPrincipalCreationParameters.RedirectAddresses.Add(new Uri(sPMarketplaceApplicationIdentityData.RedirectUri));
				}
				bool flag = false;
				try
				{
					sPAppPrincipal = appPrincipalManager.CreateAppPrincipal(sPExternalAppPrincipalCreationParameters);
					return sPAppPrincipal;
				}
				catch (SPPrincipalManagementException ex)
				{
					if (SPPrincipalManagementExceptionDetail.UniquenessConstraintViolation != ex.Detail)
					{
						ULS.SendTraceTag(2185303u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unable to store the marketplace app {0} in the external identity provider. {1}", text, ex.ToString());
						throw;
					}
					ULS.SendTraceTag(1872919u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app {0} already exists. {1}", text, ex.ToString());
					flag = true;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1872920u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unable to store the marketplace app {0} in the external identity provider. {1}", text, ex2.ToString());
					throw;
				}
				if (flag)
				{
					sPAppPrincipal = appPrincipalManager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(text));
					if (sPAppPrincipal == null)
					{
						ULS.SendTraceTag(1872921u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "The app {0} already exists, but cannot get it from the identity provider.", text);
					}
				}
			}
		}
		return sPAppPrincipal;
	}

	internal SPMarketplaceApplicationIdentityData LookupApplicationPrincipal(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			throw new ArgumentNullException("id");
		}
		SPMarketplaceApplicationIdentityData ret = null;
		if (!HasMarketplaceWebServiceApplicationProxy)
		{
			ULS.SendTraceTag(1865240u, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "The market web service is not configured. Return null.");
			return null;
		}
		try
		{
			MarketplaceWebServiceApplicationProxy.ExecuteOnChannel("LookupApplicationPrincipal", delegate(ISPMarketplaceApplicationIdentityDataService channel)
			{
				ret = channel.GetApplicationIdentityData(id);
			});
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(1865241u, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "Cannot find principal {0}. Exception={1}", id, ex.ToString());
			if (TryGetHttpStatusCode(ex, out var statusCode))
			{
				ULS.SendTraceTag(1865242u, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "HttpStatusCode={0}", statusCode.ToString());
				switch (statusCode)
				{
				case HttpStatusCode.NotFound:
					ULS.SendTraceTag(1865243u, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "The app principal cannot be found. Return null");
					return null;
				case HttpStatusCode.Unauthorized:
					ULS.SendTraceTag(1865244u, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.High, "The marketplace web service return 401");
					throw new UnauthorizedAccessException(ex.Message, ex);
				case HttpStatusCode.Forbidden:
					ULS.SendTraceTag(1865245u, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.High, "The marketplace web service return 403");
					throw new UnauthorizedAccessException(ex.Message, ex);
				case HttpStatusCode.BadRequest:
					ULS.SendTraceTag(1865246u, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.High, "The marketplace web service return BadRequest error code");
					throw new SPException(ex.Message, ex);
				}
			}
			throw;
		}
		if (ret != null && string.IsNullOrEmpty(ret.DisplayName))
		{
			ULS.SendTraceTag(2430607u, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "The display name for app {0} is empty, use its domain {1} as display name", id, ret.Domain);
			ret.DisplayName = ret.Domain;
			if (string.IsNullOrEmpty(ret.DisplayName))
			{
				ULS.SendTraceTag(2430608u, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "The display name for app {0} is empty, use its id {0} as display name", id);
				ret.DisplayName = id;
			}
		}
		return ret;
	}

	private bool TryGetHttpStatusCode(CommunicationException comEx, out HttpStatusCode statusCode)
	{
		statusCode = HttpStatusCode.OK;
		Exception innerException = comEx.InnerException;
		WebException ex = innerException as WebException;
		while (innerException != null && ex == null)
		{
			innerException = innerException.InnerException;
			ex = innerException as WebException;
		}
		if (ex != null && ex.Response is HttpWebResponse httpWebResponse)
		{
			statusCode = httpWebResponse.StatusCode;
			return true;
		}
		return false;
	}
}
