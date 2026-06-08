using System;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200198F RID: 6543
	[SPDiagnosticsDataServiceBehavior]
	[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiagnosticsDataService : IDiagnosticsDataservice
	{
		// Token: 0x06010898 RID: 67736 RVA: 0x006581DC File Offset: 0x006563DC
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

		// Token: 0x06010899 RID: 67737 RVA: 0x00658218 File Offset: 0x00656418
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

		// Token: 0x0601089A RID: 67738 RVA: 0x00658258 File Offset: 0x00656458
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

		// Token: 0x0601089B RID: 67739 RVA: 0x006582BC File Offset: 0x006564BC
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

		// Token: 0x0601089C RID: 67740 RVA: 0x006582FC File Offset: 0x006564FC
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

		// Token: 0x0601089D RID: 67741 RVA: 0x0065833C File Offset: 0x0065653C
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

		// Token: 0x0601089E RID: 67742 RVA: 0x0065837C File Offset: 0x0065657C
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

		// Token: 0x0601089F RID: 67743 RVA: 0x006583BC File Offset: 0x006565BC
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

		// Token: 0x060108A0 RID: 67744 RVA: 0x006583F4 File Offset: 0x006565F4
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

		// Token: 0x060108A1 RID: 67745 RVA: 0x0065842C File Offset: 0x0065662C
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

		// Token: 0x060108A2 RID: 67746 RVA: 0x0065846C File Offset: 0x0065666C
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

		// Token: 0x060108A3 RID: 67747 RVA: 0x006584AC File Offset: 0x006566AC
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

		// Token: 0x060108A4 RID: 67748 RVA: 0x006584E4 File Offset: 0x006566E4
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
}
