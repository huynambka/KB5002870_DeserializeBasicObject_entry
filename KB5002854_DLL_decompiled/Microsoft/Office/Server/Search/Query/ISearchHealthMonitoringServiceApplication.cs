using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISearchHealthMonitoringServiceApplication
{
	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract(Name = "RecordUIQueryDone")]
	bool RecordUIQueryDoneEvent(UIQueryLatencyDataBuffer buffer);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract(Name = "RecordWebPartQueryDone")]
	bool RecordWebPartQueryDoneEvent(WebPartQueryLatencyDataBuffer buffer);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract(Name = "RecordOMQueryDone")]
	bool RecordOMQueryDoneEvent(OMQueryLatencyDataBuffer buffer);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract(Name = "RecordQueryError")]
	bool RecordQueryErrorEvent(QueryErrorDataBuffer buffer);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	QueryHealthMonitoringSettings GetQueryHealthMonitoringSettings(string component);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	Dictionary<string, QueryHealthMonitoringSettings> GetQueryHealthMonitoringSettingsForComponents(string[] components);
}
