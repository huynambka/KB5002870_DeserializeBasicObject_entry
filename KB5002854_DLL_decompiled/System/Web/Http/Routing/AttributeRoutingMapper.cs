using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing;

internal static class AttributeRoutingMapper
{
	private const string AttributeRouteName = "MS_attributerouteWebApi";

	public static void MapAttributeRoutes(HttpConfiguration configuration, IInlineConstraintResolver constraintResolver, IDirectRouteProvider directRouteProvider)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		if (constraintResolver == null)
		{
			throw new ArgumentNullException("constraintResolver");
		}
		if (directRouteProvider == null)
		{
			throw new ArgumentNullException("directRouteProvider");
		}
		RouteCollectionRoute aggregateRoute = new RouteCollectionRoute();
		configuration.Routes.Add("MS_attributerouteWebApi", aggregateRoute);
		Action<HttpConfiguration> previousInitializer = configuration.Initializer;
		configuration.Initializer = delegate(HttpConfiguration config)
		{
			previousInitializer(config);
			SubRouteCollection subRoutes = null;
			Func<SubRouteCollection> initializer = delegate
			{
				subRoutes = new SubRouteCollection();
				AddRouteEntries(subRoutes, configuration, constraintResolver, directRouteProvider);
				return subRoutes;
			};
			aggregateRoute.EnsureInitialized(initializer);
			if (subRoutes != null)
			{
				AddGenerationHooksForSubRoutes(config.Routes, subRoutes.Entries);
			}
		};
	}

	private static void AddGenerationHooksForSubRoutes(HttpRouteCollection routeTable, IEnumerable<RouteEntry> entries)
	{
		foreach (RouteEntry entry in entries)
		{
			string name = entry.Name;
			if (name != null)
			{
				IHttpRoute route = entry.Route;
				IHttpRoute route2 = new LinkGenerationRoute(route);
				routeTable.Add(name, route2);
			}
		}
	}

	private static void AddRouteEntries(SubRouteCollection collector, HttpConfiguration configuration, IInlineConstraintResolver constraintResolver, IDirectRouteProvider directRouteProvider)
	{
		IHttpControllerSelector httpControllerSelector = configuration.Services.GetHttpControllerSelector();
		IDictionary<string, HttpControllerDescriptor> controllerMapping = httpControllerSelector.GetControllerMapping();
		if (controllerMapping == null)
		{
			return;
		}
		foreach (HttpControllerDescriptor value in controllerMapping.Values)
		{
			IHttpActionSelector actionSelector = value.Configuration.Services.GetActionSelector();
			ILookup<string, HttpActionDescriptor> actionMapping = actionSelector.GetActionMapping(value);
			if (actionMapping == null)
			{
				continue;
			}
			List<HttpActionDescriptor> actionDescriptors = actionMapping.SelectMany((IGrouping<string, HttpActionDescriptor> g) => g).ToList();
			IReadOnlyCollection<RouteEntry> directRoutes = directRouteProvider.GetDirectRoutes(value, actionDescriptors, constraintResolver);
			if (directRoutes == null)
			{
				throw Error.InvalidOperation(SRResources.TypeMethodMustNotReturnNull, typeof(IDirectRouteProvider).Name, "GetDirectRoutes");
			}
			foreach (RouteEntry item in directRoutes)
			{
				if (item == null)
				{
					throw Error.InvalidOperation(SRResources.TypeMethodMustNotReturnNull, typeof(IDirectRouteProvider).Name, "GetDirectRoutes");
				}
				DirectRouteBuilder.ValidateRouteEntry(item);
				HttpControllerDescriptor targetControllerDescriptor = item.Route.GetTargetControllerDescriptor();
				if (targetControllerDescriptor == null)
				{
					HttpActionDescriptor[] targetActionDescriptors = item.Route.GetTargetActionDescriptors();
					HttpActionDescriptor[] array = targetActionDescriptors;
					foreach (HttpActionDescriptor actionDescriptor in array)
					{
						actionDescriptor.SetIsAttributeRouted(value: true);
					}
				}
				else
				{
					targetControllerDescriptor.SetIsAttributeRouted(value: true);
				}
			}
			collector.AddRange(directRoutes);
		}
	}
}
