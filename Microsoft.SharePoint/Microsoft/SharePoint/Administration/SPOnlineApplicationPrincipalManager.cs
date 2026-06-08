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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200062D RID: 1581
	internal sealed class SPOnlineApplicationPrincipalManager : SPApplicationAuthenticationManagementComponent, IApplicationPrincipalManager, IApplicationPrincipalCredentialsManager
	{
		// Token: 0x06003EC8 RID: 16072 RVA: 0x001FE434 File Offset: 0x001FC634
		internal SPOnlineApplicationPrincipalManager(SPServiceContext serviceContext)
			: base(serviceContext)
		{
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x001FE440 File Offset: 0x001FC640
		SPApplicationPrincipal IApplicationPrincipalManager.CreateApplicationPrincipal(SPApplicationPrincipalCreationParameters creationParameters)
		{
			if (creationParameters == null)
			{
				throw new ArgumentNullException("creationParameters");
			}
			ULS.SendTraceTag(20017349U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOnlineApplicationPrincipalManager creating application principal");
			SPApplicationPrincipal spapplicationPrincipal;
			try
			{
				using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.CreateApplicationPrincipal"))
				{
					using (new SPServiceContextScope(base.ServiceContext))
					{
						using (ClientContext clientContext = this.CreateAndConfigureClientContext())
						{
							AppPrincipalManager manager = AppPrincipalManager.GetManager(clientContext, clientContext.Web);
							AppPrincipal appPrincipal = manager.CreateAppPrincipal(new ExternalAppPrincipalCreationParameters
							{
								AppIdentifier = creationParameters.ApplicationIdentifier,
								DisplayName = creationParameters.DisplayName,
								ApplicationEndpointAuthorities = creationParameters.ApplicationEndpointAuthorities,
								Credential = this.CreateAppPrincipalCredentialFromSPApplicationPrincipalCredential(clientContext, creationParameters.ApplicationPrincipalCredential),
								RedirectAddresses = this.UriListToUrlStrings(creationParameters.RedirectAddresses),
								TrustedForDelegation = creationParameters.TrustedForDelegation
							});
							clientContext.Load<AppPrincipal>(appPrincipal, new Expression<Func<AppPrincipal, object>>[0]);
							clientContext.ExecuteQuery();
							List<string> list = new List<string>();
							List<string> list2 = this.StringsToStringList(appPrincipal.EndpointAuthorities);
							List<Uri> list3 = this.UrlStringsToUriList(appPrincipal.RedirectAddresses);
							spapplicationPrincipal = new SPApplicationPrincipal(appPrincipal.NameIdentifier, appPrincipal.DisplayName, creationParameters.TrustedForDelegation, list2, list, list3);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2482656U, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while creating app principal AppIdentifier={0}, DisplayName={1}, Exception={2}", new object[]
				{
					creationParameters.ApplicationIdentifier,
					creationParameters.DisplayName,
					ex.ToString()
				});
				throw;
			}
			return spapplicationPrincipal;
		}

		// Token: 0x06003ECA RID: 16074 RVA: 0x001FE62C File Offset: 0x001FC82C
		SPApplicationPrincipal IApplicationPrincipalManager.LookupApplicationPrincipal(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			SPApplicationPrincipal spapplicationPrincipal;
			try
			{
				using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.LookupApplicationPrincipal"))
				{
					using (new SPServiceContextScope(base.ServiceContext))
					{
						using (ClientContext clientContext = this.CreateAndConfigureClientContext())
						{
							AppPrincipalManager manager = AppPrincipalManager.GetManager(clientContext, clientContext.Web);
							AppPrincipal appPrincipal = manager.LookupAppPrincipal(AppPrincipalIdentityProvider.GetExternal(clientContext), AppPrincipalName.CreateFromNameIdentifier(clientContext, nameIdentifier));
							clientContext.Load<AppPrincipal>(appPrincipal, new Expression<Func<AppPrincipal, object>>[0]);
							clientContext.ExecuteQuery();
							if (appPrincipal.ServerObjectIsNull != null && appPrincipal.ServerObjectIsNull.Value)
							{
								ULS.SendTraceTag(2482657U, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.Medium, "Server return null while looking up app principal {0}", new object[] { nameIdentifier });
								spapplicationPrincipal = null;
							}
							else
							{
								List<Uri> list = this.UrlStringsToUriList(appPrincipal.RedirectAddresses);
								List<string> list2 = this.StringsToStringList(appPrincipal.EndpointAuthorities);
								bool flag = false;
								List<string> list3 = new List<string>();
								spapplicationPrincipal = new SPApplicationPrincipal(appPrincipal.NameIdentifier, appPrincipal.DisplayName, flag, list2, list3, list);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2482658U, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while looking up app principal {0}, Exception={1}", new object[]
				{
					nameIdentifier,
					ex.ToString()
				});
				throw;
			}
			return spapplicationPrincipal;
		}

		// Token: 0x06003ECB RID: 16075 RVA: 0x001FE7F0 File Offset: 0x001FC9F0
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
						using (ClientContext clientContext = this.CreateAndConfigureClientContext())
						{
							AppPrincipalManager manager = AppPrincipalManager.GetManager(clientContext, clientContext.Web);
							AppPrincipal appPrincipal = manager.LookupAppPrincipal(AppPrincipalIdentityProvider.GetExternal(clientContext), AppPrincipalName.CreateFromNameIdentifier(clientContext, nameIdentifier));
							manager.DeleteAppPrincipal(appPrincipal);
							clientContext.ExecuteQuery();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2482659U, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while deleting app principal {0}, Exception={1}", new object[]
				{
					nameIdentifier,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06003ECC RID: 16076 RVA: 0x001FE8EC File Offset: 0x001FCAEC
		SPApplicationPrincipalConfiguration IApplicationPrincipalManager.GetApplicationPrincipalConfiguration(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			SPApplicationPrincipalConfiguration spapplicationPrincipalConfiguration;
			try
			{
				using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.GetApplicationPrincipalConfiguration"))
				{
					using (new SPServiceContextScope(base.ServiceContext))
					{
						using (ClientContext clientContext = this.CreateAndConfigureClientContext())
						{
							AppPrincipalManager manager = AppPrincipalManager.GetManager(clientContext, clientContext.Web);
							AppPrincipal appPrincipal = manager.LookupAppPrincipal(AppPrincipalIdentityProvider.GetExternal(clientContext), AppPrincipalName.CreateFromNameIdentifier(clientContext, nameIdentifier));
							ClientResult<AppPrincipalConfiguration> appPrincipalConfiguration = manager.GetAppPrincipalConfiguration(appPrincipal);
							clientContext.ExecuteQuery();
							List<string> list = this.StringsToStringList(appPrincipalConfiguration.Value.ApplicationEndpointAuthorities);
							List<Uri> list2 = this.UrlStringsToUriList(appPrincipalConfiguration.Value.RedirectAddresses);
							List<string> list3 = new List<string>();
							spapplicationPrincipalConfiguration = new SPApplicationPrincipalConfiguration(appPrincipalConfiguration.Value.NameIdentifier, list, list3, list2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2482688U, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while getting app principal configuration for app {0}, Exception={1}", new object[]
				{
					nameIdentifier,
					ex.ToString()
				});
				throw;
			}
			return spapplicationPrincipalConfiguration;
		}

		// Token: 0x06003ECD RID: 16077 RVA: 0x001FEA30 File Offset: 0x001FCC30
		void IApplicationPrincipalManager.SetApplicationPrincipalConfiguration(SPApplicationPrincipalConfiguration principalConfiguration)
		{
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
						using (ClientContext clientContext = this.CreateAndConfigureClientContext())
						{
							AppPrincipalConfiguration appPrincipalConfiguration = new AppPrincipalConfiguration();
							appPrincipalConfiguration.ApplicationEndpointAuthorities = principalConfiguration.ApplicationEndpointAuthorities;
							appPrincipalConfiguration.ApplicationPrincipalNames = principalConfiguration.ApplicationPrincipalNames;
							appPrincipalConfiguration.RedirectAddresses = this.UriListToUrlStrings(principalConfiguration.RedirectAddresses);
							appPrincipalConfiguration.NameIdentifier = principalConfiguration.NameIdentifier;
							AppPrincipalManager manager = AppPrincipalManager.GetManager(clientContext, clientContext.Web);
							manager.SetAppPrincipalConfiguration(appPrincipalConfiguration);
							clientContext.ExecuteQuery();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2482689U, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while setting app principal configuration for app {0}, Exception={1}", new object[]
				{
					principalConfiguration.NameIdentifier,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06003ECE RID: 16078 RVA: 0x001FEB54 File Offset: 0x001FCD54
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
						using (ClientContext clientContext = this.CreateAndConfigureClientContext())
						{
							AppPrincipalManager manager = AppPrincipalManager.GetManager(clientContext, clientContext.Web);
							AppPrincipal appPrincipal = manager.LookupAppPrincipal(AppPrincipalIdentityProvider.GetExternal(clientContext), AppPrincipalName.CreateFromNameIdentifier(clientContext, nameIdentifier));
							AppPrincipalCredential appPrincipalCredential = this.CreateAppPrincipalCredentialFromSPApplicationPrincipalCredential(clientContext, credential);
							manager.AddAppPrincipalCredential(appPrincipal, appPrincipalCredential);
							clientContext.ExecuteQuery();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2482690U, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while adding app principal credential for app {0}, Exception={1}", new object[]
				{
					nameIdentifier,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06003ECF RID: 16079 RVA: 0x001FEC6C File Offset: 0x001FCE6C
		IEnumerable<SPApplicationPrincipalCredentialReference> IApplicationPrincipalCredentialsManager.GetApplicationPrincipalCredentials(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			IEnumerable<SPApplicationPrincipalCredentialReference> enumerable;
			try
			{
				using (new SPMonitoredScope("SPOnlineApplicationPrincipalManager.GetApplicationPrincipalCredentials"))
				{
					using (new SPServiceContextScope(base.ServiceContext))
					{
						using (ClientContext clientContext = this.CreateAndConfigureClientContext())
						{
							AppPrincipalManager manager = AppPrincipalManager.GetManager(clientContext, clientContext.Web);
							AppPrincipal appPrincipal = manager.LookupAppPrincipal(AppPrincipalIdentityProvider.GetExternal(clientContext), AppPrincipalName.CreateFromNameIdentifier(clientContext, nameIdentifier));
							IEnumerable<AppPrincipalCredentialReference> appPrincipalCredentials = manager.GetAppPrincipalCredentials(appPrincipal);
							clientContext.ExecuteQuery();
							List<SPApplicationPrincipalCredentialReference> list = new List<SPApplicationPrincipalCredentialReference>();
							foreach (AppPrincipalCredentialReference appPrincipalCredentialReference in appPrincipalCredentials)
							{
								list.Add(new SPApplicationPrincipalCredentialReference(appPrincipalCredentialReference.NameIdentifier, appPrincipalCredentialReference.Id, appPrincipalCredentialReference.NotBefore, appPrincipalCredentialReference.NotAfter));
							}
							enumerable = list;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2482691U, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while getting app principal credentials for app {0}, Exception={1}", new object[]
				{
					nameIdentifier,
					ex.ToString()
				});
				throw;
			}
			return enumerable;
		}

		// Token: 0x06003ED0 RID: 16080 RVA: 0x001FEDD0 File Offset: 0x001FCFD0
		void IApplicationPrincipalCredentialsManager.DeleteApplicationPrincipalCredential(SPApplicationPrincipalCredentialReference credentialReference)
		{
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
						using (ClientContext clientContext = this.CreateAndConfigureClientContext())
						{
							AppPrincipalCredentialReference appPrincipalCredentialReference = new AppPrincipalCredentialReference();
							appPrincipalCredentialReference.NameIdentifier = credentialReference.NameIdentifier;
							appPrincipalCredentialReference.Id = credentialReference.ID;
							appPrincipalCredentialReference.NotAfter = credentialReference.NotAfter;
							appPrincipalCredentialReference.NotBefore = credentialReference.NotBefore;
							AppPrincipalManager manager = AppPrincipalManager.GetManager(clientContext, clientContext.Web);
							manager.DeleteAppPrincipalCredential(appPrincipalCredentialReference);
							clientContext.ExecuteQuery();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2482692U, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.High, "Error while deleting app principal credential for app {0}, Exception={1}", new object[]
				{
					credentialReference.NameIdentifier,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x06003ED1 RID: 16081 RVA: 0x001FEEF0 File Offset: 0x001FD0F0
		private SPOnlineApplicationPrincipalManagementServiceApplicationProxy SharePointOnlineApplicationPrincipalManagementServiceApplicationProxy
		{
			get
			{
				if (null == this.m_SPOnlineApplicationPrincipalManagementServiceApplicationProxy)
				{
					this.m_SPOnlineApplicationPrincipalManagementServiceApplicationProxy = SPOnlineApplicationPrincipalManagementServiceApplicationProxy.GetServiceApplicationProxy(base.ServiceContext);
				}
				if (null == this.m_SPOnlineApplicationPrincipalManagementServiceApplicationProxy)
				{
					ULS.SendTraceTag(2482693U, ULSCat.msoulscat_WSS_OnlineAppPrincipal, ULSTraceLevel.Unexpected, "A SharePoint Online App Principal service application proxy is required to complete this action.");
					throw new InvalidOperationException();
				}
				return this.m_SPOnlineApplicationPrincipalManagementServiceApplicationProxy;
			}
		}

		// Token: 0x06003ED2 RID: 16082 RVA: 0x001FEF7C File Offset: 0x001FD17C
		private ClientContext CreateAndConfigureClientContext()
		{
			SPIdentityContext elevatedIdentityContext = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				elevatedIdentityContext = SPIdentityContext.Current;
			});
			ClientContext clientContext = new ClientContext(this.SharePointOnlineApplicationPrincipalManagementServiceApplicationProxy.OnlineTenantUri.ToString());
			clientContext.TraceCorrelationId = ULS.CorrelationGetVisibleID().ToString("D");
			clientContext.Credentials = SPOAuth2BearerCredentials.Create(elevatedIdentityContext);
			clientContext.FormDigestHandlingEnabled = false;
			clientContext.ExecutingWebRequest += delegate(object sender, WebRequestEventArgs args)
			{
				args.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Authorization, "Bearer");
			};
			return clientContext;
		}

		// Token: 0x06003ED3 RID: 16083 RVA: 0x001FF014 File Offset: 0x001FD214
		private AppPrincipalCredential CreateAppPrincipalCredentialFromSPApplicationPrincipalCredential(ClientContext ctx, SPApplicationPrincipalCredential credential)
		{
			if (credential == null)
			{
				return null;
			}
			AppPrincipalCredential appPrincipalCredential;
			if (credential.CredentialType == SPApplicationPrincipalCredentialType.KeyGroupIdentifier)
			{
				appPrincipalCredential = AppPrincipalCredential.CreateFromKeyGroup(ctx, credential.AsKeyGroupIdentifier());
			}
			else
			{
				string text = SPSecureString.ToString(credential.AsSymmetricKey());
				appPrincipalCredential = AppPrincipalCredential.CreateFromSymmetricKey(ctx, text, credential.NotBefore, credential.NotAfter);
			}
			return appPrincipalCredential;
		}

		// Token: 0x06003ED4 RID: 16084 RVA: 0x001FF060 File Offset: 0x001FD260
		private List<Uri> UrlStringsToUriList(IEnumerable<string> urls)
		{
			List<Uri> list = new List<Uri>();
			if (urls != null)
			{
				foreach (string text in urls)
				{
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(new Uri(text));
					}
				}
			}
			return list;
		}

		// Token: 0x06003ED5 RID: 16085 RVA: 0x001FF0C0 File Offset: 0x001FD2C0
		private List<string> UriListToUrlStrings(IEnumerable<Uri> urls)
		{
			List<string> list = new List<string>();
			if (urls != null)
			{
				foreach (Uri uri in urls)
				{
					if (uri != null)
					{
						list.Add(uri.OriginalString);
					}
				}
			}
			return list;
		}

		// Token: 0x06003ED6 RID: 16086 RVA: 0x001FF120 File Offset: 0x001FD320
		private List<string> StringsToStringList(IEnumerable<string> strs)
		{
			if (strs == null)
			{
				return new List<string>();
			}
			return strs.ToList<string>();
		}

		// Token: 0x04002709 RID: 9993
		private SPOnlineApplicationPrincipalManagementServiceApplicationProxy m_SPOnlineApplicationPrincipalManagementServiceApplicationProxy;
	}
}
