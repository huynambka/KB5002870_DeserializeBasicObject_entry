using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Validation;

namespace System.Web.Http.Controllers;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class HttpActionContextExtensions
{
	public static ModelMetadataProvider GetMetadataProvider(this HttpActionContext actionContext)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		return actionContext.ControllerContext.Configuration.Services.GetModelMetadataProvider();
	}

	public static IEnumerable<ModelValidatorProvider> GetValidatorProviders(this HttpActionContext actionContext)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		return actionContext.ControllerContext.Configuration.Services.GetModelValidatorProviders();
	}

	public static IEnumerable<ModelValidator> GetValidators(this HttpActionContext actionContext, ModelMetadata metadata)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		IModelValidatorCache validatorCache = actionContext.GetValidatorCache();
		return actionContext.GetValidators(metadata, validatorCache);
	}

	internal static IEnumerable<ModelValidator> GetValidators(this HttpActionContext actionContext, ModelMetadata metadata, IModelValidatorCache validatorCache)
	{
		if (validatorCache == null)
		{
			return metadata.GetValidators(actionContext.GetValidatorProviders());
		}
		return validatorCache.GetValidators(metadata);
	}

	internal static IModelValidatorCache GetValidatorCache(this HttpActionContext actionContext)
	{
		HttpConfiguration configuration = actionContext.ControllerContext.Configuration;
		return configuration.Services.GetModelValidatorCache();
	}

	public static bool TryBindStrongModel<TModel>(this HttpActionContext actionContext, ModelBindingContext parentBindingContext, string propertyName, ModelMetadataProvider metadataProvider, out TModel model)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		ModelBindingContext modelBindingContext = new ModelBindingContext(parentBindingContext);
		modelBindingContext.ModelMetadata = metadataProvider.GetMetadataForType(null, typeof(TModel));
		modelBindingContext.ModelName = ModelBindingHelper.CreatePropertyModelName(parentBindingContext.ModelName, propertyName);
		ModelBindingContext modelBindingContext2 = modelBindingContext;
		if (actionContext.Bind(modelBindingContext2))
		{
			object model2 = modelBindingContext2.Model;
			model = ModelBindingHelper.CastOrDefault<TModel>(model2);
			parentBindingContext.ValidationNode.ChildNodes.Add(modelBindingContext2.ValidationNode);
			return true;
		}
		model = default(TModel);
		return false;
	}

	public static bool Bind(this HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		Type modelType = bindingContext.ModelType;
		HttpConfiguration config = actionContext.ControllerContext.Configuration;
		IEnumerable<IModelBinder> binders = from provider in config.Services.GetModelBinderProviders()
			select provider.GetBinder(config, modelType);
		return actionContext.Bind(bindingContext, binders);
	}

	public static bool Bind(this HttpActionContext actionContext, ModelBindingContext bindingContext, IEnumerable<IModelBinder> binders)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		if (bindingContext == null)
		{
			throw Error.ArgumentNull("bindingContext");
		}
		RuntimeHelpers.EnsureSufficientExecutionStack();
		Type modelType = bindingContext.ModelType;
		HttpConfiguration configuration = actionContext.ControllerContext.Configuration;
		if (ModelBindingHelper.TryGetProviderFromAttributes(modelType, out var provider))
		{
			IModelBinder binder = provider.GetBinder(configuration, modelType);
			if (binder != null)
			{
				return binder.BindModel(actionContext, bindingContext);
			}
		}
		foreach (IModelBinder binder2 in binders)
		{
			if (binder2 != null && binder2.BindModel(actionContext, bindingContext))
			{
				return true;
			}
		}
		return false;
	}
}
