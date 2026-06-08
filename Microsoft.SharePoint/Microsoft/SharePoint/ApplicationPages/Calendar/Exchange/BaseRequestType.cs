using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EE3 RID: 3811
	[XmlInclude(typeof(SyncFolderHierarchyType))]
	[XmlInclude(typeof(MoveFolderType))]
	[XmlInclude(typeof(DeleteFolderType))]
	[XmlInclude(typeof(FindFolderType))]
	[XmlInclude(typeof(CreateFolderType))]
	[XmlInclude(typeof(GetFolderType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[XmlInclude(typeof(UpdateDelegateType))]
	[XmlInclude(typeof(RemoveDelegateType))]
	[XmlInclude(typeof(AddDelegateType))]
	[XmlInclude(typeof(GetDelegateType))]
	[XmlInclude(typeof(ConvertIdType))]
	[XmlInclude(typeof(SetUserOofSettingsRequest))]
	[XmlInclude(typeof(GetUserOofSettingsRequest))]
	[XmlInclude(typeof(GetUserAvailabilityRequestType))]
	[XmlInclude(typeof(SyncFolderItemsType))]
	[XmlInclude(typeof(BaseDelegateType))]
	[XmlInclude(typeof(CopyFolderType))]
	[XmlInclude(typeof(UnsubscribeType))]
	[XmlInclude(typeof(SubscribeType))]
	[XmlInclude(typeof(CreateManagedFolderRequestType))]
	[XmlInclude(typeof(ExpandDLType))]
	[XmlInclude(typeof(ResolveNamesType))]
	[XmlInclude(typeof(GetAttachmentType))]
	[XmlInclude(typeof(DeleteAttachmentType))]
	[XmlInclude(typeof(CreateAttachmentType))]
	[XmlInclude(typeof(BaseMoveCopyFolderType))]
	[XmlInclude(typeof(SendItemType))]
	[XmlInclude(typeof(GetEventsType))]
	[XmlInclude(typeof(BaseMoveCopyItemType))]
	[XmlInclude(typeof(CopyItemType))]
	[XmlInclude(typeof(MoveItemType))]
	[XmlInclude(typeof(FindItemType))]
	[XmlInclude(typeof(DeleteItemType))]
	[XmlInclude(typeof(UpdateItemType))]
	[XmlInclude(typeof(CreateItemType))]
	[XmlInclude(typeof(GetItemType))]
	[XmlInclude(typeof(UpdateFolderType))]
	[Serializable]
	public abstract class BaseRequestType
	{
	}
}
