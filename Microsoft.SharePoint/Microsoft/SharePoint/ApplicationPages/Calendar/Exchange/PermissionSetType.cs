using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E49 RID: 3657
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class PermissionSetType
	{
		// Token: 0x17002F3C RID: 12092
		// (get) Token: 0x06009B4E RID: 39758 RVA: 0x0040AD6A File Offset: 0x00408F6A
		// (set) Token: 0x06009B4F RID: 39759 RVA: 0x0040AD72 File Offset: 0x00408F72
		[XmlArray(Order = 0)]
		[XmlArrayItem("Permission", IsNullable = false)]
		public PermissionType[] Permissions
		{
			get
			{
				return this.permissionsField;
			}
			set
			{
				this.permissionsField = value;
			}
		}

		// Token: 0x17002F3D RID: 12093
		// (get) Token: 0x06009B50 RID: 39760 RVA: 0x0040AD7B File Offset: 0x00408F7B
		// (set) Token: 0x06009B51 RID: 39761 RVA: 0x0040AD83 File Offset: 0x00408F83
		[XmlArrayItem("UnknownEntry", IsNullable = false)]
		[XmlArray(Order = 1)]
		public string[] UnknownEntries
		{
			get
			{
				return this.unknownEntriesField;
			}
			set
			{
				this.unknownEntriesField = value;
			}
		}

		// Token: 0x040058D8 RID: 22744
		private PermissionType[] permissionsField;

		// Token: 0x040058D9 RID: 22745
		private string[] unknownEntriesField;
	}
}
