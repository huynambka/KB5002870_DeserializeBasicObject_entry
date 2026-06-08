using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200204D RID: 8269
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSystemPerformanceMonitorCollection : IEnumerable<SPSystemPerformanceMonitor>, IEnumerable
	{
		// Token: 0x170061A1 RID: 24993
		// (get) Token: 0x06014585 RID: 83333 RVA: 0x007DF813 File Offset: 0x007DDA13
		public int Count
		{
			get
			{
				return this.m_Monitors.Count;
			}
		}

		// Token: 0x170061A2 RID: 24994
		// (get) Token: 0x06014586 RID: 83334 RVA: 0x007DF820 File Offset: 0x007DDA20
		// (set) Token: 0x06014587 RID: 83335 RVA: 0x007DF828 File Offset: 0x007DDA28
		internal long Version
		{
			get
			{
				return this.m_Version;
			}
			set
			{
				this.m_Version = value;
			}
		}

		// Token: 0x170061A3 RID: 24995
		public SPSystemPerformanceMonitor this[int iIndex]
		{
			get
			{
				return this.m_Monitors[iIndex];
			}
		}

		// Token: 0x0601458A RID: 83338 RVA: 0x007DF852 File Offset: 0x007DDA52
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPSystemPerformanceMonitor> GetEnumerator()
		{
			return this.m_Monitors.GetEnumerator();
		}

		// Token: 0x0601458B RID: 83339 RVA: 0x007DF864 File Offset: 0x007DDA64
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_Monitors.GetEnumerator();
		}

		// Token: 0x0601458C RID: 83340 RVA: 0x007DF876 File Offset: 0x007DDA76
		public void Add(SPSystemPerformanceMonitor monitor)
		{
			this.m_Monitors.Add(monitor);
		}

		// Token: 0x0601458D RID: 83341 RVA: 0x007DF884 File Offset: 0x007DDA84
		public void AddRange(SPSystemPerformanceMonitorCollection collection)
		{
			if (collection != null)
			{
				foreach (SPSystemPerformanceMonitor spsystemPerformanceMonitor in collection)
				{
					this.Add(spsystemPerformanceMonitor);
				}
			}
		}

		// Token: 0x0601458E RID: 83342 RVA: 0x007DF8D0 File Offset: 0x007DDAD0
		public void RemoveAt(int index)
		{
			this.m_Monitors.RemoveAt(index);
		}

		// Token: 0x0601458F RID: 83343 RVA: 0x007DF8DE File Offset: 0x007DDADE
		public void Clear()
		{
			this.m_Monitors.Clear();
		}

		// Token: 0x06014590 RID: 83344 RVA: 0x007DF8EC File Offset: 0x007DDAEC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.m_Monitors.Count; i++)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}\t{1}\n", new object[]
				{
					i,
					this.m_Monitors[i].ToString()
				});
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400D504 RID: 54532
		private List<SPSystemPerformanceMonitor> m_Monitors = new List<SPSystemPerformanceMonitor>();

		// Token: 0x0400D505 RID: 54533
		private long m_Version;
	}
}
