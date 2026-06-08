using System.Collections.Generic;

namespace System.Web.Http.ModelBinding.Binders;

public sealed class KeyValuePairModelBinderProvider : ModelBinderProvider
{
	public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
	{
		return ModelBindingHelper.GetPossibleBinderInstance(modelType, typeof(KeyValuePair<, >), typeof(KeyValuePairModelBinder<, >));
	}
}
