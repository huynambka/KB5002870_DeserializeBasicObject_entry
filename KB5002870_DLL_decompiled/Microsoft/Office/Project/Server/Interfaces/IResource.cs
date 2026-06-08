using System;
using System.Data;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Resource/", Name = "Resource")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IResource
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourcesResponse")]
	ResourceDataSet ReadResources(string xmlFilter, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceAvailabilityForGrid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceAvailabilityForGridResponse")]
	DataSet ReadResourceAvailabilityForGrid(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceAssignments", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceAssignmentsResponse")]
	ResourceAssignmentDataSet ReadResourceAssignments(string filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/GetResourceUids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/GetResourceUidsResponse")]
	Guid[] GetResourceUids(int[] resIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/CreateResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/CreateResourcesResponse")]
	ResourceDataSet CreateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/UpdateResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/UpdateResourcesResponse")]
	ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/DeleteResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/DeleteResourcesResponse")]
	void DeleteResources(Guid[] arrayRes, string deletionComment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/CheckOutResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/CheckOutResourcesResponse")]
	void CheckOutResources(Guid[] array);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/CheckInResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/CheckInResourcesResponse")]
	void CheckInResources(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadUserList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadUserListResponse")]
	ResourceDataSet ReadUserList(ResourceActiveFilter filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceListByDepartment", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceListByDepartmentResponse")]
	ResourceDataSet ReadResourceListByDepartment(Guid? departmentUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/GetCurrentUserUid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/GetCurrentUserUidResponse")]
	Guid GetCurrentUserUid();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceAuthorization", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceAuthorizationResponse")]
	ResourceAuthorizationDataSet ReadResourceAuthorization(Guid resourceUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceResponse")]
	ResourceDataSet ReadResource(Guid resourceUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/SetResourceAuthorization", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/SetResourceAuthorizationResponse")]
	void SetResourceAuthorization(ResourceAuthorizationDataSet users);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ActivateResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ActivateResourcesResponse")]
	void ActivateResources(Guid[] resourceGuids, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/DeactivateResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/DeactivateResourcesResponse")]
	void DeactivateResources(Guid[] resourceGuids, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceAvailability", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadResourceAvailabilityResponse")]
	DataSet ReadResourceAvailability(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadDelegation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadDelegationResponse")]
	UserDelegationDataSet ReadDelegation(Guid delegationUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadDelegations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/ReadDelegationsResponse")]
	UserDelegationDataSet ReadDelegations(UserDelegationConsts.DelegationFilter filter, Guid resUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/DeleteDelegations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/DeleteDelegationsResponse")]
	void DeleteDelegations(Guid[] delegationsUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/UpdateDelegations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/UpdateDelegationsResponse")]
	void UpdateDelegations(UserDelegationDataSet ds);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Resource/CreateDelegations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Resource/CreateDelegationsResponse")]
	void CreateDelegations(UserDelegationDataSet ds);
}
