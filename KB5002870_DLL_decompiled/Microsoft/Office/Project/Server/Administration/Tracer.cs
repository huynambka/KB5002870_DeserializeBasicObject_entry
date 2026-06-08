using System.Diagnostics;
using System.Globalization;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Administration;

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
		set
		{
			listener = value;
		}
	}

	private Tracer()
	{
	}

	internal static void TraceLogInfo(string message, params object[] args)
	{
		SendTrace(message, "INF", args);
	}

	internal static void TraceLogError(string message, params object[] args)
	{
		SendTrace(message, "ERR", args);
	}

	internal static void Leave(string function)
	{
		SendTrace(function, "LEAVE");
	}

	internal static void Enter(string function)
	{
		SendTrace(function, "ENTER");
	}

	internal static void SendTrace(string message, string category, params object[] args)
	{
		string text = null;
		text = ((args == null) ? message : string.Format(CultureInfo.InvariantCulture, message, args));
		if (listener != null)
		{
			SendTrace(text, category);
			return;
		}
		ULS.SendTraceTag(1717645874u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "{0}: {1}", category, text);
	}

	internal static void SendTrace(string message, string category)
	{
		if (listener == null)
		{
			ULS.SendTraceTag(1717645875u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "{0}: {1}", category, message);
		}
		else
		{
			listener.WriteLine(message, category);
		}
	}
}
