using System;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200062E RID: 1582
	internal sealed class SPMarketplaceAppPrincipalManager
	{
		// Token: 0x06003ED8 RID: 16088 RVA: 0x001FF131 File Offset: 0x001FD331
		public static SPMarketplaceAppPrincipalManager GetManager(SPWeb web)
		{
			return new SPMarketplaceAppPrincipalManager(web);
		}

		// Token: 0x06003ED9 RID: 16089 RVA: 0x001FF139 File Offset: 0x001FD339
		private SPMarketplaceAppPrincipalManager(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.m_web = web;
		}

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x06003EDA RID: 16090 RVA: 0x001FF156 File Offset: 0x001FD356
		internal bool HasMarketplaceWebServiceApplicationProxy
		{
			get
			{
				return this.MarketplaceWebServiceApplicationProxy != null;
			}
		}

		// Token: 0x06003EDB RID: 16091 RVA: 0x001FF164 File Offset: 0x001FD364
		internal SPAppPrincipalInfo LookupAppPrincipalFromMarketplace(SPAppPrincipalIdentifier appPrincipalIdentifier)
		{
			SPAppPrincipalInfo spappPrincipalInfo = null;
			if (appPrincipalIdentifier.IdentityProvider == SPAppPrincipalIdentityProvider.External)
			{
				string text = appPrincipalIdentifier.ClientId;
				Guid guid;
				if (Guid.TryParse(text, out guid))
				{
					text = guid.ToString("D");
					SPMarketplaceApplicationIdentityData spmarketplaceApplicationIdentityData = this.LookupApplicationPrincipal(text);
					if (spmarketplaceApplicationIdentityData == null)
					{
						ULS.SendTraceTag(1872914U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "App {0} does not exits in marketplace web service.", new object[] { text });
					}
					else
					{
						ULS.SendTraceTag(1872915U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "App {0} exists in marketplace. AppId={1}, KeyGroupId={2}, AccountId={3}, DisplayName={4}, HostUrl={5}, RedirectUrl={6}", new object[] { text, spmarketplaceApplicationIdentityData.ApplicationClientId, spmarketplaceApplicationIdentityData.ApplicationIdentityId, spmarketplaceApplicationIdentityData.AccountId, spmarketplaceApplicationIdentityData.DisplayName, spmarketplaceApplicationIdentityData.Domain, spmarketplaceApplicationIdentityData.RedirectUri });
						spappPrincipalInfo = new SPAppPrincipalInfo(appPrincipalIdentifier);
						string text2 = spmarketplaceApplicationIdentityData.DisplayName;
						if (string.IsNullOrWhiteSpace(text2))
						{
							text2 = spmarketplaceApplicationIdentityData.Domain;
						}
						spappPrincipalInfo.Title = text2;
						spappPrincipalInfo.AddEndpointAuthority(spmarketplaceApplicationIdentityData.Domain);
						spappPrincipalInfo.RedirectUrl = SPAppPrincipalInfo.CreateUri(spmarketplaceApplicationIdentityData.RedirectUri);
					}
				}
			}
			return spappPrincipalInfo;
		}

		// Token: 0x06003EDC RID: 16092 RVA: 0x001FF280 File Offset: 0x001FD480
		internal SPAppPrincipalInfo LookupAppPrincipalOrLookupFromMarketplace(SPAppPrincipalIdentifier appPrincipalIdentifier)
		{
			if (appPrincipalIdentifier == null)
			{
				throw new ArgumentNullException("appPrincipalIdentifier");
			}
			SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.GetContext(this.m_web.Site));
			SPAppPrincipal spappPrincipal = manager.LookupAppPrincipal(appPrincipalIdentifier);
			SPAppPrincipalInfo spappPrincipalInfo;
			if (spappPrincipal != null)
			{
				spappPrincipalInfo = spappPrincipal.AppPrincipalInfo;
			}
			else
			{
				spappPrincipalInfo = this.LookupAppPrincipalFromMarketplace(appPrincipalIdentifier);
			}
			return spappPrincipalInfo;
		}

		// Token: 0x06003EDD RID: 16093 RVA: 0x001FF2D0 File Offset: 0x001FD4D0
		public SPAppPrincipal LookupAppPrincipalOrCreateUsingMarketplaceData(SPAppPrincipalIdentifier appPrincipalIdentifier)
		{
			if (appPrincipalIdentifier == null)
			{
				throw new ArgumentNullException("appPrincipalIdentifier");
			}
			SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.GetContext(this.m_web.Site));
			SPAppPrincipal spappPrincipal = manager.LookupAppPrincipal(appPrincipalIdentifier);
			if (spappPrincipal == null)
			{
				spappPrincipal = this.CreateUsingMarketplaceData(appPrincipalIdentifier, manager);
			}
			return spappPrincipal;
		}

		// Token: 0x06003EDE RID: 16094 RVA: 0x001FF318 File Offset: 0x001FD518
		public SPAppPrincipal CreateUsingMarketplaceData(SPAppPrincipalIdentifier appPrincipalIdentifier, SPAppPrincipalManager appPrincipalManager = null)
		{
			SPAppPrincipal spappPrincipal = null;
			if (appPrincipalManager == null)
			{
				appPrincipalManager = SPAppPrincipalManager.GetManager(SPServiceContext.GetContext(this.m_web.Site));
			}
			Guid guid;
			if (Guid.TryParse(appPrincipalIdentifier.ClientId, out guid) && appPrincipalIdentifier.IdentityProvider == SPAppPrincipalIdentityProvider.External)
			{
				string text = guid.ToString("D");
				SPMarketplaceApplicationIdentityData spmarketplaceApplicationIdentityData = this.LookupApplicationPrincipal(text);
				if (spmarketplaceApplicationIdentityData != null)
				{
					ULS.SendTraceTag(1872917U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Adding marketplace app {0} to external identity provider. AppId={1}, KeyGroupId={2}, AccountId={3}, DisplayName={4}, HostUrl={5}, RedirectUrl={6}", new object[] { text, spmarketplaceApplicationIdentityData.ApplicationClientId, spmarketplaceApplicationIdentityData.ApplicationIdentityId, spmarketplaceApplicationIdentityData.AccountId, spmarketplaceApplicationIdentityData.DisplayName, spmarketplaceApplicationIdentityData.Domain, spmarketplaceApplicationIdentityData.RedirectUri });
					List<string> list = new List<string>();
					if (!string.IsNullOrWhiteSpace(spmarketplaceApplicationIdentityData.Domain))
					{
						string endpointAuthorityFromUrlOrEndpointAuthority = SPAppPrincipalInfo.GetEndpointAuthorityFromUrlOrEndpointAuthority(spmarketplaceApplicationIdentityData.Domain);
						list.Add(endpointAuthorityFromUrlOrEndpointAuthority);
					}
					SPAppPrincipalCredential spappPrincipalCredential = SPAppPrincipalCredential.CreateFromKeyGroup(new Guid(spmarketplaceApplicationIdentityData.ApplicationIdentityId));
					SPExternalAppPrincipalCreationParameters spexternalAppPrincipalCreationParameters = new SPExternalAppPrincipalCreationParameters(spmarketplaceApplicationIdentityData.ApplicationClientId, spmarketplaceApplicationIdentityData.DisplayName, list, spappPrincipalCredential);
					if (!string.IsNullOrEmpty(spmarketplaceApplicationIdentityData.RedirectUri))
					{
						spexternalAppPrincipalCreationParameters.RedirectAddresses.Add(new Uri(spmarketplaceApplicationIdentityData.RedirectUri));
					}
					bool flag = false;
					try
					{
						spappPrincipal = appPrincipalManager.CreateAppPrincipal(spexternalAppPrincipalCreationParameters);
						return spappPrincipal;
					}
					catch (SPPrincipalManagementException ex)
					{
						if (SPPrincipalManagementExceptionDetail.UniquenessConstraintViolation != ex.Detail)
						{
							ULS.SendTraceTag(2185303U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unable to store the marketplace app {0} in the external identity provider. {1}", new object[]
							{
								text,
								ex.ToString()
							});
							throw;
						}
						ULS.SendTraceTag(1872919U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app {0} already exists. {1}", new object[]
						{
							text,
							ex.ToString()
						});
						flag = true;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1872920U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unable to store the marketplace app {0} in the external identity provider. {1}", new object[]
						{
							text,
							ex2.ToString()
						});
						throw;
					}
					if (!flag)
					{
						return spappPrincipal;
					}
					spappPrincipal = appPrincipalManager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(text));
					if (spappPrincipal == null)
					{
						ULS.SendTraceTag(1872921U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "The app {0} already exists, but cannot get it from the identity provider.", new object[] { text });
						return spappPrincipal;
					}
					return spappPrincipal;
				}
				ULS.SendTraceTag(1872916U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "App {0} does not exits in marketplace web service.", new object[] { text });
			}
			return spappPrincipal;
		}

		// Token: 0x06003EDF RID: 16095 RVA: 0x001FF5B4 File Offset: 0x001FD7B4
		internal SPMarketplaceApplicationIdentityData LookupApplicationPrincipal(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentNullException("id");
			}
			SPMarketplaceApplicationIdentityData ret = null;
			if (!this.HasMarketplaceWebServiceApplicationProxy)
			{
				ULS.SendTraceTag(1865240U, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "The market web service is not configured. Return null.");
				return null;
			}
			try
			{
				this.MarketplaceWebServiceApplicationProxy.ExecuteOnChannel("LookupApplicationPrincipal", delegate(ISPMarketplaceApplicationIdentityDataService channel)
				{
					ret = channel.GetApplicationIdentityData(id);
				});
			}
			catch (CommunicationException ex)
			{
				ULS.SendTraceTag(1865241U, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "Cannot find principal {0}. Exception={1}", new object[]
				{
					id,
					ex.ToString()
				});
				HttpStatusCode httpStatusCode;
				if (this.TryGetHttpStatusCode(ex, out httpStatusCode))
				{
					ULS.SendTraceTag(1865242U, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "HttpStatusCode={0}", new object[] { httpStatusCode.ToString() });
					if (httpStatusCode == HttpStatusCode.NotFound)
					{
						ULS.SendTraceTag(1865243U, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "The app principal cannot be found. Return null");
						return null;
					}
					if (httpStatusCode == HttpStatusCode.Unauthorized)
					{
						ULS.SendTraceTag(1865244U, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.High, "The marketplace web service return 401");
						throw new UnauthorizedAccessException(ex.Message, ex);
					}
					if (httpStatusCode == HttpStatusCode.Forbidden)
					{
						ULS.SendTraceTag(1865245U, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.High, "The marketplace web service return 403");
						throw new UnauthorizedAccessException(ex.Message, ex);
					}
					if (httpStatusCode == HttpStatusCode.BadRequest)
					{
						ULS.SendTraceTag(1865246U, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.High, "The marketplace web service return BadRequest error code");
						throw new SPException(ex.Message, ex);
					}
				}
				throw;
			}
			if (ret != null && string.IsNullOrEmpty(ret.DisplayName))
			{
				ULS.SendTraceTag(2430607U, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "The display name for app {0} is empty, use its domain {1} as display name", new object[] { id, ret.Domain });
				ret.DisplayName = ret.Domain;
				if (string.IsNullOrEmpty(ret.DisplayName))
				{
					ULS.SendTraceTag(2430608U, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.Medium, "The display name for app {0} is empty, use its id {0} as display name", new object[] { id });
					ret.DisplayName = id;
				}
			}
			return ret;
		}

		// Token: 0x06003EE0 RID: 16096 RVA: 0x001FF834 File Offset: 0x001FDA34
		private bool TryGetHttpStatusCode(CommunicationException comEx, out HttpStatusCode statusCode)
		{
			statusCode = HttpStatusCode.OK;
			Exception ex = comEx.InnerException;
			WebException ex2 = ex as WebException;
			while (ex != null && ex2 == null)
			{
				ex = ex.InnerException;
				ex2 = ex as WebException;
			}
			if (ex2 != null)
			{
				HttpWebResponse httpWebResponse = ex2.Response as HttpWebResponse;
				if (httpWebResponse != null)
				{
					statusCode = httpWebResponse.StatusCode;
					return true;
				}
			}
			return false;
		}

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x06003EE1 RID: 16097 RVA: 0x001FF889 File Offset: 0x001FDA89
		private SPServiceContext ServiceContext
		{
			get
			{
				if (this.m_ServiceContext == null)
				{
					this.m_ServiceContext = SPServiceContext.GetContext(this.m_web.Site);
				}
				return this.m_ServiceContext;
			}
		}

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x06003EE2 RID: 16098 RVA: 0x001FF8B5 File Offset: 0x001FDAB5
		private SPMarketplaceWebServiceApplicationProxy MarketplaceWebServiceApplicationProxy
		{
			get
			{
				if (null == this.m_MarketplaceWebServiceApplicationProxy)
				{
					this.m_MarketplaceWebServiceApplicationProxy = SPMarketplaceWebServiceApplicationProxy.GetServiceApplicationProxy(this.ServiceContext);
				}
				return this.m_MarketplaceWebServiceApplicationProxy;
			}
		}

		// Token: 0x0400270B RID: 9995
		private SPMarketplaceWebServiceApplicationProxy m_MarketplaceWebServiceApplicationProxy;

		// Token: 0x0400270C RID: 9996
		private SPWeb m_web;

		// Token: 0x0400270D RID: 9997
		private SPServiceContext m_ServiceContext;
	}
}
