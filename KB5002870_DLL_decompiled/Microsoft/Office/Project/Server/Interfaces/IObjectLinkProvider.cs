using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/", Name = "ObjectLinkProvider")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IObjectLinkProvider
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadLinkedWebObjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadLinkedWebObjectsResponse")]
	ObjectLinkProviderDataSet ReadLinkedWebObjects(Guid objectUid, int filterWebObjectTypes);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadProjectLinkedWebObjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadProjectLinkedWebObjectsResponse")]
	ObjectLinkProviderDataSet ReadProjectLinkedWebObjects(Guid projectUid, int filterWebObjectTypes, bool includeTaskLinkedObjects);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadTaskLinkedWebObjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadTaskLinkedWebObjectsResponse")]
	ObjectLinkProviderDataSet ReadTaskLinkedWebObjects(Guid taskUid, int filterWebObjectTypes);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadSharePointItemLinkedWebObjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadSharePointItemLinkedWebObjectsResponse")]
	ObjectLinkProviderDataSet ReadSharePointItemLinkedWebObjects(int tpId, Guid sharePointListName, int filterWebObjectTypes);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadWebObject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadWebObjectResponse")]
	ObjectLinkProviderDataSet ReadWebObject(Guid webObjectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadProjectWebObject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadProjectWebObjectResponse")]
	ObjectLinkProviderDataSet ReadProjectWebObject(Guid projectUid, bool includeTaskObjects);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadTaskWebObject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadTaskWebObjectResponse")]
	ObjectLinkProviderDataSet ReadTaskWebObject(Guid taskUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadSharePointWebObject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadSharePointWebObjectResponse")]
	ObjectLinkProviderDataSet ReadSharePointWebObject(int tpId, Guid sharePointListName);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadObjectByDescription", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadObjectByDescriptionResponse")]
	ObjectLinkProviderDataSet ReadObjectByDescription(string description);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/CreateWebObjectLinksByGuid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/CreateWebObjectLinksByGuidResponse")]
	int CreateWebObjectLinksByGuid(Guid webObjectUid, Guid[] webObjectUidsToLinkTo, WebObjectLinkType[] linkTypes);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/CreateWebObjectLinks", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/CreateWebObjectLinksResponse")]
	int CreateWebObjectLinks(ObjectLinkProviderDataSet primaryDataSet, ObjectLinkProviderDataSet linkDataSet, WebObjectLinkType[] linkTypes);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadOrCreateWebObjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadOrCreateWebObjectsResponse")]
	void ReadOrCreateWebObjects(ref ObjectLinkProviderDataSet lookupDataSet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/DeleteWebObjectLink", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/DeleteWebObjectLinkResponse")]
	int DeleteWebObjectLink(Guid webObjectUid1, Guid webObjectUid2);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/DeleteProjectWebObjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/DeleteProjectWebObjectsResponse")]
	void DeleteProjectWebObjects(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/DeleteWebObject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/DeleteWebObjectResponse")]
	void DeleteWebObject(Guid webObjectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadObjectLinkType", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/ReadObjectLinkTypeResponse")]
	WebObjectLinkType ReadObjectLinkType(Guid object1, Guid object2);
}
