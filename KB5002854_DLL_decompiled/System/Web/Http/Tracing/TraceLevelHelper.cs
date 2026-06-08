namespace System.Web.Http.Tracing;

internal static class TraceLevelHelper
{
	public static bool IsDefined(TraceLevel traceLevel)
	{
		if (traceLevel != TraceLevel.Off && traceLevel != TraceLevel.Debug && traceLevel != TraceLevel.Info && traceLevel != TraceLevel.Warn && traceLevel != TraceLevel.Error)
		{
			return traceLevel == TraceLevel.Fatal;
		}
		return true;
	}

	public static void Validate(TraceLevel value, string parameterValue)
	{
		if (!IsDefined(value))
		{
			throw Error.InvalidEnumArgument(parameterValue, (int)value, typeof(TraceLevel));
		}
	}
}
