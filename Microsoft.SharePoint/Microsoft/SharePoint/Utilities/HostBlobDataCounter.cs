using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Cobalt.AllMetrics;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020F5 RID: 8437
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class HostBlobDataCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
	{
		// Token: 0x17006336 RID: 25398
		// (get) Token: 0x06014B40 RID: 84800 RVA: 0x007FEFE7 File Offset: 0x007FD1E7
		public virtual string Name
		{
			get
			{
				return "Host Blob Store Metrics";
			}
		}

		// Token: 0x17006337 RID: 25399
		// (get) Token: 0x06014B41 RID: 84801 RVA: 0x007FEFEE File Offset: 0x007FD1EE
		public virtual object Value
		{
			get
			{
				return this.m_metrics;
			}
		}

		// Token: 0x17006338 RID: 25400
		// (get) Token: 0x06014B42 RID: 84802 RVA: 0x007FEFF6 File Offset: 0x007FD1F6
		public string ValueFieldName
		{
			get
			{
				return "HostBlobDataCount";
			}
		}

		// Token: 0x17006339 RID: 25401
		// (get) Token: 0x06014B43 RID: 84803 RVA: 0x007FEFFD File Offset: 0x007FD1FD
		public string Description
		{
			get
			{
				return "Cobalt Host Blob Store metrics";
			}
		}

		// Token: 0x1700633A RID: 25402
		// (get) Token: 0x06014B44 RID: 84804 RVA: 0x007FF004 File Offset: 0x007FD204
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014B45 RID: 84805 RVA: 0x007FF008 File Offset: 0x007FD208
		public string RenderValueForWeb()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<table>");
			foreach (KeyValuePair<string, object> keyValuePair in this.NameValuePairs)
			{
				stringBuilder.AppendFormat("<tr><td>{0}</td><td>{1}</td></tr>", keyValuePair.Key, keyValuePair.Value);
			}
			stringBuilder.Append("</table>");
			return stringBuilder.ToString();
		}

		// Token: 0x06014B46 RID: 84806 RVA: 0x007FF08C File Offset: 0x007FD28C
		public void AddMetrics(HostBlobStoreMetrics newMetrics)
		{
			if (this.m_metrics == null)
			{
				this.m_metrics = newMetrics;
				return;
			}
			this.m_metrics.AddFrom(newMetrics, false);
		}

		// Token: 0x06014B47 RID: 84807 RVA: 0x007FF0AB File Offset: 0x007FD2AB
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06014B48 RID: 84808 RVA: 0x007FF0B4 File Offset: 0x007FD2B4
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x1700633B RID: 25403
		// (get) Token: 0x06014B49 RID: 84809 RVA: 0x007FF0BF File Offset: 0x007FD2BF
		public string Namespace
		{
			get
			{
				return "HostBlobStore";
			}
		}

		// Token: 0x1700633C RID: 25404
		// (get) Token: 0x06014B4A RID: 84810 RVA: 0x007FF0C8 File Offset: 0x007FD2C8
		public IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				IList<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
				if (this.m_metrics != null)
				{
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBChangeQueriedBlobs, this.m_metrics.ChangeQueriedBlobs));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBChangeQueriedBlobBytes, this.m_metrics.ChangeQueriedBlobBytes));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBReadBlobs, this.m_metrics.ReadBlobsFound));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBReadBlobBytes, this.m_metrics.ReadBlobBytes));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBEffectiveReadBlobBytes, this.m_metrics.EffectiveReadBlobBytes));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBWrittenBlobs, this.m_metrics.WrittenBlobs));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBWrittenBlobBytes, this.m_metrics.WrittenBlobBytes));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBEffectiveWrittenBlobBytes, this.m_metrics.EffectiveWrittenBlobBytes));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBDeletedBlobs, this.m_metrics.DeletedBlobs));
				}
				return list;
			}
		}

		// Token: 0x0400D7B8 RID: 55224
		private HostBlobStoreMetrics m_metrics;
	}
}
