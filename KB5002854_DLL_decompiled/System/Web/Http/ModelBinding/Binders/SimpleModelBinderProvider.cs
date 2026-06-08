using System.Web.Http.Controllers;

namespace System.Web.Http.ModelBinding.Binders;

public sealed class SimpleModelBinderProvider : ModelBinderProvider
{
	private class SimpleModelBinder : IModelBinder
	{
		private readonly SimpleModelBinderProvider _parent;

		public SimpleModelBinder(SimpleModelBinderProvider parent)
		{
			_parent = parent;
		}

		public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			if (bindingContext.ValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				IModelBinder modelBinder = _parent._modelBinderFactory();
				return modelBinder.BindModel(actionContext, bindingContext);
			}
			return false;
		}
	}

	private readonly Func<IModelBinder> _modelBinderFactory;

	private readonly Type _modelType;

	public Type ModelType => _modelType;

	public bool SuppressPrefixCheck { get; set; }

	public SimpleModelBinderProvider(Type modelType, IModelBinder modelBinder)
	{
		if (modelType == null)
		{
			throw Error.ArgumentNull("modelType");
		}
		if (modelBinder == null)
		{
			throw Error.ArgumentNull("modelBinder");
		}
		_modelType = modelType;
		_modelBinderFactory = () => modelBinder;
	}

	public SimpleModelBinderProvider(Type modelType, Func<IModelBinder> modelBinderFactory)
	{
		if (modelType == null)
		{
			throw Error.ArgumentNull("modelType");
		}
		if (modelBinderFactory == null)
		{
			throw Error.ArgumentNull("modelBinderFactory");
		}
		_modelType = modelType;
		_modelBinderFactory = modelBinderFactory;
	}

	public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
	{
		if (modelType == null)
		{
			throw Error.ArgumentNull("modelType");
		}
		if (modelType == ModelType)
		{
			if (SuppressPrefixCheck)
			{
				return _modelBinderFactory();
			}
			return new SimpleModelBinder(this);
		}
		return null;
	}
}
