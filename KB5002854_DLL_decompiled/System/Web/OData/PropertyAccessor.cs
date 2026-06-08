using System.Reflection;
using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData;

internal abstract class PropertyAccessor<TStructuralType> where TStructuralType : class
{
	public PropertyInfo Property { get; private set; }

	protected PropertyAccessor(PropertyInfo property)
	{
		if (property == null)
		{
			throw Error.ArgumentNull("property");
		}
		Property = property;
		if (Property.GetGetMethod() == null || (!Property.PropertyType.IsCollection() && Property.GetSetMethod() == null))
		{
			throw Error.Argument("property", SRResources.PropertyMustHavePublicGetterAndSetter);
		}
	}

	public void Copy(TStructuralType from, TStructuralType to)
	{
		if (from == null)
		{
			throw Error.ArgumentNull("from");
		}
		if (to == null)
		{
			throw Error.ArgumentNull("to");
		}
		SetValue(to, GetValue(from));
	}

	public abstract object GetValue(TStructuralType instance);

	public abstract void SetValue(TStructuralType instance, object value);
}
