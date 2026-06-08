namespace System.Web.Http.Routing;

internal sealed class PathParameterSubsegment : PathSubsegment
{
	public bool IsCatchAll { get; private set; }

	public string ParameterName { get; private set; }

	public PathParameterSubsegment(string parameterName)
	{
		if (parameterName.StartsWith("*", StringComparison.Ordinal))
		{
			ParameterName = parameterName.Substring(1);
			IsCatchAll = true;
		}
		else
		{
			ParameterName = parameterName;
		}
	}
}
