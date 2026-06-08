using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Validation;

namespace System.Web.Http.ModelBinding.Binders;

public class CompositeModelBinder : IModelBinder
{
	private IModelBinder[] Binders { get; set; }

	public CompositeModelBinder(IEnumerable<IModelBinder> binders)
		: this(binders.ToArray())
	{
	}

	public CompositeModelBinder(params IModelBinder[] binders)
	{
		Binders = binders;
	}

	public virtual bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		ModelBindingContext modelBindingContext = CreateNewBindingContext(bindingContext, bindingContext.ModelName);
		bool flag = TryBind(actionContext, modelBindingContext);
		if (!flag && !string.IsNullOrEmpty(bindingContext.ModelName) && bindingContext.FallbackToEmptyPrefix)
		{
			modelBindingContext = CreateNewBindingContext(bindingContext, string.Empty);
			flag = TryBind(actionContext, modelBindingContext);
		}
		if (!flag)
		{
			return false;
		}
		if (!modelBindingContext.ModelMetadata.IsComplexType && string.IsNullOrEmpty(modelBindingContext.ModelName))
		{
			modelBindingContext.ValidationNode = new ModelValidationNode(modelBindingContext.ModelMetadata, bindingContext.ModelName);
		}
		modelBindingContext.ValidationNode.Validate(actionContext, null);
		bindingContext.Model = modelBindingContext.Model;
		return true;
	}

	private bool TryBind(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		return actionContext.Bind(bindingContext, Binders);
	}

	private static ModelBindingContext CreateNewBindingContext(ModelBindingContext oldBindingContext, string modelName)
	{
		ModelBindingContext modelBindingContext = new ModelBindingContext();
		modelBindingContext.ModelMetadata = oldBindingContext.ModelMetadata;
		modelBindingContext.ModelName = modelName;
		modelBindingContext.ModelState = oldBindingContext.ModelState;
		modelBindingContext.ValueProvider = oldBindingContext.ValueProvider;
		ModelBindingContext modelBindingContext2 = modelBindingContext;
		if (object.ReferenceEquals(modelName, oldBindingContext.ModelName))
		{
			modelBindingContext2.ValidationNode = oldBindingContext.ValidationNode;
		}
		return modelBindingContext2;
	}
}
