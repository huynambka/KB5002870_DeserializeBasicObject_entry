using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.ModelBinding.Binders;

public class CollectionModelBinder<TElement> : IModelBinder
{
	private static List<TElement> BindComplexCollection(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		string key = ModelBindingHelper.CreatePropertyModelName(bindingContext.ModelName, "index");
		ValueProviderResult value = bindingContext.ValueProvider.GetValue(key);
		IEnumerable<string> indexNamesFromValueProviderResult = CollectionModelBinderUtil.GetIndexNamesFromValueProviderResult(value);
		return BindComplexCollectionFromIndexes(actionContext, bindingContext, indexNamesFromValueProviderResult);
	}

	internal static List<TElement> BindComplexCollectionFromIndexes(HttpActionContext actionContext, ModelBindingContext bindingContext, IEnumerable<string> indexNames)
	{
		bool flag;
		if (indexNames != null)
		{
			flag = true;
		}
		else
		{
			flag = false;
			indexNames = CollectionModelBinderUtil.GetZeroBasedIndexes();
		}
		List<TElement> list = new List<TElement>();
		foreach (string indexName in indexNames)
		{
			string modelName = ModelBindingHelper.CreateIndexModelName(bindingContext.ModelName, indexName);
			ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext);
			modelBindingContext.ModelMetadata = actionContext.GetMetadataProvider().GetMetadataForType(null, typeof(TElement));
			modelBindingContext.ModelName = modelName;
			ModelBindingContext modelBindingContext2 = modelBindingContext;
			bool flag2 = false;
			object model = null;
			if (actionContext.Bind(modelBindingContext2))
			{
				flag2 = true;
				model = modelBindingContext2.Model;
				bindingContext.ValidationNode.ChildNodes.Add(modelBindingContext2.ValidationNode);
			}
			if (flag2 || flag)
			{
				list.Add(ModelBindingHelper.CastOrDefault<TElement>(model));
				continue;
			}
			break;
		}
		return list;
	}

	public virtual bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		ModelBindingHelper.ValidateBindingContext(bindingContext);
		if (!bindingContext.ValueProvider.ContainsPrefix(bindingContext.ModelName))
		{
			return false;
		}
		ValueProviderResult value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
		List<TElement> newCollection = ((value != null) ? BindSimpleCollection(actionContext, bindingContext, value.RawValue, value.Culture) : BindComplexCollection(actionContext, bindingContext));
		return CreateOrReplaceCollection(actionContext, bindingContext, newCollection);
	}

	internal static List<TElement> BindSimpleCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, object rawValue, CultureInfo culture)
	{
		if (rawValue == null)
		{
			return null;
		}
		List<TElement> list = new List<TElement>();
		object[] array = ModelBindingHelper.RawValueToObjectArray(rawValue);
		object[] array2 = array;
		foreach (object rawValue2 in array2)
		{
			ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext);
			modelBindingContext.ModelMetadata = actionContext.GetMetadataProvider().GetMetadataForType(null, typeof(TElement));
			modelBindingContext.ModelName = bindingContext.ModelName;
			modelBindingContext.ValueProvider = new CompositeValueProvider
			{
				new ElementalValueProvider(bindingContext.ModelName, rawValue2, culture),
				bindingContext.ValueProvider
			};
			ModelBindingContext modelBindingContext2 = modelBindingContext;
			object model = null;
			if (actionContext.Bind(modelBindingContext2))
			{
				model = modelBindingContext2.Model;
				bindingContext.ValidationNode.ChildNodes.Add(modelBindingContext2.ValidationNode);
			}
			list.Add(ModelBindingHelper.CastOrDefault<TElement>(model));
		}
		return list;
	}

	protected virtual bool CreateOrReplaceCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, IList<TElement> newCollection)
	{
		CollectionModelBinderUtil.CreateOrReplaceCollection(bindingContext, newCollection, () => new List<TElement>());
		return true;
	}
}
