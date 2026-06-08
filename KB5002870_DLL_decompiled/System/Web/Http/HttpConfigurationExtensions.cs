using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Http.Controllers;
using System.Web.Http.Hosting;
using System.Web.Http.ModelBinding;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Routing;

namespace System.Web.Http;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class HttpConfigurationExtensions
{
	public static void BindParameter(this HttpConfiguration configuration, Type type, IModelBinder binder)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (binder == null)
		{
			throw Error.ArgumentNull("binder");
		}
		configuration.Services.Insert(typeof(ModelBinderProvider), 0, new SimpleModelBinderProvider(type, binder));
		configuration.ParameterBindingRules.Insert(0, type, (HttpParameterDescriptor param) => param.BindWithModelBinding(binder));
	}

	public static void MapHttpAttributeRoutes(this HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		AttributeRoutingMapper.MapAttributeRoutes(configuration, new DefaultInlineConstraintResolver(), new DefaultDirectRouteProvider());
	}

	public static void MapHttpAttributeRoutes(this HttpConfiguration configuration, IInlineConstraintResolver constraintResolver)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		if (constraintResolver == null)
		{
			throw new ArgumentNullException("constraintResolver");
		}
		AttributeRoutingMapper.MapAttributeRoutes(configuration, constraintResolver, new DefaultDirectRouteProvider());
	}

	public static void MapHttpAttributeRoutes(this HttpConfiguration configuration, IDirectRouteProvider directRouteProvider)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		if (directRouteProvider == null)
		{
			throw new ArgumentNullException("directRouteProvider");
		}
		AttributeRoutingMapper.MapAttributeRoutes(configuration, new DefaultInlineConstraintResolver(), directRouteProvider);
	}

	public static void MapHttpAttributeRoutes(this HttpConfiguration configuration, IInlineConstraintResolver constraintResolver, IDirectRouteProvider directRouteProvider)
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
		AttributeRoutingMapper.MapAttributeRoutes(configuration, constraintResolver, directRouteProvider);
	}

	internal static IReadOnlyCollection<IHttpRoute> GetAttributeRoutes(this HttpConfiguration configuration)
	{
		configuration.EnsureInitialized();
		HttpRouteCollection routes = configuration.Routes;
		foreach (IHttpRoute item in routes)
		{
			if (item is IReadOnlyCollection<IHttpRoute> result)
			{
				return result;
			}
		}
		return null;
	}

	public static void SuppressHostPrincipal(this HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		configuration.MessageHandlers.Insert(0, new SuppressHostPrincipalMessageHandler());
	}
}
