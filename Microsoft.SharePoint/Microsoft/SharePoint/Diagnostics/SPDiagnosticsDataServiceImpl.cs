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

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02001990 RID: 6544
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDiagnosticsDataServiceImpl
	{
		// Token: 0x17005235 RID: 21045
		// (get) Token: 0x060108A6 RID: 67750 RVA: 0x0065852C File Offset: 0x0065672C
		public static SPDiagnosticsDataServiceImpl Local
		{
			get
			{
				return SPDiagnosticsDataServiceImpl.s_Local;
			}
		}

		// Token: 0x060108A7 RID: 67751 RVA: 0x00658534 File Offset: 0x00656734
		private static bool IsServiceDisabled()
		{
			SPDeveloperDashboardSettings developerDashboardSettings = SPWebService.ContentService.DeveloperDashboardSettings;
			SPDeveloperDashboardLevel displayLevel = developerDashboardSettings.DisplayLevel;
			return !DeveloperDashboard.IsCurrentUserAlwaysOnUser(developerDashboardSettings) && SPDeveloperDashboardLevel.Off == displayLevel;
		}

		// Token: 0x060108A8 RID: 67752 RVA: 0x00658561 File Offset: 0x00656761
		private static bool CanGetUlsLog(string correlationId)
		{
			return !SPGlobal.IsSPO && (!SPDiagnosticsDataServiceImpl.IsServiceDisabled() || CorrelationId.IsDebugCorrelationId(new Guid(correlationId)));
		}

		// Token: 0x17005236 RID: 21046
		// (get) Token: 0x060108A9 RID: 67753 RVA: 0x006585A8 File Offset: 0x006567A8
		public SPDiagnosticDataStore Store
		{
			get
			{
				if (this.m_Store == null)
				{
					lock (this.m_SyncLock)
					{
						SecurityContext.RunAsProcess(delegate
						{
							SPDiagnosticsMetricsProvider local = SPDiagnosticsMetricsProvider.Local;
							if (local != null)
							{
								this.m_Store = local.DataStore;
							}
						});
					}
				}
				return this.m_Store;
			}
		}

		// Token: 0x060108AA RID: 67754 RVA: 0x00658608 File Offset: 0x00656808
		private SPDiagnosticsDataServiceImpl()
		{
		}

		// Token: 0x060108AB RID: 67755 RVA: 0x0065861C File Offset: 0x0065681C
		public SPMonitoredScopeData[] GetScopes(string correlationIdPath)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return null;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, "AccessDenied");
				return null;
			}
			WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
			if (this.Store != null && this.Store.IsReady)
			{
				Guid empty = Guid.Empty;
				if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out empty))
				{
					IList<SPMonitoredScopeData> list = this.Store.Get(empty);
					return SPDiagnosticsDataServiceImpl.ConvertIListToArray<SPMonitoredScopeData>(list);
				}
			}
			else
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, "Store hasn't been provisioned");
			}
			return null;
		}

		// Token: 0x060108AC RID: 67756 RVA: 0x006586B8 File Offset: 0x006568B8
		public SPMonitoredScopeData GetScope(string correlationIdPath, string scopeIdPath)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return null;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated", new object[0]));
				return null;
			}
			WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
			if (this.Store != null && this.Store.IsReady)
			{
				Guid guid;
				long num;
				if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out guid) && ServiceErrorProcessingUtil.VerifyPathSegmentIsLong(scopeIdPath, out num))
				{
					return this.Store.Get(guid, num);
				}
			}
			else
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, SPResource.GetString("StoreNotProvisioned", new object[0]));
			}
			return null;
		}

		// Token: 0x060108AD RID: 67757 RVA: 0x00658768 File Offset: 0x00656968
		public SPMonitoredScopeData[] GetMyScopes(DateTime startInUTC)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return null;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated", new object[0]));
				return null;
			}
			WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
			if (this.Store != null && this.Store.IsReady)
			{
				string currentUserName = SPCurrentUsernameMonitor.GetCurrentUserName();
				if (!string.IsNullOrEmpty(currentUserName))
				{
					SPRequestUsageMonitoredScope.LogDevDashboardUser(currentUserName);
				}
				return SPDiagnosticsDataServiceImpl.ConvertIListToArray<SPMonitoredScopeData>(this.Store.Get(currentUserName, startInUTC));
			}
			ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, "Store hasn't been provisioned");
			return new SPMonitoredScopeData[0];
		}

		// Token: 0x060108AE RID: 67758 RVA: 0x00658818 File Offset: 0x00656A18
		public SPDiagnosticsData[] GetDiagnosticsData(string correlationIdPath, bool executionplanAsLink)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return null;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString(CultureInfo.CurrentCulture, "UserNeedAuthenticated", new object[0]));
				return null;
			}
			WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
			if (this.Store != null && this.Store.IsReady)
			{
				Guid guid;
				if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out guid))
				{
					IList<SPDiagnosticsData> data = this.Store.GetData(guid);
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
						foreach (SPDiagnosticsData spdiagnosticsData in data)
						{
							if (spdiagnosticsData.Name.IndexOf("ExecutionPlan", StringComparison.OrdinalIgnoreCase) >= 0 && !string.IsNullOrEmpty(text))
							{
								string text2 = spdiagnosticsData.Name;
								int num2 = 0;
								if (dictionary.ContainsKey(spdiagnosticsData.Name))
								{
									num2 = dictionary[spdiagnosticsData.Name];
								}
								text2 = string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[] { text2, num2 });
								dictionary[text2] = num2 + 1;
								spdiagnosticsData.Value = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}/file", new object[] { text, correlationIdPath, text2 });
							}
						}
					}
					return SPDiagnosticsDataServiceImpl.ConvertIListToArray<SPDiagnosticsData>(data);
				}
			}
			else
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, "Store hasn't been provisioned");
			}
			return new SPDiagnosticsData[0];
		}

		// Token: 0x060108AF RID: 67759 RVA: 0x00658A10 File Offset: 0x00656C10
		public SPDiagnosticsData[] GetDiagnosticsData(string correlationIdPath, string name)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return null;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated", new object[0]));
				return null;
			}
			WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
			if (this.Store != null && this.Store.IsReady)
			{
				Guid guid;
				if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out guid))
				{
					return SPDiagnosticsDataServiceImpl.ConvertIListToArray<SPDiagnosticsData>(this.Store.GetData(guid, name));
				}
			}
			else
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, "Store hasn't been provisioned");
			}
			return new SPDiagnosticsData[0];
		}

		// Token: 0x060108B0 RID: 67760 RVA: 0x00658AB4 File Offset: 0x00656CB4
		public object GetAggregatedDiagnosticsData(string correlationIdPath, string name)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return null;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated", new object[0]));
				return null;
			}
			WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
			if (this.Store != null && this.Store.IsReady)
			{
				Guid guid;
				if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out guid))
				{
					return this.Store.GetAggregatedData(guid, name);
				}
			}
			else
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, SPResource.GetString("StoreNotProvisioned", new object[0]));
			}
			return null;
		}

		// Token: 0x060108B1 RID: 67761 RVA: 0x00658B58 File Offset: 0x00656D58
		public SPDiagnosticsData[] GetDiagnosticsData(string correlationIdPath, string scopeIdPath, string name)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return null;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated", new object[0]));
				return null;
			}
			WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
			if (this.Store != null && this.Store.IsReady)
			{
				Guid empty = Guid.Empty;
				long num;
				if (ServiceErrorProcessingUtil.VerifyPathSegmentIsGuid(correlationIdPath, out empty) && ServiceErrorProcessingUtil.VerifyPathSegmentIsLong(scopeIdPath, out num))
				{
					return SPDiagnosticsDataServiceImpl.ConvertIListToArray<SPDiagnosticsData>(this.Store.GetData(empty, num, name));
				}
			}
			else
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.InternalServerError, "Store hasn't been provisioned");
			}
			return new SPDiagnosticsData[0];
		}

		// Token: 0x060108B2 RID: 67762 RVA: 0x00658C0C File Offset: 0x00656E0C
		public void PutScopes(SPMonitoredScopeData[] scopes)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated", new object[0]));
			}
			if (this.Store != null)
			{
				try
				{
					foreach (SPMonitoredScopeData spmonitoredScopeData in scopes)
					{
						if (spmonitoredScopeData.ParentId == 0L)
						{
							spmonitoredScopeData.ParentId = -1L;
						}
						byte[] array = Guid.NewGuid().ToByteArray();
						spmonitoredScopeData.Id = (Convert.ToInt64(array[0]) << 56) + (Convert.ToInt64(array[1]) << 48) + (Convert.ToInt64(array[2]) << 40) + (Convert.ToInt64(array[3]) << 32) + (Convert.ToInt64(array[4]) << 24);
						spmonitoredScopeData.Id &= long.MaxValue;
						if (spmonitoredScopeData.Children != null)
						{
							SPThreadContext.Set("CurrentAssignedScopeId", spmonitoredScopeData.Id);
							foreach (SPMonitoredScopeData spmonitoredScopeData2 in spmonitoredScopeData.Children)
							{
								spmonitoredScopeData2.ParentId = spmonitoredScopeData.Id;
								SPDiagnosticsDataServiceImpl.AssignIdsForScope(spmonitoredScopeData2);
							}
						}
					}
					this.Store.Add(new List<SPMonitoredScopeData>(scopes));
				}
				catch (Exception ex)
				{
					ServiceErrorProcessingUtil.SetError(HttpStatusCode.BadRequest, ex.Message);
				}
			}
		}

		// Token: 0x060108B3 RID: 67763 RVA: 0x00658DA8 File Offset: 0x00656FA8
		public void PutDiagnosticsData(SPDiagnosticsData[] data)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated", new object[0]));
			}
			if (this.Store != null)
			{
				try
				{
					this.Store.Add(new List<SPDiagnosticsData>(data));
				}
				catch (Exception ex)
				{
					ServiceErrorProcessingUtil.SetError(HttpStatusCode.BadRequest, ex.Message);
				}
			}
		}

		// Token: 0x060108B4 RID: 67764 RVA: 0x00658E54 File Offset: 0x00657054
		public ULSLogEntry[] GetULSLog(string correlationIdPath, DateTime startTime, int maxEntries, int forwardScanMinutes)
		{
			if (!SPDiagnosticsDataServiceImpl.CanGetUlsLog(correlationIdPath))
			{
				return null;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString("UserNeedAuthenticated", new object[0]));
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
						foreach (LogFileEntry logFileEntry in entries)
						{
							ULSLogEntry ulslogEntry = new ULSLogEntry();
							ulslogEntry.Area = logFileEntry.Area;
							ulslogEntry.Category = logFileEntry.Category;
							ulslogEntry.Correlation = logFileEntry.Correlation;
							ulslogEntry.EventID = logFileEntry.EventID;
							ulslogEntry.Level = logFileEntry.Level;
							ulslogEntry.Message = logFileEntry.Message;
							ulslogEntry.Process = logFileEntry.Process;
							ulslogEntry.ThreadID = logFileEntry.ThreadID;
							ulslogEntry.Timestamp = logFileEntry.Timestamp;
							array[num++] = ulslogEntry;
						}
					}
				}
			}
			return array;
		}

		// Token: 0x060108B5 RID: 67765 RVA: 0x006590A0 File Offset: 0x006572A0
		public Guid GetMyCorrelationId()
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return Guid.Empty;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString(CultureInfo.CurrentCulture, "UserNeedAuthenticated", new object[0]));
				return Guid.Empty;
			}
			WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
			string currentUserName = SPCurrentUsernameMonitor.GetCurrentUserName();
			Guid guid;
			if (!string.IsNullOrEmpty(currentUserName) && SPRequestUsageMonitoredScope.TryGetUserSpecificCorrelationId(currentUserName, out guid))
			{
				return guid;
			}
			return Guid.Empty;
		}

		// Token: 0x060108B6 RID: 67766 RVA: 0x00659128 File Offset: 0x00657328
		public void SetMyCorrelationId(Guid correlationId)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return;
			}
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				ServiceErrorProcessingUtil.SetError(HttpStatusCode.Unauthorized, SPResource.GetString(CultureInfo.CurrentCulture, "UserNeedAuthenticated", new object[0]));
				return;
			}
			string currentUserName = SPCurrentUsernameMonitor.GetCurrentUserName();
			if (!string.IsNullOrEmpty(currentUserName))
			{
				SPRequestUsageMonitoredScope.SetUserSpecificCorrelationid(currentUserName, correlationId, true);
			}
		}

		// Token: 0x060108B7 RID: 67767 RVA: 0x00659180 File Offset: 0x00657380
		public Stream GetDiagnosticsDataAsFile(string correlationId, string name, string fileName)
		{
			if (SPDiagnosticsDataServiceImpl.IsServiceDisabled())
			{
				return null;
			}
			SPDiagnosticsData[] diagnosticsData = this.GetDiagnosticsData(correlationId, name);
			WebOperationContext.Current.OutgoingResponse.ContentType = "application/octet-stream";
			string text = "attachment;";
			if (!string.IsNullOrEmpty(fileName))
			{
				text += string.Format(CultureInfo.InvariantCulture, "filename={0}", new object[] { fileName });
			}
			WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control", "no-cache");
			WebOperationContext.Current.OutgoingResponse.Headers.Add("Content-Disposition", text);
			MemoryStream memoryStream = null;
			if (diagnosticsData.Length > 0)
			{
				string text2 = diagnosticsData[0].Value.ToString();
				Encoding unicode = Encoding.Unicode;
				if (!string.IsNullOrEmpty(fileName) && fileName.EndsWith(".sqlplan", StringComparison.OrdinalIgnoreCase))
				{
					text2 = unicode.GetString(unicode.GetPreamble()) + "<?xml version=\"1.0\" encoding=\"utf-16\"?>" + text2;
				}
				byte[] bytes = unicode.GetBytes(text2);
				memoryStream = new MemoryStream(bytes);
			}
			return memoryStream;
		}

		// Token: 0x060108B8 RID: 67768 RVA: 0x00659280 File Offset: 0x00657480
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

		// Token: 0x060108B9 RID: 67769 RVA: 0x006592C4 File Offset: 0x006574C4
		private static void AssignIdsForScope(SPMonitoredScopeData scope)
		{
			scope.Id = (long)SPThreadContext.Get("CurrentAssignedScopeId") + 1L;
			SPThreadContext.Set("CurrentAssignedScopeId", scope.Id);
			if (scope.Children != null)
			{
				foreach (SPMonitoredScopeData spmonitoredScopeData in scope.Children)
				{
					spmonitoredScopeData.ParentId = scope.Id;
					SPDiagnosticsDataServiceImpl.AssignIdsForScope(spmonitoredScopeData);
				}
			}
		}

		// Token: 0x0400A920 RID: 43296
		private static SPDiagnosticsDataServiceImpl s_Local = new SPDiagnosticsDataServiceImpl();

		// Token: 0x0400A921 RID: 43297
		private SPDiagnosticDataStore m_Store;

		// Token: 0x0400A922 RID: 43298
		private object m_SyncLock = new object();
	}
}
