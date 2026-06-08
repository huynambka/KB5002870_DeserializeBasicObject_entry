using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ED2 RID: 3794
	[DebuggerStepThrough]
	[XmlInclude(typeof(AppendToFolderFieldType))]
	[DesignerCategory("code")]
	[XmlInclude(typeof(DeleteFolderFieldType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(SetFolderFieldType))]
	[Serializable]
	public class FolderChangeDescriptionType : ChangeDescriptionType
	{
	}
}
