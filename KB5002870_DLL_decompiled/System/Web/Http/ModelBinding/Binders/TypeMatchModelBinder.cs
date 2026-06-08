using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;
using System.Web.Http.Validation;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding.Binders;

public sealed class TypeMatchModelBinder : IModelBinder
{
	public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		ValueProviderResult compatibleValueProviderResult = GetCompatibleValueProviderResult(bindingContext);
		if (compatibleValueProviderResult == null)
		{
			return false;
		}
		bindingContext.ModelState.SetModelValue(bindingContext.ModelName, compatibleValueProviderResult);
		object model = compatibleValueProviderResult.RawValue;
		ModelBindingHelper.ReplaceEmptyStringWithNull(bindingContext.ModelMetadata, ref model);
		bindingContext.Model = model;
		if (bindingContext.ModelMetadata.IsComplexType)
		{
			HttpControllerContext controllerContext = actionContext.ControllerContext;
			if (controllerContext == null)
			{
				throw Error.Argument("actionContext", SRResources.TypePropertyMustNotBeNull, typeof(HttpActionContext).Name, "ControllerContext");
			}
			HttpConfiguration configuration = controllerContext.Configuration;
			if (configuration == null)
			{
				throw Error.Argument("actionContext", SRResources.TypePropertyMustNotBeNull, typeof(HttpControllerContext).Name, "Configuration");
			}
			ServicesContainer services = configuration.Services;
			IBodyModelValidator bodyModelValidator = services.GetBodyModelValidator();
			ModelMetadataProvider modelMetadataProvider = services.GetModelMetadataProvider();
			if (bodyModelValidator != null && modelMetadataProvider != null)
			{
				bodyModelValidator.Validate(model, bindingContext.ModelType, modelMetadataProvider, actionContext, bindingContext.ModelName);
			}
		}
		return true;
	}

	internal static ValueProviderResult GetCompatibleValueProviderResult(ModelBindingContext bindingContext)
	{
		ModelBindingHelper.ValidateBindingContext(bindingContext);
		ValueProviderResult value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
		if (value == null)
		{
			return null;
		}
		if (!TypeHelper.IsCompatibleObject(bindingContext.ModelType, value.RawValue))
		{
			return null;
		}
		return value;
	}
}
