using System.Collections.Generic;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding.Binders;

public sealed class KeyValuePairModelBinder<TKey, TValue> : IModelBinder
{
	internal ModelMetadataProvider MetadataProvider { private get; set; }

	public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		ModelMetadataProvider metadataProvider = MetadataProvider ?? actionContext.GetMetadataProvider();
		ModelBindingHelper.ValidateBindingContext(bindingContext, typeof(KeyValuePair<TKey, TValue>), allowNullModel: true);
		TKey model;
		bool flag = actionContext.TryBindStrongModel<TKey>(bindingContext, "key", metadataProvider, out model);
		TValue model2;
		bool flag2 = actionContext.TryBindStrongModel<TValue>(bindingContext, "value", metadataProvider, out model2);
		if (flag && flag2)
		{
			bindingContext.Model = new KeyValuePair<TKey, TValue>(model, model2);
		}
		if (!flag)
		{
			return flag2;
		}
		return true;
	}
}
