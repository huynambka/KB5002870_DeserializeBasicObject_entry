using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding.Binders;

public sealed class ComplexModelDtoModelBinder : IModelBinder
{
	public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		ModelBindingHelper.ValidateBindingContext(bindingContext, typeof(ComplexModelDto), allowNullModel: false);
		ComplexModelDto complexModelDto = (ComplexModelDto)bindingContext.Model;
		foreach (ModelMetadata propertyMetadatum in complexModelDto.PropertyMetadata)
		{
			ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext);
			modelBindingContext.ModelMetadata = propertyMetadatum;
			modelBindingContext.ModelName = ModelBindingHelper.CreatePropertyModelName(bindingContext.ModelName, propertyMetadatum.PropertyName);
			ModelBindingContext modelBindingContext2 = modelBindingContext;
			if (actionContext.Bind(modelBindingContext2))
			{
				complexModelDto.Results[propertyMetadatum] = new ComplexModelDtoResult(modelBindingContext2.Model, modelBindingContext2.ValidationNode);
			}
		}
		return true;
	}
}
