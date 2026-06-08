using System.Collections.Generic;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;

namespace System.Web.Http.ValueProviders;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
public sealed class ValueProviderAttribute : ModelBinderAttribute
{
	private readonly Type[] _valueProviderFactoryTypes;

	public IEnumerable<Type> ValueProviderFactoryTypes => _valueProviderFactoryTypes;

	public ValueProviderAttribute(Type valueProviderFactory)
		: this(new Type[1] { valueProviderFactory })
	{
	}

	public ValueProviderAttribute(params Type[] valueProviderFactories)
	{
		_valueProviderFactoryTypes = valueProviderFactories;
	}

	public override IEnumerable<ValueProviderFactory> GetValueProviderFactories(HttpConfiguration configuration)
	{
		return Array.ConvertAll(_valueProviderFactoryTypes, Instantiate);
	}

	private static ValueProviderFactory Instantiate(Type factoryType)
	{
		if (factoryType == null)
		{
			throw new ArgumentNullException("factoryType");
		}
		if (!typeof(ValueProviderFactory).IsAssignableFrom(factoryType))
		{
			throw Error.InvalidOperation(SRResources.ValueProviderFactory_Cannot_Create, typeof(ValueProviderFactory), factoryType);
		}
		return (ValueProviderFactory)Activator.CreateInstance(factoryType);
	}
}
