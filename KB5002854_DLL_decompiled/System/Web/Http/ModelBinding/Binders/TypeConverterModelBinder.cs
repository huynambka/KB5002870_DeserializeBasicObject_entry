using System.Web.Http.Controllers;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding.Binders;

public sealed class TypeConverterModelBinder : IModelBinder
{
	public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		ModelBindingHelper.ValidateBindingContext(bindingContext);
		ValueProviderResult value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
		if (value == null)
		{
			return false;
		}
		bindingContext.ModelState.SetModelValue(bindingContext.ModelName, value);
		object model;
		try
		{
			model = value.ConvertTo(bindingContext.ModelType);
		}
		catch (Exception ex)
		{
			if (IsFormatException(ex))
			{
				string text = ModelBinderConfig.TypeConversionErrorMessageProvider(actionContext, bindingContext.ModelMetadata, value.AttemptedValue);
				if (text != null)
				{
					bindingContext.ModelState.AddModelError(bindingContext.ModelName, text);
				}
			}
			else
			{
				bindingContext.ModelState.AddModelError(bindingContext.ModelName, ex);
			}
			return false;
		}
		ModelBindingHelper.ReplaceEmptyStringWithNull(bindingContext.ModelMetadata, ref model);
		bindingContext.Model = model;
		return true;
	}

	private static bool IsFormatException(Exception ex)
	{
		while (ex != null)
		{
			if (ex is FormatException)
			{
				return true;
			}
			ex = ex.InnerException;
		}
		return false;
	}
}
