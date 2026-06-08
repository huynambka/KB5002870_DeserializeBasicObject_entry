using System.Collections.Generic;
using System.Linq;

namespace System.Web.Http.ModelBinding.Binders;

public sealed class CompositeModelBinderProvider : ModelBinderProvider
{
	private ModelBinderProvider[] _providers;

	public IEnumerable<ModelBinderProvider> Providers => _providers;

	public CompositeModelBinderProvider()
	{
	}

	public CompositeModelBinderProvider(IEnumerable<ModelBinderProvider> providers)
	{
		if (providers == null)
		{
			throw Error.ArgumentNull("providers");
		}
		_providers = providers.ToArray();
	}

	public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
	{
		ModelBinderProvider[] providers = _providers;
		IEnumerable<ModelBinderProvider> source = ((providers != null) ? ((IEnumerable<ModelBinderProvider>)providers) : configuration.Services.GetModelBinderProviders());
		IEnumerable<IModelBinder> binders = from provider in source
			let binder = provider.GetBinder(configuration, modelType)
			where binder != null
			select binder;
		return new CompositeModelBinder(binders);
	}
}
