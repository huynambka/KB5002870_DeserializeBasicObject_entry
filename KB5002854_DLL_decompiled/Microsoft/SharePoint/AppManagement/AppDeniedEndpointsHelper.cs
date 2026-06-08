using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppManagement;

internal class AppDeniedEndpointsHelper
{
	private List<string> m_appDeniedEndpoints;

	public AppDeniedEndpointsHelper(List<string> appDeniedEndpoints)
	{
		if (appDeniedEndpoints == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1976156u, ULSCat.msoulscat_WSS_AppManagement, "appDeniedEndpoints", typeof(ArgumentNullException));
		}
		m_appDeniedEndpoints = appDeniedEndpoints;
	}

	public void Add(string endpoint)
	{
		if (string.IsNullOrEmpty(endpoint))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1976157u, ULSCat.msoulscat_WSS_AppManagement, "endpoint", typeof(ArgumentNullException));
		}
		string endpointFormatted = null;
		if (!Find(endpoint, out endpointFormatted))
		{
			m_appDeniedEndpoints.Add(endpointFormatted);
			ULS.SendTraceTag(1976158u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Added app denied endpoint {0}", endpointFormatted);
		}
	}

	public void Remove(string endpoint)
	{
		if (string.IsNullOrEmpty(endpoint))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1976159u, ULSCat.msoulscat_WSS_AppManagement, "endpoint", typeof(ArgumentNullException));
		}
		string endpointFormatted = null;
		if (Find(endpoint, out endpointFormatted))
		{
			m_appDeniedEndpoints.Remove(endpointFormatted);
			ULS.SendTraceTag(1976160u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Removed app denied endpoint {0}", endpointFormatted);
		}
	}

	public bool Contains(string endpoint)
	{
		if (string.IsNullOrEmpty(endpoint))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1976161u, ULSCat.msoulscat_WSS_AppManagement, "endpoint", typeof(ArgumentNullException));
		}
		string endpointFormatted = null;
		return Find(endpoint, out endpointFormatted);
	}

	public void Clear()
	{
		m_appDeniedEndpoints.Clear();
		ULS.SendTraceTag(1976162u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "All app denied endpoints have been removed.");
	}

	public List<string> Copy()
	{
		List<string> list = new List<string>();
		foreach (string appDeniedEndpoint in m_appDeniedEndpoints)
		{
			list.Add(appDeniedEndpoint);
		}
		return list;
	}

	private bool Find(string endpoint, out string endpointFormatted)
	{
		endpointFormatted = endpoint.ToUpperInvariant();
		foreach (string appDeniedEndpoint in m_appDeniedEndpoints)
		{
			if (string.Compare(appDeniedEndpoint, endpointFormatted, StringComparison.Ordinal) == 0)
			{
				return true;
			}
		}
		return false;
	}
}
