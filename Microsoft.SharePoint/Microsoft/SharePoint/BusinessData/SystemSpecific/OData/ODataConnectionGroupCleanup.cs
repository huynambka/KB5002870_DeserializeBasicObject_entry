using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003773 RID: 14195
	internal class ODataConnectionGroupCleanup
	{
		// Token: 0x1700A748 RID: 42824
		// (get) Token: 0x06020E1F RID: 134687 RVA: 0x00B63BBE File Offset: 0x00B61DBE
		public static ODataConnectionGroupCleanup Instance
		{
			get
			{
				return ODataConnectionGroupCleanup.instance.Value;
			}
		}

		// Token: 0x06020E20 RID: 134688 RVA: 0x00B63BCC File Offset: 0x00B61DCC
		internal void AddConnectionGroup(string connectionGroupName, ServicePoint servicePoint)
		{
			if (!string.IsNullOrEmpty(connectionGroupName) && servicePoint != null)
			{
				string originalString = servicePoint.Address.OriginalString;
				this.RemoveExpiredConnections();
				ODataServicePoint odataServicePoint;
				if (!this.m_servicePointConnections.ContainsKey(originalString))
				{
					odataServicePoint = new ODataServicePoint(new WeakReference(servicePoint));
					this.m_servicePointConnections[originalString] = odataServicePoint;
				}
				else
				{
					odataServicePoint = this.m_servicePointConnections[originalString];
				}
				odataServicePoint.AddConnectionGroup(connectionGroupName);
				if (odataServicePoint.IsConnectionLimitExceeded())
				{
					this.CleanupConnectionGroups();
				}
			}
		}

		// Token: 0x06020E21 RID: 134689 RVA: 0x00B63C44 File Offset: 0x00B61E44
		private void RemoveExpiredConnections()
		{
			foreach (KeyValuePair<string, ODataServicePoint> keyValuePair in this.m_servicePointConnections)
			{
				string key = keyValuePair.Key;
				ODataServicePoint value = keyValuePair.Value;
				if (value != null && !value.IsValid)
				{
					ODataServicePoint odataServicePoint = null;
					this.m_servicePointConnections.TryRemove(key, out odataServicePoint);
				}
			}
		}

		// Token: 0x06020E22 RID: 134690 RVA: 0x00B63CBC File Offset: 0x00B61EBC
		private void CleanupConnectionGroups()
		{
			try
			{
				using (new SPMonitoredScope(true, "CleanupConnectionGroups - Cleaning Expired Connection Groups", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(1000U)
				}))
				{
					foreach (KeyValuePair<string, ODataServicePoint> keyValuePair in this.m_servicePointConnections)
					{
						ODataServicePoint value = keyValuePair.Value;
						ULS.SendTraceTag(2156187U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Removing idle connections for ServicePoint Address '{0}', Current connection count is '{1}'", new object[] { keyValuePair.Key, value.NrConnectionGroups });
						value.CleanupConnectionGroup();
						ULS.SendTraceTag(2156188U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Done removing idle connections for ServicePoint Address '{0}', Current connection count is '{1}'", new object[] { keyValuePair.Key, value.NrConnectionGroups });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2156189U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in executing the CleanupConnectionGroups : {0}", new object[] { ex });
			}
		}

		// Token: 0x0401AB4A RID: 109386
		private ConcurrentDictionary<string, ODataServicePoint> m_servicePointConnections = new ConcurrentDictionary<string, ODataServicePoint>();

		// Token: 0x0401AB4B RID: 109387
		private static Lazy<ODataConnectionGroupCleanup> instance = new Lazy<ODataConnectionGroupCleanup>(() => new ODataConnectionGroupCleanup());
	}
}
