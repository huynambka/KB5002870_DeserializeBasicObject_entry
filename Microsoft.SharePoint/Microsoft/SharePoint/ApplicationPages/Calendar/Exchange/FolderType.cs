using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E4A RID: 3658
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(TasksFolderType))]
	[XmlInclude(typeof(SearchFolderType))]
	[Serializable]
	public class FolderType : BaseFolderType
	{
		// Token: 0x17002F3E RID: 12094
		// (get) Token: 0x06009B53 RID: 39763 RVA: 0x0040AD94 File Offset: 0x00408F94
		// (set) Token: 0x06009B54 RID: 39764 RVA: 0x0040AD9C File Offset: 0x00408F9C
		[XmlElement(Order = 0)]
		public PermissionSetType PermissionSet
		{
			get
			{
				return this.permissionSetField;
			}
			set
			{
				this.permissionSetField = value;
			}
		}

		// Token: 0x17002F3F RID: 12095
		// (get) Token: 0x06009B55 RID: 39765 RVA: 0x0040ADA5 File Offset: 0x00408FA5
		// (set) Token: 0x06009B56 RID: 39766 RVA: 0x0040ADAD File Offset: 0x00408FAD
		[XmlElement(Order = 1)]
		public int UnreadCount
		{
			get
			{
				return this.unreadCountField;
			}
			set
			{
				this.unreadCountField = value;
			}
		}

		// Token: 0x17002F40 RID: 12096
		// (get) Token: 0x06009B57 RID: 39767 RVA: 0x0040ADB6 File Offset: 0x00408FB6
		// (set) Token: 0x06009B58 RID: 39768 RVA: 0x0040ADBE File Offset: 0x00408FBE
		[XmlIgnore]
		public bool UnreadCountSpecified
		{
			get
			{
				return this.unreadCountFieldSpecified;
			}
			set
			{
				this.unreadCountFieldSpecified = value;
			}
		}

		// Token: 0x040058DA RID: 22746
		private PermissionSetType permissionSetField;

		// Token: 0x040058DB RID: 22747
		private int unreadCountField;

		// Token: 0x040058DC RID: 22748
		private bool unreadCountFieldSpecified;
	}
}
