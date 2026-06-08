using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020F7 RID: 8439
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.PerSpec, ExcludeInterface = typeof(ISupportNameValuePairsSerialization))]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPCriticalTraceCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
	{
		// Token: 0x17006342 RID: 25410
		// (get) Token: 0x06014B57 RID: 84823 RVA: 0x007FF26C File Offset: 0x007FD46C
		public string Name
		{
			get
			{
				return SPCriticalTraceCounter.s_Name;
			}
		}

		// Token: 0x17006343 RID: 25411
		// (get) Token: 0x06014B58 RID: 84824 RVA: 0x007FF273 File Offset: 0x007FD473
		public object Value
		{
			get
			{
				return this.m_CriticalTraces.Count;
			}
		}

		// Token: 0x17006344 RID: 25412
		// (get) Token: 0x06014B59 RID: 84825 RVA: 0x007FF285 File Offset: 0x007FD485
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "CriticalEventCounterDescription", new object[0]);
			}
		}

		// Token: 0x17006345 RID: 25413
		// (get) Token: 0x06014B5A RID: 84826 RVA: 0x007FF29C File Offset: 0x007FD49C
		public bool ValueIsExcessive
		{
			get
			{
				return this.m_CriticalTraces.Count > 0;
			}
		}

		// Token: 0x17006346 RID: 25414
		// (get) Token: 0x06014B5B RID: 84827 RVA: 0x007FF2AC File Offset: 0x007FD4AC
		internal IList<SPCriticalTraceData> Traces
		{
			get
			{
				return this.m_CriticalTraces;
			}
		}

		// Token: 0x17006347 RID: 25415
		// (get) Token: 0x06014B5C RID: 84828 RVA: 0x007FF2B4 File Offset: 0x007FD4B4
		public static bool IsEnabled
		{
			get
			{
				return SPCriticalTraceCounter.s_MaxTracesToRecord > 0;
			}
		}

		// Token: 0x06014B5D RID: 84829 RVA: 0x007FF2C0 File Offset: 0x007FD4C0
		public string RenderValueForWeb()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<table>");
			foreach (SPCriticalTraceData spcriticalTraceData in this.m_CriticalTraces)
			{
				SPCallCounter.RenderPopupLink(ref stringBuilder, ULS.EventIdToString(spcriticalTraceData.TagID), string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
				{
					this.TraceLevelString(spcriticalTraceData.Level),
					spcriticalTraceData.Category
				}), this.Description, SPResource.GetString(SPGlobal.ServerCulture, "DevDashPopupDetailsSectionTitle", new object[0]), spcriticalTraceData.Message, spcriticalTraceData.StackTrace.ToString(), string.Empty, string.Empty);
			}
			stringBuilder.Append("</table>");
			return stringBuilder.ToString();
		}

		// Token: 0x06014B5F RID: 84831 RVA: 0x007FF3BF File Offset: 0x007FD5BF
		public void Dispose()
		{
		}

		// Token: 0x06014B60 RID: 84832 RVA: 0x007FF3C4 File Offset: 0x007FD5C4
		private void AddData(uint tagID, string category, ULSTraceLevel level, string message)
		{
			SPCriticalTraceData spcriticalTraceData = new SPCriticalTraceData();
			spcriticalTraceData.TagID = tagID;
			spcriticalTraceData.Level = level;
			spcriticalTraceData.Category = category;
			spcriticalTraceData.StackTrace = new StackTrace(6);
			if (this.m_CriticalTraces.Count <= SPCriticalTraceCounter.s_MaxTracesToRecord)
			{
				spcriticalTraceData.Message = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} {3}", new object[]
				{
					category,
					this.TraceLevelString(level),
					ULS.EventIdToString(tagID),
					message
				});
			}
			this.m_CriticalTraces.Add(spcriticalTraceData);
		}

		// Token: 0x06014B61 RID: 84833 RVA: 0x007FF44F File Offset: 0x007FD64F
		public static void Initialize()
		{
			if (SPCriticalTraceCounter.IsEnabled && SPSecurity.CurrentProcessIsWebServer())
			{
				DeveloperDashboard.AutoLaunch();
			}
		}

		// Token: 0x06014B62 RID: 84834 RVA: 0x007FF464 File Offset: 0x007FD664
		public static void Initialize(uint tagID, int traceLevel)
		{
			if (SPCriticalTraceCounter.IsEnabled && (traceLevel < 20 || SPCriticalTraceCounter.s_AdditionalTracesToRecord.Contains(tagID)))
			{
				DeveloperDashboard.AutoLaunch();
			}
		}

		// Token: 0x06014B63 RID: 84835 RVA: 0x007FF484 File Offset: 0x007FD684
		public static void AddDataToScope(uint tagID, string category, int traceLevel, string message)
		{
			if (SPCriticalTraceCounter.IsEnabled)
			{
				SPCriticalTraceCounter.AddDataToScope(tagID, category, traceLevel, message, SPMonitoredScope.Current);
			}
		}

		// Token: 0x06014B64 RID: 84836 RVA: 0x007FF49C File Offset: 0x007FD69C
		private static void AddDataToScope(uint tagID, string category, int traceLevel, string message, SPMonitoredScope scope)
		{
			if (scope == null || !SPCriticalTraceCounter.IsEnabled || (traceLevel >= 20 && !SPCriticalTraceCounter.s_AdditionalTracesToRecord.Contains(tagID)))
			{
				return;
			}
			while (scope != null)
			{
				SPCriticalTraceCounter monitor = scope.GetMonitor<SPCriticalTraceCounter>();
				if (monitor != null)
				{
					monitor.AddData(tagID, category, (ULSTraceLevel)traceLevel, message);
				}
				scope = scope.Parent;
			}
		}

		// Token: 0x06014B65 RID: 84837 RVA: 0x007FF4EC File Offset: 0x007FD6EC
		private string TraceLevelString(ULSTraceLevel level)
		{
			if (level <= ULSTraceLevel.Monitorable)
			{
				if (level == (ULSTraceLevel)1)
				{
					return SPResource.GetString("ULSEventLevel_Critical", new object[0]);
				}
				switch (level)
				{
				case (ULSTraceLevel)4:
					return "Exception (Watson)";
				case (ULSTraceLevel)5:
				case (ULSTraceLevel)7:
				case (ULSTraceLevel)9:
					break;
				case (ULSTraceLevel)6:
					return "Assert";
				case (ULSTraceLevel)8:
					return SPResource.GetString("ULSEventLevel_Warning", new object[0]);
				case ULSTraceLevel.Unexpected:
					return SPResource.GetString("ULSTraceLevel_Unexpected", new object[0]);
				default:
					if (level == ULSTraceLevel.Monitorable)
					{
						return SPResource.GetString("ULSTraceLevel_Monitorable", new object[0]);
					}
					break;
				}
			}
			else if (level <= ULSTraceLevel.Medium)
			{
				if (level == ULSTraceLevel.High)
				{
					return SPResource.GetString("ULSTraceLevel_High", new object[0]);
				}
				if (level == ULSTraceLevel.Medium)
				{
					return SPResource.GetString("ULSTraceLevel_Medium", new object[0]);
				}
			}
			else
			{
				if (level == ULSTraceLevel.Verbose)
				{
					return SPResource.GetString("ULSTraceLevel_Verbose", new object[0]);
				}
				if (level == ULSTraceLevel.VerboseEx)
				{
					return SPResource.GetString("ULSTraceLevel_VerboseEx", new object[0]);
				}
			}
			return level.ToString();
		}

		// Token: 0x17006348 RID: 25416
		// (get) Token: 0x06014B66 RID: 84838 RVA: 0x007FF600 File Offset: 0x007FD800
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string Namespace
		{
			get
			{
				return "CriticalTrace";
			}
		}

		// Token: 0x17006349 RID: 25417
		// (get) Token: 0x06014B67 RID: 84839 RVA: 0x007FF608 File Offset: 0x007FD808
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				foreach (SPCriticalTraceData spcriticalTraceData in this.m_CriticalTraces)
				{
					stringBuilder.Append(spcriticalTraceData.Message);
					stringBuilder.Append(Environment.NewLine);
				}
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.CriticalTraceCount, this.Value),
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.CriticalTraceMessages, stringBuilder.ToString())
				};
			}
		}

		// Token: 0x0400D7BE RID: 55230
		internal static int s_MaxTracesToRecord = 50;

		// Token: 0x0400D7BF RID: 55231
		internal static List<uint> s_AdditionalTracesToRecord = new List<uint>();

		// Token: 0x0400D7C0 RID: 55232
		private List<SPCriticalTraceData> m_CriticalTraces = new List<SPCriticalTraceData>();

		// Token: 0x0400D7C1 RID: 55233
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "CriticalEventCounterName", new object[0]);
	}
}
