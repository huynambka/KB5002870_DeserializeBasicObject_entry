using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlInclude(typeof(ConvertIdResponseType))]
[XmlInclude(typeof(CopyFolderResponseType))]
[XmlInclude(typeof(CopyItemResponseType))]
[XmlInclude(typeof(CreateAttachmentResponseType))]
[XmlInclude(typeof(CreateFolderResponseType))]
[XmlInclude(typeof(CreateItemResponseType))]
[XmlInclude(typeof(CreateManagedFolderResponseType))]
[XmlInclude(typeof(CreateUserConfigurationResponseType))]
[XmlInclude(typeof(DeleteAttachmentResponseType))]
[XmlInclude(typeof(DeleteFolderResponseType))]
[XmlInclude(typeof(DeleteItemResponseType))]
[XmlInclude(typeof(DeleteUserConfigurationResponseType))]
[XmlInclude(typeof(ExpandDLResponseType))]
[XmlInclude(typeof(FindFolderResponseType))]
[XmlInclude(typeof(FindItemResponseType))]
[XmlInclude(typeof(GetAttachmentResponseType))]
[XmlInclude(typeof(GetEventsResponseType))]
[XmlInclude(typeof(GetFolderResponseType))]
[XmlInclude(typeof(GetItemResponseType))]
[XmlInclude(typeof(GetServerTimeZonesResponseType))]
[XmlInclude(typeof(GetUserConfigurationResponseType))]
[XmlInclude(typeof(MoveFolderResponseType))]
[XmlInclude(typeof(MoveItemResponseType))]
[XmlInclude(typeof(ResolveNamesResponseType))]
[XmlInclude(typeof(SendItemResponseType))]
[XmlInclude(typeof(SendNotificationResponseType))]
[XmlInclude(typeof(SubscribeResponseType))]
[XmlInclude(typeof(SyncFolderHierarchyResponseType))]
[XmlInclude(typeof(SyncFolderItemsResponseType))]
[XmlInclude(typeof(UnsubscribeResponseType))]
[XmlInclude(typeof(UpdateFolderResponseType))]
[XmlInclude(typeof(UpdateItemResponseType))]
[XmlInclude(typeof(UpdateUserConfigurationResponseType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class BaseResponseMessageType
{
	private ArrayOfResponseMessagesType responseMessagesField;

	public ArrayOfResponseMessagesType ResponseMessages
	{
		get
		{
			return responseMessagesField;
		}
		set
		{
			responseMessagesField = value;
		}
	}
}
