using System.Reflection;
using System.Web.Http;
using System.Web.Http.Internal;
using System.Web.OData.Formatter.Deserialization;

namespace System.Web.OData;

internal class FastPropertyAccessor<TStructuralType> : PropertyAccessor<TStructuralType> where TStructuralType : class
{
	private bool _isCollection;

	private PropertyInfo _property;

	private Action<TStructuralType, object> _setter;

	private Func<object, object> _getter;

	public FastPropertyAccessor(PropertyInfo property)
		: base(property)
	{
		_property = property;
		_isCollection = property.PropertyType.IsCollection();
		if (!_isCollection)
		{
			_setter = PropertyHelper.MakeFastPropertySetter<TStructuralType>(property);
		}
		_getter = PropertyHelper.MakeFastPropertyGetter(property);
	}

	public override object GetValue(TStructuralType instance)
	{
		if (instance == null)
		{
			throw Error.ArgumentNull("instance");
		}
		return _getter(instance);
	}

	public override void SetValue(TStructuralType instance, object value)
	{
		if (instance == null)
		{
			throw Error.ArgumentNull("instance");
		}
		if (_isCollection)
		{
			DeserializationHelpers.SetCollectionProperty(instance, _property.Name, null, value, clearCollection: true);
		}
		else
		{
			_setter(instance, value);
		}
	}
}
