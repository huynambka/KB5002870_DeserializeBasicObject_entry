using System.Collections.Generic;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Formatter.Serialization;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;
using Newtonsoft.Json;

namespace System.Web.OData.Query.Expressions;

[JsonConverter(typeof(SelectExpandWrapperConverter))]
internal class SelectExpandWrapper<TElement> : IEdmEntityObject, IEdmStructuredObject, IEdmObject, ISelectExpandWrapper
{
	private static readonly IPropertyMapper DefaultPropertyMapper = new IdentityPropertyMapper();

	private static readonly Func<IEdmModel, IEdmStructuredType, IPropertyMapper> _mapperProvider = (IEdmModel m, IEdmStructuredType t) => DefaultPropertyMapper;

	private Dictionary<string, object> _containerDict;

	private TypedEdmEntityObject _typedEdmEntityObject;

	public TElement Instance { get; set; }

	public string ModelID { get; set; }

	public string TypeName { get; set; }

	public PropertyContainer Container { get; set; }

	public IEdmTypeReference GetEdmType()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		IEdmModel model = GetModel();
		if (TypeName != null)
		{
			IEdmSchemaType obj = model.FindDeclaredType(TypeName);
			IEdmEntityType val = (IEdmEntityType)(object)((obj is IEdmEntityType) ? obj : null);
			if (val == null)
			{
				throw Error.InvalidOperation(SRResources.ResourceTypeNotInModel, TypeName);
			}
			return (IEdmTypeReference)new EdmEntityTypeReference(val, false);
		}
		Type elementType = GetElementType();
		return model.GetEdmTypeReference(elementType);
	}

	public bool TryGetPropertyValue(string propertyName, out object value)
	{
		if (Container != null)
		{
			_containerDict = _containerDict ?? Container.ToDictionary(DefaultPropertyMapper);
			if (_containerDict.TryGetValue(propertyName, out value))
			{
				return true;
			}
		}
		if (Instance != null)
		{
			_typedEdmEntityObject = _typedEdmEntityObject ?? new TypedEdmEntityObject(Instance, (IEdmEntityTypeReference)/*isinst with value type is only supported in some contexts*/, GetModel());
			return _typedEdmEntityObject.TryGetPropertyValue(propertyName, out value);
		}
		value = null;
		return false;
	}

	public IDictionary<string, object> ToDictionary()
	{
		return ToDictionary(_mapperProvider);
	}

	public IDictionary<string, object> ToDictionary(Func<IEdmModel, IEdmStructuredType, IPropertyMapper> mapperProvider)
	{
		if (mapperProvider == null)
		{
			throw Error.ArgumentNull("mapperProvider");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		IEdmStructuredType val = ExtensionMethods.StructuredDefinition(EdmTypeSemantics.AsStructured(GetEdmType()));
		IPropertyMapper propertyMapper = mapperProvider(GetModel(), val);
		if (propertyMapper == null)
		{
			throw Error.InvalidOperation(SRResources.InvalidPropertyMapper, typeof(IPropertyMapper).FullName, ExtensionMethods.FullTypeName((IEdmType)(object)val));
		}
		if (Container != null)
		{
			dictionary = Container.ToDictionary(propertyMapper, includeAutoSelected: false);
		}
		if (Instance != null)
		{
			foreach (IEdmStructuralProperty item in ExtensionMethods.StructuralProperties(val))
			{
				if (TryGetPropertyValue(((IEdmNamedElement)item).Name, out var value))
				{
					string text = propertyMapper.MapProperty(((IEdmNamedElement)item).Name);
					if (string.IsNullOrWhiteSpace(text))
					{
						throw Error.InvalidOperation(SRResources.InvalidPropertyMapping, ((IEdmNamedElement)item).Name);
					}
					dictionary[text] = value;
				}
			}
		}
		return dictionary;
	}

	private Type GetElementType()
	{
		if (Instance != null)
		{
			return Instance.GetType();
		}
		return typeof(TElement);
	}

	private IEdmModel GetModel()
	{
		return ModelContainer.GetModel(ModelID);
	}
}
