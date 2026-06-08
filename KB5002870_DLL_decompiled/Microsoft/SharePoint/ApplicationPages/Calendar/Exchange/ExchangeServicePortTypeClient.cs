using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
internal class ExchangeServicePortTypeClient : ClientBase<ExchangeServicePortType>, ExchangeServicePortType
{
	public ExchangeServicePortTypeClient()
	{
	}

	public ExchangeServicePortTypeClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public ExchangeServicePortTypeClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ExchangeServicePortTypeClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ExchangeServicePortTypeClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	ResolveNamesResponse ExchangeServicePortType.ResolveNames(ResolveNamesRequest request)
	{
		return base.Channel.ResolveNames(request);
	}

	public ServerVersionInfo ResolveNames(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, ResolveNamesType ResolveNames1, out ResolveNamesResponseType ResolveNamesResponse1)
	{
		ResolveNamesRequest resolveNamesRequest = new ResolveNamesRequest();
		resolveNamesRequest.ExchangeImpersonation = ExchangeImpersonation;
		resolveNamesRequest.SerializedSecurityContext = SerializedSecurityContext;
		resolveNamesRequest.MailboxCulture = MailboxCulture;
		resolveNamesRequest.RequestServerVersion = RequestServerVersion;
		resolveNamesRequest.ResolveNames = ResolveNames1;
		ResolveNamesResponse resolveNamesResponse = ((ExchangeServicePortType)this).ResolveNames(resolveNamesRequest);
		ResolveNamesResponse1 = resolveNamesResponse.ResolveNamesResponse1;
		return resolveNamesResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	ExpandDLResponse ExchangeServicePortType.ExpandDL(ExpandDLRequest request)
	{
		return base.Channel.ExpandDL(request);
	}

	public ServerVersionInfo ExpandDL(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, ExpandDLType ExpandDL1, out ExpandDLResponseType ExpandDLResponse1)
	{
		ExpandDLRequest expandDLRequest = new ExpandDLRequest();
		expandDLRequest.ExchangeImpersonation = ExchangeImpersonation;
		expandDLRequest.SerializedSecurityContext = SerializedSecurityContext;
		expandDLRequest.MailboxCulture = MailboxCulture;
		expandDLRequest.RequestServerVersion = RequestServerVersion;
		expandDLRequest.ExpandDL = ExpandDL1;
		ExpandDLResponse expandDLResponse = ((ExchangeServicePortType)this).ExpandDL(expandDLRequest);
		ExpandDLResponse1 = expandDLResponse.ExpandDLResponse1;
		return expandDLResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	FindFolderResponse ExchangeServicePortType.FindFolder(FindFolderRequest request)
	{
		return base.Channel.FindFolder(request);
	}

	public ServerVersionInfo FindFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, FindFolderType FindFolder1, out FindFolderResponseType FindFolderResponse1)
	{
		FindFolderRequest findFolderRequest = new FindFolderRequest();
		findFolderRequest.ExchangeImpersonation = ExchangeImpersonation;
		findFolderRequest.SerializedSecurityContext = SerializedSecurityContext;
		findFolderRequest.MailboxCulture = MailboxCulture;
		findFolderRequest.RequestServerVersion = RequestServerVersion;
		findFolderRequest.FindFolder = FindFolder1;
		FindFolderResponse findFolderResponse = ((ExchangeServicePortType)this).FindFolder(findFolderRequest);
		FindFolderResponse1 = findFolderResponse.FindFolderResponse1;
		return findFolderResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	FindItemResponse ExchangeServicePortType.FindItem(FindItemRequest request)
	{
		return base.Channel.FindItem(request);
	}

	public ServerVersionInfo FindItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, FindItemType FindItem1, out FindItemResponseType FindItemResponse1)
	{
		FindItemRequest findItemRequest = new FindItemRequest();
		findItemRequest.ExchangeImpersonation = ExchangeImpersonation;
		findItemRequest.SerializedSecurityContext = SerializedSecurityContext;
		findItemRequest.MailboxCulture = MailboxCulture;
		findItemRequest.RequestServerVersion = RequestServerVersion;
		findItemRequest.FindItem = FindItem1;
		FindItemResponse findItemResponse = ((ExchangeServicePortType)this).FindItem(findItemRequest);
		FindItemResponse1 = findItemResponse.FindItemResponse1;
		return findItemResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	GetFolderResponse ExchangeServicePortType.GetFolder(GetFolderRequest request)
	{
		return base.Channel.GetFolder(request);
	}

	public ServerVersionInfo GetFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetFolderType GetFolder1, out GetFolderResponseType GetFolderResponse1)
	{
		GetFolderRequest getFolderRequest = new GetFolderRequest();
		getFolderRequest.ExchangeImpersonation = ExchangeImpersonation;
		getFolderRequest.SerializedSecurityContext = SerializedSecurityContext;
		getFolderRequest.MailboxCulture = MailboxCulture;
		getFolderRequest.RequestServerVersion = RequestServerVersion;
		getFolderRequest.GetFolder = GetFolder1;
		GetFolderResponse folder = ((ExchangeServicePortType)this).GetFolder(getFolderRequest);
		GetFolderResponse1 = folder.GetFolderResponse1;
		return folder.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	ConvertIdResponse ExchangeServicePortType.ConvertId(ConvertIdRequest request)
	{
		return base.Channel.ConvertId(request);
	}

	public ServerVersionInfo ConvertId(RequestServerVersion RequestServerVersion, ConvertIdType ConvertId1, out ConvertIdResponseType ConvertIdResponse1)
	{
		ConvertIdRequest convertIdRequest = new ConvertIdRequest();
		convertIdRequest.RequestServerVersion = RequestServerVersion;
		convertIdRequest.ConvertId = ConvertId1;
		ConvertIdResponse convertIdResponse = ((ExchangeServicePortType)this).ConvertId(convertIdRequest);
		ConvertIdResponse1 = convertIdResponse.ConvertIdResponse1;
		return convertIdResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	CreateFolderResponse ExchangeServicePortType.CreateFolder(CreateFolderRequest request)
	{
		return base.Channel.CreateFolder(request);
	}

	public ServerVersionInfo CreateFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CreateFolderType CreateFolder1, out CreateFolderResponseType CreateFolderResponse1)
	{
		CreateFolderRequest createFolderRequest = new CreateFolderRequest();
		createFolderRequest.ExchangeImpersonation = ExchangeImpersonation;
		createFolderRequest.SerializedSecurityContext = SerializedSecurityContext;
		createFolderRequest.MailboxCulture = MailboxCulture;
		createFolderRequest.RequestServerVersion = RequestServerVersion;
		createFolderRequest.CreateFolder = CreateFolder1;
		CreateFolderResponse createFolderResponse = ((ExchangeServicePortType)this).CreateFolder(createFolderRequest);
		CreateFolderResponse1 = createFolderResponse.CreateFolderResponse1;
		return createFolderResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	DeleteFolderResponse ExchangeServicePortType.DeleteFolder(DeleteFolderRequest request)
	{
		return base.Channel.DeleteFolder(request);
	}

	public ServerVersionInfo DeleteFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, DeleteFolderType DeleteFolder1, out DeleteFolderResponseType DeleteFolderResponse1)
	{
		DeleteFolderRequest deleteFolderRequest = new DeleteFolderRequest();
		deleteFolderRequest.ExchangeImpersonation = ExchangeImpersonation;
		deleteFolderRequest.SerializedSecurityContext = SerializedSecurityContext;
		deleteFolderRequest.MailboxCulture = MailboxCulture;
		deleteFolderRequest.RequestServerVersion = RequestServerVersion;
		deleteFolderRequest.DeleteFolder = DeleteFolder1;
		DeleteFolderResponse deleteFolderResponse = ((ExchangeServicePortType)this).DeleteFolder(deleteFolderRequest);
		DeleteFolderResponse1 = deleteFolderResponse.DeleteFolderResponse1;
		return deleteFolderResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	UpdateFolderResponse ExchangeServicePortType.UpdateFolder(UpdateFolderRequest request)
	{
		return base.Channel.UpdateFolder(request);
	}

	public ServerVersionInfo UpdateFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, UpdateFolderType UpdateFolder1, out UpdateFolderResponseType UpdateFolderResponse1)
	{
		UpdateFolderRequest updateFolderRequest = new UpdateFolderRequest();
		updateFolderRequest.ExchangeImpersonation = ExchangeImpersonation;
		updateFolderRequest.SerializedSecurityContext = SerializedSecurityContext;
		updateFolderRequest.MailboxCulture = MailboxCulture;
		updateFolderRequest.RequestServerVersion = RequestServerVersion;
		updateFolderRequest.UpdateFolder = UpdateFolder1;
		UpdateFolderResponse updateFolderResponse = ((ExchangeServicePortType)this).UpdateFolder(updateFolderRequest);
		UpdateFolderResponse1 = updateFolderResponse.UpdateFolderResponse1;
		return updateFolderResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	MoveFolderResponse ExchangeServicePortType.MoveFolder(MoveFolderRequest request)
	{
		return base.Channel.MoveFolder(request);
	}

	public ServerVersionInfo MoveFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, MoveFolderType MoveFolder1, out MoveFolderResponseType MoveFolderResponse1)
	{
		MoveFolderRequest moveFolderRequest = new MoveFolderRequest();
		moveFolderRequest.ExchangeImpersonation = ExchangeImpersonation;
		moveFolderRequest.SerializedSecurityContext = SerializedSecurityContext;
		moveFolderRequest.MailboxCulture = MailboxCulture;
		moveFolderRequest.RequestServerVersion = RequestServerVersion;
		moveFolderRequest.MoveFolder = MoveFolder1;
		MoveFolderResponse moveFolderResponse = ((ExchangeServicePortType)this).MoveFolder(moveFolderRequest);
		MoveFolderResponse1 = moveFolderResponse.MoveFolderResponse1;
		return moveFolderResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	CopyFolderResponse ExchangeServicePortType.CopyFolder(CopyFolderRequest request)
	{
		return base.Channel.CopyFolder(request);
	}

	public ServerVersionInfo CopyFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CopyFolderType CopyFolder1, out CopyFolderResponseType CopyFolderResponse1)
	{
		CopyFolderRequest copyFolderRequest = new CopyFolderRequest();
		copyFolderRequest.ExchangeImpersonation = ExchangeImpersonation;
		copyFolderRequest.SerializedSecurityContext = SerializedSecurityContext;
		copyFolderRequest.MailboxCulture = MailboxCulture;
		copyFolderRequest.RequestServerVersion = RequestServerVersion;
		copyFolderRequest.CopyFolder = CopyFolder1;
		CopyFolderResponse copyFolderResponse = ((ExchangeServicePortType)this).CopyFolder(copyFolderRequest);
		CopyFolderResponse1 = copyFolderResponse.CopyFolderResponse1;
		return copyFolderResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	SubscribeResponse ExchangeServicePortType.Subscribe(SubscribeRequest request)
	{
		return base.Channel.Subscribe(request);
	}

	public ServerVersionInfo Subscribe(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, SubscribeType Subscribe1, out SubscribeResponseType SubscribeResponse1)
	{
		SubscribeRequest subscribeRequest = new SubscribeRequest();
		subscribeRequest.ExchangeImpersonation = ExchangeImpersonation;
		subscribeRequest.SerializedSecurityContext = SerializedSecurityContext;
		subscribeRequest.MailboxCulture = MailboxCulture;
		subscribeRequest.RequestServerVersion = RequestServerVersion;
		subscribeRequest.Subscribe = Subscribe1;
		SubscribeResponse subscribeResponse = ((ExchangeServicePortType)this).Subscribe(subscribeRequest);
		SubscribeResponse1 = subscribeResponse.SubscribeResponse1;
		return subscribeResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	UnsubscribeResponse ExchangeServicePortType.Unsubscribe(UnsubscribeRequest request)
	{
		return base.Channel.Unsubscribe(request);
	}

	public ServerVersionInfo Unsubscribe(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, UnsubscribeType Unsubscribe1, out UnsubscribeResponseType UnsubscribeResponse1)
	{
		UnsubscribeRequest unsubscribeRequest = new UnsubscribeRequest();
		unsubscribeRequest.ExchangeImpersonation = ExchangeImpersonation;
		unsubscribeRequest.SerializedSecurityContext = SerializedSecurityContext;
		unsubscribeRequest.MailboxCulture = MailboxCulture;
		unsubscribeRequest.RequestServerVersion = RequestServerVersion;
		unsubscribeRequest.Unsubscribe = Unsubscribe1;
		UnsubscribeResponse unsubscribeResponse = ((ExchangeServicePortType)this).Unsubscribe(unsubscribeRequest);
		UnsubscribeResponse1 = unsubscribeResponse.UnsubscribeResponse1;
		return unsubscribeResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	GetEventsResponse ExchangeServicePortType.GetEvents(GetEventsRequest request)
	{
		return base.Channel.GetEvents(request);
	}

	public ServerVersionInfo GetEvents(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetEventsType GetEvents1, out GetEventsResponseType GetEventsResponse1)
	{
		GetEventsRequest getEventsRequest = new GetEventsRequest();
		getEventsRequest.ExchangeImpersonation = ExchangeImpersonation;
		getEventsRequest.SerializedSecurityContext = SerializedSecurityContext;
		getEventsRequest.MailboxCulture = MailboxCulture;
		getEventsRequest.RequestServerVersion = RequestServerVersion;
		getEventsRequest.GetEvents = GetEvents1;
		GetEventsResponse events = ((ExchangeServicePortType)this).GetEvents(getEventsRequest);
		GetEventsResponse1 = events.GetEventsResponse1;
		return events.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	SyncFolderHierarchyResponse ExchangeServicePortType.SyncFolderHierarchy(SyncFolderHierarchyRequest request)
	{
		return base.Channel.SyncFolderHierarchy(request);
	}

	public ServerVersionInfo SyncFolderHierarchy(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, SyncFolderHierarchyType SyncFolderHierarchy1, out SyncFolderHierarchyResponseType SyncFolderHierarchyResponse1)
	{
		SyncFolderHierarchyRequest syncFolderHierarchyRequest = new SyncFolderHierarchyRequest();
		syncFolderHierarchyRequest.ExchangeImpersonation = ExchangeImpersonation;
		syncFolderHierarchyRequest.SerializedSecurityContext = SerializedSecurityContext;
		syncFolderHierarchyRequest.MailboxCulture = MailboxCulture;
		syncFolderHierarchyRequest.RequestServerVersion = RequestServerVersion;
		syncFolderHierarchyRequest.SyncFolderHierarchy = SyncFolderHierarchy1;
		SyncFolderHierarchyResponse syncFolderHierarchyResponse = ((ExchangeServicePortType)this).SyncFolderHierarchy(syncFolderHierarchyRequest);
		SyncFolderHierarchyResponse1 = syncFolderHierarchyResponse.SyncFolderHierarchyResponse1;
		return syncFolderHierarchyResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	SyncFolderItemsResponse ExchangeServicePortType.SyncFolderItems(SyncFolderItemsRequest request)
	{
		return base.Channel.SyncFolderItems(request);
	}

	public ServerVersionInfo SyncFolderItems(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, SyncFolderItemsType SyncFolderItems1, out SyncFolderItemsResponseType SyncFolderItemsResponse1)
	{
		SyncFolderItemsRequest syncFolderItemsRequest = new SyncFolderItemsRequest();
		syncFolderItemsRequest.ExchangeImpersonation = ExchangeImpersonation;
		syncFolderItemsRequest.SerializedSecurityContext = SerializedSecurityContext;
		syncFolderItemsRequest.MailboxCulture = MailboxCulture;
		syncFolderItemsRequest.RequestServerVersion = RequestServerVersion;
		syncFolderItemsRequest.SyncFolderItems = SyncFolderItems1;
		SyncFolderItemsResponse syncFolderItemsResponse = ((ExchangeServicePortType)this).SyncFolderItems(syncFolderItemsRequest);
		SyncFolderItemsResponse1 = syncFolderItemsResponse.SyncFolderItemsResponse1;
		return syncFolderItemsResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	CreateManagedFolderResponse ExchangeServicePortType.CreateManagedFolder(CreateManagedFolderRequest request)
	{
		return base.Channel.CreateManagedFolder(request);
	}

	public ServerVersionInfo CreateManagedFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CreateManagedFolderRequestType CreateManagedFolder1, out CreateManagedFolderResponseType CreateManagedFolderResponse1)
	{
		CreateManagedFolderRequest createManagedFolderRequest = new CreateManagedFolderRequest();
		createManagedFolderRequest.ExchangeImpersonation = ExchangeImpersonation;
		createManagedFolderRequest.SerializedSecurityContext = SerializedSecurityContext;
		createManagedFolderRequest.MailboxCulture = MailboxCulture;
		createManagedFolderRequest.RequestServerVersion = RequestServerVersion;
		createManagedFolderRequest.CreateManagedFolder = CreateManagedFolder1;
		CreateManagedFolderResponse createManagedFolderResponse = ((ExchangeServicePortType)this).CreateManagedFolder(createManagedFolderRequest);
		CreateManagedFolderResponse1 = createManagedFolderResponse.CreateManagedFolderResponse1;
		return createManagedFolderResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	GetItemResponse ExchangeServicePortType.GetItem(GetItemRequest request)
	{
		return base.Channel.GetItem(request);
	}

	public ServerVersionInfo GetItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetItemType GetItem1, out GetItemResponseType GetItemResponse1)
	{
		GetItemRequest getItemRequest = new GetItemRequest();
		getItemRequest.ExchangeImpersonation = ExchangeImpersonation;
		getItemRequest.SerializedSecurityContext = SerializedSecurityContext;
		getItemRequest.MailboxCulture = MailboxCulture;
		getItemRequest.RequestServerVersion = RequestServerVersion;
		getItemRequest.GetItem = GetItem1;
		GetItemResponse item = ((ExchangeServicePortType)this).GetItem(getItemRequest);
		GetItemResponse1 = item.GetItemResponse1;
		return item.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	CreateItemResponse ExchangeServicePortType.CreateItem(CreateItemRequest request)
	{
		return base.Channel.CreateItem(request);
	}

	public ServerVersionInfo CreateItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CreateItemType CreateItem1, out CreateItemResponseType CreateItemResponse1)
	{
		CreateItemRequest createItemRequest = new CreateItemRequest();
		createItemRequest.ExchangeImpersonation = ExchangeImpersonation;
		createItemRequest.SerializedSecurityContext = SerializedSecurityContext;
		createItemRequest.MailboxCulture = MailboxCulture;
		createItemRequest.RequestServerVersion = RequestServerVersion;
		createItemRequest.CreateItem = CreateItem1;
		CreateItemResponse createItemResponse = ((ExchangeServicePortType)this).CreateItem(createItemRequest);
		CreateItemResponse1 = createItemResponse.CreateItemResponse1;
		return createItemResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	DeleteItemResponse ExchangeServicePortType.DeleteItem(DeleteItemRequest request)
	{
		return base.Channel.DeleteItem(request);
	}

	public ServerVersionInfo DeleteItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, DeleteItemType DeleteItem1, out DeleteItemResponseType DeleteItemResponse1)
	{
		DeleteItemRequest deleteItemRequest = new DeleteItemRequest();
		deleteItemRequest.ExchangeImpersonation = ExchangeImpersonation;
		deleteItemRequest.SerializedSecurityContext = SerializedSecurityContext;
		deleteItemRequest.MailboxCulture = MailboxCulture;
		deleteItemRequest.RequestServerVersion = RequestServerVersion;
		deleteItemRequest.DeleteItem = DeleteItem1;
		DeleteItemResponse deleteItemResponse = ((ExchangeServicePortType)this).DeleteItem(deleteItemRequest);
		DeleteItemResponse1 = deleteItemResponse.DeleteItemResponse1;
		return deleteItemResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	UpdateItemResponse ExchangeServicePortType.UpdateItem(UpdateItemRequest request)
	{
		return base.Channel.UpdateItem(request);
	}

	public ServerVersionInfo UpdateItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, UpdateItemType UpdateItem1, out UpdateItemResponseType UpdateItemResponse1)
	{
		UpdateItemRequest updateItemRequest = new UpdateItemRequest();
		updateItemRequest.ExchangeImpersonation = ExchangeImpersonation;
		updateItemRequest.SerializedSecurityContext = SerializedSecurityContext;
		updateItemRequest.MailboxCulture = MailboxCulture;
		updateItemRequest.RequestServerVersion = RequestServerVersion;
		updateItemRequest.UpdateItem = UpdateItem1;
		UpdateItemResponse updateItemResponse = ((ExchangeServicePortType)this).UpdateItem(updateItemRequest);
		UpdateItemResponse1 = updateItemResponse.UpdateItemResponse1;
		return updateItemResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	SendItemResponse ExchangeServicePortType.SendItem(SendItemRequest request)
	{
		return base.Channel.SendItem(request);
	}

	public ServerVersionInfo SendItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, SendItemType SendItem1, out SendItemResponseType SendItemResponse1)
	{
		SendItemRequest sendItemRequest = new SendItemRequest();
		sendItemRequest.ExchangeImpersonation = ExchangeImpersonation;
		sendItemRequest.SerializedSecurityContext = SerializedSecurityContext;
		sendItemRequest.MailboxCulture = MailboxCulture;
		sendItemRequest.RequestServerVersion = RequestServerVersion;
		sendItemRequest.SendItem = SendItem1;
		SendItemResponse sendItemResponse = ((ExchangeServicePortType)this).SendItem(sendItemRequest);
		SendItemResponse1 = sendItemResponse.SendItemResponse1;
		return sendItemResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	MoveItemResponse ExchangeServicePortType.MoveItem(MoveItemRequest request)
	{
		return base.Channel.MoveItem(request);
	}

	public ServerVersionInfo MoveItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, MoveItemType MoveItem1, out MoveItemResponseType MoveItemResponse1)
	{
		MoveItemRequest moveItemRequest = new MoveItemRequest();
		moveItemRequest.ExchangeImpersonation = ExchangeImpersonation;
		moveItemRequest.SerializedSecurityContext = SerializedSecurityContext;
		moveItemRequest.MailboxCulture = MailboxCulture;
		moveItemRequest.RequestServerVersion = RequestServerVersion;
		moveItemRequest.MoveItem = MoveItem1;
		MoveItemResponse moveItemResponse = ((ExchangeServicePortType)this).MoveItem(moveItemRequest);
		MoveItemResponse1 = moveItemResponse.MoveItemResponse1;
		return moveItemResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	CopyItemResponse ExchangeServicePortType.CopyItem(CopyItemRequest request)
	{
		return base.Channel.CopyItem(request);
	}

	public ServerVersionInfo CopyItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CopyItemType CopyItem1, out CopyItemResponseType CopyItemResponse1)
	{
		CopyItemRequest copyItemRequest = new CopyItemRequest();
		copyItemRequest.ExchangeImpersonation = ExchangeImpersonation;
		copyItemRequest.SerializedSecurityContext = SerializedSecurityContext;
		copyItemRequest.MailboxCulture = MailboxCulture;
		copyItemRequest.RequestServerVersion = RequestServerVersion;
		copyItemRequest.CopyItem = CopyItem1;
		CopyItemResponse copyItemResponse = ((ExchangeServicePortType)this).CopyItem(copyItemRequest);
		CopyItemResponse1 = copyItemResponse.CopyItemResponse1;
		return copyItemResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	CreateAttachmentResponse ExchangeServicePortType.CreateAttachment(CreateAttachmentRequest request)
	{
		return base.Channel.CreateAttachment(request);
	}

	public ServerVersionInfo CreateAttachment(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CreateAttachmentType CreateAttachment1, out CreateAttachmentResponseType CreateAttachmentResponse1)
	{
		CreateAttachmentRequest createAttachmentRequest = new CreateAttachmentRequest();
		createAttachmentRequest.ExchangeImpersonation = ExchangeImpersonation;
		createAttachmentRequest.SerializedSecurityContext = SerializedSecurityContext;
		createAttachmentRequest.MailboxCulture = MailboxCulture;
		createAttachmentRequest.RequestServerVersion = RequestServerVersion;
		createAttachmentRequest.CreateAttachment = CreateAttachment1;
		CreateAttachmentResponse createAttachmentResponse = ((ExchangeServicePortType)this).CreateAttachment(createAttachmentRequest);
		CreateAttachmentResponse1 = createAttachmentResponse.CreateAttachmentResponse1;
		return createAttachmentResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	DeleteAttachmentResponse ExchangeServicePortType.DeleteAttachment(DeleteAttachmentRequest request)
	{
		return base.Channel.DeleteAttachment(request);
	}

	public ServerVersionInfo DeleteAttachment(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, DeleteAttachmentType DeleteAttachment1, out DeleteAttachmentResponseType DeleteAttachmentResponse1)
	{
		DeleteAttachmentRequest deleteAttachmentRequest = new DeleteAttachmentRequest();
		deleteAttachmentRequest.ExchangeImpersonation = ExchangeImpersonation;
		deleteAttachmentRequest.SerializedSecurityContext = SerializedSecurityContext;
		deleteAttachmentRequest.MailboxCulture = MailboxCulture;
		deleteAttachmentRequest.RequestServerVersion = RequestServerVersion;
		deleteAttachmentRequest.DeleteAttachment = DeleteAttachment1;
		DeleteAttachmentResponse deleteAttachmentResponse = ((ExchangeServicePortType)this).DeleteAttachment(deleteAttachmentRequest);
		DeleteAttachmentResponse1 = deleteAttachmentResponse.DeleteAttachmentResponse1;
		return deleteAttachmentResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	GetAttachmentResponse ExchangeServicePortType.GetAttachment(GetAttachmentRequest request)
	{
		return base.Channel.GetAttachment(request);
	}

	public ServerVersionInfo GetAttachment(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetAttachmentType GetAttachment1, out GetAttachmentResponseType GetAttachmentResponse1)
	{
		GetAttachmentRequest getAttachmentRequest = new GetAttachmentRequest();
		getAttachmentRequest.ExchangeImpersonation = ExchangeImpersonation;
		getAttachmentRequest.SerializedSecurityContext = SerializedSecurityContext;
		getAttachmentRequest.MailboxCulture = MailboxCulture;
		getAttachmentRequest.RequestServerVersion = RequestServerVersion;
		getAttachmentRequest.GetAttachment = GetAttachment1;
		GetAttachmentResponse attachment = ((ExchangeServicePortType)this).GetAttachment(getAttachmentRequest);
		GetAttachmentResponse1 = attachment.GetAttachmentResponse1;
		return attachment.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	GetDelegateResponse ExchangeServicePortType.GetDelegate(GetDelegateRequest request)
	{
		return base.Channel.GetDelegate(request);
	}

	public ServerVersionInfo GetDelegate(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetDelegateType GetDelegate1, out GetDelegateResponseMessageType GetDelegateResponse1)
	{
		GetDelegateRequest getDelegateRequest = new GetDelegateRequest();
		getDelegateRequest.ExchangeImpersonation = ExchangeImpersonation;
		getDelegateRequest.SerializedSecurityContext = SerializedSecurityContext;
		getDelegateRequest.MailboxCulture = MailboxCulture;
		getDelegateRequest.RequestServerVersion = RequestServerVersion;
		getDelegateRequest.GetDelegate = GetDelegate1;
		GetDelegateResponse getDelegateResponse = ((ExchangeServicePortType)this).GetDelegate(getDelegateRequest);
		GetDelegateResponse1 = getDelegateResponse.GetDelegateResponse1;
		return getDelegateResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	AddDelegateResponse ExchangeServicePortType.AddDelegate(AddDelegateRequest request)
	{
		return base.Channel.AddDelegate(request);
	}

	public ServerVersionInfo AddDelegate(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, AddDelegateType AddDelegate1, out AddDelegateResponseMessageType AddDelegateResponse1)
	{
		AddDelegateRequest addDelegateRequest = new AddDelegateRequest();
		addDelegateRequest.ExchangeImpersonation = ExchangeImpersonation;
		addDelegateRequest.SerializedSecurityContext = SerializedSecurityContext;
		addDelegateRequest.MailboxCulture = MailboxCulture;
		addDelegateRequest.RequestServerVersion = RequestServerVersion;
		addDelegateRequest.AddDelegate = AddDelegate1;
		AddDelegateResponse addDelegateResponse = ((ExchangeServicePortType)this).AddDelegate(addDelegateRequest);
		AddDelegateResponse1 = addDelegateResponse.AddDelegateResponse1;
		return addDelegateResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	RemoveDelegateResponse ExchangeServicePortType.RemoveDelegate(RemoveDelegateRequest request)
	{
		return base.Channel.RemoveDelegate(request);
	}

	public ServerVersionInfo RemoveDelegate(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, RemoveDelegateType RemoveDelegate1, out RemoveDelegateResponseMessageType RemoveDelegateResponse1)
	{
		RemoveDelegateRequest removeDelegateRequest = new RemoveDelegateRequest();
		removeDelegateRequest.ExchangeImpersonation = ExchangeImpersonation;
		removeDelegateRequest.SerializedSecurityContext = SerializedSecurityContext;
		removeDelegateRequest.MailboxCulture = MailboxCulture;
		removeDelegateRequest.RequestServerVersion = RequestServerVersion;
		removeDelegateRequest.RemoveDelegate = RemoveDelegate1;
		RemoveDelegateResponse removeDelegateResponse = ((ExchangeServicePortType)this).RemoveDelegate(removeDelegateRequest);
		RemoveDelegateResponse1 = removeDelegateResponse.RemoveDelegateResponse1;
		return removeDelegateResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	UpdateDelegateResponse ExchangeServicePortType.UpdateDelegate(UpdateDelegateRequest request)
	{
		return base.Channel.UpdateDelegate(request);
	}

	public ServerVersionInfo UpdateDelegate(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, UpdateDelegateType UpdateDelegate1, out UpdateDelegateResponseMessageType UpdateDelegateResponse1)
	{
		UpdateDelegateRequest updateDelegateRequest = new UpdateDelegateRequest();
		updateDelegateRequest.ExchangeImpersonation = ExchangeImpersonation;
		updateDelegateRequest.SerializedSecurityContext = SerializedSecurityContext;
		updateDelegateRequest.MailboxCulture = MailboxCulture;
		updateDelegateRequest.RequestServerVersion = RequestServerVersion;
		updateDelegateRequest.UpdateDelegate = UpdateDelegate1;
		UpdateDelegateResponse updateDelegateResponse = ((ExchangeServicePortType)this).UpdateDelegate(updateDelegateRequest);
		UpdateDelegateResponse1 = updateDelegateResponse.UpdateDelegateResponse1;
		return updateDelegateResponse.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	GetUserAvailabilityResponse ExchangeServicePortType.GetUserAvailability(GetUserAvailabilityRequest request)
	{
		return base.Channel.GetUserAvailability(request);
	}

	public ServerVersionInfo GetUserAvailability(SerializedSecurityContextType SerializedSecurityContext, AvailabilityProxyRequestType ProxyRequestTypeHeader, GetUserAvailabilityRequestType GetUserAvailabilityRequest1, out GetUserAvailabilityResponseType GetUserAvailabilityResponse1)
	{
		GetUserAvailabilityRequest getUserAvailabilityRequest = new GetUserAvailabilityRequest();
		getUserAvailabilityRequest.SerializedSecurityContext = SerializedSecurityContext;
		getUserAvailabilityRequest.ProxyRequestTypeHeader = ProxyRequestTypeHeader;
		getUserAvailabilityRequest.GetUserAvailabilityRequest1 = GetUserAvailabilityRequest1;
		GetUserAvailabilityResponse userAvailability = ((ExchangeServicePortType)this).GetUserAvailability(getUserAvailabilityRequest);
		GetUserAvailabilityResponse1 = userAvailability.GetUserAvailabilityResponse1;
		return userAvailability.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	GetUserOofSettingsResponse1 ExchangeServicePortType.GetUserOofSettings(GetUserOofSettingsRequest1 request)
	{
		return base.Channel.GetUserOofSettings(request);
	}

	public ServerVersionInfo GetUserOofSettings(GetUserOofSettingsRequest GetUserOofSettingsRequest, out GetUserOofSettingsResponse GetUserOofSettingsResponse)
	{
		GetUserOofSettingsRequest1 getUserOofSettingsRequest = new GetUserOofSettingsRequest1();
		getUserOofSettingsRequest.GetUserOofSettingsRequest = GetUserOofSettingsRequest;
		GetUserOofSettingsResponse1 userOofSettings = ((ExchangeServicePortType)this).GetUserOofSettings(getUserOofSettingsRequest);
		GetUserOofSettingsResponse = userOofSettings.GetUserOofSettingsResponse;
		return userOofSettings.ServerVersionInfo;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	SetUserOofSettingsResponse1 ExchangeServicePortType.SetUserOofSettings(SetUserOofSettingsRequest1 request)
	{
		return base.Channel.SetUserOofSettings(request);
	}

	public ServerVersionInfo SetUserOofSettings(SetUserOofSettingsRequest SetUserOofSettingsRequest, out SetUserOofSettingsResponse SetUserOofSettingsResponse)
	{
		SetUserOofSettingsRequest1 setUserOofSettingsRequest = new SetUserOofSettingsRequest1();
		setUserOofSettingsRequest.SetUserOofSettingsRequest = SetUserOofSettingsRequest;
		SetUserOofSettingsResponse1 setUserOofSettingsResponse = ((ExchangeServicePortType)this).SetUserOofSettings(setUserOofSettingsRequest);
		SetUserOofSettingsResponse = setUserOofSettingsResponse.SetUserOofSettingsResponse;
		return setUserOofSettingsResponse.ServerVersionInfo;
	}
}
