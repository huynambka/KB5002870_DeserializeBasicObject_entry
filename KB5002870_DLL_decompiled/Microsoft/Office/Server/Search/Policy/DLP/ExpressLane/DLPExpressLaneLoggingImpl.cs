using System.Diagnostics;
using System.Globalization;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

namespace Microsoft.Office.Server.Search.Policy.DLP.ExpressLane;

internal class DLPExpressLaneLoggingImpl : IClientLoggingService
{
	public void SendTraceTag(uint tag, string category, TraceEventType eventType, string message, params object[] messageArgs)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		if (!string.IsNullOrEmpty(category))
		{
			text = string.Format(CultureInfo.InvariantCulture, "[{0}] ", new object[1] { category });
		}
		ULSTraceLevel val = MapTraveEventType(eventType);
		ULS.SendTraceTag(tag, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, val, string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { text, message }), messageArgs);
	}

	public void ShipAssertTag(uint tag, string category, bool condition, string message, params object[] messageArgs)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(category))
		{
			text = string.Format(CultureInfo.InvariantCulture, "[{0}] ", new object[1] { category });
		}
		ULS.ShipAssertTag(tag, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, condition, string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { text, message }), messageArgs);
	}

	private static ULSTraceLevel MapTraveEventType(TraceEventType eventType)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		return (ULSTraceLevel)(eventType switch
		{
			TraceEventType.Critical => 10, 
			TraceEventType.Error => 20, 
			TraceEventType.Warning => 15, 
			TraceEventType.Information => 50, 
			TraceEventType.Verbose => 100, 
			_ => throw new DLPExpressLaneInvalidArgumentException("Unknown event type"), 
		});
	}
}
