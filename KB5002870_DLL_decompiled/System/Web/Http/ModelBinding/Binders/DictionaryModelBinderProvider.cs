using System.Collections.Generic;
using System.Web.Http.Internal;

namespace System.Web.Http.ModelBinding.Binders;

public sealed class DictionaryModelBinderProvider : ModelBinderProvider
{
	public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
	{
		return CollectionModelBinderUtil.GetGenericBinder(typeof(IDictionary<, >), typeof(Dictionary<, >), typeof(DictionaryModelBinder<, >), modelType);
	}
}
