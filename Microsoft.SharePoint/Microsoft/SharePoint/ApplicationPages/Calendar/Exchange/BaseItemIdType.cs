using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DD0 RID: 3536
	[XmlInclude(typeof(RecurringMasterItemIdType))]
	[XmlInclude(typeof(OccurrenceItemIdType))]
	[XmlInclude(typeof(ItemIdType))]
	[DebuggerStepThrough]
	[XmlInclude(typeof(RootItemIdType))]
	[XmlInclude(typeof(AttachmentIdType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(RequestAttachmentIdType))]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public abstract class BaseItemIdType
	{
	}
}
