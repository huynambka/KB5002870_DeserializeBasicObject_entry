using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[WebServiceBinding(Name = "ExchangeServiceBinding", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
[XmlInclude(typeof(AttachmentType))]
[XmlInclude(typeof(AttendeeConflictData))]
[XmlInclude(typeof(BaseEmailAddressType))]
[XmlInclude(typeof(BaseFolderIdType))]
[XmlInclude(typeof(BaseFolderType))]
[XmlInclude(typeof(BaseGroupByType))]
[XmlInclude(typeof(BaseItemIdType))]
[XmlInclude(typeof(BasePagingType))]
[XmlInclude(typeof(BasePermissionType))]
[XmlInclude(typeof(BaseRequestType))]
[XmlInclude(typeof(BaseResponseMessageType))]
[XmlInclude(typeof(BaseSubscriptionRequestType))]
[XmlInclude(typeof(ChangeDescriptionType))]
[XmlInclude(typeof(RecurrencePatternBaseType))]
[XmlInclude(typeof(RecurrenceRangeBaseType))]
public class ExchangeServiceBinding : SoapHttpClientProtocol
{
	private ExchangeImpersonationType exchangeImpersonationField;

	private SerializedSecurityContextType serializedSecurityContextField;

	private language mailboxCultureField;

	private RequestServerVersion requestServerVersionValueField;

	private ServerVersionInfo serverVersionInfoValueField;

	private SendOrPostCallback ResolveNamesOperationCompleted;

	private SendOrPostCallback ExpandDLOperationCompleted;

	private SendOrPostCallback FindFolderOperationCompleted;

	private SendOrPostCallback FindItemOperationCompleted;

	private SendOrPostCallback GetFolderOperationCompleted;

	private SendOrPostCallback ConvertIdOperationCompleted;

	private SendOrPostCallback CreateFolderOperationCompleted;

	private SendOrPostCallback DeleteFolderOperationCompleted;

	private SendOrPostCallback UpdateFolderOperationCompleted;

	private SendOrPostCallback MoveFolderOperationCompleted;

	private SendOrPostCallback CopyFolderOperationCompleted;

	private SendOrPostCallback SubscribeOperationCompleted;

	private SendOrPostCallback UnsubscribeOperationCompleted;

	private SendOrPostCallback GetEventsOperationCompleted;

	private SendOrPostCallback SyncFolderHierarchyOperationCompleted;

	private SendOrPostCallback SyncFolderItemsOperationCompleted;

	private SendOrPostCallback CreateManagedFolderOperationCompleted;

	private SendOrPostCallback GetItemOperationCompleted;

	private SendOrPostCallback CreateItemOperationCompleted;

	private SendOrPostCallback DeleteItemOperationCompleted;

	private SendOrPostCallback UpdateItemOperationCompleted;

	private SendOrPostCallback SendItemOperationCompleted;

	private SendOrPostCallback MoveItemOperationCompleted;

	private SendOrPostCallback CopyItemOperationCompleted;

	private SendOrPostCallback CreateAttachmentOperationCompleted;

	private SendOrPostCallback DeleteAttachmentOperationCompleted;

	private SendOrPostCallback GetAttachmentOperationCompleted;

	private SendOrPostCallback GetDelegateOperationCompleted;

	private SendOrPostCallback AddDelegateOperationCompleted;

	private SendOrPostCallback RemoveDelegateOperationCompleted;

	private SendOrPostCallback UpdateDelegateOperationCompleted;

	private AvailabilityProxyRequestType proxyRequestTypeHeaderField;

	private SendOrPostCallback GetUserAvailabilityOperationCompleted;

	private SendOrPostCallback GetUserOofSettingsOperationCompleted;

	private SendOrPostCallback SetUserOofSettingsOperationCompleted;

	public ExchangeImpersonationType ExchangeImpersonation
	{
		get
		{
			return exchangeImpersonationField;
		}
		set
		{
			exchangeImpersonationField = value;
		}
	}

	public SerializedSecurityContextType SerializedSecurityContext
	{
		get
		{
			return serializedSecurityContextField;
		}
		set
		{
			serializedSecurityContextField = value;
		}
	}

	public language MailboxCulture
	{
		get
		{
			return mailboxCultureField;
		}
		set
		{
			mailboxCultureField = value;
		}
	}

	public RequestServerVersion RequestServerVersionValue
	{
		get
		{
			return requestServerVersionValueField;
		}
		set
		{
			requestServerVersionValueField = value;
		}
	}

	public ServerVersionInfo ServerVersionInfoValue
	{
		get
		{
			return serverVersionInfoValueField;
		}
		set
		{
			serverVersionInfoValueField = value;
		}
	}

	public AvailabilityProxyRequestType ProxyRequestTypeHeader
	{
		get
		{
			return proxyRequestTypeHeaderField;
		}
		set
		{
			proxyRequestTypeHeaderField = value;
		}
	}

	public event ResolveNamesCompletedEventHandler ResolveNamesCompleted;

	public event ExpandDLCompletedEventHandler ExpandDLCompleted;

	public event FindFolderCompletedEventHandler FindFolderCompleted;

	public event FindItemCompletedEventHandler FindItemCompleted;

	public event GetFolderCompletedEventHandler GetFolderCompleted;

	public event ConvertIdCompletedEventHandler ConvertIdCompleted;

	public event CreateFolderCompletedEventHandler CreateFolderCompleted;

	public event DeleteFolderCompletedEventHandler DeleteFolderCompleted;

	public event UpdateFolderCompletedEventHandler UpdateFolderCompleted;

	public event MoveFolderCompletedEventHandler MoveFolderCompleted;

	public event CopyFolderCompletedEventHandler CopyFolderCompleted;

	public event SubscribeCompletedEventHandler SubscribeCompleted;

	public event UnsubscribeCompletedEventHandler UnsubscribeCompleted;

	public event GetEventsCompletedEventHandler GetEventsCompleted;

	public event SyncFolderHierarchyCompletedEventHandler SyncFolderHierarchyCompleted;

	public event SyncFolderItemsCompletedEventHandler SyncFolderItemsCompleted;

	public event CreateManagedFolderCompletedEventHandler CreateManagedFolderCompleted;

	public event GetItemCompletedEventHandler GetItemCompleted;

	public event CreateItemCompletedEventHandler CreateItemCompleted;

	public event DeleteItemCompletedEventHandler DeleteItemCompleted;

	public event UpdateItemCompletedEventHandler UpdateItemCompleted;

	public event SendItemCompletedEventHandler SendItemCompleted;

	public event MoveItemCompletedEventHandler MoveItemCompleted;

	public event CopyItemCompletedEventHandler CopyItemCompleted;

	public event CreateAttachmentCompletedEventHandler CreateAttachmentCompleted;

	public event DeleteAttachmentCompletedEventHandler DeleteAttachmentCompleted;

	public event GetAttachmentCompletedEventHandler GetAttachmentCompleted;

	public event GetDelegateCompletedEventHandler GetDelegateCompleted;

	public event AddDelegateCompletedEventHandler AddDelegateCompleted;

	public event RemoveDelegateCompletedEventHandler RemoveDelegateCompleted;

	public event UpdateDelegateCompletedEventHandler UpdateDelegateCompleted;

	public event GetUserAvailabilityCompletedEventHandler GetUserAvailabilityCompleted;

	public event GetUserOofSettingsCompletedEventHandler GetUserOofSettingsCompleted;

	public event SetUserOofSettingsCompletedEventHandler SetUserOofSettingsCompleted;

	protected override XmlReader GetReaderForMessage(SoapClientMessage message, int bufferSize)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CheckCharacters = false;
		return XmlReader.Create(message.Stream, xmlReaderSettings);
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/ResolveNames", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("ResolveNamesResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public ResolveNamesResponseType ResolveNames([XmlElement("ResolveNames", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] ResolveNamesType ResolveNames1)
	{
		object[] array = Invoke("ResolveNames", new object[1] { ResolveNames1 });
		return (ResolveNamesResponseType)array[0];
	}

	public IAsyncResult BeginResolveNames(ResolveNamesType ResolveNames1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("ResolveNames", new object[1] { ResolveNames1 }, callback, asyncState);
	}

	public ResolveNamesResponseType EndResolveNames(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (ResolveNamesResponseType)array[0];
	}

	public void ResolveNamesAsync(ResolveNamesType ResolveNames1)
	{
		ResolveNamesAsync(ResolveNames1, null);
	}

	public void ResolveNamesAsync(ResolveNamesType ResolveNames1, object userState)
	{
		if (ResolveNamesOperationCompleted == null)
		{
			ResolveNamesOperationCompleted = OnResolveNamesOperationCompleted;
		}
		InvokeAsync("ResolveNames", new object[1] { ResolveNames1 }, ResolveNamesOperationCompleted, userState);
	}

	private void OnResolveNamesOperationCompleted(object arg)
	{
		if (this.ResolveNamesCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ResolveNamesCompleted(this, new ResolveNamesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/ExpandDL", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("ExpandDLResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public ExpandDLResponseType ExpandDL([XmlElement("ExpandDL", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] ExpandDLType ExpandDL1)
	{
		object[] array = Invoke("ExpandDL", new object[1] { ExpandDL1 });
		return (ExpandDLResponseType)array[0];
	}

	public IAsyncResult BeginExpandDL(ExpandDLType ExpandDL1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("ExpandDL", new object[1] { ExpandDL1 }, callback, asyncState);
	}

	public ExpandDLResponseType EndExpandDL(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (ExpandDLResponseType)array[0];
	}

	public void ExpandDLAsync(ExpandDLType ExpandDL1)
	{
		ExpandDLAsync(ExpandDL1, null);
	}

	public void ExpandDLAsync(ExpandDLType ExpandDL1, object userState)
	{
		if (ExpandDLOperationCompleted == null)
		{
			ExpandDLOperationCompleted = OnExpandDLOperationCompleted;
		}
		InvokeAsync("ExpandDL", new object[1] { ExpandDL1 }, ExpandDLOperationCompleted, userState);
	}

	private void OnExpandDLOperationCompleted(object arg)
	{
		if (this.ExpandDLCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ExpandDLCompleted(this, new ExpandDLCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/FindFolder", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("FindFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public FindFolderResponseType FindFolder([XmlElement("FindFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] FindFolderType FindFolder1)
	{
		object[] array = Invoke("FindFolder", new object[1] { FindFolder1 });
		return (FindFolderResponseType)array[0];
	}

	public IAsyncResult BeginFindFolder(FindFolderType FindFolder1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("FindFolder", new object[1] { FindFolder1 }, callback, asyncState);
	}

	public FindFolderResponseType EndFindFolder(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (FindFolderResponseType)array[0];
	}

	public void FindFolderAsync(FindFolderType FindFolder1)
	{
		FindFolderAsync(FindFolder1, null);
	}

	public void FindFolderAsync(FindFolderType FindFolder1, object userState)
	{
		if (FindFolderOperationCompleted == null)
		{
			FindFolderOperationCompleted = OnFindFolderOperationCompleted;
		}
		InvokeAsync("FindFolder", new object[1] { FindFolder1 }, FindFolderOperationCompleted, userState);
	}

	private void OnFindFolderOperationCompleted(object arg)
	{
		if (this.FindFolderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.FindFolderCompleted(this, new FindFolderCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/FindItem", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("FindItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public FindItemResponseType FindItem([XmlElement("FindItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] FindItemType FindItem1)
	{
		object[] array = Invoke("FindItem", new object[1] { FindItem1 });
		return (FindItemResponseType)array[0];
	}

	public IAsyncResult BeginFindItem(FindItemType FindItem1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("FindItem", new object[1] { FindItem1 }, callback, asyncState);
	}

	public FindItemResponseType EndFindItem(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (FindItemResponseType)array[0];
	}

	public void FindItemAsync(FindItemType FindItem1)
	{
		FindItemAsync(FindItem1, null);
	}

	public void FindItemAsync(FindItemType FindItem1, object userState)
	{
		if (FindItemOperationCompleted == null)
		{
			FindItemOperationCompleted = OnFindItemOperationCompleted;
		}
		InvokeAsync("FindItem", new object[1] { FindItem1 }, FindItemOperationCompleted, userState);
	}

	private void OnFindItemOperationCompleted(object arg)
	{
		if (this.FindItemCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.FindItemCompleted(this, new FindItemCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/GetFolder", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetFolderResponseType GetFolder([XmlElement("GetFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetFolderType GetFolder1)
	{
		object[] array = Invoke("GetFolder", new object[1] { GetFolder1 });
		return (GetFolderResponseType)array[0];
	}

	public IAsyncResult BeginGetFolder(GetFolderType GetFolder1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetFolder", new object[1] { GetFolder1 }, callback, asyncState);
	}

	public GetFolderResponseType EndGetFolder(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (GetFolderResponseType)array[0];
	}

	public void GetFolderAsync(GetFolderType GetFolder1)
	{
		GetFolderAsync(GetFolder1, null);
	}

	public void GetFolderAsync(GetFolderType GetFolder1, object userState)
	{
		if (GetFolderOperationCompleted == null)
		{
			GetFolderOperationCompleted = OnGetFolderOperationCompleted;
		}
		InvokeAsync("GetFolder", new object[1] { GetFolder1 }, GetFolderOperationCompleted, userState);
	}

	private void OnGetFolderOperationCompleted(object arg)
	{
		if (this.GetFolderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetFolderCompleted(this, new GetFolderCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/ConvertId", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("ConvertIdResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public ConvertIdResponseType ConvertId([XmlElement("ConvertId", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] ConvertIdType ConvertId1)
	{
		object[] array = Invoke("ConvertId", new object[1] { ConvertId1 });
		return (ConvertIdResponseType)array[0];
	}

	public IAsyncResult BeginConvertId(ConvertIdType ConvertId1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("ConvertId", new object[1] { ConvertId1 }, callback, asyncState);
	}

	public ConvertIdResponseType EndConvertId(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (ConvertIdResponseType)array[0];
	}

	public void ConvertIdAsync(ConvertIdType ConvertId1)
	{
		ConvertIdAsync(ConvertId1, null);
	}

	public void ConvertIdAsync(ConvertIdType ConvertId1, object userState)
	{
		if (ConvertIdOperationCompleted == null)
		{
			ConvertIdOperationCompleted = OnConvertIdOperationCompleted;
		}
		InvokeAsync("ConvertId", new object[1] { ConvertId1 }, ConvertIdOperationCompleted, userState);
	}

	private void OnConvertIdOperationCompleted(object arg)
	{
		if (this.ConvertIdCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ConvertIdCompleted(this, new ConvertIdCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/CreateFolder", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CreateFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CreateFolderResponseType CreateFolder([XmlElement("CreateFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CreateFolderType CreateFolder1)
	{
		object[] array = Invoke("CreateFolder", new object[1] { CreateFolder1 });
		return (CreateFolderResponseType)array[0];
	}

	public IAsyncResult BeginCreateFolder(CreateFolderType CreateFolder1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateFolder", new object[1] { CreateFolder1 }, callback, asyncState);
	}

	public CreateFolderResponseType EndCreateFolder(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (CreateFolderResponseType)array[0];
	}

	public void CreateFolderAsync(CreateFolderType CreateFolder1)
	{
		CreateFolderAsync(CreateFolder1, null);
	}

	public void CreateFolderAsync(CreateFolderType CreateFolder1, object userState)
	{
		if (CreateFolderOperationCompleted == null)
		{
			CreateFolderOperationCompleted = OnCreateFolderOperationCompleted;
		}
		InvokeAsync("CreateFolder", new object[1] { CreateFolder1 }, CreateFolderOperationCompleted, userState);
	}

	private void OnCreateFolderOperationCompleted(object arg)
	{
		if (this.CreateFolderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CreateFolderCompleted(this, new CreateFolderCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/DeleteFolder", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("DeleteFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public DeleteFolderResponseType DeleteFolder([XmlElement("DeleteFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] DeleteFolderType DeleteFolder1)
	{
		object[] array = Invoke("DeleteFolder", new object[1] { DeleteFolder1 });
		return (DeleteFolderResponseType)array[0];
	}

	public IAsyncResult BeginDeleteFolder(DeleteFolderType DeleteFolder1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteFolder", new object[1] { DeleteFolder1 }, callback, asyncState);
	}

	public DeleteFolderResponseType EndDeleteFolder(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DeleteFolderResponseType)array[0];
	}

	public void DeleteFolderAsync(DeleteFolderType DeleteFolder1)
	{
		DeleteFolderAsync(DeleteFolder1, null);
	}

	public void DeleteFolderAsync(DeleteFolderType DeleteFolder1, object userState)
	{
		if (DeleteFolderOperationCompleted == null)
		{
			DeleteFolderOperationCompleted = OnDeleteFolderOperationCompleted;
		}
		InvokeAsync("DeleteFolder", new object[1] { DeleteFolder1 }, DeleteFolderOperationCompleted, userState);
	}

	private void OnDeleteFolderOperationCompleted(object arg)
	{
		if (this.DeleteFolderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.DeleteFolderCompleted(this, new DeleteFolderCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/UpdateFolder", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("UpdateFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public UpdateFolderResponseType UpdateFolder([XmlElement("UpdateFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] UpdateFolderType UpdateFolder1)
	{
		object[] array = Invoke("UpdateFolder", new object[1] { UpdateFolder1 });
		return (UpdateFolderResponseType)array[0];
	}

	public IAsyncResult BeginUpdateFolder(UpdateFolderType UpdateFolder1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateFolder", new object[1] { UpdateFolder1 }, callback, asyncState);
	}

	public UpdateFolderResponseType EndUpdateFolder(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (UpdateFolderResponseType)array[0];
	}

	public void UpdateFolderAsync(UpdateFolderType UpdateFolder1)
	{
		UpdateFolderAsync(UpdateFolder1, null);
	}

	public void UpdateFolderAsync(UpdateFolderType UpdateFolder1, object userState)
	{
		if (UpdateFolderOperationCompleted == null)
		{
			UpdateFolderOperationCompleted = OnUpdateFolderOperationCompleted;
		}
		InvokeAsync("UpdateFolder", new object[1] { UpdateFolder1 }, UpdateFolderOperationCompleted, userState);
	}

	private void OnUpdateFolderOperationCompleted(object arg)
	{
		if (this.UpdateFolderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.UpdateFolderCompleted(this, new UpdateFolderCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/MoveFolder", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("MoveFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public MoveFolderResponseType MoveFolder([XmlElement("MoveFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] MoveFolderType MoveFolder1)
	{
		object[] array = Invoke("MoveFolder", new object[1] { MoveFolder1 });
		return (MoveFolderResponseType)array[0];
	}

	public IAsyncResult BeginMoveFolder(MoveFolderType MoveFolder1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("MoveFolder", new object[1] { MoveFolder1 }, callback, asyncState);
	}

	public MoveFolderResponseType EndMoveFolder(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MoveFolderResponseType)array[0];
	}

	public void MoveFolderAsync(MoveFolderType MoveFolder1)
	{
		MoveFolderAsync(MoveFolder1, null);
	}

	public void MoveFolderAsync(MoveFolderType MoveFolder1, object userState)
	{
		if (MoveFolderOperationCompleted == null)
		{
			MoveFolderOperationCompleted = OnMoveFolderOperationCompleted;
		}
		InvokeAsync("MoveFolder", new object[1] { MoveFolder1 }, MoveFolderOperationCompleted, userState);
	}

	private void OnMoveFolderOperationCompleted(object arg)
	{
		if (this.MoveFolderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.MoveFolderCompleted(this, new MoveFolderCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/CopyFolder", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CopyFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CopyFolderResponseType CopyFolder([XmlElement("CopyFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CopyFolderType CopyFolder1)
	{
		object[] array = Invoke("CopyFolder", new object[1] { CopyFolder1 });
		return (CopyFolderResponseType)array[0];
	}

	public IAsyncResult BeginCopyFolder(CopyFolderType CopyFolder1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CopyFolder", new object[1] { CopyFolder1 }, callback, asyncState);
	}

	public CopyFolderResponseType EndCopyFolder(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (CopyFolderResponseType)array[0];
	}

	public void CopyFolderAsync(CopyFolderType CopyFolder1)
	{
		CopyFolderAsync(CopyFolder1, null);
	}

	public void CopyFolderAsync(CopyFolderType CopyFolder1, object userState)
	{
		if (CopyFolderOperationCompleted == null)
		{
			CopyFolderOperationCompleted = OnCopyFolderOperationCompleted;
		}
		InvokeAsync("CopyFolder", new object[1] { CopyFolder1 }, CopyFolderOperationCompleted, userState);
	}

	private void OnCopyFolderOperationCompleted(object arg)
	{
		if (this.CopyFolderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CopyFolderCompleted(this, new CopyFolderCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/Subscribe", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("SubscribeResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public SubscribeResponseType Subscribe([XmlElement("Subscribe", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] SubscribeType Subscribe1)
	{
		object[] array = Invoke("Subscribe", new object[1] { Subscribe1 });
		return (SubscribeResponseType)array[0];
	}

	public IAsyncResult BeginSubscribe(SubscribeType Subscribe1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("Subscribe", new object[1] { Subscribe1 }, callback, asyncState);
	}

	public SubscribeResponseType EndSubscribe(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (SubscribeResponseType)array[0];
	}

	public void SubscribeAsync(SubscribeType Subscribe1)
	{
		SubscribeAsync(Subscribe1, null);
	}

	public void SubscribeAsync(SubscribeType Subscribe1, object userState)
	{
		if (SubscribeOperationCompleted == null)
		{
			SubscribeOperationCompleted = OnSubscribeOperationCompleted;
		}
		InvokeAsync("Subscribe", new object[1] { Subscribe1 }, SubscribeOperationCompleted, userState);
	}

	private void OnSubscribeOperationCompleted(object arg)
	{
		if (this.SubscribeCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SubscribeCompleted(this, new SubscribeCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/Unsubscribe", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("UnsubscribeResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public UnsubscribeResponseType Unsubscribe([XmlElement("Unsubscribe", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] UnsubscribeType Unsubscribe1)
	{
		object[] array = Invoke("Unsubscribe", new object[1] { Unsubscribe1 });
		return (UnsubscribeResponseType)array[0];
	}

	public IAsyncResult BeginUnsubscribe(UnsubscribeType Unsubscribe1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("Unsubscribe", new object[1] { Unsubscribe1 }, callback, asyncState);
	}

	public UnsubscribeResponseType EndUnsubscribe(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (UnsubscribeResponseType)array[0];
	}

	public void UnsubscribeAsync(UnsubscribeType Unsubscribe1)
	{
		UnsubscribeAsync(Unsubscribe1, null);
	}

	public void UnsubscribeAsync(UnsubscribeType Unsubscribe1, object userState)
	{
		if (UnsubscribeOperationCompleted == null)
		{
			UnsubscribeOperationCompleted = OnUnsubscribeOperationCompleted;
		}
		InvokeAsync("Unsubscribe", new object[1] { Unsubscribe1 }, UnsubscribeOperationCompleted, userState);
	}

	private void OnUnsubscribeOperationCompleted(object arg)
	{
		if (this.UnsubscribeCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.UnsubscribeCompleted(this, new UnsubscribeCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/GetEvents", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetEventsResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetEventsResponseType GetEvents([XmlElement("GetEvents", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetEventsType GetEvents1)
	{
		object[] array = Invoke("GetEvents", new object[1] { GetEvents1 });
		return (GetEventsResponseType)array[0];
	}

	public IAsyncResult BeginGetEvents(GetEventsType GetEvents1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetEvents", new object[1] { GetEvents1 }, callback, asyncState);
	}

	public GetEventsResponseType EndGetEvents(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (GetEventsResponseType)array[0];
	}

	public void GetEventsAsync(GetEventsType GetEvents1)
	{
		GetEventsAsync(GetEvents1, null);
	}

	public void GetEventsAsync(GetEventsType GetEvents1, object userState)
	{
		if (GetEventsOperationCompleted == null)
		{
			GetEventsOperationCompleted = OnGetEventsOperationCompleted;
		}
		InvokeAsync("GetEvents", new object[1] { GetEvents1 }, GetEventsOperationCompleted, userState);
	}

	private void OnGetEventsOperationCompleted(object arg)
	{
		if (this.GetEventsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetEventsCompleted(this, new GetEventsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/SyncFolderHierarchy", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("SyncFolderHierarchyResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public SyncFolderHierarchyResponseType SyncFolderHierarchy([XmlElement("SyncFolderHierarchy", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] SyncFolderHierarchyType SyncFolderHierarchy1)
	{
		object[] array = Invoke("SyncFolderHierarchy", new object[1] { SyncFolderHierarchy1 });
		return (SyncFolderHierarchyResponseType)array[0];
	}

	public IAsyncResult BeginSyncFolderHierarchy(SyncFolderHierarchyType SyncFolderHierarchy1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SyncFolderHierarchy", new object[1] { SyncFolderHierarchy1 }, callback, asyncState);
	}

	public SyncFolderHierarchyResponseType EndSyncFolderHierarchy(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (SyncFolderHierarchyResponseType)array[0];
	}

	public void SyncFolderHierarchyAsync(SyncFolderHierarchyType SyncFolderHierarchy1)
	{
		SyncFolderHierarchyAsync(SyncFolderHierarchy1, null);
	}

	public void SyncFolderHierarchyAsync(SyncFolderHierarchyType SyncFolderHierarchy1, object userState)
	{
		if (SyncFolderHierarchyOperationCompleted == null)
		{
			SyncFolderHierarchyOperationCompleted = OnSyncFolderHierarchyOperationCompleted;
		}
		InvokeAsync("SyncFolderHierarchy", new object[1] { SyncFolderHierarchy1 }, SyncFolderHierarchyOperationCompleted, userState);
	}

	private void OnSyncFolderHierarchyOperationCompleted(object arg)
	{
		if (this.SyncFolderHierarchyCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SyncFolderHierarchyCompleted(this, new SyncFolderHierarchyCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/SyncFolderItems", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("SyncFolderItemsResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public SyncFolderItemsResponseType SyncFolderItems([XmlElement("SyncFolderItems", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] SyncFolderItemsType SyncFolderItems1)
	{
		object[] array = Invoke("SyncFolderItems", new object[1] { SyncFolderItems1 });
		return (SyncFolderItemsResponseType)array[0];
	}

	public IAsyncResult BeginSyncFolderItems(SyncFolderItemsType SyncFolderItems1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SyncFolderItems", new object[1] { SyncFolderItems1 }, callback, asyncState);
	}

	public SyncFolderItemsResponseType EndSyncFolderItems(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (SyncFolderItemsResponseType)array[0];
	}

	public void SyncFolderItemsAsync(SyncFolderItemsType SyncFolderItems1)
	{
		SyncFolderItemsAsync(SyncFolderItems1, null);
	}

	public void SyncFolderItemsAsync(SyncFolderItemsType SyncFolderItems1, object userState)
	{
		if (SyncFolderItemsOperationCompleted == null)
		{
			SyncFolderItemsOperationCompleted = OnSyncFolderItemsOperationCompleted;
		}
		InvokeAsync("SyncFolderItems", new object[1] { SyncFolderItems1 }, SyncFolderItemsOperationCompleted, userState);
	}

	private void OnSyncFolderItemsOperationCompleted(object arg)
	{
		if (this.SyncFolderItemsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SyncFolderItemsCompleted(this, new SyncFolderItemsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/CreateManagedFolder", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CreateManagedFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CreateManagedFolderResponseType CreateManagedFolder([XmlElement("CreateManagedFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CreateManagedFolderRequestType CreateManagedFolder1)
	{
		object[] array = Invoke("CreateManagedFolder", new object[1] { CreateManagedFolder1 });
		return (CreateManagedFolderResponseType)array[0];
	}

	public IAsyncResult BeginCreateManagedFolder(CreateManagedFolderRequestType CreateManagedFolder1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateManagedFolder", new object[1] { CreateManagedFolder1 }, callback, asyncState);
	}

	public CreateManagedFolderResponseType EndCreateManagedFolder(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (CreateManagedFolderResponseType)array[0];
	}

	public void CreateManagedFolderAsync(CreateManagedFolderRequestType CreateManagedFolder1)
	{
		CreateManagedFolderAsync(CreateManagedFolder1, null);
	}

	public void CreateManagedFolderAsync(CreateManagedFolderRequestType CreateManagedFolder1, object userState)
	{
		if (CreateManagedFolderOperationCompleted == null)
		{
			CreateManagedFolderOperationCompleted = OnCreateManagedFolderOperationCompleted;
		}
		InvokeAsync("CreateManagedFolder", new object[1] { CreateManagedFolder1 }, CreateManagedFolderOperationCompleted, userState);
	}

	private void OnCreateManagedFolderOperationCompleted(object arg)
	{
		if (this.CreateManagedFolderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CreateManagedFolderCompleted(this, new CreateManagedFolderCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/GetItem", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetItemResponseType GetItem([XmlElement("GetItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetItemType GetItem1)
	{
		object[] array = Invoke("GetItem", new object[1] { GetItem1 });
		return (GetItemResponseType)array[0];
	}

	public IAsyncResult BeginGetItem(GetItemType GetItem1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetItem", new object[1] { GetItem1 }, callback, asyncState);
	}

	public GetItemResponseType EndGetItem(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (GetItemResponseType)array[0];
	}

	public void GetItemAsync(GetItemType GetItem1)
	{
		GetItemAsync(GetItem1, null);
	}

	public void GetItemAsync(GetItemType GetItem1, object userState)
	{
		if (GetItemOperationCompleted == null)
		{
			GetItemOperationCompleted = OnGetItemOperationCompleted;
		}
		InvokeAsync("GetItem", new object[1] { GetItem1 }, GetItemOperationCompleted, userState);
	}

	private void OnGetItemOperationCompleted(object arg)
	{
		if (this.GetItemCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetItemCompleted(this, new GetItemCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/CreateItem", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CreateItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CreateItemResponseType CreateItem([XmlElement("CreateItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CreateItemType CreateItem1)
	{
		object[] array = Invoke("CreateItem", new object[1] { CreateItem1 });
		return (CreateItemResponseType)array[0];
	}

	public IAsyncResult BeginCreateItem(CreateItemType CreateItem1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateItem", new object[1] { CreateItem1 }, callback, asyncState);
	}

	public CreateItemResponseType EndCreateItem(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (CreateItemResponseType)array[0];
	}

	public void CreateItemAsync(CreateItemType CreateItem1)
	{
		CreateItemAsync(CreateItem1, null);
	}

	public void CreateItemAsync(CreateItemType CreateItem1, object userState)
	{
		if (CreateItemOperationCompleted == null)
		{
			CreateItemOperationCompleted = OnCreateItemOperationCompleted;
		}
		InvokeAsync("CreateItem", new object[1] { CreateItem1 }, CreateItemOperationCompleted, userState);
	}

	private void OnCreateItemOperationCompleted(object arg)
	{
		if (this.CreateItemCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CreateItemCompleted(this, new CreateItemCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/DeleteItem", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("DeleteItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public DeleteItemResponseType DeleteItem([XmlElement("DeleteItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] DeleteItemType DeleteItem1)
	{
		object[] array = Invoke("DeleteItem", new object[1] { DeleteItem1 });
		return (DeleteItemResponseType)array[0];
	}

	public IAsyncResult BeginDeleteItem(DeleteItemType DeleteItem1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteItem", new object[1] { DeleteItem1 }, callback, asyncState);
	}

	public DeleteItemResponseType EndDeleteItem(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DeleteItemResponseType)array[0];
	}

	public void DeleteItemAsync(DeleteItemType DeleteItem1)
	{
		DeleteItemAsync(DeleteItem1, null);
	}

	public void DeleteItemAsync(DeleteItemType DeleteItem1, object userState)
	{
		if (DeleteItemOperationCompleted == null)
		{
			DeleteItemOperationCompleted = OnDeleteItemOperationCompleted;
		}
		InvokeAsync("DeleteItem", new object[1] { DeleteItem1 }, DeleteItemOperationCompleted, userState);
	}

	private void OnDeleteItemOperationCompleted(object arg)
	{
		if (this.DeleteItemCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.DeleteItemCompleted(this, new DeleteItemCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/UpdateItem", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("UpdateItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public UpdateItemResponseType UpdateItem([XmlElement("UpdateItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] UpdateItemType UpdateItem1)
	{
		object[] array = Invoke("UpdateItem", new object[1] { UpdateItem1 });
		return (UpdateItemResponseType)array[0];
	}

	public IAsyncResult BeginUpdateItem(UpdateItemType UpdateItem1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateItem", new object[1] { UpdateItem1 }, callback, asyncState);
	}

	public UpdateItemResponseType EndUpdateItem(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (UpdateItemResponseType)array[0];
	}

	public void UpdateItemAsync(UpdateItemType UpdateItem1)
	{
		UpdateItemAsync(UpdateItem1, null);
	}

	public void UpdateItemAsync(UpdateItemType UpdateItem1, object userState)
	{
		if (UpdateItemOperationCompleted == null)
		{
			UpdateItemOperationCompleted = OnUpdateItemOperationCompleted;
		}
		InvokeAsync("UpdateItem", new object[1] { UpdateItem1 }, UpdateItemOperationCompleted, userState);
	}

	private void OnUpdateItemOperationCompleted(object arg)
	{
		if (this.UpdateItemCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.UpdateItemCompleted(this, new UpdateItemCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/SendItem", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("SendItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public SendItemResponseType SendItem([XmlElement("SendItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] SendItemType SendItem1)
	{
		object[] array = Invoke("SendItem", new object[1] { SendItem1 });
		return (SendItemResponseType)array[0];
	}

	public IAsyncResult BeginSendItem(SendItemType SendItem1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SendItem", new object[1] { SendItem1 }, callback, asyncState);
	}

	public SendItemResponseType EndSendItem(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (SendItemResponseType)array[0];
	}

	public void SendItemAsync(SendItemType SendItem1)
	{
		SendItemAsync(SendItem1, null);
	}

	public void SendItemAsync(SendItemType SendItem1, object userState)
	{
		if (SendItemOperationCompleted == null)
		{
			SendItemOperationCompleted = OnSendItemOperationCompleted;
		}
		InvokeAsync("SendItem", new object[1] { SendItem1 }, SendItemOperationCompleted, userState);
	}

	private void OnSendItemOperationCompleted(object arg)
	{
		if (this.SendItemCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SendItemCompleted(this, new SendItemCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/MoveItem", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("MoveItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public MoveItemResponseType MoveItem([XmlElement("MoveItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] MoveItemType MoveItem1)
	{
		object[] array = Invoke("MoveItem", new object[1] { MoveItem1 });
		return (MoveItemResponseType)array[0];
	}

	public IAsyncResult BeginMoveItem(MoveItemType MoveItem1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("MoveItem", new object[1] { MoveItem1 }, callback, asyncState);
	}

	public MoveItemResponseType EndMoveItem(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MoveItemResponseType)array[0];
	}

	public void MoveItemAsync(MoveItemType MoveItem1)
	{
		MoveItemAsync(MoveItem1, null);
	}

	public void MoveItemAsync(MoveItemType MoveItem1, object userState)
	{
		if (MoveItemOperationCompleted == null)
		{
			MoveItemOperationCompleted = OnMoveItemOperationCompleted;
		}
		InvokeAsync("MoveItem", new object[1] { MoveItem1 }, MoveItemOperationCompleted, userState);
	}

	private void OnMoveItemOperationCompleted(object arg)
	{
		if (this.MoveItemCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.MoveItemCompleted(this, new MoveItemCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/CopyItem", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CopyItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CopyItemResponseType CopyItem([XmlElement("CopyItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CopyItemType CopyItem1)
	{
		object[] array = Invoke("CopyItem", new object[1] { CopyItem1 });
		return (CopyItemResponseType)array[0];
	}

	public IAsyncResult BeginCopyItem(CopyItemType CopyItem1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CopyItem", new object[1] { CopyItem1 }, callback, asyncState);
	}

	public CopyItemResponseType EndCopyItem(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (CopyItemResponseType)array[0];
	}

	public void CopyItemAsync(CopyItemType CopyItem1)
	{
		CopyItemAsync(CopyItem1, null);
	}

	public void CopyItemAsync(CopyItemType CopyItem1, object userState)
	{
		if (CopyItemOperationCompleted == null)
		{
			CopyItemOperationCompleted = OnCopyItemOperationCompleted;
		}
		InvokeAsync("CopyItem", new object[1] { CopyItem1 }, CopyItemOperationCompleted, userState);
	}

	private void OnCopyItemOperationCompleted(object arg)
	{
		if (this.CopyItemCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CopyItemCompleted(this, new CopyItemCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/CreateAttachment", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CreateAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CreateAttachmentResponseType CreateAttachment([XmlElement("CreateAttachment", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CreateAttachmentType CreateAttachment1)
	{
		object[] array = Invoke("CreateAttachment", new object[1] { CreateAttachment1 });
		return (CreateAttachmentResponseType)array[0];
	}

	public IAsyncResult BeginCreateAttachment(CreateAttachmentType CreateAttachment1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateAttachment", new object[1] { CreateAttachment1 }, callback, asyncState);
	}

	public CreateAttachmentResponseType EndCreateAttachment(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (CreateAttachmentResponseType)array[0];
	}

	public void CreateAttachmentAsync(CreateAttachmentType CreateAttachment1)
	{
		CreateAttachmentAsync(CreateAttachment1, null);
	}

	public void CreateAttachmentAsync(CreateAttachmentType CreateAttachment1, object userState)
	{
		if (CreateAttachmentOperationCompleted == null)
		{
			CreateAttachmentOperationCompleted = OnCreateAttachmentOperationCompleted;
		}
		InvokeAsync("CreateAttachment", new object[1] { CreateAttachment1 }, CreateAttachmentOperationCompleted, userState);
	}

	private void OnCreateAttachmentOperationCompleted(object arg)
	{
		if (this.CreateAttachmentCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CreateAttachmentCompleted(this, new CreateAttachmentCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/DeleteAttachment", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("DeleteAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public DeleteAttachmentResponseType DeleteAttachment([XmlElement("DeleteAttachment", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] DeleteAttachmentType DeleteAttachment1)
	{
		object[] array = Invoke("DeleteAttachment", new object[1] { DeleteAttachment1 });
		return (DeleteAttachmentResponseType)array[0];
	}

	public IAsyncResult BeginDeleteAttachment(DeleteAttachmentType DeleteAttachment1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteAttachment", new object[1] { DeleteAttachment1 }, callback, asyncState);
	}

	public DeleteAttachmentResponseType EndDeleteAttachment(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DeleteAttachmentResponseType)array[0];
	}

	public void DeleteAttachmentAsync(DeleteAttachmentType DeleteAttachment1)
	{
		DeleteAttachmentAsync(DeleteAttachment1, null);
	}

	public void DeleteAttachmentAsync(DeleteAttachmentType DeleteAttachment1, object userState)
	{
		if (DeleteAttachmentOperationCompleted == null)
		{
			DeleteAttachmentOperationCompleted = OnDeleteAttachmentOperationCompleted;
		}
		InvokeAsync("DeleteAttachment", new object[1] { DeleteAttachment1 }, DeleteAttachmentOperationCompleted, userState);
	}

	private void OnDeleteAttachmentOperationCompleted(object arg)
	{
		if (this.DeleteAttachmentCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.DeleteAttachmentCompleted(this, new DeleteAttachmentCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/GetAttachment", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetAttachmentResponseType GetAttachment([XmlElement("GetAttachment", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetAttachmentType GetAttachment1)
	{
		object[] array = Invoke("GetAttachment", new object[1] { GetAttachment1 });
		return (GetAttachmentResponseType)array[0];
	}

	public IAsyncResult BeginGetAttachment(GetAttachmentType GetAttachment1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAttachment", new object[1] { GetAttachment1 }, callback, asyncState);
	}

	public GetAttachmentResponseType EndGetAttachment(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (GetAttachmentResponseType)array[0];
	}

	public void GetAttachmentAsync(GetAttachmentType GetAttachment1)
	{
		GetAttachmentAsync(GetAttachment1, null);
	}

	public void GetAttachmentAsync(GetAttachmentType GetAttachment1, object userState)
	{
		if (GetAttachmentOperationCompleted == null)
		{
			GetAttachmentOperationCompleted = OnGetAttachmentOperationCompleted;
		}
		InvokeAsync("GetAttachment", new object[1] { GetAttachment1 }, GetAttachmentOperationCompleted, userState);
	}

	private void OnGetAttachmentOperationCompleted(object arg)
	{
		if (this.GetAttachmentCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetAttachmentCompleted(this, new GetAttachmentCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/GetDelegate", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetDelegateResponseMessageType GetDelegate([XmlElement("GetDelegate", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetDelegateType GetDelegate1)
	{
		object[] array = Invoke("GetDelegate", new object[1] { GetDelegate1 });
		return (GetDelegateResponseMessageType)array[0];
	}

	public IAsyncResult BeginGetDelegate(GetDelegateType GetDelegate1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetDelegate", new object[1] { GetDelegate1 }, callback, asyncState);
	}

	public GetDelegateResponseMessageType EndGetDelegate(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (GetDelegateResponseMessageType)array[0];
	}

	public void GetDelegateAsync(GetDelegateType GetDelegate1)
	{
		GetDelegateAsync(GetDelegate1, null);
	}

	public void GetDelegateAsync(GetDelegateType GetDelegate1, object userState)
	{
		if (GetDelegateOperationCompleted == null)
		{
			GetDelegateOperationCompleted = OnGetDelegateOperationCompleted;
		}
		InvokeAsync("GetDelegate", new object[1] { GetDelegate1 }, GetDelegateOperationCompleted, userState);
	}

	private void OnGetDelegateOperationCompleted(object arg)
	{
		if (this.GetDelegateCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetDelegateCompleted(this, new GetDelegateCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/AddDelegate", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("AddDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public AddDelegateResponseMessageType AddDelegate([XmlElement("AddDelegate", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] AddDelegateType AddDelegate1)
	{
		object[] array = Invoke("AddDelegate", new object[1] { AddDelegate1 });
		return (AddDelegateResponseMessageType)array[0];
	}

	public IAsyncResult BeginAddDelegate(AddDelegateType AddDelegate1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("AddDelegate", new object[1] { AddDelegate1 }, callback, asyncState);
	}

	public AddDelegateResponseMessageType EndAddDelegate(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (AddDelegateResponseMessageType)array[0];
	}

	public void AddDelegateAsync(AddDelegateType AddDelegate1)
	{
		AddDelegateAsync(AddDelegate1, null);
	}

	public void AddDelegateAsync(AddDelegateType AddDelegate1, object userState)
	{
		if (AddDelegateOperationCompleted == null)
		{
			AddDelegateOperationCompleted = OnAddDelegateOperationCompleted;
		}
		InvokeAsync("AddDelegate", new object[1] { AddDelegate1 }, AddDelegateOperationCompleted, userState);
	}

	private void OnAddDelegateOperationCompleted(object arg)
	{
		if (this.AddDelegateCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.AddDelegateCompleted(this, new AddDelegateCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/RemoveDelegate", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("RemoveDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public RemoveDelegateResponseMessageType RemoveDelegate([XmlElement("RemoveDelegate", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] RemoveDelegateType RemoveDelegate1)
	{
		object[] array = Invoke("RemoveDelegate", new object[1] { RemoveDelegate1 });
		return (RemoveDelegateResponseMessageType)array[0];
	}

	public IAsyncResult BeginRemoveDelegate(RemoveDelegateType RemoveDelegate1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("RemoveDelegate", new object[1] { RemoveDelegate1 }, callback, asyncState);
	}

	public RemoveDelegateResponseMessageType EndRemoveDelegate(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (RemoveDelegateResponseMessageType)array[0];
	}

	public void RemoveDelegateAsync(RemoveDelegateType RemoveDelegate1)
	{
		RemoveDelegateAsync(RemoveDelegate1, null);
	}

	public void RemoveDelegateAsync(RemoveDelegateType RemoveDelegate1, object userState)
	{
		if (RemoveDelegateOperationCompleted == null)
		{
			RemoveDelegateOperationCompleted = OnRemoveDelegateOperationCompleted;
		}
		InvokeAsync("RemoveDelegate", new object[1] { RemoveDelegate1 }, RemoveDelegateOperationCompleted, userState);
	}

	private void OnRemoveDelegateOperationCompleted(object arg)
	{
		if (this.RemoveDelegateCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.RemoveDelegateCompleted(this, new RemoveDelegateCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/UpdateDelegate", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("RequestServerVersionValue")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("UpdateDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public UpdateDelegateResponseMessageType UpdateDelegate([XmlElement("UpdateDelegate", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] UpdateDelegateType UpdateDelegate1)
	{
		object[] array = Invoke("UpdateDelegate", new object[1] { UpdateDelegate1 });
		return (UpdateDelegateResponseMessageType)array[0];
	}

	public IAsyncResult BeginUpdateDelegate(UpdateDelegateType UpdateDelegate1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateDelegate", new object[1] { UpdateDelegate1 }, callback, asyncState);
	}

	public UpdateDelegateResponseMessageType EndUpdateDelegate(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (UpdateDelegateResponseMessageType)array[0];
	}

	public void UpdateDelegateAsync(UpdateDelegateType UpdateDelegate1)
	{
		UpdateDelegateAsync(UpdateDelegate1, null);
	}

	public void UpdateDelegateAsync(UpdateDelegateType UpdateDelegate1, object userState)
	{
		if (UpdateDelegateOperationCompleted == null)
		{
			UpdateDelegateOperationCompleted = OnUpdateDelegateOperationCompleted;
		}
		InvokeAsync("UpdateDelegate", new object[1] { UpdateDelegate1 }, UpdateDelegateOperationCompleted, userState);
	}

	private void OnUpdateDelegateOperationCompleted(object arg)
	{
		if (this.UpdateDelegateCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.UpdateDelegateCompleted(this, new UpdateDelegateCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/GetUserAvailability", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ProxyRequestTypeHeader")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetUserAvailabilityResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetUserAvailabilityResponseType GetUserAvailability([XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetUserAvailabilityRequestType GetUserAvailabilityRequest)
	{
		object[] array = Invoke("GetUserAvailability", new object[1] { GetUserAvailabilityRequest });
		return (GetUserAvailabilityResponseType)array[0];
	}

	public IAsyncResult BeginGetUserAvailability(GetUserAvailabilityRequestType GetUserAvailabilityRequest, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetUserAvailability", new object[1] { GetUserAvailabilityRequest }, callback, asyncState);
	}

	public GetUserAvailabilityResponseType EndGetUserAvailability(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (GetUserAvailabilityResponseType)array[0];
	}

	public void GetUserAvailabilityAsync(GetUserAvailabilityRequestType GetUserAvailabilityRequest)
	{
		GetUserAvailabilityAsync(GetUserAvailabilityRequest, null);
	}

	public void GetUserAvailabilityAsync(GetUserAvailabilityRequestType GetUserAvailabilityRequest, object userState)
	{
		if (GetUserAvailabilityOperationCompleted == null)
		{
			GetUserAvailabilityOperationCompleted = OnGetUserAvailabilityOperationCompleted;
		}
		InvokeAsync("GetUserAvailability", new object[1] { GetUserAvailabilityRequest }, GetUserAvailabilityOperationCompleted, userState);
	}

	private void OnGetUserAvailabilityOperationCompleted(object arg)
	{
		if (this.GetUserAvailabilityCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetUserAvailabilityCompleted(this, new GetUserAvailabilityCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/GetUserOofSettings", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetUserOofSettingsResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetUserOofSettingsResponse GetUserOofSettings([XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetUserOofSettingsRequest GetUserOofSettingsRequest)
	{
		object[] array = Invoke("GetUserOofSettings", new object[1] { GetUserOofSettingsRequest });
		return (GetUserOofSettingsResponse)array[0];
	}

	public IAsyncResult BeginGetUserOofSettings(GetUserOofSettingsRequest GetUserOofSettingsRequest, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetUserOofSettings", new object[1] { GetUserOofSettingsRequest }, callback, asyncState);
	}

	public GetUserOofSettingsResponse EndGetUserOofSettings(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (GetUserOofSettingsResponse)array[0];
	}

	public void GetUserOofSettingsAsync(GetUserOofSettingsRequest GetUserOofSettingsRequest)
	{
		GetUserOofSettingsAsync(GetUserOofSettingsRequest, null);
	}

	public void GetUserOofSettingsAsync(GetUserOofSettingsRequest GetUserOofSettingsRequest, object userState)
	{
		if (GetUserOofSettingsOperationCompleted == null)
		{
			GetUserOofSettingsOperationCompleted = OnGetUserOofSettingsOperationCompleted;
		}
		InvokeAsync("GetUserOofSettings", new object[1] { GetUserOofSettingsRequest }, GetUserOofSettingsOperationCompleted, userState);
	}

	private void OnGetUserOofSettingsOperationCompleted(object arg)
	{
		if (this.GetUserOofSettingsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetUserOofSettingsCompleted(this, new GetUserOofSettingsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/SetUserOofSettings", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("SetUserOofSettingsResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public SetUserOofSettingsResponse SetUserOofSettings([XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] SetUserOofSettingsRequest SetUserOofSettingsRequest)
	{
		object[] array = Invoke("SetUserOofSettings", new object[1] { SetUserOofSettingsRequest });
		return (SetUserOofSettingsResponse)array[0];
	}

	public IAsyncResult BeginSetUserOofSettings(SetUserOofSettingsRequest SetUserOofSettingsRequest, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SetUserOofSettings", new object[1] { SetUserOofSettingsRequest }, callback, asyncState);
	}

	public SetUserOofSettingsResponse EndSetUserOofSettings(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (SetUserOofSettingsResponse)array[0];
	}

	public void SetUserOofSettingsAsync(SetUserOofSettingsRequest SetUserOofSettingsRequest)
	{
		SetUserOofSettingsAsync(SetUserOofSettingsRequest, null);
	}

	public void SetUserOofSettingsAsync(SetUserOofSettingsRequest SetUserOofSettingsRequest, object userState)
	{
		if (SetUserOofSettingsOperationCompleted == null)
		{
			SetUserOofSettingsOperationCompleted = OnSetUserOofSettingsOperationCompleted;
		}
		InvokeAsync("SetUserOofSettings", new object[1] { SetUserOofSettingsRequest }, SetUserOofSettingsOperationCompleted, userState);
	}

	private void OnSetUserOofSettingsOperationCompleted(object arg)
	{
		if (this.SetUserOofSettingsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SetUserOofSettingsCompleted(this, new SetUserOofSettingsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
