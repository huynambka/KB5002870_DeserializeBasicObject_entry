using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Cobalt.AllMetrics;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class HostBlobDataCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
{
	private HostBlobStoreMetrics m_metrics;

	public virtual string Name => "Host Blob Store Metrics";

	public virtual object Value => m_metrics;

	public string ValueFieldName => "HostBlobDataCount";

	public string Description => "Cobalt Host Blob Store metrics";

	public bool ValueIsExcessive => false;

	public string Namespace => "HostBlobStore";

	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			IList<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			if (m_metrics != null)
			{
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBChangeQueriedBlobs, m_metrics.ChangeQueriedBlobs));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBChangeQueriedBlobBytes, m_metrics.ChangeQueriedBlobBytes));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBReadBlobs, m_metrics.ReadBlobsFound));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBReadBlobBytes, m_metrics.ReadBlobBytes));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBEffectiveReadBlobBytes, m_metrics.EffectiveReadBlobBytes));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBWrittenBlobs, m_metrics.WrittenBlobs));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBWrittenBlobBytes, m_metrics.WrittenBlobBytes));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBEffectiveWrittenBlobBytes, m_metrics.EffectiveWrittenBlobBytes));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.HBDeletedBlobs, m_metrics.DeletedBlobs));
			}
			return list;
		}
	}

	public string RenderValueForWeb()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<table>");
		foreach (KeyValuePair<string, object> nameValuePair in NameValuePairs)
		{
			stringBuilder.AppendFormat("<tr><td>{0}</td><td>{1}</td></tr>", nameValuePair.Key, nameValuePair.Value);
		}
		stringBuilder.Append("</table>");
		return stringBuilder.ToString();
	}

	public void AddMetrics(HostBlobStoreMetrics newMetrics)
	{
		if (m_metrics == null)
		{
			m_metrics = newMetrics;
		}
		else
		{
			m_metrics.AddFrom(newMetrics);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}
}
