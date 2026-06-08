using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.ModelBinding;

public class ModelBinderParameterBinding : HttpParameterBinding, IValueProviderParameterBinding
{
	private readonly ValueProviderFactory[] _valueProviderFactories;

	private readonly IModelBinder _binder;

	public IEnumerable<ValueProviderFactory> ValueProviderFactories => _valueProviderFactories;

	public IModelBinder Binder => _binder;

	public ModelBinderParameterBinding(HttpParameterDescriptor descriptor, IModelBinder modelBinder, IEnumerable<ValueProviderFactory> valueProviderFactories)
		: base(descriptor)
	{
		if (modelBinder == null)
		{
			throw Error.ArgumentNull("modelBinder");
		}
		if (valueProviderFactories == null)
		{
			throw Error.ArgumentNull("valueProviderFactories");
		}
		_binder = modelBinder;
		_valueProviderFactories = valueProviderFactories.ToArray();
	}

	public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		ModelBindingContext modelBindingContext = GetModelBindingContext(metadataProvider, actionContext);
		object value = (_binder.BindModel(actionContext, modelBindingContext) ? modelBindingContext.Model : base.Descriptor.DefaultValue);
		SetValue(actionContext, value);
		return TaskHelpers.Completed();
	}

	private ModelBindingContext GetModelBindingContext(ModelMetadataProvider metadataProvider, HttpActionContext actionContext)
	{
		string parameterName = base.Descriptor.ParameterName;
		Type parameterType = base.Descriptor.ParameterType;
		string prefix = base.Descriptor.Prefix;
		IValueProvider valueProvider = CompositeValueProviderFactory.GetValueProvider(actionContext, _valueProviderFactories);
		ModelBindingContext modelBindingContext = new ModelBindingContext();
		modelBindingContext.ModelName = prefix ?? parameterName;
		modelBindingContext.FallbackToEmptyPrefix = prefix == null;
		modelBindingContext.ModelMetadata = metadataProvider.GetMetadataForType(null, parameterType);
		modelBindingContext.ModelState = actionContext.ModelState;
		modelBindingContext.ValueProvider = valueProvider;
		return modelBindingContext;
	}
}
