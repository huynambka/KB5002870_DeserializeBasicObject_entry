using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public abstract class EdmStructuredObject : Delta, IEdmStructuredObject, IEdmObject
{
	private Dictionary<string, object> _container = new Dictionary<string, object>();

	private HashSet<string> _setProperties = new HashSet<string>();

	private IEdmStructuredType _expectedEdmType;

	private IEdmStructuredType _actualEdmType;

	public IEdmStructuredType ExpectedEdmType
	{
		get
		{
			return _expectedEdmType;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			if (!EdmTypeSemantics.IsOrInheritsFrom((IEdmType)(object)_actualEdmType, (IEdmType)(object)value))
			{
				throw Error.InvalidOperation(SRResources.DeltaEntityTypeNotAssignable, ToTraceStringExtensionMethods.ToTraceString((IEdmType)(object)_actualEdmType), ToTraceStringExtensionMethods.ToTraceString((IEdmType)(object)value));
			}
			_expectedEdmType = value;
		}
	}

	public IEdmStructuredType ActualEdmType
	{
		get
		{
			return _actualEdmType;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			if (!EdmTypeSemantics.IsOrInheritsFrom((IEdmType)(object)value, (IEdmType)(object)_expectedEdmType))
			{
				throw Error.InvalidOperation(SRResources.DeltaEntityTypeNotAssignable, ToTraceStringExtensionMethods.ToTraceString((IEdmType)(object)value), ToTraceStringExtensionMethods.ToTraceString((IEdmType)(object)_expectedEdmType));
			}
			_actualEdmType = value;
		}
	}

	public bool IsNullable { get; set; }

	protected EdmStructuredObject(IEdmStructuredType edmType)
		: this(edmType, isNullable: false)
	{
	}

	protected EdmStructuredObject(IEdmStructuredTypeReference edmType)
		: this(ExtensionMethods.StructuredDefinition(edmType), ((IEdmTypeReference)edmType).IsNullable)
	{
	}

	protected EdmStructuredObject(IEdmStructuredType edmType, bool isNullable)
	{
		if (edmType == null)
		{
			throw Error.ArgumentNull("edmType");
		}
		_expectedEdmType = edmType;
		_actualEdmType = edmType;
		IsNullable = isNullable;
	}

	public override void Clear()
	{
		_container.Clear();
		_setProperties.Clear();
	}

	public override bool TrySetPropertyValue(string name, object value)
	{
		IEdmProperty val = _actualEdmType.FindProperty(name);
		if (val != null || _actualEdmType.IsOpen)
		{
			_setProperties.Add(name);
			_container[name] = value;
			return true;
		}
		return false;
	}

	public override bool TryGetPropertyValue(string name, out object value)
	{
		IEdmProperty val = _actualEdmType.FindProperty(name);
		if (val != null || _actualEdmType.IsOpen)
		{
			if (_container.ContainsKey(name))
			{
				value = _container[name];
				return true;
			}
			value = GetDefaultValue(val.Type);
			_container[name] = value;
			return true;
		}
		value = null;
		return false;
	}

	public override bool TryGetPropertyType(string name, out Type type)
	{
		IEdmProperty val = _actualEdmType.FindProperty(name);
		if (val != null)
		{
			type = GetClrTypeForUntypedDelta(val.Type);
			return true;
		}
		if (_actualEdmType.IsOpen && _container.ContainsKey(name))
		{
			type = _container[name].GetType();
			return true;
		}
		type = null;
		return false;
	}

	public Dictionary<string, object> TryGetDynamicProperties()
	{
		if (!_actualEdmType.IsOpen)
		{
			return new Dictionary<string, object>();
		}
		return _container.Where((KeyValuePair<string, object> p) => _actualEdmType.FindProperty(p.Key) == null).ToDictionary((KeyValuePair<string, object> property) => property.Key, (KeyValuePair<string, object> property) => property.Value);
	}

	public override IEnumerable<string> GetChangedPropertyNames()
	{
		return _setProperties;
	}

	public override IEnumerable<string> GetUnchangedPropertyNames()
	{
		return (from p in ExtensionMethods.Properties(_actualEdmType)
			select ((IEdmNamedElement)p).Name).Except(GetChangedPropertyNames());
	}

	public IEdmTypeReference GetEdmType()
	{
		return ((IEdmType)(object)_actualEdmType).ToEdmTypeReference(IsNullable);
	}

	internal static object GetDefaultValue(IEdmTypeReference propertyType)
	{
		bool flag = EdmTypeSemantics.IsCollection(propertyType);
		if (!propertyType.IsNullable || flag)
		{
			Type clrTypeForUntypedDelta = GetClrTypeForUntypedDelta(propertyType);
			if (EdmTypeSemantics.IsPrimitive(propertyType) || (flag && EdmTypeSemantics.IsPrimitive(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(propertyType)))))
			{
				return Activator.CreateInstance(clrTypeForUntypedDelta);
			}
			return Activator.CreateInstance(clrTypeForUntypedDelta, propertyType);
		}
		return null;
	}

	internal static Type GetClrTypeForUntypedDelta(IEdmTypeReference edmType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		EdmTypeKind val = ExtensionMethods.TypeKind(edmType);
		switch (val - 1)
		{
		case 0:
			return EdmLibHelpers.GetClrType((IEdmTypeReference)(object)EdmTypeSemantics.AsPrimitive(edmType), (IEdmModel)(object)EdmCoreModel.Instance);
		case 2:
			return typeof(EdmComplexObject);
		case 1:
			return typeof(EdmEntityObject);
		case 5:
			return typeof(EdmEnumObject);
		case 3:
		{
			IEdmTypeReference val2 = ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(edmType));
			if (EdmTypeSemantics.IsPrimitive(val2))
			{
				Type clrTypeForUntypedDelta = GetClrTypeForUntypedDelta(val2);
				return typeof(List<>).MakeGenericType(clrTypeForUntypedDelta);
			}
			if (EdmTypeSemantics.IsComplex(val2))
			{
				return typeof(EdmComplexObjectCollection);
			}
			if (EdmTypeSemantics.IsEntity(val2))
			{
				return typeof(EdmEntityObjectCollection);
			}
			if (EdmTypeSemantics.IsEnum(val2))
			{
				return typeof(EdmEnumObjectCollection);
			}
			break;
		}
		}
		throw Error.InvalidOperation(SRResources.UnsupportedEdmType, ToTraceStringExtensionMethods.ToTraceString(edmType), ExtensionMethods.TypeKind(edmType));
	}
}
