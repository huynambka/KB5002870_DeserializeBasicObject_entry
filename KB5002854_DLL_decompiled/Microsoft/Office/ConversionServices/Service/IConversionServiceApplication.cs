using System;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.ConversionServices.Service.Messages;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.ConversionServices.Service;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/service")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IConversionServiceApplication
{
	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/ping", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/ping/response")]
	PingResponse Ping(PingRequest request);

	[FaultContract(typeof(ReadOnlyFault), Action = "http://schemas.microsoft.com/office/server/word/2009/08/readOnlyFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/cancelJob", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/cancelJob/response")]
	CancelJobResponse CancelJob(CancelJobRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response")]
	GetJobStatusResponse GetJobStatus(GetJobStatusRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus/response")]
	BatchGetSyncJobStatusResponse BatchGetSyncJobStatus(BatchGetSyncJobStatusRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob/response")]
	AddSyncJobResponse AddSyncJob(AddSyncJobRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob/response")]
	AddSyncStreamJobResponse AddSyncStreamJob(AddSyncStreamJobRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncStreamOutputBytes", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncStreamOutputBytes/response")]
	GetSyncStreamOutputBytesResponse GetSyncStreamOutputBytes(GetSyncStreamOutputBytesRequest request);

	[FaultContract(typeof(ReadOnlyFault), Action = "http://schemas.microsoft.com/office/server/word/2009/08/readOnlyFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/addJob", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/addJob/response")]
	AddJobResponse AddJob(AddJobRequest request);

	[FaultContract(typeof(ReadOnlyFault), Action = "http://schemas.microsoft.com/office/server/word/2009/08/readOnlyFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup/response")]
	AddGroupResponse AddGroup(AddGroupRequest request);

	[FaultContract(typeof(ReadOnlyFault), Action = "http://schemas.microsoft.com/office/server/word/2009/08/readOnlyFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/addItems", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup/response")]
	AddItemsResponse AddItems(AddItemsRequest request);

	[FaultContract(typeof(ReadOnlyFault), Action = "http://schemas.microsoft.com/office/server/word/2009/08/readOnlyFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/submitJob", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/submitJob/response")]
	SubmitJobResponse SubmitJob(SubmitJobRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs/response")]
	GetJobsResponse GetJobs(GetJobsRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups/response")]
	GetGroupsResponse GetGroups(GetGroupsRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/getItems", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/getItems/response")]
	GetItemsResponse GetItems(GetItemsRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/convertBatch", IsOneWay = true)]
	void ConvertBatch(ConvertBatchRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/getId", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/getId/response")]
	GetIdResponse GetId(GetIdRequest request);

	[OperationContract(Action = "http://schemas.microsoft.com/office/server/word/2009/08/getId", ReplyAction = "http://schemas.microsoft.com/office/server/word/2009/08/getId/response", AsyncPattern = true)]
	IAsyncResult BeginGetId(GetIdRequest request, AsyncCallback callback, object asyncState);

	GetIdResponse EndGetId(IAsyncResult asyncResult);
}
