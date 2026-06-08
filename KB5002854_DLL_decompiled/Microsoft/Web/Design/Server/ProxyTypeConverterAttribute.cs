using System;

namespace Microsoft.Web.Design.Server;

[AttributeUsage(AttributeTargets.Class)]
public sealed class ProxyTypeConverterAttribute : Attribute
{
	private readonly string _typeConverterName;

	public string TypeConverterName => _typeConverterName;

	public ProxyTypeConverterAttribute(string typeConverterName)
	{
		_typeConverterName = typeConverterName;
	}

	public ProxyTypeConverterAttribute(Type typeConverter)
	{
		_typeConverterName = typeConverter.AssemblyQualifiedName;
	}
}
