namespace System.Web.Http.Tracing;

internal static class TraceKindHelper
{
	public static bool IsDefined(TraceKind traceKind)
	{
		if (traceKind != TraceKind.Trace && traceKind != TraceKind.Begin)
		{
			return traceKind == TraceKind.End;
		}
		return true;
	}

	public static void Validate(TraceKind value, string parameterValue)
	{
		if (!IsDefined(value))
		{
			throw Error.InvalidEnumArgument(parameterValue, (int)value, typeof(TraceKind));
		}
	}
}
