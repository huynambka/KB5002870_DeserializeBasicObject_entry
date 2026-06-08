using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Navigation.REST;

[ClientCallableType(Name = "NavigationServiceRest", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{8FE28B7A-6EBF-4F28-B564-5F0729301FAC}")]
internal sealed class NavigationServiceRest
{
	private const string DelimiterToken = "__Delimiter__TOKEN__";

	private const string PropertyDelimiterEscapeString = "\\";

	private const char CustomPropertyDelimiter = ',';

	private const string DefaultSiteMapProviderName = "SPNavigationProvider";

	private static readonly Guid NavRestApiFailureKillSwitch = new Guid("AF4EE2EC-4290-4F24-8460-24D1DE3316D5");

	[ClientCallableMethod(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
	public NavigationServiceRest()
	{
	}

	[ClientCallableMethod(Name = "MenuState", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal EditableAspMenuState GetNavigationState(string menuNodeKey = null, string mapProviderName = null, int depth = 10, string customProperties = null)
	{
		return Execute(delegate
		{
			SiteMapProvider navigationProvider = GetNavigationProvider(mapProviderName);
			if (!(navigationProvider is IEditableSiteMapProvider editableSiteMapProvider))
			{
				throw new NavigationServiceException(SPResource.GetString("SiteMapProviderDoesNotSupportMenuState"), HttpStatusCode.BadRequest);
			}
			StringCollection customProperties2 = BuildCustomPropertiesList(customProperties);
			string startNodeId = GetStartNodeId(navigationProvider, menuNodeKey);
			return editableSiteMapProvider.GetMenuState(startNodeId, depth, customProperties2);
		});
	}

	[ClientCallableMethod(Name = "SaveMenuState", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal HttpStatusCode SaveUpdatedMenuState(EditableAspMenuState menuState, string mapProviderName = null)
	{
		return Execute(delegate
		{
			try
			{
				if (menuState == null)
				{
					throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "JSONDeserializeErrorMessage"));
				}
				SiteMapProvider navigationProvider = GetNavigationProvider(mapProviderName);
				if (!(navigationProvider is IEditableSiteMapProvider editableSiteMapProvider))
				{
					throw new NavigationServiceException(SPResource.GetString("SiteMapProviderDoesNotSupportMenuState"), HttpStatusCode.BadRequest);
				}
				editableSiteMapProvider.SaveUpdatedMenuState(menuState);
				return HttpStatusCode.OK;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19276067u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SaveUpdatedMenuState REST call failed with exception {0}", ex.Message);
				throw;
			}
		});
	}

	[ClientCallableMethod(Name = "MenuNodeKey", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal string GetMenuNodeKey(string currentUrl = null, string mapProviderName = null)
	{
		return Execute(delegate
		{
			SiteMapProvider navigationProvider = GetNavigationProvider(mapProviderName);
			return GetMenuNodeIdByPath(currentUrl, navigationProvider);
		});
	}

	[ClientCallableMethod(Name = "GetPublishingNavigationProviderType", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal PublishingNavigationProviderType GetPublishingNavigationProviderType([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string mapProviderName)
	{
		return Execute(delegate
		{
			PublishingNavigationProviderType result = PublishingNavigationProviderType.InvalidSiteMapProvider;
			try
			{
				SiteMapProvider navigationProvider = GetNavigationProvider(mapProviderName);
				if (navigationProvider != null && navigationProvider.CurrentNode != null && navigationProvider.CurrentNode.Provider != null)
				{
					string fullName = navigationProvider.CurrentNode.Provider.GetType().FullName;
					if (fullName == "Microsoft.SharePoint.Publishing.Navigation.PortalSiteMapProvider")
					{
						result = PublishingNavigationProviderType.PortalSiteMapProvider;
					}
					else if (fullName == "Microsoft.SharePoint.Publishing.Navigation.TaxonomySiteMapProvider")
					{
						result = PublishingNavigationProviderType.TaxonomySiteMapProvider;
					}
				}
				return result;
			}
			catch (NavigationServiceException ex)
			{
				ULS.SendTraceTag(21030603u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetNavigationProviderType REST call failed with exception {0}", ex.Message);
				return result;
			}
		});
	}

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
				throw new NavigationServiceException(SPResource.GetString("SiteMapProviderRootNodeNotFound"), HttpStatusCode.NotFound);
			}
			return siteMapProvider.RootNode.Key;
		}
		SiteMapNode siteMapNode = null;
		try
		{
			siteMapNode = siteMapProvider.FindSiteMapNodeFromKey(menuNodeId);
		}
		catch (FormatException)
		{
			throw new NavigationServiceException(SPResource.GetString("SiteMapProviderInvalidMenuNodeKey"), HttpStatusCode.BadRequest);
		}
		if (siteMapNode == null)
		{
			throw new NavigationServiceException(SPResource.GetString("SiteMapProviderInvalidMenuNodeKey"), HttpStatusCode.BadRequest);
		}
		return menuNodeId;
	}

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
			throw new NavigationServiceException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("SiteMapProviderMenuNodeKeyFoundByUrl")), HttpStatusCode.NotFound);
		}
		return siteMapNode.Key;
	}

	private static SiteMapProvider GetNavigationProvider(string siteMapProviderName)
	{
		SiteMapProvider siteMapProvider = ((siteMapProviderName != null) ? SiteMap.Providers[siteMapProviderName] : SiteMap.Providers["SPNavigationProvider"]);
		if (siteMapProvider == null)
		{
			if (siteMapProviderName == null)
			{
				throw new NavigationServiceException(SPResource.GetString("DefaultSiteMapProviderNotFound"), HttpStatusCode.NotFound);
			}
			throw new NavigationServiceException(SPResource.GetString("SiteMapProviderNotFound"), HttpStatusCode.NotFound);
		}
		return siteMapProvider;
	}

	private void Execute(Action action)
	{
		Execute(delegate
		{
			action();
			return false;
		});
	}

	private T Execute<T>(Func<T> action)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(NavRestApiFailureKillSwitch, "11/13/2015", "NavRestApiFailureKillSwitch"))
			{
				using (new SPMaxSPRequestResourcesScope(1000))
				{
					int activeSPRequestsInThread = SPRequestManager.ActiveSPRequestsInThread;
					ULS.SendTraceTag(17184987u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Starting a navigation REST action with {0} active SPRequest objects", activeSPRequestsInThread);
					T result = action();
					ULS.SendTraceTag(17184988u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The navigation REST action completed with {0} active SPRequest objects; difference is {1}", SPRequestManager.ActiveSPRequestsInThread, SPRequestManager.ActiveSPRequestsInThread - activeSPRequestsInThread);
					return result;
				}
			}
			return action();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1848597u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception caught in NavigationServiceRest.Execute method. Exception: {0}", ex.ToString());
			if (ex is NavigationServiceException)
			{
				throw;
			}
			throw new NavigationServiceException(SPResource.GetString("UnexpectedErrorMessage", string.Empty), HttpStatusCode.InternalServerError, ex);
		}
	}

	private static StringCollection BuildCustomPropertiesList(string customProperties)
	{
		if (customProperties == null)
		{
			return null;
		}
		return SplitWithEscape(customProperties, ',');
	}

	private static StringCollection SplitWithEscape(string value, char delimiter)
	{
		value = value.Replace("\\" + delimiter, "__Delimiter__TOKEN__");
		string[] source = value.Split(delimiter);
		StringCollection stringCollection = new StringCollection();
		stringCollection.AddRange(source.Select((string t) => t.Replace("__Delimiter__TOKEN__", new string(new char[1] { delimiter })).Trim()).ToArray());
		return stringCollection;
	}
}
