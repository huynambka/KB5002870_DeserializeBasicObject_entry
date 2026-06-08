using System;
using System.IO;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200198E RID: 6542
	[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IDiagnosticsDataservice
	{
		// Token: 0x0601088B RID: 67723
		[OperationContract]
		[WebGet(UriTemplate = "{CorrelationId}/Scopes", ResponseFormat = WebMessageFormat.Json)]
		SPMonitoredScopeData[] GetScopes(string correlationId);

		// Token: 0x0601088C RID: 67724
		[OperationContract]
		[WebGet(UriTemplate = "{CorrelationId}/{ScopeId}/Scopes", ResponseFormat = WebMessageFormat.Json)]
		SPMonitoredScopeData GetScope(string correlationId, string scopeId);

		// Token: 0x0601088D RID: 67725
		[WebGet(UriTemplate = "My/Scopes?startTimeUtc={startTimeUtc}", ResponseFormat = WebMessageFormat.Json)]
		[OperationContract]
		SPMonitoredScopeData[] GetMyScopes(DateTime startTimeUtc);

		// Token: 0x0601088E RID: 67726
		[WebGet(UriTemplate = "{CorrelationId}/Data?executionplanAsLink={executionplanAsLink}", ResponseFormat = WebMessageFormat.Json)]
		[OperationContract]
		SPDiagnosticsData[] GetDiagnosticsData(string correlationId, bool executionplanAsLink);

		// Token: 0x0601088F RID: 67727
		[WebGet(UriTemplate = "{CorrelationId}/{Name}/Data", ResponseFormat = WebMessageFormat.Json)]
		[OperationContract(Name = "GetDiagnosticsDataInCorrelation")]
		SPDiagnosticsData[] GetDiagnosticsData(string correlationId, string name);

		// Token: 0x06010890 RID: 67728
		[ServiceKnownType(typeof(double))]
		[WebGet(UriTemplate = "{CorrelationId}/{Name}/Aggregate", ResponseFormat = WebMessageFormat.Json)]
		[OperationContract]
		[ServiceKnownType(typeof(long))]
		object GetAggregatedDiagnosticsData(string correlationId, string name);

		// Token: 0x06010891 RID: 67729
		[OperationContract(Name = "GetDiagnosticsDataInScope")]
		[WebGet(UriTemplate = "{CorrelationId}/{ScopeId}/{Name}/Data", ResponseFormat = WebMessageFormat.Json)]
		SPDiagnosticsData[] GetDiagnosticsData(string correlationId, string scopeId, string name);

		// Token: 0x06010892 RID: 67730
		[OperationContract]
		[WebInvoke(UriTemplate = "Scopes", Method = "PUT", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
		void PutScopes(SPMonitoredScopeData[] scopes);

		// Token: 0x06010893 RID: 67731
		[OperationContract]
		[WebInvoke(UriTemplate = "Data", Method = "PUT", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
		void PutDiagnosticsData(SPDiagnosticsData[] scopes);

		// Token: 0x06010894 RID: 67732
		[WebGet(UriTemplate = "{CorrelationId}/ULS?startTimeUtc={startTimeUtc}&maxEntries={maxEntries}&forwardScanMinutes={forwardScanMinutes}", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
		[OperationContract]
		ULSLogEntry[] GetULSLog(string correlationId, DateTime startTimeUtc, int maxEntries, int forwardScanMinutes);

		// Token: 0x06010895 RID: 67733
		[OperationContract]
		[WebInvoke(UriTemplate = "My/CorrelationId", Method = "GET", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
		Guid GetMyCorrelationId();

		// Token: 0x06010896 RID: 67734
		[OperationContract]
		[WebInvoke(UriTemplate = "My/CorrelationId", Method = "POST", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
		void SetMyCorrelationId(Guid correlationId);

		// Token: 0x06010897 RID: 67735
		[OperationContract(Name = "GetDiagnosticsDataInCorrelationAsFile")]
		[WebGet(UriTemplate = "{CorrelationId}/{Name}/file?fileName={fileName}")]
		Stream GetDiagnosticsDataAsFile(string correlationId, string name, string fileName);
	}
}
