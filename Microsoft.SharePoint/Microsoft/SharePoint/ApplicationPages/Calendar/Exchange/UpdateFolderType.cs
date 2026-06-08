using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F09 RID: 3849
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class UpdateFolderType : BaseRequestType
	{
		// Token: 0x1700308A RID: 12426
		// (get) Token: 0x06009E90 RID: 40592 RVA: 0x0040C8CF File Offset: 0x0040AACF
		// (set) Token: 0x06009E91 RID: 40593 RVA: 0x0040C8D7 File Offset: 0x0040AAD7
		[XmlArray(Order = 0)]
		[XmlArrayItem("FolderChange", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		public FolderChangeType[] FolderChanges
		{
			get
			{
				return this.folderChangesField;
			}
			set
			{
				this.folderChangesField = value;
			}
		}

		// Token: 0x04005AB6 RID: 23222
		private FolderChangeType[] folderChangesField;
	}
}
