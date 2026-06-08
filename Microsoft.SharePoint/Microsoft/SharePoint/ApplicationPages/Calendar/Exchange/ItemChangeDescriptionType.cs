using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ED0 RID: 3792
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(AppendToItemFieldType))]
	[XmlInclude(typeof(SetItemFieldType))]
	[XmlInclude(typeof(DeleteItemFieldType))]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ItemChangeDescriptionType : ChangeDescriptionType
	{
	}
}
