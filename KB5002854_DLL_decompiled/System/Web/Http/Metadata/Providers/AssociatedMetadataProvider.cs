using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Reflection.Emit;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.Metadata.Providers;

public abstract class AssociatedMetadataProvider<TModelMetadata> : ModelMetadataProvider where TModelMetadata : ModelMetadata
{
	private class TypeInformation
	{
		public ICustomTypeDescriptor TypeDescriptor { get; set; }

		public TModelMetadata Prototype { get; set; }

		public Dictionary<string, PropertyInformation> Properties { get; set; }
	}

	private class PropertyInformation
	{
		public Func<object, object> ValueAccessor { get; set; }

		public TModelMetadata Prototype { get; set; }
	}

	private ConcurrentDictionary<Type, TypeInformation> _typeInfoCache = new ConcurrentDictionary<Type, TypeInformation>();

	public sealed override IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType)
	{
		if (containerType == null)
		{
			throw Error.ArgumentNull("containerType");
		}
		return GetMetadataForPropertiesImpl(container, containerType);
	}

	private IEnumerable<ModelMetadata> GetMetadataForPropertiesImpl(object container, Type containerType)
	{
		TypeInformation typeInfo = GetTypeInformation(containerType);
		foreach (KeyValuePair<string, PropertyInformation> kvp in typeInfo.Properties)
		{
			KeyValuePair<string, PropertyInformation> keyValuePair = kvp;
			PropertyInformation propertyInfo = keyValuePair.Value;
			Func<object> modelAccessor = null;
			if (container != null)
			{
				Func<object, object> propertyGetter = propertyInfo.ValueAccessor;
				modelAccessor = () => propertyGetter(container);
			}
			yield return CreateMetadataFromPrototype(propertyInfo.Prototype, modelAccessor);
		}
	}

	public sealed override ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName)
	{
		if (containerType == null)
		{
			throw Error.ArgumentNull("containerType");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw Error.ArgumentNullOrEmpty("propertyName");
		}
		TypeInformation typeInformation = GetTypeInformation(containerType);
		if (!typeInformation.Properties.TryGetValue(propertyName, out var value))
		{
			throw Error.Argument("propertyName", SRResources.Common_PropertyNotFound, containerType, propertyName);
		}
		return CreateMetadataFromPrototype(value.Prototype, modelAccessor);
	}

	public sealed override ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType)
	{
		if (modelType == null)
		{
			throw Error.ArgumentNull("modelType");
		}
		TModelMetadata prototype = GetTypeInformation(modelType).Prototype;
		return CreateMetadataFromPrototype(prototype, modelAccessor);
	}

	protected abstract TModelMetadata CreateMetadataPrototype(IEnumerable<Attribute> attributes, Type containerType, Type modelType, string propertyName);

	protected abstract TModelMetadata CreateMetadataFromPrototype(TModelMetadata prototype, Func<object> modelAccessor);

	private TypeInformation GetTypeInformation(Type type)
	{
		if (!_typeInfoCache.TryGetValue(type, out var value))
		{
			value = CreateTypeInformation(type);
			_typeInfoCache.TryAdd(type, value);
		}
		return value;
	}

	private TypeInformation CreateTypeInformation(Type type)
	{
		TypeInformation typeInformation = new TypeInformation();
		ICustomTypeDescriptor customTypeDescriptor = (typeInformation.TypeDescriptor = TypeDescriptorHelper.Get(type));
		typeInformation.Prototype = CreateMetadataPrototype(AsAttributes(customTypeDescriptor.GetAttributes()), null, type, null);
		Dictionary<string, PropertyInformation> dictionary = new Dictionary<string, PropertyInformation>();
		foreach (PropertyDescriptor property in customTypeDescriptor.GetProperties())
		{
			if (!dictionary.ContainsKey(property.Name))
			{
				dictionary.Add(property.Name, CreatePropertyInformation(type, property));
			}
		}
		typeInformation.Properties = dictionary;
		return typeInformation;
	}

	private PropertyInformation CreatePropertyInformation(Type containerType, PropertyDescriptor property)
	{
		PropertyInformation propertyInformation = new PropertyInformation();
		propertyInformation.ValueAccessor = CreatePropertyValueAccessor(property);
		propertyInformation.Prototype = CreateMetadataPrototype(AsAttributes(property.Attributes), containerType, property.PropertyType, property.Name);
		return propertyInformation;
	}

	private static IEnumerable<Attribute> AsAttributes(IEnumerable attributes)
	{
		foreach (object attribute in attributes)
		{
			yield return attribute as Attribute;
		}
	}

	private static Func<object, object> CreatePropertyValueAccessor(PropertyDescriptor property)
	{
		Type componentType = property.ComponentType;
		if (componentType.IsVisible)
		{
			string name = property.Name;
			PropertyInfo property2 = componentType.GetProperty(name, property.PropertyType);
			if (property2 != null && property2.CanRead)
			{
				MethodInfo getMethod = property2.GetGetMethod();
				if (getMethod != null)
				{
					return CreateDynamicValueAccessor(getMethod, componentType, name);
				}
			}
		}
		return (object container) => property.GetValue(container);
	}

	private static Func<object, object> CreateDynamicValueAccessor(MethodInfo getMethodInfo, Type declaringType, string propertyName)
	{
		Type returnType = getMethodInfo.ReturnType;
		DynamicMethod dynamicMethod = new DynamicMethod("Get" + propertyName + "From" + declaringType.Name, typeof(object), new Type[1] { typeof(object) });
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		if (declaringType.IsValueType)
		{
			iLGenerator.Emit(OpCodes.Unbox, declaringType);
		}
		else
		{
			iLGenerator.Emit(OpCodes.Castclass, declaringType);
		}
		if (declaringType.IsValueType || !getMethodInfo.IsVirtual || getMethodInfo.IsFinal)
		{
			iLGenerator.Emit(OpCodes.Call, getMethodInfo);
		}
		else
		{
			iLGenerator.Emit(OpCodes.Callvirt, getMethodInfo);
		}
		if (returnType.IsValueType)
		{
			iLGenerator.Emit(OpCodes.Box, returnType);
		}
		iLGenerator.Emit(OpCodes.Ret);
		return (Func<object, object>)dynamicMethod.CreateDelegate(typeof(Func<object, object>));
	}
}
