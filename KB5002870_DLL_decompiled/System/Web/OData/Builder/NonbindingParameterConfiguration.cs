namespace System.Web.OData.Builder;

public class NonbindingParameterConfiguration : ParameterConfiguration
{
	public NonbindingParameterConfiguration(string name, IEdmTypeConfiguration parameterType)
		: base(name, parameterType)
	{
	}
}
