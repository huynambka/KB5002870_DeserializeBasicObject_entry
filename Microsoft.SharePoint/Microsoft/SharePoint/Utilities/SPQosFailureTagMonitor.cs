using System;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020FB RID: 8443
	internal sealed class SPQosFailureTagMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
	{
		// Token: 0x17006357 RID: 25431
		// (get) Token: 0x06014B84 RID: 84868 RVA: 0x007FFA6F File Offset: 0x007FDC6F
		public string Name
		{
			get
			{
				return "Qos Failure Tags";
			}
		}

		// Token: 0x17006358 RID: 25432
		// (get) Token: 0x06014B85 RID: 84869 RVA: 0x007FFA76 File Offset: 0x007FDC76
		public object Value
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17006359 RID: 25433
		// (get) Token: 0x06014B86 RID: 84870 RVA: 0x007FFA79 File Offset: 0x007FDC79
		public string Description
		{
			get
			{
				return "Monitor that records ULS Tags that are deemed to be Quality of Service (QoS) impacting";
			}
		}

		// Token: 0x1700635A RID: 25434
		// (get) Token: 0x06014B87 RID: 84871 RVA: 0x007FFA80 File Offset: 0x007FDC80
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700635B RID: 25435
		// (get) Token: 0x06014B88 RID: 84872 RVA: 0x007FFA83 File Offset: 0x007FDC83
		public StringBuilder QosFailureTags
		{
			get
			{
				return this.m_QosFailureTags;
			}
		}

		// Token: 0x06014B89 RID: 84873 RVA: 0x007FFA8B File Offset: 0x007FDC8B
		public SPQosFailureTagMonitor()
		{
			this.m_QosFailureTags = new StringBuilder();
		}

		// Token: 0x06014B8A RID: 84874 RVA: 0x007FFA9E File Offset: 0x007FDC9E
		void IDisposable.Dispose()
		{
		}

		// Token: 0x06014B8B RID: 84875 RVA: 0x007FFAA0 File Offset: 0x007FDCA0
		public static void AddQosFailureTag(uint tagID)
		{
			try
			{
				SPQosFailureTagMonitor spqosFailureTagMonitor = null;
				SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
				int num = 0;
				while (spmonitoredScope != null && (spqosFailureTagMonitor = spmonitoredScope.GetMonitor<SPQosFailureTagMonitor>()) == null && num++ < 50)
				{
					spmonitoredScope = spmonitoredScope.Parent;
				}
				if (spqosFailureTagMonitor != null)
				{
					spqosFailureTagMonitor.QosFailureTags.AppendFormat("{0};", TaggingUtilities.GetTagFromiTag(tagID));
				}
				else
				{
					ULS.SendTraceTag(7219394U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Monitor not found to log QOS Tag with tagId : {0} LoopCount : {1}", new object[] { tagID, num });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7219395U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Failed logging QOS Tags with tagId : {0} Error : {1}", new object[]
				{
					tagID,
					ex.ToString()
				});
			}
		}

		// Token: 0x06014B8C RID: 84876 RVA: 0x007FFB70 File Offset: 0x007FDD70
		public string RenderValueForWeb()
		{
			return "";
		}

		// Token: 0x0400D7C9 RID: 55241
		private StringBuilder m_QosFailureTags;
	}
}
