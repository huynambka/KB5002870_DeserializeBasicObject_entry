namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class NoOpSqmAdapter : SqmAdapterBase
{
	public NoOpSqmAdapter()
		: base(throwNotImplementedException: false)
	{
	}
}
