using System.Diagnostics;
using System.Globalization;

namespace Microsoft.SharePoint;

internal class Tracer
{
	private const string InformationalTrace = "INF";

	private const string ErrorTrace = "ERR";

	private const string WarningTrace = "WRN";

	private const string EnterFunctionTrace = "ENTER";

	private const string LeaveFunctionTrace = "LEAVE";

	private static TraceListener listener;

	internal static TraceListener Listener
	{
		get
		{
			return listener;
		}
		set
		{
			listener = value;
		}
	}

	private Tracer()
	{
	}

	internal static void TraceLogInfo(string toTrace, params object[] args)
	{
		SendTrace(toTrace, "INF", args);
	}

	internal static void TraceLogWarn(string toTrace, params object[] args)
	{
		SendTrace(toTrace, "WRN", args);
	}

	internal static void TraceLogError(string toTrace, params object[] args)
	{
		SendTrace(toTrace, "ERR", args);
	}

	internal static void Leave(string function)
	{
		SendTrace(function, "LEAVE");
	}

	internal static void Enter(string function)
	{
		SendTrace(function, "ENTER");
	}

	internal static void SendTrace(string ToTrace, string category, params object[] args)
	{
		string text = null;
		text = ((args == null) ? ToTrace : string.Format(CultureInfo.InvariantCulture, ToTrace, args));
		SendTrace(text, category);
	}

	internal static void SendTrace(string ToTrace, string category)
	{
		if (listener != null)
		{
			listener.WriteLine(ToTrace, category);
		}
	}
}
