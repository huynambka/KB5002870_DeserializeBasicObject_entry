using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000766 RID: 1894
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPBandwidthUsageMonitoredScope : SPResourceBudget
	{
		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x060049C7 RID: 18887 RVA: 0x00241194 File Offset: 0x0023F394
		// (set) Token: 0x060049C8 RID: 18888 RVA: 0x002411A1 File Offset: 0x0023F3A1
		public int RequestContentLen
		{
			get
			{
				return this.m_UsageEntry.RequestContentLen;
			}
			set
			{
				this.m_UsageEntry.RequestContentLen = value;
			}
		}

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x060049C9 RID: 18889 RVA: 0x002411AF File Offset: 0x0023F3AF
		// (set) Token: 0x060049CA RID: 18890 RVA: 0x002411BC File Offset: 0x0023F3BC
		public int ResponseContentLen
		{
			get
			{
				return this.m_UsageEntry.ResponseContentLen;
			}
			set
			{
				this.m_UsageEntry.ResponseContentLen = value;
			}
		}

		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x060049CB RID: 18891 RVA: 0x002411CA File Offset: 0x0023F3CA
		// (set) Token: 0x060049CC RID: 18892 RVA: 0x002411D7 File Offset: 0x0023F3D7
		public int Result
		{
			get
			{
				return this.m_UsageEntry.Result;
			}
			set
			{
				this.m_UsageEntry.Result = value;
			}
		}

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x060049CD RID: 18893 RVA: 0x002411E8 File Offset: 0x0023F3E8
		private Guid ProductId
		{
			get
			{
				Guid empty = Guid.Empty;
				if (SPAppRequestContext.Current != null && SPAppRequestContext.Current.AppIdentifier != null && SPAppRequestContext.Current.AppIdentifier.IndexOf('@') != -1)
				{
					string text = SPAppRequestContext.Current.AppIdentifier;
					text = ((text.LastIndexOf('|') != -1) ? text.Substring(text.LastIndexOf('|') + 1) : text);
					text = ((text.LastIndexOf('@') != -1) ? text.Substring(0, text.LastIndexOf('@')) : text);
					if (!Guid.TryParse(text, out empty))
					{
						ULS.SendTraceTag(1949859U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "AppIdentifier is invalid");
					}
				}
				return empty;
			}
		}

		// Token: 0x060049CE RID: 18894 RVA: 0x00241290 File Offset: 0x0023F490
		internal static ISPScopedPerformanceMonitor[] CreatePerformanceMonitors()
		{
			return new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(2147483647U)
			};
		}

		// Token: 0x060049CF RID: 18895 RVA: 0x002412B2 File Offset: 0x0023F4B2
		private SPBandwidthUsageMonitoredScope()
			: base(true, "BandwidthUsageMonitor", TraceSeverity.Medium, SPBandwidthUsageMonitoredScope.CreatePerformanceMonitors())
		{
		}

		// Token: 0x060049D0 RID: 18896 RVA: 0x002412C8 File Offset: 0x0023F4C8
		public SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId componentId, SPBandwidthAccessType accessType, string url, Guid productId)
			: this()
		{
			this.m_UsageEntry = new SPBandwidthUsageEntry((int)componentId, productId, url, (int)accessType, 0, 0, 0, new long?(0L));
		}

		// Token: 0x060049D1 RID: 18897 RVA: 0x002412F8 File Offset: 0x0023F4F8
		public SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId componentId, SPBandwidthAccessType accessType, string url)
			: this()
		{
			this.m_UsageEntry = new SPBandwidthUsageEntry((int)componentId, this.ProductId, url, (int)accessType, 0, 0, 0, new long?(0L));
		}

		// Token: 0x060049D2 RID: 18898 RVA: 0x0024132C File Offset: 0x0023F52C
		protected override void OnDisposing()
		{
			try
			{
				base.OnDisposing();
				if (!(SPBandwidthUsageDefinition.Local == null) && SPBandwidthUsageDefinition.Local.Enabled)
				{
					SPUsageManager local = SPUsageManager.Local;
					if (this.m_UsageEntry != null && null != local)
					{
						if (string.IsNullOrEmpty(this.m_UsageEntry.User))
						{
							this.m_UsageEntry.User = SPUtility.GetCurrentThreadUserLogin();
						}
						else
						{
							this.m_UsageEntry.User = this.m_UsageEntry.User.ToLowerInvariant();
						}
						this.CollectMonitorInfo();
						local.LogUsage(this.m_UsageEntry);
					}
					else
					{
						ULS.SendTraceTag(1896786U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "SPBandwidthUsageMonitoredScope.OnDisposing: SPUsageManager.Local found to be null. Logging of entry failed");
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1896787U, ULSCat.msoulscat_WSS_Usage, ex, "SPBandwidth Usage entry dropped due to exception.", new object[0]);
			}
		}

		// Token: 0x060049D3 RID: 18899 RVA: 0x00241410 File Offset: 0x0023F610
		private void CollectMonitorInfo()
		{
			ISPScopedPerformanceMonitor monitor = base.GetMonitor<SPExecutionTimeCounter>();
			this.m_UsageEntry.Latency = new long?(Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x04002E04 RID: 11780
		private SPBandwidthUsageEntry m_UsageEntry;
	}
}
