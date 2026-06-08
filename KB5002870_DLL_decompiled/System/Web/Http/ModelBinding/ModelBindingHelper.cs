using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;

namespace System.Web.Http.ModelBinding;

internal static class ModelBindingHelper
{
	private static readonly ConcurrentDictionary<Type, ModelBinderAttribute> _modelBinderAttributeCache = new ConcurrentDictionary<Type, ModelBinderAttribute>();

	internal static TModel CastOrDefault<TModel>(object model)
	{
		if (!(model is TModel))
		{
			return default(TModel);
		}
		return (TModel)model;
	}

	internal static string CreateIndexModelName(string parentName, int index)
	{
		return CreateIndexModelName(parentName, index.ToString(CultureInfo.InvariantCulture));
	}

	internal static string CreateIndexModelName(string parentName, string index)
	{
		if (parentName.Length != 0)
		{
			return parentName + "[" + index + "]";
		}
		return "[" + index + "]";
	}

	internal static string CreatePropertyModelName(string prefix, string propertyName)
	{
		if (string.IsNullOrEmpty(prefix))
		{
			return propertyName ?? string.Empty;
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			return prefix ?? string.Empty;
		}
		return prefix + "." + propertyName;
	}

	internal static string ConcatenateKeys(string prefix, string suffix)
	{
		if (string.IsNullOrEmpty(suffix))
		{
			return prefix;
		}
		if (!suffix.StartsWith("[", StringComparison.Ordinal))
		{
			return prefix + "." + suffix;
		}
		return prefix + suffix;
	}

	internal static IModelBinder GetPossibleBinderInstance(Type closedModelType, Type openModelType, Type openBinderType)
	{
		Type[] typeArgumentsIfMatch = TypeHelper.GetTypeArgumentsIfMatch(closedModelType, openModelType);
		if (typeArgumentsIfMatch == null)
		{
			return null;
		}
		return (IModelBinder)Activator.CreateInstance(openBinderType.MakeGenericType(typeArgumentsIfMatch));
	}

	internal static object[] RawValueToObjectArray(object rawValue)
	{
		if (rawValue is string)
		{
			return new object[1] { rawValue };
		}
		if (rawValue is object[] result)
		{
			return result;
		}
		if (rawValue is IEnumerable source)
		{
			return source.Cast<object>().ToArray();
		}
		return new object[1] { rawValue };
	}

	internal static void ReplaceEmptyStringWithNull(ModelMetadata modelMetadata, ref object model)
	{
		if (model is string && modelMetadata.ConvertEmptyStringToNull && string.IsNullOrWhiteSpace(model as string))
		{
			model = null;
		}
	}

	internal static bool TryGetProviderFromAttribute(Type modelType, ModelBinderAttribute modelBinderAttribute, out ModelBinderProvider provider)
	{
		if (modelBinderAttribute.BinderType == null)
		{
			provider = null;
			return false;
		}
		if (typeof(ModelBinderProvider).IsAssignableFrom(modelBinderAttribute.BinderType))
		{
			provider = (ModelBinderProvider)Activator.CreateInstance(modelBinderAttribute.BinderType);
		}
		else
		{
			if (!typeof(IModelBinder).IsAssignableFrom(modelBinderAttribute.BinderType))
			{
				throw Error.InvalidOperation(SRResources.ModelBinderProviderCollection_InvalidBinderType, modelBinderAttribute.BinderType, typeof(ModelBinderProvider), typeof(IModelBinder));
			}
			Type type = (modelBinderAttribute.BinderType.IsGenericTypeDefinition ? modelBinderAttribute.BinderType.MakeGenericType(modelType.GetGenericArguments()) : modelBinderAttribute.BinderType);
			IModelBinder modelBinder = (IModelBinder)Activator.CreateInstance(type);
			provider = new SimpleModelBinderProvider(modelType, modelBinder)
			{
				SuppressPrefixCheck = modelBinderAttribute.SuppressPrefixCheck
			};
		}
		return true;
	}

	internal static bool TryGetProviderFromAttributes(Type modelType, out ModelBinderProvider provider)
	{
		ModelBinderAttribute modelBinderAttribute = GetModelBinderAttribute(modelType);
		if (modelBinderAttribute == null)
		{
			provider = null;
			return false;
		}
		return TryGetProviderFromAttribute(modelType, modelBinderAttribute, out provider);
	}

	private static ModelBinderAttribute GetModelBinderAttribute(Type modelType)
	{
		if (!_modelBinderAttributeCache.TryGetValue(modelType, out var value))
		{
			value = TypeDescriptorHelper.Get(modelType).GetAttributes().OfType<ModelBinderAttribute>()
				.FirstOrDefault();
			_modelBinderAttributeCache.TryAdd(modelType, value);
		}
		return value;
	}

	internal static void ValidateBindingContext(ModelBindingContext bindingContext)
	{
		if (bindingContext == null)
		{
			throw Error.ArgumentNull("bindingContext");
		}
		if (bindingContext.ModelMetadata == null)
		{
			throw Error.Argument("bindingContext", SRResources.ModelBinderUtil_ModelMetadataCannotBeNull);
		}
	}

	internal static void ValidateBindingContext(ModelBindingContext bindingContext, Type requiredType, bool allowNullModel)
	{
		ValidateBindingContext(bindingContext);
		if (bindingContext.ModelType != requiredType)
		{
			throw Error.Argument("bindingContext", SRResources.ModelBinderUtil_ModelTypeIsWrong, bindingContext.ModelType, requiredType);
		}
		if (!allowNullModel && bindingContext.Model == null)
		{
			throw Error.Argument("bindingContext", SRResources.ModelBinderUtil_ModelCannotBeNull, requiredType);
		}
		if (bindingContext.Model != null && !requiredType.IsInstanceOfType(bindingContext.Model))
		{
			throw Error.Argument("bindingContext", SRResources.ModelBinderUtil_ModelInstanceIsWrong, bindingContext.Model.GetType(), requiredType);
		}
	}
}
