using System;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPQosFailureTagMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
{
	private StringBuilder m_QosFailureTags;

	public string Name => "Qos Failure Tags";

	public object Value => null;

	public string Description => "Monitor that records ULS Tags that are deemed to be Quality of Service (QoS) impacting";

	public bool ValueIsExcessive => false;

	public StringBuilder QosFailureTags => m_QosFailureTags;

	public SPQosFailureTagMonitor()
	{
		m_QosFailureTags = new StringBuilder();
	}

	void IDisposable.Dispose()
	{
	}

	public static void AddQosFailureTag(uint tagID)
	{
		try
		{
			SPQosFailureTagMonitor sPQosFailureTagMonitor = null;
			SPMonitoredScope sPMonitoredScope = SPMonitoredScope.Current;
			int num = 0;
			while (sPMonitoredScope != null && (sPQosFailureTagMonitor = sPMonitoredScope.GetMonitor<SPQosFailureTagMonitor>()) == null && num++ < 50)
			{
				sPMonitoredScope = sPMonitoredScope.Parent;
			}
			if (sPQosFailureTagMonitor != null)
			{
				sPQosFailureTagMonitor.QosFailureTags.AppendFormat("{0};", TaggingUtilities.GetTagFromiTag(tagID));
				return;
			}
			ULS.SendTraceTag(7219394u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Monitor not found to log QOS Tag with tagId : {0} LoopCount : {1}", tagID, num);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7219395u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Failed logging QOS Tags with tagId : {0} Error : {1}", tagID, ex.ToString());
		}
	}

	public string RenderValueForWeb()
	{
		return "";
	}
}
