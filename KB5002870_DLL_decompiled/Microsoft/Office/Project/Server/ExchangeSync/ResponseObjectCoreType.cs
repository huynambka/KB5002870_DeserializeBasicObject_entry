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
[XmlInclude(typeof(AcceptItemType))]
[XmlInclude(typeof(AcceptSharingInvitationType))]
[XmlInclude(typeof(CancelCalendarItemType))]
[XmlInclude(typeof(DeclineItemType))]
[XmlInclude(typeof(ForwardItemType))]
[XmlInclude(typeof(PostReplyItemBaseType))]
[XmlInclude(typeof(PostReplyItemType))]
[XmlInclude(typeof(ReferenceItemResponseType))]
[XmlInclude(typeof(RemoveItemType))]
[XmlInclude(typeof(ReplyAllToItemType))]
[XmlInclude(typeof(ReplyToItemType))]
[XmlInclude(typeof(ResponseObjectType))]
[XmlInclude(typeof(SmartResponseBaseType))]
[XmlInclude(typeof(SmartResponseType))]
[XmlInclude(typeof(SuppressReadReceiptType))]
[XmlInclude(typeof(TentativelyAcceptItemType))]
[XmlInclude(typeof(WellKnownResponseObjectType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class ResponseObjectCoreType : MessageType
{
	private ItemIdType referenceItemIdField;

	public ItemIdType ReferenceItemId
	{
		get
		{
			return referenceItemIdField;
		}
		set
		{
			referenceItemIdField = value;
		}
	}
}
