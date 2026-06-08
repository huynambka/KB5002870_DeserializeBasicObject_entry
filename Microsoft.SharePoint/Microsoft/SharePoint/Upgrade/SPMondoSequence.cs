using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003062 RID: 12386
	internal abstract class SPMondoSequence : SPSequence
	{
		// Token: 0x0601DF7E RID: 122750 RVA: 0x00A58F7C File Offset: 0x00A5717C
		protected virtual void DoUpgrade()
		{
		}

		// Token: 0x0601DF7F RID: 122751 RVA: 0x00A58F80 File Offset: 0x00A57180
		public override void Upgrade()
		{
			bool flag = this is SPFarmSequence2 || this is SPWssWebApplicationSequence2 || this is SPSiteWssSequence2 || this is SPWebWssSequence2;
			bool flag2 = this is SPWebTemplateSequence;
			try
			{
				if (flag)
				{
					base.Log.DebugTag(2941853U, "Entering feature upgrade sequence");
				}
				else if (flag2)
				{
					base.Log.DebugTag(2941854U, "Entering template upgrade sequence");
				}
				else
				{
					base.Log.DebugTag(2941855U, "Entering non-action-based upgrade sequence");
				}
				using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope(base.Type.Name, TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPRequestUsageCounter()
				}))
				{
					try
					{
						this.DoUpgrade();
					}
					finally
					{
						foreach (ISPPerformanceMonitor ispperformanceMonitor in spmonitoredScope.Monitors)
						{
							ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = (ISPScopedPerformanceMonitor)ispperformanceMonitor;
							base.Log.DebugTag(2459036U, string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[]
							{
								ispscopedPerformanceMonitor.Name,
								ispscopedPerformanceMonitor.Value.ToString()
							}));
						}
					}
				}
			}
			finally
			{
				if (flag)
				{
					base.Log.DebugTag(2941856U, "Exiting feature upgrade sequence");
				}
				else if (flag2)
				{
					base.Log.DebugTag(2941857U, "Exiting template upgrade sequence");
				}
				else
				{
					base.Log.DebugTag(2941858U, "Exiting non-action-based upgrade sequence");
				}
			}
		}
	}
}
