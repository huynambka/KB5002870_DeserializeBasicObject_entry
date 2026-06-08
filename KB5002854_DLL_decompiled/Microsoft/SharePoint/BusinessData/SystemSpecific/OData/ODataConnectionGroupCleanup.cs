using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class ODataConnectionGroupCleanup
{
	private ConcurrentDictionary<string, ODataServicePoint> m_servicePointConnections = new ConcurrentDictionary<string, ODataServicePoint>();

	private static Lazy<ODataConnectionGroupCleanup> instance = new Lazy<ODataConnectionGroupCleanup>(() => new ODataConnectionGroupCleanup());

	public static ODataConnectionGroupCleanup Instance => instance.Value;

	internal void AddConnectionGroup(string connectionGroupName, ServicePoint servicePoint)
	{
		if (!string.IsNullOrEmpty(connectionGroupName) && servicePoint != null)
		{
			string originalString = servicePoint.Address.OriginalString;
			RemoveExpiredConnections();
			ODataServicePoint oDataServicePoint = null;
			if (!m_servicePointConnections.ContainsKey(originalString))
			{
				oDataServicePoint = new ODataServicePoint(new WeakReference(servicePoint));
				m_servicePointConnections[originalString] = oDataServicePoint;
			}
			else
			{
				oDataServicePoint = m_servicePointConnections[originalString];
			}
			oDataServicePoint.AddConnectionGroup(connectionGroupName);
			if (oDataServicePoint.IsConnectionLimitExceeded())
			{
				CleanupConnectionGroups();
			}
		}
	}

	private void RemoveExpiredConnections()
	{
		foreach (KeyValuePair<string, ODataServicePoint> servicePointConnection in m_servicePointConnections)
		{
			string key = servicePointConnection.Key;
			ODataServicePoint value = servicePointConnection.Value;
			if (value != null && !value.IsValid)
			{
				ODataServicePoint value2 = null;
				m_servicePointConnections.TryRemove(key, out value2);
			}
		}
	}

	private void CleanupConnectionGroups()
	{
		try
		{
			using (new SPMonitoredScope(true, "CleanupConnectionGroups - Cleaning Expired Connection Groups", TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
			{
				foreach (KeyValuePair<string, ODataServicePoint> servicePointConnection in m_servicePointConnections)
				{
					ODataServicePoint value = servicePointConnection.Value;
					ULS.SendTraceTag(2156187u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Removing idle connections for ServicePoint Address '{0}', Current connection count is '{1}'", servicePointConnection.Key, value.NrConnectionGroups);
					value.CleanupConnectionGroup();
					ULS.SendTraceTag(2156188u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Done removing idle connections for ServicePoint Address '{0}', Current connection count is '{1}'", servicePointConnection.Key, value.NrConnectionGroups);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2156189u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in executing the CleanupConnectionGroups : {0}", ex);
		}
	}
}
