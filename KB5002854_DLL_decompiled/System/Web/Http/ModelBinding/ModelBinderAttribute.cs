using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Dependencies;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
public class ModelBinderAttribute : ParameterBindingAttribute
{
	public Type BinderType { get; set; }

	public string Name { get; set; }

	public bool SuppressPrefixCheck { get; set; }

	public ModelBinderAttribute()
		: this(null)
	{
	}

	public ModelBinderAttribute(Type binderType)
	{
		BinderType = binderType;
	}

	public override HttpParameterBinding GetBinding(HttpParameterDescriptor parameter)
	{
		HttpConfiguration configuration = parameter.Configuration;
		IModelBinder modelBinder = GetModelBinder(configuration, parameter.ParameterType);
		IEnumerable<ValueProviderFactory> valueProviderFactories = GetValueProviderFactories(configuration);
		return new ModelBinderParameterBinding(parameter, modelBinder, valueProviderFactories);
	}

	public ModelBinderProvider GetModelBinderProvider(HttpConfiguration configuration)
	{
		if (BinderType != null)
		{
			object orInstantiate = GetOrInstantiate(configuration, BinderType);
			if (orInstantiate != null)
			{
				VerifyBinderType(orInstantiate.GetType());
				return (ModelBinderProvider)orInstantiate;
			}
		}
		IEnumerable<ModelBinderProvider> modelBinderProviders = configuration.Services.GetModelBinderProviders();
		if (modelBinderProviders.Count() == 1)
		{
			return modelBinderProviders.First();
		}
		return new CompositeModelBinderProvider(modelBinderProviders);
	}

	public IModelBinder GetModelBinder(HttpConfiguration configuration, Type modelType)
	{
		if (BinderType == null)
		{
			ModelBinderProvider modelBinderProvider = GetModelBinderProvider(configuration);
			return modelBinderProvider.GetBinder(configuration, modelType);
		}
		object orInstantiate = GetOrInstantiate(configuration, BinderType);
		if (orInstantiate is IModelBinder result)
		{
			return result;
		}
		if (orInstantiate is ModelBinderProvider modelBinderProvider2)
		{
			return modelBinderProvider2.GetBinder(configuration, modelType);
		}
		Type typeFromHandle = typeof(IModelBinder);
		throw Error.InvalidOperation(SRResources.ValueProviderFactory_Cannot_Create, typeFromHandle.Name, orInstantiate.GetType().Name, typeFromHandle.Name);
	}

	public virtual IEnumerable<ValueProviderFactory> GetValueProviderFactories(HttpConfiguration configuration)
	{
		return configuration.Services.GetValueProviderFactories();
	}

	private static void VerifyBinderType(Type attemptedType)
	{
		Type typeFromHandle = typeof(ModelBinderProvider);
		if (!typeFromHandle.IsAssignableFrom(attemptedType))
		{
			throw Error.InvalidOperation(SRResources.ValueProviderFactory_Cannot_Create, typeFromHandle.Name, attemptedType.Name, typeFromHandle.Name);
		}
	}

	private static object GetOrInstantiate(HttpConfiguration configuration, Type type)
	{
		IDependencyResolver dependencyResolver = configuration.DependencyResolver;
		object service = dependencyResolver.GetService(type);
		if (service != null)
		{
			return service;
		}
		return Activator.CreateInstance(type);
	}
}
