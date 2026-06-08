using System.Web.Http;
using System.Web.OData.Formatter;

namespace System.Web.OData.Builder;

public abstract class ParameterConfiguration
{
	public string Name { get; protected set; }

	public IEdmTypeConfiguration TypeConfiguration { get; protected set; }

	public bool OptionalParameter { get; set; }

	protected ParameterConfiguration(string name, IEdmTypeConfiguration parameterType)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (parameterType == null)
		{
			throw Error.ArgumentNull("parameterType");
		}
		Name = name;
		TypeConfiguration = parameterType;
		OptionalParameter = (parameterType.ClrType.IsCollection(out var elementType) ? EdmLibHelpers.IsNullable(elementType) : EdmLibHelpers.IsNullable(parameterType.ClrType));
	}
}
