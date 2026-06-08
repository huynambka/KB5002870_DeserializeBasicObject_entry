using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing;

public class DefaultDirectRouteProvider : IDirectRouteProvider
{
	public virtual IReadOnlyList<RouteEntry> GetDirectRoutes(HttpControllerDescriptor controllerDescriptor, IReadOnlyList<HttpActionDescriptor> actionDescriptors, IInlineConstraintResolver constraintResolver)
	{
		List<RouteEntry> list = new List<RouteEntry>();
		List<HttpActionDescriptor> list2 = new List<HttpActionDescriptor>();
		foreach (HttpActionDescriptor actionDescriptor in actionDescriptors)
		{
			IReadOnlyList<IDirectRouteFactory> actionRouteFactories = GetActionRouteFactories(actionDescriptor);
			if (actionRouteFactories != null && actionRouteFactories.Count > 0)
			{
				IReadOnlyCollection<RouteEntry> actionDirectRoutes = GetActionDirectRoutes(actionDescriptor, actionRouteFactories, constraintResolver);
				if (actionDirectRoutes != null)
				{
					list.AddRange(actionDirectRoutes);
				}
			}
			else
			{
				list2.Add(actionDescriptor);
			}
		}
		if (list2.Count > 0)
		{
			IReadOnlyList<IDirectRouteFactory> controllerRouteFactories = GetControllerRouteFactories(controllerDescriptor);
			if (controllerRouteFactories != null && controllerRouteFactories.Count > 0)
			{
				IReadOnlyCollection<RouteEntry> controllerDirectRoutes = GetControllerDirectRoutes(controllerDescriptor, list2, controllerRouteFactories, constraintResolver);
				if (controllerDirectRoutes != null)
				{
					list.AddRange(controllerDirectRoutes);
				}
			}
		}
		return list;
	}

	protected virtual IReadOnlyList<IDirectRouteFactory> GetControllerRouteFactories(HttpControllerDescriptor controllerDescriptor)
	{
		Collection<IDirectRouteFactory> customAttributes = controllerDescriptor.GetCustomAttributes<IDirectRouteFactory>(inherit: false);
		Collection<IHttpRouteInfoProvider> customAttributes2 = controllerDescriptor.GetCustomAttributes<IHttpRouteInfoProvider>(inherit: false);
		List<IDirectRouteFactory> list = new List<IDirectRouteFactory>();
		list.AddRange(customAttributes);
		foreach (IHttpRouteInfoProvider item in customAttributes2)
		{
			if (!(item is IDirectRouteFactory))
			{
				list.Add(new RouteInfoDirectRouteFactory(item));
			}
		}
		return list;
	}

	protected virtual IReadOnlyList<IDirectRouteFactory> GetActionRouteFactories(HttpActionDescriptor actionDescriptor)
	{
		if (actionDescriptor is ReflectedHttpActionDescriptor reflectedHttpActionDescriptor && reflectedHttpActionDescriptor.MethodInfo != null && reflectedHttpActionDescriptor.MethodInfo.DeclaringType != actionDescriptor.ControllerDescriptor.ControllerType)
		{
			return null;
		}
		Collection<IDirectRouteFactory> customAttributes = actionDescriptor.GetCustomAttributes<IDirectRouteFactory>(inherit: false);
		Collection<IHttpRouteInfoProvider> customAttributes2 = actionDescriptor.GetCustomAttributes<IHttpRouteInfoProvider>(inherit: false);
		List<IDirectRouteFactory> list = new List<IDirectRouteFactory>();
		list.AddRange(customAttributes);
		foreach (IHttpRouteInfoProvider item in customAttributes2)
		{
			if (!(item is IDirectRouteFactory))
			{
				list.Add(new RouteInfoDirectRouteFactory(item));
			}
		}
		return list;
	}

	protected virtual IReadOnlyList<RouteEntry> GetControllerDirectRoutes(HttpControllerDescriptor controllerDescriptor, IReadOnlyList<HttpActionDescriptor> actionDescriptors, IReadOnlyList<IDirectRouteFactory> factories, IInlineConstraintResolver constraintResolver)
	{
		return CreateRouteEntries(GetRoutePrefix(controllerDescriptor), factories, actionDescriptors, constraintResolver, targetIsAction: false);
	}

	protected virtual IReadOnlyList<RouteEntry> GetActionDirectRoutes(HttpActionDescriptor actionDescriptor, IReadOnlyList<IDirectRouteFactory> factories, IInlineConstraintResolver constraintResolver)
	{
		return CreateRouteEntries(GetRoutePrefix(actionDescriptor.ControllerDescriptor), factories, (IReadOnlyCollection<HttpActionDescriptor>)(object)new HttpActionDescriptor[1] { actionDescriptor }, constraintResolver, targetIsAction: true);
	}

	protected virtual string GetRoutePrefix(HttpControllerDescriptor controllerDescriptor)
	{
		Collection<IRoutePrefix> customAttributes = controllerDescriptor.GetCustomAttributes<IRoutePrefix>(inherit: false);
		if (customAttributes == null)
		{
			return null;
		}
		if (customAttributes.Count > 1)
		{
			string message = Error.Format(SRResources.RoutePrefix_CannotSupportMultiRoutePrefix, controllerDescriptor.ControllerType.FullName);
			throw new InvalidOperationException(message);
		}
		if (customAttributes.Count == 1)
		{
			IRoutePrefix routePrefix = customAttributes[0];
			if (routePrefix != null)
			{
				string prefix = routePrefix.Prefix;
				if (prefix == null)
				{
					string message2 = Error.Format(SRResources.RoutePrefix_PrefixCannotBeNull, controllerDescriptor.ControllerType.FullName);
					throw new InvalidOperationException(message2);
				}
				if (prefix.EndsWith("/", StringComparison.Ordinal))
				{
					throw Error.InvalidOperation(SRResources.AttributeRoutes_InvalidPrefix, prefix, controllerDescriptor.ControllerName);
				}
				return prefix;
			}
		}
		return null;
	}

	private static IReadOnlyList<RouteEntry> CreateRouteEntries(string prefix, IReadOnlyCollection<IDirectRouteFactory> factories, IReadOnlyCollection<HttpActionDescriptor> actions, IInlineConstraintResolver constraintResolver, bool targetIsAction)
	{
		List<RouteEntry> list = new List<RouteEntry>();
		foreach (IDirectRouteFactory factory in factories)
		{
			RouteEntry item = CreateRouteEntry(prefix, factory, actions, constraintResolver, targetIsAction);
			list.Add(item);
		}
		return list;
	}

	private static RouteEntry CreateRouteEntry(string prefix, IDirectRouteFactory factory, IReadOnlyCollection<HttpActionDescriptor> actions, IInlineConstraintResolver constraintResolver, bool targetIsAction)
	{
		DirectRouteFactoryContext context = new DirectRouteFactoryContext(prefix, actions, constraintResolver, targetIsAction);
		RouteEntry routeEntry = factory.CreateRoute(context);
		if (routeEntry == null)
		{
			throw Error.InvalidOperation(SRResources.TypeMethodMustNotReturnNull, typeof(IDirectRouteFactory).Name, "CreateRoute");
		}
		DirectRouteBuilder.ValidateRouteEntry(routeEntry);
		return routeEntry;
	}
}
