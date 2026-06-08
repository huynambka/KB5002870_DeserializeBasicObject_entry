using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.ServiceModel.Web;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDiagnosticsDataServiceImpl
{
	private static SPDiagnosticsDataServiceImpl s_Local = new SPDiagnosticsDataServiceImpl();

	private SPDiagnosticDataStore m_Store;

	private object m_SyncLock = new object();

	public static SPDiagnosticsDataServiceImpl Local => s_Local;

	public SPDiagnosticDataStore Store
	{
		get
		{
			if (m_Store == null)
			{
				lock (m_SyncLock)
				{
					SecurityContext.RunAsProcess(delegate
					{
						SPDiagnosticsMetricsProvider local = SPDiagnosticsMetricsProvider.Local;
						if (local != null)
						{
							m_Store = local.DataStore;
						}
					});
				}
			}
			return m_Store;
		}
	}

	private static bool IsServiceDisabled()
	{
		SPDeveloperDashboardSettings developerDashboardSettings = SPWebService.ContentService.DeveloperDashboardSettings;
		SPDeveloperDashboardLevel displayLevel = developerDashboardSettings.DisplayLevel;
		if (!DeveloperDashboard.IsCurrentUserAlwaysOnUser(developerDashboardSettings))
		{
			return SPDeveloperDashboardLevel.Off == displayLevel;
		}
		return false;
	}

	private static bool CanGetUlsLog(string correlationId)
	{
		if (SPGlobal.IsSPO)
		{
			return false;
		}
		if (!IsServiceDisabled())
		{
			return true;
		}
		return CorrelationId.IsDebugCorrelationId(new Guid(correlationId));
	}

	private SPDiagnosticsDataServiceImpl()
	{
	}

	public SPMonitoredScopeData[] GetScopes(string correlationIdPath)
	{
		if (IsServiceDisabled())
		{
			return null;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, "AccessDenied");
			return null;
		}
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
		if (Store != null && Store.IsReady)
		{
			Guid value = Guid.Empty;
			if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out value))
			{
				IList<SPMonitoredScopeData> values = Store.Get(value);
				return ConvertIListToArray(values);
			}
		}
		else
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, "Store hasn't been provisioned");
		}
		return null;
	}

	public SPMonitoredScopeData GetScope(string correlationIdPath, string scopeIdPath)
	{
		if (IsServiceDisabled())
		{
			return null;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated"));
			return null;
		}
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
		if (Store != null && Store.IsReady)
		{
			if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out var value) && ServiceErrorProcessingUtil.VerifyPathSegmentIsLong(scopeIdPath, out var value2))
			{
				return Store.Get(value, value2);
			}
		}
		else
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, SPResource.GetString("StoreNotProvisioned"));
		}
		return null;
	}

	public SPMonitoredScopeData[] GetMyScopes(DateTime startInUTC)
	{
		if (IsServiceDisabled())
		{
			return null;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated"));
			return null;
		}
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
		if (Store != null && Store.IsReady)
		{
			string currentUserName = SPCurrentUsernameMonitor.GetCurrentUserName();
			if (!string.IsNullOrEmpty(currentUserName))
			{
				SPRequestUsageMonitoredScope.LogDevDashboardUser(currentUserName);
			}
			return ConvertIListToArray(Store.Get(currentUserName, startInUTC));
		}
		ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, "Store hasn't been provisioned");
		return new SPMonitoredScopeData[0];
	}

	public SPDiagnosticsData[] GetDiagnosticsData(string correlationIdPath, bool executionplanAsLink)
	{
		if (IsServiceDisabled())
		{
			return null;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString(CultureInfo.CurrentCulture, "UserNeedAuthenticated"));
			return null;
		}
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
		if (Store != null && Store.IsReady)
		{
			if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out var value))
			{
				IList<SPDiagnosticsData> data = Store.GetData(value);
				if (executionplanAsLink)
				{
					string text = string.Empty;
					if (HttpContext.Current != null)
					{
						string originalString = SPAlternateUrl.ContextUri.OriginalString;
						int num = originalString.IndexOf("diagnosticsdata.svc", StringComparison.OrdinalIgnoreCase);
						if (num > 0)
						{
							text = originalString.Substring(0, num + "diagnosticsdata.svc".Length);
						}
					}
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					foreach (SPDiagnosticsData item in data)
					{
						if (item.Name.IndexOf("ExecutionPlan", StringComparison.OrdinalIgnoreCase) >= 0 && !string.IsNullOrEmpty(text))
						{
							string name = item.Name;
							int num2 = 0;
							if (dictionary.ContainsKey(item.Name))
							{
								num2 = dictionary[item.Name];
							}
							name = string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[2] { name, num2 });
							dictionary[name] = num2 + 1;
							item.Value = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}/file", new object[3] { text, correlationIdPath, name });
						}
					}
				}
				return ConvertIListToArray(data);
			}
		}
		else
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, "Store hasn't been provisioned");
		}
		return new SPDiagnosticsData[0];
	}

	public SPDiagnosticsData[] GetDiagnosticsData(string correlationIdPath, string name)
	{
		if (IsServiceDisabled())
		{
			return null;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated"));
			return null;
		}
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
		if (Store != null && Store.IsReady)
		{
			if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out var value))
			{
				return ConvertIListToArray(Store.GetData(value, name));
			}
		}
		else
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, "Store hasn't been provisioned");
		}
		return new SPDiagnosticsData[0];
	}

	public object GetAggregatedDiagnosticsData(string correlationIdPath, string name)
	{
		if (IsServiceDisabled())
		{
			return null;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated"));
			return null;
		}
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
		if (Store != null && Store.IsReady)
		{
			if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out var value))
			{
				return Store.GetAggregatedData(value, name);
			}
		}
		else
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, SPResource.GetString("StoreNotProvisioned"));
		}
		return null;
	}

	public SPDiagnosticsData[] GetDiagnosticsData(string correlationIdPath, string scopeIdPath, string name)
	{
		if (IsServiceDisabled())
		{
			return null;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated"));
			return null;
		}
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
		if (Store != null && Store.IsReady)
		{
			Guid value = Guid.Empty;
			if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out value) && ServiceErrorProcessingUtil.VerifyPathSegmentIsLong(scopeIdPath, out var value2))
			{
				return ConvertIListToArray(Store.GetData(value, value2, name));
			}
		}
		else
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, "Store hasn't been provisioned");
		}
		return new SPDiagnosticsData[0];
	}

	public void PutScopes(SPMonitoredScopeData[] scopes)
	{
		if (IsServiceDisabled())
		{
			return;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated"));
		}
		if (Store == null)
		{
			return;
		}
		try
		{
			foreach (SPMonitoredScopeData sPMonitoredScopeData in scopes)
			{
				if (sPMonitoredScopeData.ParentId == 0)
				{
					sPMonitoredScopeData.ParentId = -1L;
				}
				byte[] array = Guid.NewGuid().ToByteArray();
				sPMonitoredScopeData.Id = (Convert.ToInt64(array[0]) << 56) + (Convert.ToInt64(array[1]) << 48) + (Convert.ToInt64(array[2]) << 40) + (Convert.ToInt64(array[3]) << 32) + (Convert.ToInt64(array[4]) << 24);
				sPMonitoredScopeData.Id &= long.MaxValue;
				if (sPMonitoredScopeData.Children == null)
				{
					continue;
				}
				SPThreadContext.Set("CurrentAssignedScopeId", sPMonitoredScopeData.Id);
				foreach (SPMonitoredScopeData child in sPMonitoredScopeData.Children)
				{
					child.ParentId = sPMonitoredScopeData.Id;
					AssignIdsForScope(child);
				}
			}
			Store.Add(new List<SPMonitoredScopeData>(scopes));
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.BadRequest, ex.Message);
		}
	}

	public void PutDiagnosticsData(SPDiagnosticsData[] data)
	{
		if (IsServiceDisabled())
		{
			return;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated"));
		}
		if (Store == null)
		{
			return;
		}
		try
		{
			Store.Add(new List<SPDiagnosticsData>(data));
		}
		catch (Exception ex)
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.BadRequest, ex.Message);
		}
	}

	public ULSLogEntry[] GetULSLog(string correlationIdPath, DateTime startTime, int maxEntries, int forwardScanMinutes)
	{
		if (!CanGetUlsLog(correlationIdPath))
		{
			return null;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated"));
		}
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
		ULSLogEntry[] array = new ULSLogEntry[0];
		using (new SPMonitoredScope("Retrieve ULS Log"))
		{
			Guid correlationId = Guid.Empty;
			if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out correlationId))
			{
				DateTime dateTime = new DateTime(startTime.Year, startTime.Month, startTime.Day, startTime.Hour, startTime.Minute, startTime.Second, startTime.Millisecond, DateTimeKind.Utc);
				maxEntries = ((maxEntries <= 0) ? 1000 : maxEntries);
				forwardScanMinutes = ((forwardScanMinutes <= 0) ? 5 : forwardScanMinutes);
				SPULSRetriever ulsRetriever = new SPULSRetriever(forwardScanMinutes, maxEntries, dateTime.ToLocalTime());
				IList<LogFileEntry> entries = null;
				SecurityContext.RunAsProcess(delegate
				{
					entries = ulsRetriever.GetULSEntries(correlationId);
				});
				if (entries != null)
				{
					array = new ULSLogEntry[entries.Count];
					int num = 0;
					foreach (LogFileEntry item in entries)
					{
						ULSLogEntry uLSLogEntry = new ULSLogEntry();
						uLSLogEntry.Area = item.Area;
						uLSLogEntry.Category = item.Category;
						uLSLogEntry.Correlation = item.Correlation;
						uLSLogEntry.EventID = item.EventID;
						uLSLogEntry.Level = item.Level;
						uLSLogEntry.Message = item.Message;
						uLSLogEntry.Process = item.Process;
						uLSLogEntry.ThreadID = item.ThreadID;
						uLSLogEntry.Timestamp = item.Timestamp;
						array[num++] = uLSLogEntry;
					}
				}
			}
		}
		return array;
	}

	public Guid GetMyCorrelationId()
	{
		if (IsServiceDisabled())
		{
			return Guid.Empty;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString(CultureInfo.CurrentCulture, "UserNeedAuthenticated"));
			return Guid.Empty;
		}
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
		string currentUserName = SPCurrentUsernameMonitor.GetCurrentUserName();
		if (!string.IsNullOrEmpty(currentUserName) && SPRequestUsageMonitoredScope.TryGetUserSpecificCorrelationId(currentUserName, out var correlationId))
		{
			return correlationId;
		}
		return Guid.Empty;
	}

	public void SetMyCorrelationId(Guid correlationId)
	{
		if (IsServiceDisabled())
		{
			return;
		}
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString(CultureInfo.CurrentCulture, "UserNeedAuthenticated"));
			return;
		}
		string currentUserName = SPCurrentUsernameMonitor.GetCurrentUserName();
		if (!string.IsNullOrEmpty(currentUserName))
		{
			SPRequestUsageMonitoredScope.SetUserSpecificCorrelationid(currentUserName, correlationId, enableDevDashboard: true);
		}
	}

	public Stream GetDiagnosticsDataAsFile(string correlationId, string name, string fileName)
	{
		if (IsServiceDisabled())
		{
			return null;
		}
		SPDiagnosticsData[] diagnosticsData = GetDiagnosticsData(correlationId, name);
		WebOperationContext.Current.OutgoingResponse.ContentType = "application/octet-stream";
		string text = "attachment;";
		if (!string.IsNullOrEmpty(fileName))
		{
			text += string.Format(CultureInfo.InvariantCulture, "filename={0}", new object[1] { fileName });
		}
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
		WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", text);
		MemoryStream result = null;
		if (diagnosticsData.Length > 0)
		{
			string text2 = diagnosticsData[0].Value.ToString();
			Encoding unicode = Encoding.Unicode;
			if (!string.IsNullOrEmpty(fileName) && fileName.EndsWith(".sqlplan", StringComparison.OrdinalIgnoreCase))
			{
				text2 = unicode.GetString(unicode.GetPreamble()) + "<?xml version=\"1.0\" encoding=\"utf-16\"?>" + text2;
			}
			byte[] bytes = unicode.GetBytes(text2);
			result = new MemoryStream(bytes);
		}
		return result;
	}

	private static T[] ConvertIListToArray<T>(IList<T> values)
	{
		if (values != null)
		{
			T[] array = new T[values.Count];
			for (int i = 0; i < values.Count; i++)
			{
				array[i] = values[i];
			}
			return array;
		}
		return new T[0];
	}

	private static void AssignIdsForScope(SPMonitoredScopeData scope)
	{
		scope.Id = (long)SPThreadContext.Get("CurrentAssignedScopeId") + 1;
		SPThreadContext.Set("CurrentAssignedScopeId", scope.Id);
		if (scope.Children == null)
		{
			return;
		}
		foreach (SPMonitoredScopeData child in scope.Children)
		{
			child.ParentId = scope.Id;
			AssignIdsForScope(child);
		}
	}
}
