using System;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Dispatcher;
using Microsoft.Office.Server.Search.Query.Ims.Http;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;
using Microsoft.Office.Server.Search.WebServices.Authentication;

namespace Microsoft.Office.Server.Search.WebServices;

public static class WebApiConfig
{
	public static HttpMessageHandler CreateHandlersWithSsaId(HttpMessageHandler dispatcher, Guid ssaId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0022: Expected O, but got Unknown
		return CreateHandlersWithInterfaces(dispatcher, (ITenantIndexOperations)new SearchSubscriptionSettingsStore(ssaId), (IRealmResolver)new RealmResolver(ssaId), new DefaultEvoTokenValidIssuer("https://{0}-sa.{1}.sponlinesearch.com"), new FailoverState(ssaId));
	}

	public static HttpMessageHandler CreateHandlersWithInterfaces(HttpMessageHandler dispatcher, ITenantIndexOperations tenantRedirection, IRealmResolver realmResolver, IEvoValidationParametersAccessor evoValidationAccessor, IFailoverState failoverState)
	{
		ChameleonPrincipalHandler chameleonPrincipalHandler = new ChameleonPrincipalHandler();
		chameleonPrincipalHandler.InnerHandler = dispatcher;
		ChameleonPrincipalHandler innerHandler = chameleonPrincipalHandler;
		ChameleonRequestHandler chameleonRequestHandler = new ChameleonRequestHandler();
		chameleonRequestHandler.InnerHandler = innerHandler;
		ChameleonRequestHandler innerHandler2 = chameleonRequestHandler;
		TenantRedirectionHandler tenantRedirectionHandler = new TenantRedirectionHandler(tenantRedirection, realmResolver);
		tenantRedirectionHandler.InnerHandler = innerHandler2;
		TenantRedirectionHandler innerHandler3 = tenantRedirectionHandler;
		RealmHandler realmHandler = new RealmHandler(realmResolver);
		realmHandler.InnerHandler = innerHandler3;
		RealmHandler innerHandler4 = realmHandler;
		EvoAuthenticationHandler evoAuthenticationHandler = new EvoAuthenticationHandler(evoValidationAccessor);
		evoAuthenticationHandler.InnerHandler = innerHandler4;
		EvoAuthenticationHandler innerHandler5 = evoAuthenticationHandler;
		FailoverRedirectionHandler failoverRedirectionHandler = new FailoverRedirectionHandler(failoverState);
		failoverRedirectionHandler.InnerHandler = innerHandler5;
		return failoverRedirectionHandler;
	}

	public static void Register(HttpConfiguration config, HttpMessageHandler chameleonControllerHandler)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (config != null)
		{
			new HttpControllerDispatcher(config);
			HttpRouteCollection routes = config.Routes;
			HttpRouteCollectionExtensions.MapHttpRoute(routes, "MethodRoute", "api/{controller}/{method}/{realm}", (object)new
			{
				controller = "Chameleon"
			}, (object)null, chameleonControllerHandler);
			HttpRouteCollectionExtensions.MapHttpRoute(routes, "EmptyMethodRoute", "api/{controller}/{realm}", (object)new
			{
				controller = "Chameleon",
				method = "unknown"
			}, (object)null, chameleonControllerHandler);
			HttpConfigurationExtensions.MapHttpAttributeRoutes(config);
		}
	}
}
