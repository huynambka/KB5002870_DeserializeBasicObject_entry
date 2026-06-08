using System;
using System.IO;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IDiagnosticsDataservice
{
	[OperationContract]
	[WebGet(UriTemplate = "{CorrelationId}/Scopes", ResponseFormat = WebMessageFormat.Json)]
	SPMonitoredScopeData[] GetScopes(string correlationId);

	[OperationContract]
	[WebGet(UriTemplate = "{CorrelationId}/{ScopeId}/Scopes", ResponseFormat = WebMessageFormat.Json)]
	SPMonitoredScopeData GetScope(string correlationId, string scopeId);

	[OperationContract]
	[WebGet(UriTemplate = "My/Scopes?startTimeUtc={startTimeUtc}", ResponseFormat = WebMessageFormat.Json)]
	SPMonitoredScopeData[] GetMyScopes(DateTime startTimeUtc);

	[OperationContract]
	[WebGet(UriTemplate = "{CorrelationId}/Data?executionplanAsLink={executionplanAsLink}", ResponseFormat = WebMessageFormat.Json)]
	SPDiagnosticsData[] GetDiagnosticsData(string correlationId, bool executionplanAsLink);

	[OperationContract(Name = "GetDiagnosticsDataInCorrelation")]
	[WebGet(UriTemplate = "{CorrelationId}/{Name}/Data", ResponseFormat = WebMessageFormat.Json)]
	SPDiagnosticsData[] GetDiagnosticsData(string correlationId, string name);

	[OperationContract]
	[ServiceKnownType(typeof(double))]
	[ServiceKnownType(typeof(long))]
	[WebGet(UriTemplate = "{CorrelationId}/{Name}/Aggregate", ResponseFormat = WebMessageFormat.Json)]
	object GetAggregatedDiagnosticsData(string correlationId, string name);

	[OperationContract(Name = "GetDiagnosticsDataInScope")]
	[WebGet(UriTemplate = "{CorrelationId}/{ScopeId}/{Name}/Data", ResponseFormat = WebMessageFormat.Json)]
	SPDiagnosticsData[] GetDiagnosticsData(string correlationId, string scopeId, string name);

	[OperationContract]
	[WebInvoke(UriTemplate = "Scopes", Method = "PUT", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	void PutScopes(SPMonitoredScopeData[] scopes);

	[OperationContract]
	[WebInvoke(UriTemplate = "Data", Method = "PUT", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	void PutDiagnosticsData(SPDiagnosticsData[] scopes);

	[OperationContract]
	[WebGet(UriTemplate = "{CorrelationId}/ULS?startTimeUtc={startTimeUtc}&maxEntries={maxEntries}&forwardScanMinutes={forwardScanMinutes}", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	ULSLogEntry[] GetULSLog(string correlationId, DateTime startTimeUtc, int maxEntries, int forwardScanMinutes);

	[OperationContract]
	[WebInvoke(UriTemplate = "My/CorrelationId", Method = "GET", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	Guid GetMyCorrelationId();

	[OperationContract]
	[WebInvoke(UriTemplate = "My/CorrelationId", Method = "POST", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	void SetMyCorrelationId(Guid correlationId);

	[OperationContract(Name = "GetDiagnosticsDataInCorrelationAsFile")]
	[WebGet(UriTemplate = "{CorrelationId}/{Name}/file?fileName={fileName}")]
	Stream GetDiagnosticsDataAsFile(string correlationId, string name, string fileName);
}
