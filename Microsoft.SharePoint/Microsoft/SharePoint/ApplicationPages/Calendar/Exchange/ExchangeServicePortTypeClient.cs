using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F5B RID: 3931
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	internal class ExchangeServicePortTypeClient : ClientBase<ExchangeServicePortType>, ExchangeServicePortType
	{
		// Token: 0x06009F54 RID: 40788 RVA: 0x0040D572 File Offset: 0x0040B772
		public ExchangeServicePortTypeClient()
		{
		}

		// Token: 0x06009F55 RID: 40789 RVA: 0x0040D57A File Offset: 0x0040B77A
		public ExchangeServicePortTypeClient(string endpointConfigurationName)
			: base(endpointConfigurationName)
		{
		}

		// Token: 0x06009F56 RID: 40790 RVA: 0x0040D583 File Offset: 0x0040B783
		public ExchangeServicePortTypeClient(string endpointConfigurationName, string remoteAddress)
			: base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x06009F57 RID: 40791 RVA: 0x0040D58D File Offset: 0x0040B78D
		public ExchangeServicePortTypeClient(string endpointConfigurationName, EndpointAddress remoteAddress)
			: base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x06009F58 RID: 40792 RVA: 0x0040D597 File Offset: 0x0040B797
		public ExchangeServicePortTypeClient(Binding binding, EndpointAddress remoteAddress)
			: base(binding, remoteAddress)
		{
		}

		// Token: 0x06009F59 RID: 40793 RVA: 0x0040D5A1 File Offset: 0x0040B7A1
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		ResolveNamesResponse ExchangeServicePortType.ResolveNames(ResolveNamesRequest request)
		{
			return base.Channel.ResolveNames(request);
		}

		// Token: 0x06009F5A RID: 40794 RVA: 0x0040D5B0 File Offset: 0x0040B7B0
		public ServerVersionInfo ResolveNames(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, ResolveNamesType ResolveNames1, out ResolveNamesResponseType ResolveNamesResponse1)
		{
			ResolveNamesResponse resolveNamesResponse = ((ExchangeServicePortType)this).ResolveNames(new ResolveNamesRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				ResolveNames = ResolveNames1
			});
			ResolveNamesResponse1 = resolveNamesResponse.ResolveNamesResponse1;
			return resolveNamesResponse.ServerVersionInfo;
		}

		// Token: 0x06009F5B RID: 40795 RVA: 0x0040D5FF File Offset: 0x0040B7FF
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		ExpandDLResponse ExchangeServicePortType.ExpandDL(ExpandDLRequest request)
		{
			return base.Channel.ExpandDL(request);
		}

		// Token: 0x06009F5C RID: 40796 RVA: 0x0040D610 File Offset: 0x0040B810
		public ServerVersionInfo ExpandDL(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, ExpandDLType ExpandDL1, out ExpandDLResponseType ExpandDLResponse1)
		{
			ExpandDLResponse expandDLResponse = ((ExchangeServicePortType)this).ExpandDL(new ExpandDLRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				ExpandDL = ExpandDL1
			});
			ExpandDLResponse1 = expandDLResponse.ExpandDLResponse1;
			return expandDLResponse.ServerVersionInfo;
		}

		// Token: 0x06009F5D RID: 40797 RVA: 0x0040D65F File Offset: 0x0040B85F
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		FindFolderResponse ExchangeServicePortType.FindFolder(FindFolderRequest request)
		{
			return base.Channel.FindFolder(request);
		}

		// Token: 0x06009F5E RID: 40798 RVA: 0x0040D670 File Offset: 0x0040B870
		public ServerVersionInfo FindFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, FindFolderType FindFolder1, out FindFolderResponseType FindFolderResponse1)
		{
			FindFolderResponse findFolderResponse = ((ExchangeServicePortType)this).FindFolder(new FindFolderRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				FindFolder = FindFolder1
			});
			FindFolderResponse1 = findFolderResponse.FindFolderResponse1;
			return findFolderResponse.ServerVersionInfo;
		}

		// Token: 0x06009F5F RID: 40799 RVA: 0x0040D6BF File Offset: 0x0040B8BF
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		FindItemResponse ExchangeServicePortType.FindItem(FindItemRequest request)
		{
			return base.Channel.FindItem(request);
		}

		// Token: 0x06009F60 RID: 40800 RVA: 0x0040D6D0 File Offset: 0x0040B8D0
		public ServerVersionInfo FindItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, FindItemType FindItem1, out FindItemResponseType FindItemResponse1)
		{
			FindItemResponse findItemResponse = ((ExchangeServicePortType)this).FindItem(new FindItemRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				FindItem = FindItem1
			});
			FindItemResponse1 = findItemResponse.FindItemResponse1;
			return findItemResponse.ServerVersionInfo;
		}

		// Token: 0x06009F61 RID: 40801 RVA: 0x0040D71F File Offset: 0x0040B91F
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		GetFolderResponse ExchangeServicePortType.GetFolder(GetFolderRequest request)
		{
			return base.Channel.GetFolder(request);
		}

		// Token: 0x06009F62 RID: 40802 RVA: 0x0040D730 File Offset: 0x0040B930
		public ServerVersionInfo GetFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetFolderType GetFolder1, out GetFolderResponseType GetFolderResponse1)
		{
			GetFolderResponse folder = ((ExchangeServicePortType)this).GetFolder(new GetFolderRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				GetFolder = GetFolder1
			});
			GetFolderResponse1 = folder.GetFolderResponse1;
			return folder.ServerVersionInfo;
		}

		// Token: 0x06009F63 RID: 40803 RVA: 0x0040D77F File Offset: 0x0040B97F
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		ConvertIdResponse ExchangeServicePortType.ConvertId(ConvertIdRequest request)
		{
			return base.Channel.ConvertId(request);
		}

		// Token: 0x06009F64 RID: 40804 RVA: 0x0040D790 File Offset: 0x0040B990
		public ServerVersionInfo ConvertId(RequestServerVersion RequestServerVersion, ConvertIdType ConvertId1, out ConvertIdResponseType ConvertIdResponse1)
		{
			ConvertIdResponse convertIdResponse = ((ExchangeServicePortType)this).ConvertId(new ConvertIdRequest
			{
				RequestServerVersion = RequestServerVersion,
				ConvertId = ConvertId1
			});
			ConvertIdResponse1 = convertIdResponse.ConvertIdResponse1;
			return convertIdResponse.ServerVersionInfo;
		}

		// Token: 0x06009F65 RID: 40805 RVA: 0x0040D7C7 File Offset: 0x0040B9C7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		CreateFolderResponse ExchangeServicePortType.CreateFolder(CreateFolderRequest request)
		{
			return base.Channel.CreateFolder(request);
		}

		// Token: 0x06009F66 RID: 40806 RVA: 0x0040D7D8 File Offset: 0x0040B9D8
		public ServerVersionInfo CreateFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CreateFolderType CreateFolder1, out CreateFolderResponseType CreateFolderResponse1)
		{
			CreateFolderResponse createFolderResponse = ((ExchangeServicePortType)this).CreateFolder(new CreateFolderRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				CreateFolder = CreateFolder1
			});
			CreateFolderResponse1 = createFolderResponse.CreateFolderResponse1;
			return createFolderResponse.ServerVersionInfo;
		}

		// Token: 0x06009F67 RID: 40807 RVA: 0x0040D827 File Offset: 0x0040BA27
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		DeleteFolderResponse ExchangeServicePortType.DeleteFolder(DeleteFolderRequest request)
		{
			return base.Channel.DeleteFolder(request);
		}

		// Token: 0x06009F68 RID: 40808 RVA: 0x0040D838 File Offset: 0x0040BA38
		public ServerVersionInfo DeleteFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, DeleteFolderType DeleteFolder1, out DeleteFolderResponseType DeleteFolderResponse1)
		{
			DeleteFolderResponse deleteFolderResponse = ((ExchangeServicePortType)this).DeleteFolder(new DeleteFolderRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				DeleteFolder = DeleteFolder1
			});
			DeleteFolderResponse1 = deleteFolderResponse.DeleteFolderResponse1;
			return deleteFolderResponse.ServerVersionInfo;
		}

		// Token: 0x06009F69 RID: 40809 RVA: 0x0040D887 File Offset: 0x0040BA87
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		UpdateFolderResponse ExchangeServicePortType.UpdateFolder(UpdateFolderRequest request)
		{
			return base.Channel.UpdateFolder(request);
		}

		// Token: 0x06009F6A RID: 40810 RVA: 0x0040D898 File Offset: 0x0040BA98
		public ServerVersionInfo UpdateFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, UpdateFolderType UpdateFolder1, out UpdateFolderResponseType UpdateFolderResponse1)
		{
			UpdateFolderResponse updateFolderResponse = ((ExchangeServicePortType)this).UpdateFolder(new UpdateFolderRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				UpdateFolder = UpdateFolder1
			});
			UpdateFolderResponse1 = updateFolderResponse.UpdateFolderResponse1;
			return updateFolderResponse.ServerVersionInfo;
		}

		// Token: 0x06009F6B RID: 40811 RVA: 0x0040D8E7 File Offset: 0x0040BAE7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		MoveFolderResponse ExchangeServicePortType.MoveFolder(MoveFolderRequest request)
		{
			return base.Channel.MoveFolder(request);
		}

		// Token: 0x06009F6C RID: 40812 RVA: 0x0040D8F8 File Offset: 0x0040BAF8
		public ServerVersionInfo MoveFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, MoveFolderType MoveFolder1, out MoveFolderResponseType MoveFolderResponse1)
		{
			MoveFolderResponse moveFolderResponse = ((ExchangeServicePortType)this).MoveFolder(new MoveFolderRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				MoveFolder = MoveFolder1
			});
			MoveFolderResponse1 = moveFolderResponse.MoveFolderResponse1;
			return moveFolderResponse.ServerVersionInfo;
		}

		// Token: 0x06009F6D RID: 40813 RVA: 0x0040D947 File Offset: 0x0040BB47
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		CopyFolderResponse ExchangeServicePortType.CopyFolder(CopyFolderRequest request)
		{
			return base.Channel.CopyFolder(request);
		}

		// Token: 0x06009F6E RID: 40814 RVA: 0x0040D958 File Offset: 0x0040BB58
		public ServerVersionInfo CopyFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CopyFolderType CopyFolder1, out CopyFolderResponseType CopyFolderResponse1)
		{
			CopyFolderResponse copyFolderResponse = ((ExchangeServicePortType)this).CopyFolder(new CopyFolderRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				CopyFolder = CopyFolder1
			});
			CopyFolderResponse1 = copyFolderResponse.CopyFolderResponse1;
			return copyFolderResponse.ServerVersionInfo;
		}

		// Token: 0x06009F6F RID: 40815 RVA: 0x0040D9A7 File Offset: 0x0040BBA7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		SubscribeResponse ExchangeServicePortType.Subscribe(SubscribeRequest request)
		{
			return base.Channel.Subscribe(request);
		}

		// Token: 0x06009F70 RID: 40816 RVA: 0x0040D9B8 File Offset: 0x0040BBB8
		public ServerVersionInfo Subscribe(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, SubscribeType Subscribe1, out SubscribeResponseType SubscribeResponse1)
		{
			SubscribeResponse subscribeResponse = ((ExchangeServicePortType)this).Subscribe(new SubscribeRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				Subscribe = Subscribe1
			});
			SubscribeResponse1 = subscribeResponse.SubscribeResponse1;
			return subscribeResponse.ServerVersionInfo;
		}

		// Token: 0x06009F71 RID: 40817 RVA: 0x0040DA07 File Offset: 0x0040BC07
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		UnsubscribeResponse ExchangeServicePortType.Unsubscribe(UnsubscribeRequest request)
		{
			return base.Channel.Unsubscribe(request);
		}

		// Token: 0x06009F72 RID: 40818 RVA: 0x0040DA18 File Offset: 0x0040BC18
		public ServerVersionInfo Unsubscribe(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, UnsubscribeType Unsubscribe1, out UnsubscribeResponseType UnsubscribeResponse1)
		{
			UnsubscribeResponse unsubscribeResponse = ((ExchangeServicePortType)this).Unsubscribe(new UnsubscribeRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				Unsubscribe = Unsubscribe1
			});
			UnsubscribeResponse1 = unsubscribeResponse.UnsubscribeResponse1;
			return unsubscribeResponse.ServerVersionInfo;
		}

		// Token: 0x06009F73 RID: 40819 RVA: 0x0040DA67 File Offset: 0x0040BC67
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		GetEventsResponse ExchangeServicePortType.GetEvents(GetEventsRequest request)
		{
			return base.Channel.GetEvents(request);
		}

		// Token: 0x06009F74 RID: 40820 RVA: 0x0040DA78 File Offset: 0x0040BC78
		public ServerVersionInfo GetEvents(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetEventsType GetEvents1, out GetEventsResponseType GetEventsResponse1)
		{
			GetEventsResponse events = ((ExchangeServicePortType)this).GetEvents(new GetEventsRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				GetEvents = GetEvents1
			});
			GetEventsResponse1 = events.GetEventsResponse1;
			return events.ServerVersionInfo;
		}

		// Token: 0x06009F75 RID: 40821 RVA: 0x0040DAC7 File Offset: 0x0040BCC7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		SyncFolderHierarchyResponse ExchangeServicePortType.SyncFolderHierarchy(SyncFolderHierarchyRequest request)
		{
			return base.Channel.SyncFolderHierarchy(request);
		}

		// Token: 0x06009F76 RID: 40822 RVA: 0x0040DAD8 File Offset: 0x0040BCD8
		public ServerVersionInfo SyncFolderHierarchy(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, SyncFolderHierarchyType SyncFolderHierarchy1, out SyncFolderHierarchyResponseType SyncFolderHierarchyResponse1)
		{
			SyncFolderHierarchyResponse syncFolderHierarchyResponse = ((ExchangeServicePortType)this).SyncFolderHierarchy(new SyncFolderHierarchyRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				SyncFolderHierarchy = SyncFolderHierarchy1
			});
			SyncFolderHierarchyResponse1 = syncFolderHierarchyResponse.SyncFolderHierarchyResponse1;
			return syncFolderHierarchyResponse.ServerVersionInfo;
		}

		// Token: 0x06009F77 RID: 40823 RVA: 0x0040DB27 File Offset: 0x0040BD27
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		SyncFolderItemsResponse ExchangeServicePortType.SyncFolderItems(SyncFolderItemsRequest request)
		{
			return base.Channel.SyncFolderItems(request);
		}

		// Token: 0x06009F78 RID: 40824 RVA: 0x0040DB38 File Offset: 0x0040BD38
		public ServerVersionInfo SyncFolderItems(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, SyncFolderItemsType SyncFolderItems1, out SyncFolderItemsResponseType SyncFolderItemsResponse1)
		{
			SyncFolderItemsResponse syncFolderItemsResponse = ((ExchangeServicePortType)this).SyncFolderItems(new SyncFolderItemsRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				SyncFolderItems = SyncFolderItems1
			});
			SyncFolderItemsResponse1 = syncFolderItemsResponse.SyncFolderItemsResponse1;
			return syncFolderItemsResponse.ServerVersionInfo;
		}

		// Token: 0x06009F79 RID: 40825 RVA: 0x0040DB87 File Offset: 0x0040BD87
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		CreateManagedFolderResponse ExchangeServicePortType.CreateManagedFolder(CreateManagedFolderRequest request)
		{
			return base.Channel.CreateManagedFolder(request);
		}

		// Token: 0x06009F7A RID: 40826 RVA: 0x0040DB98 File Offset: 0x0040BD98
		public ServerVersionInfo CreateManagedFolder(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CreateManagedFolderRequestType CreateManagedFolder1, out CreateManagedFolderResponseType CreateManagedFolderResponse1)
		{
			CreateManagedFolderResponse createManagedFolderResponse = ((ExchangeServicePortType)this).CreateManagedFolder(new CreateManagedFolderRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				CreateManagedFolder = CreateManagedFolder1
			});
			CreateManagedFolderResponse1 = createManagedFolderResponse.CreateManagedFolderResponse1;
			return createManagedFolderResponse.ServerVersionInfo;
		}

		// Token: 0x06009F7B RID: 40827 RVA: 0x0040DBE7 File Offset: 0x0040BDE7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		GetItemResponse ExchangeServicePortType.GetItem(GetItemRequest request)
		{
			return base.Channel.GetItem(request);
		}

		// Token: 0x06009F7C RID: 40828 RVA: 0x0040DBF8 File Offset: 0x0040BDF8
		public ServerVersionInfo GetItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetItemType GetItem1, out GetItemResponseType GetItemResponse1)
		{
			GetItemResponse item = ((ExchangeServicePortType)this).GetItem(new GetItemRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				GetItem = GetItem1
			});
			GetItemResponse1 = item.GetItemResponse1;
			return item.ServerVersionInfo;
		}

		// Token: 0x06009F7D RID: 40829 RVA: 0x0040DC47 File Offset: 0x0040BE47
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		CreateItemResponse ExchangeServicePortType.CreateItem(CreateItemRequest request)
		{
			return base.Channel.CreateItem(request);
		}

		// Token: 0x06009F7E RID: 40830 RVA: 0x0040DC58 File Offset: 0x0040BE58
		public ServerVersionInfo CreateItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CreateItemType CreateItem1, out CreateItemResponseType CreateItemResponse1)
		{
			CreateItemResponse createItemResponse = ((ExchangeServicePortType)this).CreateItem(new CreateItemRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				CreateItem = CreateItem1
			});
			CreateItemResponse1 = createItemResponse.CreateItemResponse1;
			return createItemResponse.ServerVersionInfo;
		}

		// Token: 0x06009F7F RID: 40831 RVA: 0x0040DCA7 File Offset: 0x0040BEA7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		DeleteItemResponse ExchangeServicePortType.DeleteItem(DeleteItemRequest request)
		{
			return base.Channel.DeleteItem(request);
		}

		// Token: 0x06009F80 RID: 40832 RVA: 0x0040DCB8 File Offset: 0x0040BEB8
		public ServerVersionInfo DeleteItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, DeleteItemType DeleteItem1, out DeleteItemResponseType DeleteItemResponse1)
		{
			DeleteItemResponse deleteItemResponse = ((ExchangeServicePortType)this).DeleteItem(new DeleteItemRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				DeleteItem = DeleteItem1
			});
			DeleteItemResponse1 = deleteItemResponse.DeleteItemResponse1;
			return deleteItemResponse.ServerVersionInfo;
		}

		// Token: 0x06009F81 RID: 40833 RVA: 0x0040DD07 File Offset: 0x0040BF07
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		UpdateItemResponse ExchangeServicePortType.UpdateItem(UpdateItemRequest request)
		{
			return base.Channel.UpdateItem(request);
		}

		// Token: 0x06009F82 RID: 40834 RVA: 0x0040DD18 File Offset: 0x0040BF18
		public ServerVersionInfo UpdateItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, UpdateItemType UpdateItem1, out UpdateItemResponseType UpdateItemResponse1)
		{
			UpdateItemResponse updateItemResponse = ((ExchangeServicePortType)this).UpdateItem(new UpdateItemRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				UpdateItem = UpdateItem1
			});
			UpdateItemResponse1 = updateItemResponse.UpdateItemResponse1;
			return updateItemResponse.ServerVersionInfo;
		}

		// Token: 0x06009F83 RID: 40835 RVA: 0x0040DD67 File Offset: 0x0040BF67
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		SendItemResponse ExchangeServicePortType.SendItem(SendItemRequest request)
		{
			return base.Channel.SendItem(request);
		}

		// Token: 0x06009F84 RID: 40836 RVA: 0x0040DD78 File Offset: 0x0040BF78
		public ServerVersionInfo SendItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, SendItemType SendItem1, out SendItemResponseType SendItemResponse1)
		{
			SendItemResponse sendItemResponse = ((ExchangeServicePortType)this).SendItem(new SendItemRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				SendItem = SendItem1
			});
			SendItemResponse1 = sendItemResponse.SendItemResponse1;
			return sendItemResponse.ServerVersionInfo;
		}

		// Token: 0x06009F85 RID: 40837 RVA: 0x0040DDC7 File Offset: 0x0040BFC7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		MoveItemResponse ExchangeServicePortType.MoveItem(MoveItemRequest request)
		{
			return base.Channel.MoveItem(request);
		}

		// Token: 0x06009F86 RID: 40838 RVA: 0x0040DDD8 File Offset: 0x0040BFD8
		public ServerVersionInfo MoveItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, MoveItemType MoveItem1, out MoveItemResponseType MoveItemResponse1)
		{
			MoveItemResponse moveItemResponse = ((ExchangeServicePortType)this).MoveItem(new MoveItemRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				MoveItem = MoveItem1
			});
			MoveItemResponse1 = moveItemResponse.MoveItemResponse1;
			return moveItemResponse.ServerVersionInfo;
		}

		// Token: 0x06009F87 RID: 40839 RVA: 0x0040DE27 File Offset: 0x0040C027
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		CopyItemResponse ExchangeServicePortType.CopyItem(CopyItemRequest request)
		{
			return base.Channel.CopyItem(request);
		}

		// Token: 0x06009F88 RID: 40840 RVA: 0x0040DE38 File Offset: 0x0040C038
		public ServerVersionInfo CopyItem(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CopyItemType CopyItem1, out CopyItemResponseType CopyItemResponse1)
		{
			CopyItemResponse copyItemResponse = ((ExchangeServicePortType)this).CopyItem(new CopyItemRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				CopyItem = CopyItem1
			});
			CopyItemResponse1 = copyItemResponse.CopyItemResponse1;
			return copyItemResponse.ServerVersionInfo;
		}

		// Token: 0x06009F89 RID: 40841 RVA: 0x0040DE87 File Offset: 0x0040C087
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		CreateAttachmentResponse ExchangeServicePortType.CreateAttachment(CreateAttachmentRequest request)
		{
			return base.Channel.CreateAttachment(request);
		}

		// Token: 0x06009F8A RID: 40842 RVA: 0x0040DE98 File Offset: 0x0040C098
		public ServerVersionInfo CreateAttachment(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, CreateAttachmentType CreateAttachment1, out CreateAttachmentResponseType CreateAttachmentResponse1)
		{
			CreateAttachmentResponse createAttachmentResponse = ((ExchangeServicePortType)this).CreateAttachment(new CreateAttachmentRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				CreateAttachment = CreateAttachment1
			});
			CreateAttachmentResponse1 = createAttachmentResponse.CreateAttachmentResponse1;
			return createAttachmentResponse.ServerVersionInfo;
		}

		// Token: 0x06009F8B RID: 40843 RVA: 0x0040DEE7 File Offset: 0x0040C0E7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		DeleteAttachmentResponse ExchangeServicePortType.DeleteAttachment(DeleteAttachmentRequest request)
		{
			return base.Channel.DeleteAttachment(request);
		}

		// Token: 0x06009F8C RID: 40844 RVA: 0x0040DEF8 File Offset: 0x0040C0F8
		public ServerVersionInfo DeleteAttachment(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, DeleteAttachmentType DeleteAttachment1, out DeleteAttachmentResponseType DeleteAttachmentResponse1)
		{
			DeleteAttachmentResponse deleteAttachmentResponse = ((ExchangeServicePortType)this).DeleteAttachment(new DeleteAttachmentRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				DeleteAttachment = DeleteAttachment1
			});
			DeleteAttachmentResponse1 = deleteAttachmentResponse.DeleteAttachmentResponse1;
			return deleteAttachmentResponse.ServerVersionInfo;
		}

		// Token: 0x06009F8D RID: 40845 RVA: 0x0040DF47 File Offset: 0x0040C147
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		GetAttachmentResponse ExchangeServicePortType.GetAttachment(GetAttachmentRequest request)
		{
			return base.Channel.GetAttachment(request);
		}

		// Token: 0x06009F8E RID: 40846 RVA: 0x0040DF58 File Offset: 0x0040C158
		public ServerVersionInfo GetAttachment(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetAttachmentType GetAttachment1, out GetAttachmentResponseType GetAttachmentResponse1)
		{
			GetAttachmentResponse attachment = ((ExchangeServicePortType)this).GetAttachment(new GetAttachmentRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				GetAttachment = GetAttachment1
			});
			GetAttachmentResponse1 = attachment.GetAttachmentResponse1;
			return attachment.ServerVersionInfo;
		}

		// Token: 0x06009F8F RID: 40847 RVA: 0x0040DFA7 File Offset: 0x0040C1A7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		GetDelegateResponse ExchangeServicePortType.GetDelegate(GetDelegateRequest request)
		{
			return base.Channel.GetDelegate(request);
		}

		// Token: 0x06009F90 RID: 40848 RVA: 0x0040DFB8 File Offset: 0x0040C1B8
		public ServerVersionInfo GetDelegate(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetDelegateType GetDelegate1, out GetDelegateResponseMessageType GetDelegateResponse1)
		{
			GetDelegateResponse @delegate = ((ExchangeServicePortType)this).GetDelegate(new GetDelegateRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				GetDelegate = GetDelegate1
			});
			GetDelegateResponse1 = @delegate.GetDelegateResponse1;
			return @delegate.ServerVersionInfo;
		}

		// Token: 0x06009F91 RID: 40849 RVA: 0x0040E007 File Offset: 0x0040C207
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		AddDelegateResponse ExchangeServicePortType.AddDelegate(AddDelegateRequest request)
		{
			return base.Channel.AddDelegate(request);
		}

		// Token: 0x06009F92 RID: 40850 RVA: 0x0040E018 File Offset: 0x0040C218
		public ServerVersionInfo AddDelegate(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, AddDelegateType AddDelegate1, out AddDelegateResponseMessageType AddDelegateResponse1)
		{
			AddDelegateResponse addDelegateResponse = ((ExchangeServicePortType)this).AddDelegate(new AddDelegateRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				AddDelegate = AddDelegate1
			});
			AddDelegateResponse1 = addDelegateResponse.AddDelegateResponse1;
			return addDelegateResponse.ServerVersionInfo;
		}

		// Token: 0x06009F93 RID: 40851 RVA: 0x0040E067 File Offset: 0x0040C267
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		RemoveDelegateResponse ExchangeServicePortType.RemoveDelegate(RemoveDelegateRequest request)
		{
			return base.Channel.RemoveDelegate(request);
		}

		// Token: 0x06009F94 RID: 40852 RVA: 0x0040E078 File Offset: 0x0040C278
		public ServerVersionInfo RemoveDelegate(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, RemoveDelegateType RemoveDelegate1, out RemoveDelegateResponseMessageType RemoveDelegateResponse1)
		{
			RemoveDelegateResponse removeDelegateResponse = ((ExchangeServicePortType)this).RemoveDelegate(new RemoveDelegateRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				RemoveDelegate = RemoveDelegate1
			});
			RemoveDelegateResponse1 = removeDelegateResponse.RemoveDelegateResponse1;
			return removeDelegateResponse.ServerVersionInfo;
		}

		// Token: 0x06009F95 RID: 40853 RVA: 0x0040E0C7 File Offset: 0x0040C2C7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		UpdateDelegateResponse ExchangeServicePortType.UpdateDelegate(UpdateDelegateRequest request)
		{
			return base.Channel.UpdateDelegate(request);
		}

		// Token: 0x06009F96 RID: 40854 RVA: 0x0040E0D8 File Offset: 0x0040C2D8
		public ServerVersionInfo UpdateDelegate(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, UpdateDelegateType UpdateDelegate1, out UpdateDelegateResponseMessageType UpdateDelegateResponse1)
		{
			UpdateDelegateResponse updateDelegateResponse = ((ExchangeServicePortType)this).UpdateDelegate(new UpdateDelegateRequest
			{
				ExchangeImpersonation = ExchangeImpersonation,
				SerializedSecurityContext = SerializedSecurityContext,
				MailboxCulture = MailboxCulture,
				RequestServerVersion = RequestServerVersion,
				UpdateDelegate = UpdateDelegate1
			});
			UpdateDelegateResponse1 = updateDelegateResponse.UpdateDelegateResponse1;
			return updateDelegateResponse.ServerVersionInfo;
		}

		// Token: 0x06009F97 RID: 40855 RVA: 0x0040E127 File Offset: 0x0040C327
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		GetUserAvailabilityResponse ExchangeServicePortType.GetUserAvailability(GetUserAvailabilityRequest request)
		{
			return base.Channel.GetUserAvailability(request);
		}

		// Token: 0x06009F98 RID: 40856 RVA: 0x0040E138 File Offset: 0x0040C338
		public ServerVersionInfo GetUserAvailability(SerializedSecurityContextType SerializedSecurityContext, AvailabilityProxyRequestType ProxyRequestTypeHeader, GetUserAvailabilityRequestType GetUserAvailabilityRequest1, out GetUserAvailabilityResponseType GetUserAvailabilityResponse1)
		{
			GetUserAvailabilityResponse userAvailability = ((ExchangeServicePortType)this).GetUserAvailability(new GetUserAvailabilityRequest
			{
				SerializedSecurityContext = SerializedSecurityContext,
				ProxyRequestTypeHeader = ProxyRequestTypeHeader,
				GetUserAvailabilityRequest1 = GetUserAvailabilityRequest1
			});
			GetUserAvailabilityResponse1 = userAvailability.GetUserAvailabilityResponse1;
			return userAvailability.ServerVersionInfo;
		}

		// Token: 0x06009F99 RID: 40857 RVA: 0x0040E177 File Offset: 0x0040C377
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		GetUserOofSettingsResponse1 ExchangeServicePortType.GetUserOofSettings(GetUserOofSettingsRequest1 request)
		{
			return base.Channel.GetUserOofSettings(request);
		}

		// Token: 0x06009F9A RID: 40858 RVA: 0x0040E188 File Offset: 0x0040C388
		public ServerVersionInfo GetUserOofSettings(GetUserOofSettingsRequest GetUserOofSettingsRequest, out GetUserOofSettingsResponse GetUserOofSettingsResponse)
		{
			GetUserOofSettingsResponse1 userOofSettings = ((ExchangeServicePortType)this).GetUserOofSettings(new GetUserOofSettingsRequest1
			{
				GetUserOofSettingsRequest = GetUserOofSettingsRequest
			});
			GetUserOofSettingsResponse = userOofSettings.GetUserOofSettingsResponse;
			return userOofSettings.ServerVersionInfo;
		}

		// Token: 0x06009F9B RID: 40859 RVA: 0x0040E1B8 File Offset: 0x0040C3B8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		SetUserOofSettingsResponse1 ExchangeServicePortType.SetUserOofSettings(SetUserOofSettingsRequest1 request)
		{
			return base.Channel.SetUserOofSettings(request);
		}

		// Token: 0x06009F9C RID: 40860 RVA: 0x0040E1C8 File Offset: 0x0040C3C8
		public ServerVersionInfo SetUserOofSettings(SetUserOofSettingsRequest SetUserOofSettingsRequest, out SetUserOofSettingsResponse SetUserOofSettingsResponse)
		{
			SetUserOofSettingsResponse1 setUserOofSettingsResponse = ((ExchangeServicePortType)this).SetUserOofSettings(new SetUserOofSettingsRequest1
			{
				SetUserOofSettingsRequest = SetUserOofSettingsRequest
			});
			SetUserOofSettingsResponse = setUserOofSettingsResponse.SetUserOofSettingsResponse;
			return setUserOofSettingsResponse.ServerVersionInfo;
		}
	}
}
