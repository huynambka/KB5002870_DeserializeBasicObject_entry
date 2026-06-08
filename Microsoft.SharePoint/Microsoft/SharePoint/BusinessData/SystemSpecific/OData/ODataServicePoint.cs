using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003774 RID: 14196
	internal class ODataServicePoint
	{
		// Token: 0x06020E26 RID: 134694 RVA: 0x00B63E47 File Offset: 0x00B62047
		public ODataServicePoint(WeakReference spRef)
		{
			this.servicePointRef = spRef;
		}

		// Token: 0x1700A749 RID: 42825
		// (get) Token: 0x06020E27 RID: 134695 RVA: 0x00B63E80 File Offset: 0x00B62080
		public ServicePoint ServicePoint
		{
			get
			{
				ServicePoint servicePoint = null;
				if (this.servicePointRef != null && this.servicePointRef.IsAlive)
				{
					servicePoint = this.servicePointRef.Target as ServicePoint;
				}
				return servicePoint;
			}
		}

		// Token: 0x06020E28 RID: 134696 RVA: 0x00B63EB6 File Offset: 0x00B620B6
		public bool IsConnectionLimitExceeded()
		{
			return this.CurrentConnections > this.MaxConnections;
		}

		// Token: 0x06020E29 RID: 134697 RVA: 0x00B63EC6 File Offset: 0x00B620C6
		public void AddConnectionGroup(string connectionGroup)
		{
			this.m_connectionIdleTime[connectionGroup] = DateTime.UtcNow;
		}

		// Token: 0x1700A74A RID: 42826
		// (get) Token: 0x06020E2A RID: 134698 RVA: 0x00B63ED9 File Offset: 0x00B620D9
		public bool IsValid
		{
			get
			{
				return this.ServicePoint != null && this.CurrentConnections > 0;
			}
		}

		// Token: 0x06020E2B RID: 134699 RVA: 0x00B63EF0 File Offset: 0x00B620F0
		public void CleanupConnectionGroup()
		{
			foreach (KeyValuePair<string, DateTime> keyValuePair in this.m_connectionIdleTime)
			{
				string key = keyValuePair.Key;
				if (DateTime.UtcNow - keyValuePair.Value > this.m_MaxIdleTime)
				{
					ServicePoint servicePoint = this.ServicePoint;
					if (servicePoint != null && !servicePoint.CloseConnectionGroup(key))
					{
						ULS.SendTraceTag(2156190U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Failed to close connection group with id '{0}', may not exist for endpoint '{1}'", new object[] { key, servicePoint.Address });
					}
					DateTime dateTime;
					this.m_connectionIdleTime.TryRemove(key, out dateTime);
				}
			}
		}

		// Token: 0x1700A74B RID: 42827
		// (get) Token: 0x06020E2C RID: 134700 RVA: 0x00B63FB8 File Offset: 0x00B621B8
		public int NrConnectionGroups
		{
			get
			{
				return this.m_connectionIdleTime.Keys.Count;
			}
		}

		// Token: 0x1700A74C RID: 42828
		// (get) Token: 0x06020E2D RID: 134701 RVA: 0x00B63FCA File Offset: 0x00B621CA
		private int CurrentConnections
		{
			get
			{
				if (this.ServicePoint == null)
				{
					return 0;
				}
				return this.ServicePoint.CurrentConnections;
			}
		}

		// Token: 0x0401AB4D RID: 109389
		private WeakReference servicePointRef;

		// Token: 0x0401AB4E RID: 109390
		private TimeSpan m_MaxIdleTime = TimeSpan.FromSeconds(30.0);

		// Token: 0x0401AB4F RID: 109391
		private int MaxConnections = 32;

		// Token: 0x0401AB50 RID: 109392
		private ConcurrentDictionary<string, DateTime> m_connectionIdleTime = new ConcurrentDictionary<string, DateTime>();
	}
}
