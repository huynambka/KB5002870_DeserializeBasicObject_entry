using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Navigation.REST
{
	// Token: 0x02001D3D RID: 7485
	[ClientCallableType(Name = "NavigationServiceRest", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{8FE28B7A-6EBF-4F28-B564-5F0729301FAC}")]
	internal sealed class NavigationServiceRest
	{
		// Token: 0x06012878 RID: 75896 RVA: 0x0071AB13 File Offset: 0x00718D13
		[ClientCallableMethod(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
		public NavigationServiceRest()
		{
		}

		// Token: 0x06012879 RID: 75897 RVA: 0x0071AB8C File Offset: 0x00718D8C
		[ClientCallableMethod(Name = "MenuState", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal EditableAspMenuState GetNavigationState(string menuNodeKey = null, string mapProviderName = null, int depth = 10, string customProperties = null)
		{
			return this.Execute<EditableAspMenuState>(delegate
			{
				SiteMapProvider navigationProvider = NavigationServiceRest.GetNavigationProvider(mapProviderName);
				IEditableSiteMapProvider editableSiteMapProvider = navigationProvider as IEditableSiteMapProvider;
				if (editableSiteMapProvider == null)
				{
					throw new NavigationServiceException(SPResource.GetString("SiteMapProviderDoesNotSupportMenuState", new object[0]), HttpStatusCode.BadRequest);
				}
				StringCollection stringCollection = NavigationServiceRest.BuildCustomPropertiesList(customProperties);
				string startNodeId = NavigationServiceRest.GetStartNodeId(navigationProvider, menuNodeKey);
				return editableSiteMapProvider.GetMenuState(startNodeId, depth, stringCollection);
			});
		}

		// Token: 0x0601287A RID: 75898 RVA: 0x0071AC8C File Offset: 0x00718E8C
		[ClientCallableMethod(Name = "SaveMenuState", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal HttpStatusCode SaveUpdatedMenuState(EditableAspMenuState menuState, string mapProviderName = null)
		{
			return this.Execute<HttpStatusCode>(delegate
			{
				HttpStatusCode httpStatusCode;
				try
				{
					if (menuState == null)
					{
						throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "JSONDeserializeErrorMessage", new object[0]));
					}
					SiteMapProvider navigationProvider = NavigationServiceRest.GetNavigationProvider(mapProviderName);
					IEditableSiteMapProvider editableSiteMapProvider = navigationProvider as IEditableSiteMapProvider;
					if (editableSiteMapProvider == null)
					{
						throw new NavigationServiceException(SPResource.GetString("SiteMapProviderDoesNotSupportMenuState", new object[0]), HttpStatusCode.BadRequest);
					}
					editableSiteMapProvider.SaveUpdatedMenuState(menuState);
					httpStatusCode = HttpStatusCode.OK;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19276067U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SaveUpdatedMenuState REST call failed with exception {0}", new object[] { ex.Message });
					throw;
				}
				return httpStatusCode;
			});
		}

		// Token: 0x0601287B RID: 75899 RVA: 0x0071ACF0 File Offset: 0x00718EF0
		[ClientCallableMethod(Name = "MenuNodeKey", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal string GetMenuNodeKey(string currentUrl = null, string mapProviderName = null)
		{
			return this.Execute<string>(delegate
			{
				SiteMapProvider navigationProvider = NavigationServiceRest.GetNavigationProvider(mapProviderName);
				return NavigationServiceRest.GetMenuNodeIdByPath(currentUrl, navigationProvider);
			});
		}

		// Token: 0x0601287C RID: 75900 RVA: 0x0071ADDC File Offset: 0x00718FDC
		[ClientCallableMethod(Name = "GetPublishingNavigationProviderType", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal PublishingNavigationProviderType GetPublishingNavigationProviderType([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string mapProviderName)
		{
			return this.Execute<PublishingNavigationProviderType>(delegate
			{
				PublishingNavigationProviderType publishingNavigationProviderType = PublishingNavigationProviderType.InvalidSiteMapProvider;
				PublishingNavigationProviderType publishingNavigationProviderType2;
				try
				{
					SiteMapProvider navigationProvider = NavigationServiceRest.GetNavigationProvider(mapProviderName);
					if (navigationProvider != null && navigationProvider.CurrentNode != null && navigationProvider.CurrentNode.Provider != null)
					{
						string fullName = navigationProvider.CurrentNode.Provider.GetType().FullName;
						if (fullName == "Microsoft.SharePoint.Publishing.Navigation.PortalSiteMapProvider")
						{
							publishingNavigationProviderType = PublishingNavigationProviderType.PortalSiteMapProvider;
						}
						else if (fullName == "Microsoft.SharePoint.Publishing.Navigation.TaxonomySiteMapProvider")
						{
							publishingNavigationProviderType = PublishingNavigationProviderType.TaxonomySiteMapProvider;
						}
					}
					publishingNavigationProviderType2 = publishingNavigationProviderType;
				}
				catch (NavigationServiceException ex)
				{
					ULS.SendTraceTag(21030603U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetNavigationProviderType REST call failed with exception {0}", new object[] { ex.Message });
					publishingNavigationProviderType2 = publishingNavigationProviderType;
				}
				return publishingNavigationProviderType2;
			});
		}

		// Token: 0x0601287D RID: 75901 RVA: 0x0071AE08 File Offset: 0x00719008
		private static string GetStartNodeId(SiteMapProvider siteMapProvider, string menuNodeId)
		{
			if (siteMapProvider == null)
			{
				throw new ArgumentNullException("siteMapProvider");
			}
			if (string.IsNullOrEmpty(menuNodeId))
			{
				if (siteMapProvider.RootNode == null)
				{
					throw new NavigationServiceException(SPResource.GetString("SiteMapProviderRootNodeNotFound", new object[0]), HttpStatusCode.NotFound);
				}
				return siteMapProvider.RootNode.Key;
			}
			else
			{
				SiteMapNode siteMapNode = null;
				try
				{
					siteMapNode = siteMapProvider.FindSiteMapNodeFromKey(menuNodeId);
				}
				catch (FormatException)
				{
					throw new NavigationServiceException(SPResource.GetString("SiteMapProviderInvalidMenuNodeKey", new object[0]), HttpStatusCode.BadRequest);
				}
				if (siteMapNode == null)
				{
					throw new NavigationServiceException(SPResource.GetString("SiteMapProviderInvalidMenuNodeKey", new object[0]), HttpStatusCode.BadRequest);
				}
				return menuNodeId;
			}
		}

		// Token: 0x0601287E RID: 75902 RVA: 0x0071AEB4 File Offset: 0x007190B4
		private static string GetMenuNodeIdByPath(string url, SiteMapProvider provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			string text = url;
			if (provider.CurrentNode != null)
			{
				if (text == null)
				{
					text = "";
				}
				if (!text.StartsWith(provider.CurrentNode.Url, StringComparison.OrdinalIgnoreCase))
				{
					text = provider.CurrentNode.Url + ((!text.StartsWith("/", StringComparison.OrdinalIgnoreCase)) ? "/" : "") + text;
				}
			}
			SiteMapNode siteMapNode = null;
			try
			{
				siteMapNode = provider.FindSiteMapNode(text);
			}
			catch (ArgumentNullException)
			{
			}
			if (siteMapNode == null)
			{
				throw new NavigationServiceException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("SiteMapProviderMenuNodeKeyFoundByUrl", new object[0]), new object[0]), HttpStatusCode.NotFound);
			}
			return siteMapNode.Key;
		}

		// Token: 0x0601287F RID: 75903 RVA: 0x0071AF78 File Offset: 0x00719178
		private static SiteMapProvider GetNavigationProvider(string siteMapProviderName)
		{
			SiteMapProvider siteMapProvider = ((siteMapProviderName != null) ? SiteMap.Providers[siteMapProviderName] : SiteMap.Providers["SPNavigationProvider"]);
			if (siteMapProvider != null)
			{
				return siteMapProvider;
			}
			if (siteMapProviderName == null)
			{
				throw new NavigationServiceException(SPResource.GetString("DefaultSiteMapProviderNotFound", new object[0]), HttpStatusCode.NotFound);
			}
			throw new NavigationServiceException(SPResource.GetString("SiteMapProviderNotFound", new object[0]), HttpStatusCode.NotFound);
		}

		// Token: 0x06012880 RID: 75904 RVA: 0x0071AFF8 File Offset: 0x007191F8
		private void Execute(Action action)
		{
			this.Execute<bool>(delegate
			{
				action();
				return false;
			});
		}

		// Token: 0x06012881 RID: 75905 RVA: 0x0071B028 File Offset: 0x00719228
		private T Execute<T>(Func<T> action)
		{
			T t2;
			try
			{
				if (!SPKillSwitch.IsActivated(NavigationServiceRest.NavRestApiFailureKillSwitch, "11/13/2015", "NavRestApiFailureKillSwitch"))
				{
					using (new SPMaxSPRequestResourcesScope(1000))
					{
						int activeSPRequestsInThread = SPRequestManager.ActiveSPRequestsInThread;
						ULS.SendTraceTag(17184987U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Starting a navigation REST action with {0} active SPRequest objects", new object[] { activeSPRequestsInThread });
						T t = action();
						ULS.SendTraceTag(17184988U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The navigation REST action completed with {0} active SPRequest objects; difference is {1}", new object[]
						{
							SPRequestManager.ActiveSPRequestsInThread,
							SPRequestManager.ActiveSPRequestsInThread - activeSPRequestsInThread
						});
						return t;
					}
				}
				t2 = action();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1848597U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception caught in NavigationServiceRest.Execute method. Exception: {0}", new object[] { ex.ToString() });
				if (ex is NavigationServiceException)
				{
					throw;
				}
				throw new NavigationServiceException(SPResource.GetString("UnexpectedErrorMessage", new object[] { string.Empty }), HttpStatusCode.InternalServerError, ex);
			}
			return t2;
		}

		// Token: 0x06012882 RID: 75906 RVA: 0x0071B164 File Offset: 0x00719364
		private static StringCollection BuildCustomPropertiesList(string customProperties)
		{
			if (customProperties == null)
			{
				return null;
			}
			return NavigationServiceRest.SplitWithEscape(customProperties, ',');
		}

		// Token: 0x06012883 RID: 75907 RVA: 0x0071B1B0 File Offset: 0x007193B0
		private static StringCollection SplitWithEscape(string value, char delimiter)
		{
			value = value.Replace("\\" + delimiter, "__Delimiter__TOKEN__");
			string[] array = value.Split(new char[] { delimiter });
			StringCollection stringCollection = new StringCollection();
			stringCollection.AddRange(array.Select<string, string>((string t) => t.Replace("__Delimiter__TOKEN__", new string(new char[] { delimiter })).Trim()).ToArray<string>());
			return stringCollection;
		}

		// Token: 0x0400C360 RID: 50016
		private const string DelimiterToken = "__Delimiter__TOKEN__";

		// Token: 0x0400C361 RID: 50017
		private const string PropertyDelimiterEscapeString = "\\";

		// Token: 0x0400C362 RID: 50018
		private const char CustomPropertyDelimiter = ',';

		// Token: 0x0400C363 RID: 50019
		private const string DefaultSiteMapProviderName = "SPNavigationProvider";

		// Token: 0x0400C364 RID: 50020
		private static readonly Guid NavRestApiFailureKillSwitch = new Guid("AF4EE2EC-4290-4F24-8460-24D1DE3316D5");
	}
}
