using System;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
[SPDiagnosticsDataServiceBehavior]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDiagnosticsDataService : IDiagnosticsDataservice
{
	public SPMonitoredScopeData[] GetScopes(string correlationId)
	{
		try
		{
			return SPDiagnosticsDataServiceImpl.Local.GetScopes(correlationId);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
		return null;
	}

	[OperationBehavior(Impersonation = ImpersonationOption.Allowed)]
	public SPMonitoredScopeData GetScope(string correlationId, string scopeId)
	{
		try
		{
			return SPDiagnosticsDataServiceImpl.Local.GetScope(correlationId, scopeId);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
		return null;
	}

	public SPMonitoredScopeData[] GetMyScopes(DateTime startTimeUtc)
	{
		try
		{
			if (startTimeUtc == DateTime.MinValue)
			{
				startTimeUtc = DateTime.UtcNow.AddSeconds(-10.0);
			}
			return SPDiagnosticsDataServiceImpl.Local.GetMyScopes(startTimeUtc);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
		return null;
	}

	public SPDiagnosticsData[] GetDiagnosticsData(string correlationId, bool executionplanAsLink)
	{
		try
		{
			return SPDiagnosticsDataServiceImpl.Local.GetDiagnosticsData(correlationId, executionplanAsLink);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
		return null;
	}

	public SPDiagnosticsData[] GetDiagnosticsData(string correlationId, string name)
	{
		try
		{
			return SPDiagnosticsDataServiceImpl.Local.GetDiagnosticsData(correlationId, name);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
		return null;
	}

	public object GetAggregatedDiagnosticsData(string correlationId, string name)
	{
		try
		{
			return SPDiagnosticsDataServiceImpl.Local.GetAggregatedDiagnosticsData(correlationId, name);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
		return null;
	}

	public SPDiagnosticsData[] GetDiagnosticsData(string correlationId, string scopeId, string name)
	{
		try
		{
			return SPDiagnosticsDataServiceImpl.Local.GetDiagnosticsData(correlationId, scopeId, name);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
		return null;
	}

	public void PutScopes(SPMonitoredScopeData[] scopes)
	{
		try
		{
			SPDiagnosticsDataServiceImpl.Local.PutScopes(scopes);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
	}

	public void PutDiagnosticsData(SPDiagnosticsData[] data)
	{
		try
		{
			SPDiagnosticsDataServiceImpl.Local.PutDiagnosticsData(data);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
	}

	public ULSLogEntry[] GetULSLog(string correlationId, DateTime startTime, int maxEntries, int forwardScanMinutes)
	{
		try
		{
			return SPDiagnosticsDataServiceImpl.Local.GetULSLog(correlationId, startTime, maxEntries, forwardScanMinutes);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
		return null;
	}

	public Guid GetMyCorrelationId()
	{
		try
		{
			return SPDiagnosticsDataServiceImpl.Local.GetMyCorrelationId();
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
		return Guid.Empty;
	}

	public void SetMyCorrelationId(Guid correlationId)
	{
		try
		{
			SPDiagnosticsDataServiceImpl.Local.SetMyCorrelationId(correlationId);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
	}

	public Stream GetDiagnosticsDataAsFile(string correlationId, string name, string fileName)
	{
		try
		{
			return SPDiagnosticsDataServiceImpl.Local.GetDiagnosticsDataAsFile(correlationId, name, fileName);
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetException(HttpStatusCode.BadRequest, ex);
		}
		return null;
	}
}
