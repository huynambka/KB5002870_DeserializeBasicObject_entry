using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Portal.WebControls;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.42")]
[WebServiceBinding(Name = "ExchangeServiceBinding", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
[XmlInclude(typeof(AttachmentType))]
[XmlInclude(typeof(AttendeeConflictData))]
[XmlInclude(typeof(BaseEmailAddressType))]
[XmlInclude(typeof(BaseFolderIdType))]
[XmlInclude(typeof(BaseFolderType))]
[XmlInclude(typeof(BaseGroupByType))]
[XmlInclude(typeof(BaseItemIdType))]
[XmlInclude(typeof(BasePagingType))]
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

	private ServerVersionInfo serverVersionInfoValueField;

	private SendOrPostCallback ResolveNamesOperationCompleted;

	private SendOrPostCallback ExpandDLOperationCompleted;

	private SendOrPostCallback FindFolderOperationCompleted;

	private SendOrPostCallback FindItemOperationCompleted;

	private SendOrPostCallback GetFolderOperationCompleted;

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

	private AvailabilityProxyRequestType proxyRequestTypeHeaderField;

	private SendOrPostCallback GetUserAvailabilityOperationCompleted;

	private SendOrPostCallback GetUserOofSettingsOperationCompleted;

	private SendOrPostCallback SetUserOofSettingsOperationCompleted;

	private bool useDefaultCredentialsSetExplicitly;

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

	public new string Url
	{
		get
		{
			return base.Url;
		}
		set
		{
			if (IsLocalFileSystemWebService(base.Url) && !useDefaultCredentialsSetExplicitly && !IsLocalFileSystemWebService(value))
			{
				base.UseDefaultCredentials = false;
			}
			base.Url = value;
		}
	}

	public new bool UseDefaultCredentials
	{
		get
		{
			return base.UseDefaultCredentials;
		}
		set
		{
			base.UseDefaultCredentials = value;
			useDefaultCredentialsSetExplicitly = true;
		}
	}

	public event ResolveNamesCompletedEventHandler ResolveNamesCompleted;

	public event ExpandDLCompletedEventHandler ExpandDLCompleted;

	public event FindFolderCompletedEventHandler FindFolderCompleted;

	public event FindItemCompletedEventHandler FindItemCompleted;

	public event GetFolderCompletedEventHandler GetFolderCompleted;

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

	public event GetUserAvailabilityCompletedEventHandler GetUserAvailabilityCompleted;

	public event GetUserOofSettingsCompletedEventHandler GetUserOofSettingsCompleted;

	public event SetUserOofSettingsCompletedEventHandler SetUserOofSettingsCompleted;

	public ExchangeServiceBinding(Uri uri)
		: this(uri.AbsoluteUri)
	{
	}

	public ExchangeServiceBinding(string url)
	{
		Url = url;
		if (IsLocalFileSystemWebService(Url))
		{
			UseDefaultCredentials = true;
			useDefaultCredentialsSetExplicitly = false;
		}
		else
		{
			useDefaultCredentialsSetExplicitly = true;
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/ResolveNames", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("ResolveNamesResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public ResolveNamesResponseType ResolveNames([XmlElement("ResolveNames", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] ResolveNamesType ResolveNames1)
	{
		object[] array = Invoke("ResolveNames", new object[1] { ResolveNames1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("ExpandDLResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public ExpandDLResponseType ExpandDL([XmlElement("ExpandDL", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] ExpandDLType ExpandDL1)
	{
		object[] array = Invoke("ExpandDL", new object[1] { ExpandDL1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("FindFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public FindFolderResponseType FindFolder([XmlElement("FindFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] FindFolderType FindFolder1)
	{
		object[] array = Invoke("FindFolder", new object[1] { FindFolder1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("FindItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public FindItemResponseType FindItem([XmlElement("FindItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] FindItemType FindItem1)
	{
		object[] array = Invoke("FindItem", new object[1] { FindItem1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetFolderResponseType GetFolder([XmlElement("GetFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetFolderType GetFolder1)
	{
		object[] array = Invoke("GetFolder", new object[1] { GetFolder1 });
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

	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/CreateFolder", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[SoapHeader("ExchangeImpersonation")]
	[SoapHeader("MailboxCulture")]
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CreateFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CreateFolderResponseType CreateFolder([XmlElement("CreateFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CreateFolderType CreateFolder1)
	{
		object[] array = Invoke("CreateFolder", new object[1] { CreateFolder1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("DeleteFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public DeleteFolderResponseType DeleteFolder([XmlElement("DeleteFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] DeleteFolderType DeleteFolder1)
	{
		object[] array = Invoke("DeleteFolder", new object[1] { DeleteFolder1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("UpdateFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public UpdateFolderResponseType UpdateFolder([XmlElement("UpdateFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] UpdateFolderType UpdateFolder1)
	{
		object[] array = Invoke("UpdateFolder", new object[1] { UpdateFolder1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("MoveFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public MoveFolderResponseType MoveFolder([XmlElement("MoveFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] MoveFolderType MoveFolder1)
	{
		object[] array = Invoke("MoveFolder", new object[1] { MoveFolder1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CopyFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CopyFolderResponseType CopyFolder([XmlElement("CopyFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CopyFolderType CopyFolder1)
	{
		object[] array = Invoke("CopyFolder", new object[1] { CopyFolder1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("SubscribeResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public SubscribeResponseType Subscribe([XmlElement("Subscribe", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] SubscribeType Subscribe1)
	{
		object[] array = Invoke("Subscribe", new object[1] { Subscribe1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("UnsubscribeResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public UnsubscribeResponseType Unsubscribe([XmlElement("Unsubscribe", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] UnsubscribeType Unsubscribe1)
	{
		object[] array = Invoke("Unsubscribe", new object[1] { Unsubscribe1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetEventsResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetEventsResponseType GetEvents([XmlElement("GetEvents", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetEventsType GetEvents1)
	{
		object[] array = Invoke("GetEvents", new object[1] { GetEvents1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("SyncFolderHierarchyResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public SyncFolderHierarchyResponseType SyncFolderHierarchy([XmlElement("SyncFolderHierarchy", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] SyncFolderHierarchyType SyncFolderHierarchy1)
	{
		object[] array = Invoke("SyncFolderHierarchy", new object[1] { SyncFolderHierarchy1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("SyncFolderItemsResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public SyncFolderItemsResponseType SyncFolderItems([XmlElement("SyncFolderItems", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] SyncFolderItemsType SyncFolderItems1)
	{
		object[] array = Invoke("SyncFolderItems", new object[1] { SyncFolderItems1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CreateManagedFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CreateManagedFolderResponseType CreateManagedFolder([XmlElement("CreateManagedFolder", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CreateManagedFolderRequestType CreateManagedFolder1)
	{
		object[] array = Invoke("CreateManagedFolder", new object[1] { CreateManagedFolder1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetItemResponseType GetItem([XmlElement("GetItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetItemType GetItem1)
	{
		object[] array = Invoke("GetItem", new object[1] { GetItem1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CreateItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CreateItemResponseType CreateItem([XmlElement("CreateItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CreateItemType CreateItem1)
	{
		object[] array = Invoke("CreateItem", new object[1] { CreateItem1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("DeleteItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public DeleteItemResponseType DeleteItem([XmlElement("DeleteItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] DeleteItemType DeleteItem1)
	{
		object[] array = Invoke("DeleteItem", new object[1] { DeleteItem1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("UpdateItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public UpdateItemResponseType UpdateItem([XmlElement("UpdateItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] UpdateItemType UpdateItem1)
	{
		object[] array = Invoke("UpdateItem", new object[1] { UpdateItem1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("SendItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public SendItemResponseType SendItem([XmlElement("SendItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] SendItemType SendItem1)
	{
		object[] array = Invoke("SendItem", new object[1] { SendItem1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("MoveItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public MoveItemResponseType MoveItem([XmlElement("MoveItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] MoveItemType MoveItem1)
	{
		object[] array = Invoke("MoveItem", new object[1] { MoveItem1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CopyItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CopyItemResponseType CopyItem([XmlElement("CopyItem", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CopyItemType CopyItem1)
	{
		object[] array = Invoke("CopyItem", new object[1] { CopyItem1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("CreateAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public CreateAttachmentResponseType CreateAttachment([XmlElement("CreateAttachment", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] CreateAttachmentType CreateAttachment1)
	{
		object[] array = Invoke("CreateAttachment", new object[1] { CreateAttachment1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("DeleteAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public DeleteAttachmentResponseType DeleteAttachment([XmlElement("DeleteAttachment", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] DeleteAttachmentType DeleteAttachment1)
	{
		object[] array = Invoke("DeleteAttachment", new object[1] { DeleteAttachment1 });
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
	[SoapHeader("SerializedSecurityContext")]
	[SoapHeader("ServerVersionInfoValue", Direction = SoapHeaderDirection.Out)]
	[return: XmlElement("GetAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	public GetAttachmentResponseType GetAttachment([XmlElement("GetAttachment", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] GetAttachmentType GetAttachment1)
	{
		object[] array = Invoke("GetAttachment", new object[1] { GetAttachment1 });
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

	private bool IsLocalFileSystemWebService(string url)
	{
		if (url == null || url == string.Empty)
		{
			return false;
		}
		Uri uri = new Uri(url);
		if (uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}
}
